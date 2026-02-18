using Domain.Entities;
using System.Data.Entity.ModelConfiguration;

namespace Infrastructure.Data.Configurations;

public class CompanyConfiguration : EntityTypeConfiguration<Company>
{
    public CompanyConfiguration()
    {
        ToTable("Company");
        HasKey(c => c.CompanyId);

        Property(c => c.CompanyId).HasColumnName("pk_comp_id");
        Property(c => c.CompanyName).HasColumnName("comp_name");
        Property(c => c.GSTIN).HasColumnName("comp_gstin");
        Property(c => c.Country).HasColumnName("comp_country");
        Property(c => c.State).HasColumnName("comp_state");
    }
}
