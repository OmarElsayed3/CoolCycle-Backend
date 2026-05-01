using CoolCycle_Backend.Domain.Identity;
using CoolCycle_Backend.Domain.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CoolCycle_Backend.Infrastructure.Configurations;

public class IdentityConfiguration :
    IEntityTypeConfiguration<User>,
    IEntityTypeConfiguration<Role>,
    IEntityTypeConfiguration<IdentityUserRole<Guid>>,
    IEntityTypeConfiguration<IdentityUserLogin<Guid>>,
    IEntityTypeConfiguration<IdentityUserToken<Guid>>,
    IEntityTypeConfiguration<UserCode>
{
    private readonly string _schema = "Identity";


    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users", _schema);

        builder.Property(u => u.Name)
            .IsRequired()
            .HasMaxLength(BaseConstraints.NameMaxLength);
        
        builder.HasIndex(u => u.PhoneNumber)
            .IsUnique()
            .HasFilter("[phone_number] IS NOT NULL");
    }

    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles", _schema);
        
        // builder.ToSqlQuery("SELECT * FROM [Identity].[vw_RolesWithLocalization]");
    }

    public void Configure(EntityTypeBuilder<IdentityUserRole<Guid>> builder)
    {
        builder.ToTable("UserRoles", _schema);
    }

    public void Configure(EntityTypeBuilder<IdentityUserLogin<Guid>> builder)
    {
        builder.ToTable("UserLogins", _schema);
    }
    
    public void Configure(EntityTypeBuilder<IdentityUserToken<Guid>> builder)
    {
        builder.ToTable("UserTokens", _schema);
    }

    public void Configure(EntityTypeBuilder<UserCode> builder)
    {
        builder.ToTable("UserCodes", _schema);

        builder.HasKey(uc => uc.Id);

        builder.Property(uc => uc.Id)
            .ValueGeneratedOnAdd();

        builder.Property(uc => uc.Code)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(uc => uc.Token)
            .IsRequired();

        builder.HasIndex(uc => new { uc.UserId, uc.Code })
            .IsUnique();

        builder.HasIndex(uc => new { uc.UserId, uc.Token })
            .IsUnique();
    }
}

