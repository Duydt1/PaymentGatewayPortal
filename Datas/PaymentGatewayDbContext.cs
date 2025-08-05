using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PaymentGatewayPortal.Datas.Entities;

namespace PaymentGatewayPortal.Datas
{
	public class PaymentGatewayDbContext(DbContextOptions<PaymentGatewayDbContext> options) : IdentityDbContext<AppUser>(options)
    {
		public DbSet<Bank> Bank { get; set; }
        public DbSet<Merchant> Merchant { get; set; }
        public DbSet<Terminal> Terminal { get; set; }
        public DbSet<Order> Order { get; set; }
        public DbSet<OrderDetail> OrderDetail { get; set; }
        public DbSet<ReceiptTemplate> ReceiptTemplate { get; set; }
        public DbSet<PaymentAccount> PaymentAccount { get; set; }
        public DbSet<TransactionLog> TransactionLog { get; set; }
        public DbSet<SmsLog> SmsLog { get; set; }
		public DbSet<Setting> Setting { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
			//List<IdentityRole> roles = new List<IdentityRole>
			//{
			//	new IdentityRole
			//	{
			//		Name = "Admin",
			//		NormalizedName = "ADMIN"
			//	},
			//	new IdentityRole
			//	{
			//		Name = "User",
			//		NormalizedName = "USER"
			//	}
			//};
			//modelBuilder.Entity<IdentityRole>().HasData(roles);
		}
    }
}
