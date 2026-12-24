using BloodBank.Application.Features.PatientRequest.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Application.Common.Interfaces
{
    public interface IFileStorage
    {
        Task<string> SaveAsync(FileDto file, string folder, CancellationToken ct = default);
        Task DeleteAsync(string path, CancellationToken ct = default);

         string? GetUrl(string? path);
    }
}
