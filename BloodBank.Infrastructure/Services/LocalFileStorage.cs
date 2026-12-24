using BloodBank.Application.Common.Interfaces;
using BloodBank.Application.Features.PatientRequest.Dtos;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;
//using static System.Net.WebRequestMethods;

namespace BloodBank.Infrastructure.Services
{
    public class LocalFileStorage : IFileStorage
    {
        private readonly string _root;
        private readonly IHttpContextAccessor _http;

        public LocalFileStorage(IWebHostEnvironment env, IHttpContextAccessor http)
        {
            _root = Path.Combine(env.ContentRootPath, "uploads");
            _http = http;
        }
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



        public string? GetUrl(string? path)
        {
            if (string.IsNullOrWhiteSpace(path)) return null;

            var req = _http.HttpContext!.Request;
            return $"{req.Scheme}://{req.Host}/uploads/{path}";
        }
    }
}
