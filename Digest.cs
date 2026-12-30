using System;


namespace EntityDigest
{
    public class Digest
    {
        public int Id { get; set; }
        public string DigestName { get; set; }
        public bool IsActive { get; set; }
        
    }

    public class ImageGallery
    {
        public int Id { get; set; }
        public string PictureName { get; set; }
        public byte[] PictureBin { get; set; }
        public int IdDigest { get; set; }
        
    }
}
