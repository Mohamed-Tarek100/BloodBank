using BloodBank.Domain.Common;
using BloodBank.Domain.Features.Result;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Domain.Features.Identity
{
    public class RefreshToken:AuditableEntity
    {

        public string? Token { get; }
        public string? UserId { get; }
        public DateTimeOffset ExpiresOnUtc { get; }


        // for ef core
        private RefreshToken()
        {

        }

        private RefreshToken(Guid id, string token, string userId, DateTimeOffset expiresOnUtc) : base(id)
        {
            Token = token;
            UserId = userId;
            ExpiresOnUtc = expiresOnUtc;
        }


        // factory method 
        public static Result<RefreshToken> Create(Guid Id, string token, string userid, DateTimeOffset exprieonutc)
        {
            if (Id == Guid.Empty)
            {
                return RefreshTokenError.IdIsRequired;
            }
            if (string.IsNullOrWhiteSpace(token))
            {
                return RefreshTokenError.TokenRequired;
            }

            if (string.IsNullOrWhiteSpace(userid))
            {
                return RefreshTokenError.UserIdRequired;
            }

            if (exprieonutc <= DateTimeOffset.UtcNow)
            {
                return RefreshTokenError.ExpiryInvalid;
            }

            return new RefreshToken(Id, token, userid, exprieonutc);
        }

    }
}
