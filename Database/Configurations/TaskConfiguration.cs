using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Models;

namespace Database.Configurations;

internal class TaskConfiguration : IEntityTypeConfiguration<TodoTask>
{
   public void Configure(EntityTypeBuilder<TodoTask> builder)
   {
      builder.ToTable("Tasks");

      builder.HasKey(x => x.Id);

      builder.Property(x => x.Id)
       .ValueGeneratedOnAdd()
       .HasDefaultValueSql("gen_random_uuid()");

      builder.Property(x => x.Title)
             .IsRequired()
             .HasMaxLength(200);

      builder.Property(x => x.Description)
             .HasMaxLength(1000);

      builder.Property(x => x.Status)
             .IsRequired()
             .HasConversion<int>();

      builder.Property(x => x.CreatedDate)
       .HasDefaultValueSql("now()");
   }
}