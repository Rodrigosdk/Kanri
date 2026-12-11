using Kanri.Domain.Entities;
using Kanri.Domain.Validations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Kanri.Infrastructure.DataAccess.Mappings;

internal class UserMap : IEntityTypeConfiguration<User>
{
    public const string ActiveFilter = "ActiveUsers";
    public const string ActiveEmailIndex = "IX_users_email_active";

    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("users");

        builder.HasKey(user => user.Id);

        builder.HasQueryFilter(ActiveFilter, user => user.Active);

        builder.Property(user => user.Id)
            .HasColumnName("id")
            .ValueGeneratedNever();

        builder.Property(user => user.Name)
            .HasColumnName("name")
            .HasMaxLength(FieldLimits.UserName)
            .IsRequired();

        builder.Property(user => user.Email)
            .HasColumnName("email")
            .HasMaxLength(FieldLimits.Email)
            .IsRequired();

        builder.HasIndex(user => user.Email)
            .HasDatabaseName(ActiveEmailIndex)
            .IsUnique()
            .HasFilter("\"active\" = TRUE");

        builder.Property(user => user.Password)
            .HasColumnName("password")
            .HasColumnType("text")
            .IsRequired();

        builder.Property(user => user.CreatedAt)
            .HasColumnName("created_at")
            .IsRequired();

        builder.Property(user => user.UpdatedAt)
            .HasColumnName("updated_at");

        builder.Property(user => user.Active)
            .HasColumnName("active")
            .IsRequired();

        builder.Property(user => user.DeactivatedAt)
            .HasColumnName("deactivated_at");

        builder.Property<uint>("Version").IsRowVersion();
    }
}
