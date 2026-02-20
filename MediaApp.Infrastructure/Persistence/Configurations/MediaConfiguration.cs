using MediaApp.Domain.Entities;
using MediaApp.Domain.Enums;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaApp.Infrastructure.Persistence.Configurations
{

    public class MediaConfiguration : IEntityTypeConfiguration<Media>
    {
        public void Configure(EntityTypeBuilder<Media> builder)
        {
            // table name
            builder.ToTable("Medias");

            // primary key
            builder.HasKey(m => m.Id);

            // properties
            builder.Property(m => m.Title)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(m => m.Description)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(m => m.FilePath)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(m => m.MediaType)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(m => m.Status)
                .IsRequired()
                .HasDefaultValue(MediaStatus.Pending)
                .HasConversion<string>();     // saves "Pending"/"Approved"/"Rejected" in DB

            builder.Property(m => m.RejectionReason)
                .HasMaxLength(500);

            builder.Property(m => m.CreatedAt)
                .IsRequired();

            // relationship: Media → ApplicationUser
            builder.HasOne(m => m.User)
                .WithMany(u => u.Medias)
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // index for faster queries by UserId and Status
            builder.HasIndex(m => m.UserId);
            builder.HasIndex(m => m.Status);
        }
    }
}
