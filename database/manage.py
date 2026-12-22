"""Explicit SQLite upgrades and consistent backups. Stop the API before upgrade/restore."""
import argparse
from contextlib import closing
from datetime import datetime, timezone
from pathlib import Path
import os
import sqlite3
import tempfile

MIGRATIONS = Path(__file__).with_name("migrations")


def connect(path, readonly=False):
    path = Path(path).resolve()
    if not path.is_file():
        raise ValueError("Database file does not exist.")
    return sqlite3.connect(path.as_uri() + ("?mode=ro" if readonly else "?mode=rw"), uri=True)


def verify(path):
    with closing(connect(path, readonly=True)) as database:
        if database.execute("PRAGMA integrity_check").fetchall() != [("ok",)]:
            raise ValueError("Database integrity check failed.")
        if database.execute("PRAGMA foreign_key_check").fetchall():
            raise ValueError("Database foreign key check failed.")
        return database.execute("PRAGMA user_version").fetchone()[0]


def backup(source, destination):
    source, destination = Path(source).resolve(), Path(destination).resolve()
    if source == destination:
        raise ValueError("Backup must use a different file.")
    destination.parent.mkdir(parents=True, exist_ok=True)
    with destination.open("xb"):
        pass
    try:
        with closing(connect(source, readonly=True)) as original, closing(sqlite3.connect(destination)) as copy:
            original.backup(copy)
        verify(destination)
    except BaseException:
        destination.unlink(missing_ok=True)
        raise


def ensure_stopped(path):
    if Path(path).exists():
        with closing(connect(path)) as database:
            if database.execute("PRAGMA wal_checkpoint(TRUNCATE)").fetchone()[0] != 0:
                raise ValueError("Database is busy; stop all database users first.")
    if any(Path(str(path) + suffix).exists() for suffix in ("-wal", "-shm", "-journal")):
        raise ValueError("Stop all database users and close their connections before upgrade or restore.")


def safety_path(path, operation):
    stamp = datetime.now(timezone.utc).strftime("%Y%m%dT%H%M%S%f")
    return path.with_name(path.stem + ".before-" + operation + "-" + stamp + ".db")


def restore(source, destination, replace=False):
    source, destination = Path(source).resolve(), Path(destination).resolve()
    verify(source)
    if source == destination:
        raise ValueError("Restore must use a different source file.")
    if destination.exists() and not replace:
        raise ValueError("Destination exists; use --replace after stopping the application.")
    ensure_stopped(destination)
    if destination.exists():
        backup(destination, safety_path(destination, "restore"))
    destination.parent.mkdir(parents=True, exist_ok=True)
    descriptor, temporary = tempfile.mkstemp(prefix=".restore-", suffix=".db", dir=destination.parent)
    os.close(descriptor)
    Path(temporary).unlink()
    try:
        backup(source, temporary)
        os.replace(temporary, destination)
    finally:
        Path(temporary).unlink(missing_ok=True)


def upgrade(path):
    path = Path(path).resolve()
    ensure_stopped(path)
    version = verify(path)
    scripts = sorted(MIGRATIONS.glob("[0-9][0-9][0-9]_*.sql"))
    latest = len(scripts)
    if version > latest:
        raise ValueError("Database schema is newer than this application.")
    if version == latest:
        return version
    with closing(connect(path, readonly=True)) as database:
        required = {"TblUsers", "TblRoles", "TblPermissions", "TblTrainingCalendar", "TblLeaveRecords", "TblAssignmentSubmissions"}
        actual = {row[0] for row in database.execute("SELECT name FROM sqlite_master WHERE type='table'")}
        if not required.issubset(actual):
            raise ValueError("This is not a supported DevTrack database.")
    backup(path, safety_path(path, "upgrade"))
    with closing(connect(path)) as database:
        database.execute("PRAGMA foreign_keys=ON")
        pending = []
        for number, script in enumerate(scripts, start=1):
            if int(script.name[:3]) != number:
                raise ValueError("Migration numbers must be contiguous.")
            if number > version:
                pending.append(script.read_text(encoding="utf-8"))
        try:
            database.executescript("BEGIN IMMEDIATE;\n" + "\n".join(pending)
                                   + f"\nPRAGMA user_version={latest};\n")
            if database.execute("PRAGMA foreign_key_check").fetchall():
                raise ValueError("Migration introduced invalid references.")
            database.commit()
        except BaseException:
            database.rollback()
            raise
    verify(path)
    return latest


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    commands = parser.add_subparsers(dest="command", required=True)
    for name in ("verify", "upgrade"):
        commands.add_parser(name).add_argument("database", type=Path)
    for name in ("backup", "restore"):
        command = commands.add_parser(name)
        command.add_argument("source", type=Path)
        command.add_argument("destination", type=Path)
        if name == "restore":
            command.add_argument("--replace", action="store_true")
    args = parser.parse_args()
    if args.command == "verify":
        print("Database verified. Schema version:", verify(args.database))
    elif args.command == "upgrade":
        print("Database upgraded. Schema version:", upgrade(args.database))
    elif args.command == "backup":
        backup(args.source, args.destination)
        print("Consistent backup created and verified.")
    else:
        restore(args.source, args.destination, args.replace)
        print("Database restored and verified.")


if __name__ == "__main__":
    main()
