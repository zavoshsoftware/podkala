
using System;
using System.Collections.Generic;
using System.Data.Entity;
using BeautyEshop.Models.Entities;
using BeautyEshop.Models.Entities.Blog;
using BeautyEshop.Models.Entities.Content;
using BeautyEshop.Models.Entities.Digipay;
using BeautyEshop.Models.Entities.Inventory;
using BeautyEshop.Models.Entities.Order;
using BeautyEshop.Models.Entities.Payment;
using BeautyEshop.Models.Entities.Product;
using BeautyEshop.Models.Entities.Sms;
using BeautyEshop.Models.Entities.User;
using BeautyEshop.Models.Migrations;

namespace BeautyEshop.Models
{
    public class DatabaseContext : DbContext
    {
        static DatabaseContext()
        {
            System.Data.Entity.Database.SetInitializer(new MigrateDatabaseToLatestVersion<DatabaseContext, Configuration>());
        }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<BlogGroup> BlogGroups { get; set; }
        public DbSet<BlogComment> BlogComments { get; set; }

        public DbSet<TextItem> TextItems { get; set; }
        public DbSet<TextType> TextTypes { get; set; }
        public DbSet<StorefrontRequest> StorefrontRequests { get; set; }
        public DbSet<SliderItem> SliderItems { get; set; }

        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<InventoryDetail> InventoryDetails { get; set; }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<DiscountCode> DiscountCodes { get; set; }
        public DbSet<ShipmentType> ShipmentTypes { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }

        public System.Data.Entity.DbSet<PaymentUniqueCodes> PaymentUniqeCodes { get; set; }
        public System.Data.Entity.DbSet<Payment> Payments { get; set; }
        public System.Data.Entity.DbSet<PaymentGateway> PaymentGateways { get; set; }

        public DbSet<Product> Products { get; set; }
        public DbSet<ProductGroup> ProductGroups { get; set; }
        public DbSet<Color> Colors { get; set; }
        public System.Data.Entity.DbSet<ProductImage> ProductImages { get; set; }
        public System.Data.Entity.DbSet<Brand> Brands { get; set; }
        public DbSet<ProductComment> ProductComments { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<ProductTag> ProductTags { get; set; }

        public DbSet<User> Users { get; set; }
        public DbSet<UserRegisterRequest> UserRegisterRequests  { get; set; }
        public DbSet<UserWalletItem> UserWalletItems  { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<Province> Provinces { get; set; }
        public DbSet<ProductSpec> ProductSpecs { get; set; }
        public DbSet<BrandGroup> BrandGroups { get; set; }
        public DbSet<SettingValue> SettingValues { get; set; }
        public DbSet<UserAddress> UserAddresses { get; set; }
        public DbSet<ZarinpallAuthority> ZarinpallAuthorities { get; set; }
        public DbSet<ExternalPaymentTransaction> ExternalPaymentTransactions { get; set; }

        public System.Data.Entity.DbSet<BeautyEshop.Models.Entities.Product.UsersProductVisit> UsersProductVisits { get; set; }

        public System.Data.Entity.DbSet<BeautyEshop.Models.Entities.Product.ProductPriceChangeHistory> ProductPriceChangeHistories { get; set; }
        public DbSet<Sms> Sms { get; set; }
        public DbSet<SmsReciever> SmsRecievers { get; set; }

        public System.Data.Entity.DbSet<BeautyEshop.Models.Entities.Cost.CostType> CostTypes { get; set; }

        public System.Data.Entity.DbSet<BeautyEshop.Models.Entities.Cost.Cost> Costs { get; set; }
        public System.Data.Entity.DbSet<BeautyEshop.Models.Entities.Snapp.PaymentSnappLog> PaymentSnappLogs { get; set; }
        public System.Data.Entity.DbSet<BeautyEshop.Models.Entities.Snapp.UpdateSnapp> UpdateSnapps { get; set; }
        public System.Data.Entity.DbSet<UnavailableProductForm> UnavailableProductForms { get; set; }

        public System.Data.Entity.DbSet<BeautyEshop.Models.Entities.Inventory.InventoryEntry> InventoryEntries { get; set; }

        public System.Data.Entity.DbSet<BeautyEshop.Models.Entities.Blog.BlogFaq> BlogFaqs { get; set; }
        public System.Data.Entity.DbSet<SmsLog> SmsLogs { get; set; }
        public System.Data.Entity.DbSet<PaymentDigipayLog> PaymentDigipayLogs { get; set; }
        public System.Data.Entity.DbSet<Video> Videos { get; set; }

        public System.Data.Entity.DbSet<BeautyEshop.Models.Entities.Cost.Pack> Packs { get; set; }
        public System.Data.Entity.DbSet<BeautyEshop.Models.Entities.Message.Conversation> Conversations { get; set; }
        public System.Data.Entity.DbSet<BeautyEshop.Models.Entities.Message.Message> Messages { get; set; }
    }
}
