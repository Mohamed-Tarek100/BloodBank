using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.PatientRequest.Dtos;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.Text;

namespace BloodBank.Infrastructure.Services
{
    public class LocalFileStorage : IFileStorage
    {
        private readonly string _root;
        public LocalFileStorage(IWebHostEnvironment env)
            => _root = Path.Combine(env.ContentRootPath, "uploads");
        public Task DeleteAsync(string path, CancellationToken ct = default)
        {
            var full = Path.Combine(_root, path);
            if (File.Exists(full)) File.Delete(full);
            return Task.CompletedTask;
        }

        public async Task<string> SaveAsync(FileDto file, string folder, CancellationToken ct = default)
        {
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();// png, jpg etc.....
            var name = $"{Guid.NewGuid()}{ext}";
            var dir = Path.Combine(_root, folder);
            Directory.CreateDirectory(dir);

            await using var fileStream = File.Create(Path.Combine(dir, name));
            await file.Content.CopyToAsync(fileStream, ct);

            return $"{folder}/{name}";
        }
    }
}
