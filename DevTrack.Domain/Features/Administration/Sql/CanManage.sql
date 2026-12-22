SELECT EXISTS(SELECT 1 FROM TblUsers u WHERE u.Id=@ActorId AND u.IsActive=1
    AND EXISTS(SELECT 1 FROM TblRolePermissions rp JOIN TblPermissions p ON p.Id=rp.PermissionId
        WHERE rp.RoleId=u.RoleId AND p.PermissionName='administration.manage'));
