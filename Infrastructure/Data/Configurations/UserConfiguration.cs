using Domain.Entities;
using System.Data.Entity.ModelConfiguration;

namespace Infrastructure.Data.Configurations;

public class UserConfiguration : EntityTypeConfiguration<User>
{
    public UserConfiguration()
    {
        // Table and Primary Key (redundant with attributes but good for separation)
        ToTable("User");
        HasKey(u => u.UserId);

        // Column Mappings
        Property(u => u.UserId).HasColumnName("pk_userid");
        Property(u => u.UserName).HasColumnName("user_name");
        Property(u => u.Password).HasColumnName("user_password");
        Property(u => u.CompanyId).HasColumnName("fk_comp_id");

        // Relationship
        HasRequired(u => u.Company)
            .WithMany()
            .HasForeignKey(u => u.CompanyId)
            .WillCascadeOnDelete(false);
    }
}
