using Microsoft.EntityFrameworkCore;
using System;


namespace EntityDigest
{
    public class DigestContext: DbContext
    {
        public DbSet<Digest> Digest { get; set; }
        public DbSet<ImageGallery> ImageGallery { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Your connection string");
        }
    }
}
