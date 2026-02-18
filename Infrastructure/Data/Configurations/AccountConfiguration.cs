using Domain.Entities;
using System.Data.Entity.ModelConfiguration;

namespace Infrastructure.Data.Configurations;

public class AccountConfiguration : EntityTypeConfiguration<Account>
{
    public AccountConfiguration()
    {
        // Column Mappings
        ToTable("Account");
        HasKey(a => a.AccountId);
        Property(a => a.AccountId).HasColumnName("pk_accountid");
        Property(a => a.AccountName).HasColumnName("acc_name");
        Property(a => a.AccountGroup).HasColumnName("acc_grp");
        Property(a => a.Balance).HasColumnName("acc_balance");
        Property(a => a.UserId).HasColumnName("user_id");
        Property(a => a.CompanyId).HasColumnName("comp_id");

        // Configure User -> Account relationship
        HasRequired(a => a.User)
            .WithMany()
            .HasForeignKey(a => a.UserId)
            .WillCascadeOnDelete(false);

        // Configure Company -> Account relationship
        HasRequired(a => a.Company)
            .WithMany()
            .HasForeignKey(a => a.CompanyId)
            .WillCascadeOnDelete(false);
    }
}
