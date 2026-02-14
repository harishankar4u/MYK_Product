namespace Productsvc.Services
{
    using Azure.Storage.Blobs;
    using MYK.Core;
    using MYK.Core.Extensions;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using Microsoft.WindowsAzure.Storage;
    using Microsoft.WindowsAzure.Storage.Blob;
    using Productsvc.Constants;
    using Productsvc.Models.Request;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Threading.Tasks;
    using Productsvc.Contracts;

    /// <summary>
    /// 
    /// </summary>
    public class BlobStorageService : IBlobStorage
    {
        private readonly IImageService _imageService;
        private readonly ILogger<BlobStorageService> _logger;
        private readonly string tempContainerName;
        private readonly string blobContainerName;
        private readonly int height;
        private readonly int width;
        private readonly string connectionString;
        //private readonly BlobServiceClient _serviceClient;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="azureKeyVault"></param>
        /// <param name="imageService"></param>
        /// <param name="config"></param>
        /// <param name="logger"></param>
        public BlobStorageService(IImageService imageService,
            IConfiguration config,
            ILogger<BlobStorageService> logger)
        {
            connectionString = Environment.GetEnvironmentVariable("BlobConnectionString").DecodingFromBase64();
            _imageService = imageService;
            tempContainerName = config.GetSection("BlobStorageSettings:TempContainerName").Value;
            blobContainerName = config.GetSection("BlobStorageSettings:BlobContainerName").Value;
            height = Convert.ToInt32(config.GetSection("BlobStorageSettings:Height").Value);
            width = Convert.ToInt32(config.GetSection("BlobStorageSettings:Width").Value);
            _logger = logger;
            //_serviceClient = new BlobServiceClient(connectionString);
            /*var path = Path.GetTempPath();
            inPath = path + @"InputBlob\";
            if (!Directory.Exists(inPath))
            {
                Directory.CreateDirectory(inPath);
            }
            outPath = path + @"OutputBlob\";
            if (!Directory.Exists(outPath))
            {
                Directory.CreateDirectory(outPath);
            }*/
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task ConvertImage(ConvertBlobRequest request)
        {

            var blobref = request.FileCategory + "/" + request.FileNameWithExtension;
            var thumBlobref = request.FileCategory + "/thumb_" + request.FileNameWithExtension;
            //convert image into webp
            await _imageService.ConvertToWebpAsync(blobref, tempContainerName, blobref, blobContainerName, connectionString);
            //convert image into temp_image and delete source file 
            await _imageService.ResizeImageWebpAsync(blobref, tempContainerName, thumBlobref, blobContainerName, connectionString, height, width, false);

            await DeletFromTempBlob(new CreateBlobRequest
            {
                FileCategory = request.FileCategory,
                FileNameWithExtension = request.FileNameWithExtension
            });
        }
        /// <summary>
        /// this method use for video
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task ConvertVideo(ConvertBlobRequest request)
        {

            var blobref = request.FileCategory + "/" + request.FileNameWithExtension;

            CloudStorageAccount storageAccount = CloudStorageAccount.Parse(connectionString);
            CloudBlobClient blobClient = storageAccount.CreateCloudBlobClient();

            CloudBlobContainer sourceContainer = blobClient.GetContainerReference(tempContainerName);
            CloudBlockBlob sourceBlob = sourceContainer.GetBlockBlobReference(blobref);

            CloudBlobContainer destinationContainer = blobClient.GetContainerReference(blobContainerName);
            CloudBlockBlob destinationBlob = destinationContainer.GetBlockBlobReference(blobref);

            await destinationBlob.StartCopyAsync(sourceBlob);

            await sourceBlob.DeleteAsync();

        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="fileName"></param>
        /// <param name="fileCategory"></param>
        /// <returns></returns>
        //public async Task ConvertToWebpAndThumb(string fileName, string fileCategory)
        //{

        //    var iPath = inPath + fileName;
        //    var oFilename = Path.ChangeExtension(fileName, ".webp");
        //    var oThumbFilename = "thumb_" + oFilename;
        //    var oPath = outPath + oFilename;
        //    var oThumbPath = outPath + oThumbFilename;
        //    //for nrml image in webp
        //    _imageService.ConvertToWebpAsync(iPath, oPath);
        //    var request = new CreateBlobRequest()
        //    {
        //        FileNameWithExtension = oFilename,
        //        FileCategory = fileCategory,
        //        FilePath = oPath
        //    };
        //    await CreateImageInBlob(request);


        //    //for thumb image in webp
        //    _imageService.ResizeImageWebpAsync(iPath, oThumbPath, height, width, false);
        //    request = new CreateBlobRequest()
        //    {
        //        FileNameWithExtension = oThumbFilename,
        //        FileCategory = fileCategory,
        //        FilePath = oThumbPath
        //    };
        //    await CreateImageInBlob(request);


        //    //delete from temp blob storage
        //    request = new CreateBlobRequest()
        //    {
        //        FileNameWithExtension = fileName,
        //        FileCategory = fileCategory,
        //        FilePath = iPath
        //    };
        //    await DeletFromTempBlob(request);


        //    //delete from  temp file locations
        //    List<string> lstpath = new List<string>();
        //    lstpath.Add(iPath);
        //    lstpath.Add(oPath);
        //    lstpath.Add(oThumbPath);
        //    foreach (var item in lstpath)
        //    {
        //        await DeletInTemp(item);
        //    }


        //}
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task CreateImageInBlob(CreateBlobRequest request)
        {
            var blobName = $"{request.FileCategory}/{request.FileNameWithExtension}";
            var blob = new BlobClient(connectionString, blobContainerName, blobName);
            await blob.UploadAsync(request.FilePath, true);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task DeletFromTempBlob(CreateBlobRequest request)
        {
            var blobName = $"{request.FileCategory}/{request.FileNameWithExtension}";
            var blob = new BlobClient(connectionString, tempContainerName, blobName);
            await blob.DeleteIfExistsAsync();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        //public async Task DeletInTemp(string filePath)
        //{
        //    if (File.Exists(filePath))
        //    {
        //        File.Delete(filePath);
        //    }
        //}
    }
}
