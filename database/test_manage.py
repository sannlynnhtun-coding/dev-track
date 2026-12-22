import sqlite3
from contextlib import closing
import tempfile
import unittest
from pathlib import Path
import manage


class DatabaseToolTests(unittest.TestCase):
    def setUp(self):
        self.directory = tempfile.TemporaryDirectory()
        self.addCleanup(self.directory.cleanup)
        self.path = Path(self.directory.name) / "runtime.db"
        database = sqlite3.connect(self.path)
        database.executescript((Path(__file__).with_name("legacy") / "sqlite-v1.sql").read_text())
        database.execute("INSERT INTO TblDevelopers (FullName) VALUES ('Preserved developer')")
        database.execute("PRAGMA user_version=0")
        database.commit()
        database.close()

    def test_upgrade_is_repeatable_and_preserves_data(self):
        self.assertEqual(manage.upgrade(self.path), 2)
        self.assertEqual(manage.upgrade(self.path), 2)
        with closing(sqlite3.connect(self.path)) as database:
            self.assertEqual(database.execute("SELECT FullName FROM TblDevelopers").fetchone()[0], "Preserved developer")
        self.assertEqual(len(list(self.path.parent.glob("*.before-upgrade-*.db"))), 1)

    def test_backup_includes_uncheckpointed_wal(self):
        original = sqlite3.connect(self.path)
        try:
            original.execute("INSERT INTO TblDevelopers (FullName) VALUES ('WAL developer')")
            original.commit()
            destination = self.path.with_name("backup.db")
            manage.backup(self.path, destination)
            with closing(sqlite3.connect(destination)) as copy:
                self.assertEqual(copy.execute("SELECT COUNT(*) FROM TblDevelopers").fetchone()[0], 2)
        finally:
            original.close()

    def test_restore_refuses_overwrite_and_preserves_original_with_replace(self):
        snapshot = self.path.with_name("backup.db")
        manage.backup(self.path, snapshot)
        with self.assertRaises(ValueError):
            manage.restore(snapshot, self.path)
        with closing(sqlite3.connect(self.path)) as database:
            database.execute("INSERT INTO TblDevelopers (FullName) VALUES ('Later change')")
            database.commit()
        manage.restore(snapshot, self.path, replace=True)
        with closing(sqlite3.connect(self.path)) as database:
            self.assertEqual(database.execute("SELECT COUNT(*) FROM TblDevelopers").fetchone()[0], 1)
        self.assertEqual(len(list(self.path.parent.glob("*.before-restore-*.db"))), 1)
        self.assertEqual(manage.verify(self.path), 0)

    def test_failed_upgrade_rolls_back_all_changes(self):
        migrations = self.path.parent / "migrations"
        migrations.mkdir()
        (migrations / "001_failure.sql").write_text("CREATE TABLE RollbackProbe (Id INTEGER); SELECT * FROM MissingTable;")
        original = manage.MIGRATIONS
        try:
            manage.MIGRATIONS = migrations
            with self.assertRaises(sqlite3.OperationalError):
                manage.upgrade(self.path)
        finally:
            manage.MIGRATIONS = original
        self.assertEqual(manage.verify(self.path), 0)
        with closing(sqlite3.connect(self.path)) as database:
            self.assertIsNone(database.execute("SELECT name FROM sqlite_master WHERE name='RollbackProbe'").fetchone())

    def test_newer_schema_and_corrupt_backup_are_rejected(self):
        with closing(sqlite3.connect(self.path)) as database:
            database.execute("PRAGMA user_version=999")
            database.commit()
        with self.assertRaises(ValueError):
            manage.upgrade(self.path)
        broken = self.path.with_name("broken.db")
        broken.write_text("not a database")
        with self.assertRaises(sqlite3.DatabaseError):
            manage.restore(broken, self.path, replace=True)
        self.assertEqual(manage.verify(self.path), 999)


if __name__ == "__main__":
    unittest.main()
