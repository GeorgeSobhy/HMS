using Azure;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using System.Text.Json;
using HMS.Data.ApplicationContext;
using HMS.Entities.Entities;
using HMS.Models.Models.Cached;
using HMS.Settings.Enums;



namespace HMS.Services.AppFileHandler
{
    public interface IAppFileService
    {
        Task<AppFile> UploadAsync(
            IFormFile file,
            AppFileType objectType,
            int objectId);

        Task<CachedFile?> GetFileAsync(
            AppFileType objectType,
            int objectId);

        Task DeleteAsync(
            int objectId,
            AppFileType objectType,
            Guid? exceptfileId = null);
    }

public class AppFileService : IAppFileService
    {
        private readonly BlobContainerClient _container;
        private readonly HMSDbContext _context;
        private readonly IMemoryCache _cache;


        public AppFileService(
    IConfiguration configuration,
    HMSDbContext context,
    IMemoryCache cache,
    BlobServiceClient blobServiceClient)
        {
            _context = context;
            _cache = cache;

            var containerName =
                configuration["AzureBlob:ContainerName"]!;

            _container = blobServiceClient.GetBlobContainerClient(containerName);

            _container.CreateIfNotExists();
        }


        public async Task<AppFile> UploadAsync(
            IFormFile file,
            AppFileType objectType,
            int objectId)
        {

            var extension =
                Path.GetExtension(file.FileName);


            var blobName =
                $"{objectType}/{objectId}/{Guid.NewGuid()}{extension}";


            var blobClient =
                _container.GetBlobClient(blobName);


            using var stream =
                file.OpenReadStream();


            try
            {
                var contentType = ResolveContentType((string)file.ContentType, (string)file.FileName);
                await blobClient.UploadAsync(
                    stream,
                    new BlobUploadOptions
                    {
                        HttpHeaders = new BlobHttpHeaders
                        {
                            ContentType = contentType
                        }
                    });

                var appfile = new AppFile
                {
                    ObjectType = objectType,
                    ObjectId = objectId,
                    BlobName = blobName,
                    FileName = file.FileName
                };

                _context.AppFiles.Add(appfile);
                await _context.SaveChangesAsync();
                _cache.Remove($"appfile:{objectType}:{objectId}");

                return appfile;
            }
            catch
            {
                await blobClient.DeleteIfExistsAsync();
                throw;
            }
        }



        public async Task<CachedFile?> GetFileAsync(
    AppFileType objectType,
    int objectId)
        {
            var cacheKey = $"appfile:{objectType}:{objectId}";

            // ----------------------------
            // Server Memory Cache
            // ----------------------------
            if (_cache.TryGetValue(cacheKey, out CachedFile? cached))
            {
                return cached;
            }

            // ----------------------------
            // SQL
            // ----------------------------
            var file = await _context.AppFiles
                .AsNoTracking()
                .FirstOrDefaultAsync(x =>
                    x.ObjectType == objectType &&
                    x.ObjectId == objectId);

            if (file == null)
                return null;

            // ----------------------------
            // Blob
            // ----------------------------
            var blob = _container.GetBlobClient(file.BlobName);

            try
            {
                var download = await blob.DownloadContentAsync();

                var result = new CachedFile
                {
                    Bytes = download.Value.Content.ToArray(),
                    ContentType = ResolveContentType(
                        download.Value.Details.ContentType,
                        file.FileName),
                    FileName = file.FileName
                };

                // ----------------------------
                // Cache for 1 hour
                // ----------------------------
                _cache.Set(
                    cacheKey,
                    result,
                    TimeSpan.FromHours(1));

                return result;
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                return null;
            }
        }

        private static string ResolveContentType(string? contentType, string fileName)
        {
            if (!string.IsNullOrWhiteSpace(contentType) &&
                !contentType.Equals("application/octet-stream", StringComparison.OrdinalIgnoreCase))
            {
                return contentType;
            }

            return Path.GetExtension(fileName).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "appfile/jpeg",
                ".png" => "appfile/png",
                ".webp" => "appfile/webp",
                ".glb" => "model/gltf-binary",
                ".opus" => "audio/opus",
                _ => "application/octet-stream"
            };
        }


        public async Task DeleteAsync(
            int objectId,
            AppFileType objectType,
            Guid? exceptfileId = null)
        {

            var files = await _context.AppFiles
                .Where(x =>
                    x.ObjectType == objectType &&
                    x.ObjectId == objectId &&
                    (!exceptfileId.HasValue || x.Id != exceptfileId.Value))
                .ToListAsync();

            if (files.Count == 0)
                return;

            foreach (var file in files)
            {
                var blob = _container.GetBlobClient(file.BlobName);
                await blob.DeleteIfExistsAsync();
            }

            _context.AppFiles.RemoveRange(files);

            await _context.SaveChangesAsync();
            _cache.Remove($"appfile:{objectType}:{objectId}");
        }
    }
}
