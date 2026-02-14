using Newtonsoft.Json;
using System;
using System.Collections.Generic;
namespace Productsvc.Data.Entity
{
    public record ProductAttribute
    {
        public string A_Key { get; set; }
        public string A_Value { get; set; }
    }

    public record MediaSASURI
    {
        public string ThumbnailURI { get; set; }
        public string URI { get; set; }
    }
    public record Media
    {
        public IEnumerable<string> imageList { get; set; }
        public IEnumerable<MediaSASURI> imageUriList { get; set; }
        public IEnumerable<string> videoList { get; set; }
        public IEnumerable<MediaSASURI> videosUriList {  get; set; }
    }
}
