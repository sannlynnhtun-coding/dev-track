SELECT s.UserId FROM TblAccessSessions s JOIN TblUsers u ON u.Id = s.UserId
WHERE s.TokenHash = @TokenHash AND s.IsRevoked = 0 AND s.ExpiresAtUtc > @Now AND u.IsActive = 1;
