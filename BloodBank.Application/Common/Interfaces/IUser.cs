using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Common.Interfaces
{
    public interface IUser
    {
        string? Id { get; }
        string? Email { get; }
        string? Role { get; }
    }
}
