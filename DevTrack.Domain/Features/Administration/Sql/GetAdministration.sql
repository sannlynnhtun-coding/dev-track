SELECT Id,Username,DisplayName,RoleId,IsActive FROM TblUsers ORDER BY Username;
SELECT Id,RoleName FROM TblRoles ORDER BY RoleName;
SELECT Id,PermissionName FROM TblPermissions ORDER BY PermissionName;
SELECT Id,RoleId,PermissionId FROM TblRolePermissions;
