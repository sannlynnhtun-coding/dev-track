SELECT u.Id AS UserId, u.Username, u.DisplayName, r.RoleName AS Role
FROM TblUsers u JOIN TblRoles r ON r.Id = u.RoleId WHERE u.Id = @UserId AND u.IsActive = 1;
SELECT p.PermissionName FROM TblUsers u
JOIN TblRolePermissions rp ON rp.RoleId = u.RoleId
JOIN TblPermissions p ON p.Id = rp.PermissionId
WHERE u.Id = @UserId AND u.IsActive = 1 ORDER BY p.PermissionName;
