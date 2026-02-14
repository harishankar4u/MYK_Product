using Azure.Storage;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Productsvc.Services
{
    using MYK.Core.Extensions;
    using Productsvc.Constants;
    using Productsvc.Contracts;
    using Productsvc.Models;
    using Productsvc.Models.Request;
    using Productsvc.Models.Response;
    using System.IO;
    using System.Text;

    /// <summary>
    /// BlobManager
    /// </summary>
    public class BlobManager : IBlobManager
    {
        private readonly ILogger<BlobManager> _logger;
        private readonly string blobContainerName;
        private readonly string blobTempContainerName;
        private readonly string connectionString;
        private readonly int minutesForSAS;
        private readonly BlobServiceClient _serviceClient;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="config"></param>
        /// <param name="logger"></param>
        public BlobManager(IConfiguration config, ILogger<BlobManager> logger)
        {
            connectionString = Environment.GetEnvironmentVariable(ServiceConstants.BlobConnectionString).DecodingFromBase64();
            blobContainerName = ServiceConstants.ReadContainerName;
            blobTempContainerName = ServiceConstants.WriteContainerName;
            minutesForSAS = Convert.ToInt32(config.GetSection("BlobStorageSettings:SASTimeOutMinutes").Value);
            _logger = logger;
            _serviceClient = new BlobServiceClient(connectionString);
        }
        /// <summary>
        /// CreateContentsAsync
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BlobContentInfo> CreateContentsAsync(CreateContentRequest request)
        {
            var resource = $"files/{request.FileNameWithExtension}";
            var container = _serviceClient.GetBlobContainerClient(blobContainerName);
            var blobClient = container.GetBlobClient(resource);
            var bytes = Encoding.UTF8.GetBytes(request.Contents);
            using var memStream = new MemoryStream(bytes);
            var resp = await blobClient.UploadAsync(memStream,
                new BlobHttpHeaders { ContentType = request.FileNameWithExtension.GetContentType() });
            return resp;
        }

        /// <summary>
        /// Upload blob file
        /// </summary>
        /// <param name="blobrequest"></param>
        /// <returns></returns>        
        public async Task<BlobContentInfo> CreateAsync(CreateBlobRequest blobrequest)
        {

            //Console.WriteLine("\nTransfer started...");

            var blobName = $"{blobrequest.FileCategory}/{blobrequest.FileNameWithExtension}";
            var blob = new BlobClient(connectionString, blobTempContainerName, blobName);
            using (Stream stream = blobrequest.Attachment.OpenReadStream())
            {
                // Upload the stream to the blob
                var resp = await blob.UploadAsync(stream);
                return resp;
            }
        }
        /// <summary>
        /// DeleteAsync
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(DeleteBlobRequest request)
        {
            var resource = $"{request.FileCategory}/{request.FileNameWithExtension}";
            var container = _serviceClient.GetBlobContainerClient(blobContainerName);
            var blobClient = container.GetBlobClient(resource);
            return await blobClient.DeleteIfExistsAsync();
        }
        /// <summary>
        /// GetByIdAsync
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<IEnumerable<BlobQueryResponse>> GetByIdAsync(GetBlobRequest request)
        {
            List<BlobQueryResponse> response = new();
            if (request.FileNameWithExtension == null)
            {
                return response.AsEnumerable();
            }

            var (sasURI, sasToken) = await GenerateSASURL(blobContainerName, string.Empty, minutesForSAS, SASResourceLevel.ContainerLevel);

            await Task.Run(() =>
            {
                foreach (string fileName in request.FileNameWithExtension)
                {
                    response.Add(new BlobQueryResponse
                    {
                        URI = $"{sasURI}/{request.FileCategory + "/" + fileName}?{sasToken}",
                        ThumbnailURI = $"{sasURI}/{request.FileCategory + "/thumb_" + fileName}?{sasToken}"
                    });
                }
            });
            return response.AsEnumerable();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="containerName"></param>
        /// <param name="blobName"></param>
        /// <param name="minutes"></param>
        /// <param name="sASResourceLevel"></param>
        /// <returns></returns>
        private async Task<(string sasURI, string sasToken)> GenerateSASURL(string containerName, string blobName, int minutes, SASResourceLevel sASResourceLevel)
        {
            BlobContainerClient containerClient = _serviceClient.GetBlobContainerClient(containerName);
            BlobClient blobClient = containerClient.GetBlobClient(blobName);
            Azure.Storage.Sas.BlobSasBuilder blobSasBuilder = new()
            {
                BlobContainerName = containerName,
                BlobName = blobName,
                Resource = ((sASResourceLevel == SASResourceLevel.BlobResourceLevel) ? "b" : "c"),
                StartsOn = DateTime.UtcNow,
                ExpiresOn = DateTime.UtcNow.AddMinutes(minutes),//Let SAS token expire after given minutes.
            };
            //User will only be able to read the blob and it's properties
            blobSasBuilder.SetPermissions(Azure.Storage.Sas.BlobSasPermissions.Read);

            var token = blobSasBuilder.ToSasQueryParameters(
                new StorageSharedKeyCredential(await GetKeyValueFromConnectionString("AccountName"),
                await GetKeyValueFromConnectionString("AccountKey"))).ToString();
            var uri = ((sASResourceLevel == SASResourceLevel.BlobResourceLevel) ? $"{blobClient.Uri}" : $"{containerClient.Uri}");
            return (uri, token);
        }
        public async Task<(string sasURI, string sasToken)> GenerateSASURL(string blobName, int minutes, SASResourceLevel sASResourceLevel)
        {
            BlobContainerClient containerClient = _serviceClient.GetBlobContainerClient(blobContainerName);
            BlobClient blobClient = containerClient.GetBlobClient(blobName);
            Azure.Storage.Sas.BlobSasBuilder blobSasBuilder = new()
            {
                BlobContainerName = blobContainerName,
                BlobName = blobName,
                Resource = ((sASResourceLevel == SASResourceLevel.BlobResourceLevel) ? "b" : "c"),
                StartsOn = DateTime.UtcNow,
                ExpiresOn = DateTime.UtcNow.AddMinutes(minutes),//Let SAS token expire after given minutes.
            };
            //User will only be able to read the blob and it's properties
            blobSasBuilder.SetPermissions(Azure.Storage.Sas.BlobSasPermissions.Read);

            var token = blobSasBuilder.ToSasQueryParameters(
                new StorageSharedKeyCredential(await GetKeyValueFromConnectionString("AccountName"),
                await GetKeyValueFromConnectionString("AccountKey"))).ToString();
            var uri = ((sASResourceLevel == SASResourceLevel.BlobResourceLevel) ? $"{blobClient.Uri}" : $"{containerClient.Uri}");
            return (uri, token);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        private async Task<string> GetKeyValueFromConnectionString(string key)
        {
            IDictionary<string, string> settings = new Dictionary<string, string>();
            var splitted = connectionString.Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (var nameValue in splitted)
            {
                var splittedNameValue = nameValue.Split(new char[] { '=' }, 2);
                settings.Add(splittedNameValue[0], splittedNameValue[1]);
            }
            return settings[key];
        }
        public async Task<BlobContentInfo> UploadAsync(UploadBlobRequest blobrequest)
        {
            var blobName = $"{blobrequest.FileCategory}/{blobrequest.FileNameWithExtension}";
            var blob = new BlobClient(connectionString, blobrequest.ContainerName, blobName);
            using Stream stream = blobrequest.Attachment.OpenReadStream();
            // Upload the stream to the blob
            var resp = await blob.UploadAsync(stream);
            return resp;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="directory"></param>
        /// <param name="fileNameWithextension"></param>
        /// <param name="minutes"></param>
        /// <returns></returns>
        public async Task<BlobQueryResponse> GetAsync(string directory, string fileNameWithextension, int minutes)
        {
            var blobref = directory + "/" + fileNameWithextension;
            var (sasURI, sasToken) = await GenerateSASURL(blobContainerName, blobref, Convert.ToInt32(minutes), SASResourceLevel.BlobResourceLevel);

            return new BlobQueryResponse
            {
                URI = $"{sasURI}?{sasToken}"
            };
        }
    }


}
