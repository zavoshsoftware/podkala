namespace BeautyEshop.Models.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class V1 : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.BlogComments",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 200),
                        Email = c.String(maxLength: 256),
                        Message = c.String(nullable: false),
                        Response = c.String(),
                        BlogId = c.Long(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Blogs", t => t.BlogId, cascadeDelete: true)
                .Index(t => t.BlogId);
            
            CreateTable(
                "dbo.Blogs",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        Title = c.String(nullable: false),
                        Summary = c.String(nullable: false),
                        ImageUrl = c.String(),
                        IsInHome = c.Boolean(nullable: false),
                        UrlParam = c.String(),
                        Visit = c.Int(nullable: false),
                        Body = c.String(),
                        BlogGroupId = c.Long(nullable: false),
                        TitleTag = c.String(),
                        MetaDescriptionTag = c.String(),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.BlogGroups", t => t.BlogGroupId, cascadeDelete: true)
                .Index(t => t.BlogGroupId);
            
            CreateTable(
                "dbo.BlogGroups",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        Title = c.String(nullable: false),
                        Summary = c.String(nullable: false),
                        UrlParam = c.String(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Brands",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 500),
                        TitleEn = c.String(maxLength: 500),
                        ImageUrl = c.String(maxLength: 500),
                        Body = c.String(),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Cities",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        ProvinceId = c.Long(nullable: false),
                        Title = c.String(nullable: false, maxLength: 100),
                        IsCenter = c.Boolean(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Provinces", t => t.ProvinceId, cascadeDelete: true)
                .Index(t => t.ProvinceId);
            
            CreateTable(
                "dbo.Orders",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        UserId = c.Long(nullable: false),
                        ReferenceId = c.String(maxLength: 1000),
                        Address = c.String(),
                        PostalCode = c.String(maxLength: 20),
                        OrderStatus = c.Int(nullable: false),
                        PhoneNumber = c.String(maxLength: 12),
                        PaymentGatewayId = c.Long(),
                        IsPaid = c.Boolean(nullable: false),
                        DiscountCodeId = c.Long(),
                        ShipmentTypeId = c.Long(),
                        SentDate = c.DateTime(),
                        SendRefrenceCode = c.String(maxLength: 200),
                        CancelDate = c.DateTime(),
                        SubAmount = c.Decimal(storeType: "money"),
                        ShipmentAmount = c.Decimal(storeType: "money"),
                        DiscountAmount = c.Decimal(storeType: "money"),
                        UsedWalletAmount = c.Decimal(storeType: "money"),
                        PaymentAmount = c.Decimal(storeType: "money"),
                        TotalAmount = c.Decimal(nullable: false, storeType: "money"),
                        UserWallet = c.Decimal(storeType: "money"),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                        City_Id = c.Long(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DiscountCodes", t => t.DiscountCodeId)
                .ForeignKey("dbo.Users", t => t.UserId, cascadeDelete: true)
                .ForeignKey("dbo.PaymentGateways", t => t.PaymentGatewayId)
                .ForeignKey("dbo.ShipmentTypes", t => t.ShipmentTypeId)
                .ForeignKey("dbo.Cities", t => t.City_Id)
                .Index(t => t.UserId)
                .Index(t => t.PaymentGatewayId)
                .Index(t => t.DiscountCodeId)
                .Index(t => t.ShipmentTypeId)
                .Index(t => t.City_Id);
            
            CreateTable(
                "dbo.DiscountCodes",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        Code = c.String(nullable: false, maxLength: 50),
                        ExpireDate = c.DateTime(nullable: false),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        MaxAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        IsMultiUsing = c.Boolean(nullable: false),
                        IsPublic = c.Boolean(nullable: false),
                        IsUsed = c.Boolean(nullable: false),
                        AvailableInPromotion = c.Boolean(nullable: false),
                        IsGiftCode = c.Boolean(nullable: false),
                        UserId = c.Long(),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.UserId)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.Users",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        PhoneNumber = c.String(maxLength: 12),
                        Password = c.String(maxLength: 20),
                        FirstName = c.String(maxLength: 300),
                        LastName = c.String(maxLength: 300),
                        Email = c.String(maxLength: 256),
                        SecurityRole = c.String(),
                        WalletAmount = c.Decimal(precision: 18, scale: 2),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.UserWalletItems",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        Title = c.String(maxLength: 1000),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        UserWalletType = c.Int(nullable: false),
                        UserId = c.Long(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Users", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.OrderDetails",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        OrderId = c.Long(nullable: false),
                        ProductId = c.Long(nullable: false),
                        Quantity = c.Int(nullable: false),
                        Amount = c.Decimal(nullable: false, storeType: "money"),
                        DiscountAmount = c.Decimal(nullable: false, storeType: "money"),
                        RowAmount = c.Decimal(nullable: false, storeType: "money"),
                        IsSent = c.Boolean(nullable: false),
                        AdditionalInfo = c.String(maxLength: 500),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Orders", t => t.OrderId, cascadeDelete: true)
                .ForeignKey("dbo.Products", t => t.ProductId, cascadeDelete: true)
                .Index(t => t.OrderId)
                .Index(t => t.ProductId);
            
            CreateTable(
                "dbo.Products",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        Order = c.Int(nullable: false),
                        Title = c.String(nullable: false, maxLength: 500),
                        ImageUrl = c.String(maxLength: 200),
                        SecondImageUrl = c.String(),
                        Barcode = c.String(),
                        NetAmount = c.Decimal(storeType: "money"),
                        VatAmount = c.Decimal(storeType: "money"),
                        Amount = c.Decimal(storeType: "money"),
                        IsInPromotion = c.Boolean(nullable: false),
                        DiscountAmount = c.Decimal(storeType: "money"),
                        DiscountPercent = c.Decimal(precision: 18, scale: 2),
                        Quantity = c.Decimal(nullable: false, precision: 18, scale: 2),
                        HasTag = c.Boolean(nullable: false),
                        TagTitle = c.String(),
                        Visit = c.Int(),
                        IsAvailable = c.Boolean(nullable: false),
                        Body = c.String(),
                        UsingMethod = c.String(),
                        MadeInBy = c.String(),
                        ParentId = c.Long(),
                        ProductGroupId = c.Long(),
                        ColorId = c.Long(),
                        BrandId = c.Long(),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Brands", t => t.BrandId)
                .ForeignKey("dbo.Colors", t => t.ColorId)
                .ForeignKey("dbo.Products", t => t.ParentId)
                .ForeignKey("dbo.ProductGroups", t => t.ProductGroupId)
                .Index(t => t.ParentId)
                .Index(t => t.ProductGroupId)
                .Index(t => t.ColorId)
                .Index(t => t.BrandId);
            
            CreateTable(
                "dbo.Colors",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        Title = c.String(maxLength: 500),
                        Code = c.String(maxLength: 10),
                        HexCode = c.String(maxLength: 10),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.ProductComments",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        Name = c.String(maxLength: 200),
                        Email = c.String(maxLength: 256),
                        PhoneNumber = c.String(),
                        Message = c.String(nullable: false),
                        Response = c.String(),
                        ProductId = c.Long(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                        ProductGroup_Id = c.Long(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Products", t => t.ProductId, cascadeDelete: true)
                .ForeignKey("dbo.ProductGroups", t => t.ProductGroup_Id)
                .Index(t => t.ProductId)
                .Index(t => t.ProductGroup_Id);
            
            CreateTable(
                "dbo.ProductGroups",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 500),
                        UrlParam = c.String(maxLength: 100),
                        TitleTag = c.String(maxLength: 300),
                        MetaDescriptionTag = c.String(maxLength: 1000),
                        Order = c.Int(nullable: false),
                        ImageUrl = c.String(maxLength: 500),
                        Body = c.String(),
                        IsInHome = c.Boolean(nullable: false),
                        IsPopularCategory = c.Boolean(nullable: false),
                        ParentId = c.Long(),
                        SizeGuideImageUrl = c.String(),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ProductGroups", t => t.ParentId)
                .Index(t => t.ParentId);
            
            CreateTable(
                "dbo.ProductImages",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        ImageUrl = c.String(maxLength: 1000),
                        Order = c.Int(nullable: false),
                        ProductId = c.Long(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Products", t => t.ProductId, cascadeDelete: true)
                .Index(t => t.ProductId);
            
            CreateTable(
                "dbo.ProductTags",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        TagId = c.Long(nullable: false),
                        ProductId = c.Long(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Products", t => t.ProductId, cascadeDelete: true)
                .ForeignKey("dbo.Tags", t => t.TagId, cascadeDelete: true)
                .Index(t => t.TagId)
                .Index(t => t.ProductId);
            
            CreateTable(
                "dbo.Tags",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        Title = c.String(maxLength: 500),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.PaymentGateways",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        Title = c.String(maxLength: 500),
                        ImageUrl = c.String(maxLength: 500),
                        Order = c.Int(nullable: false),
                        Summary = c.String(maxLength: 2000),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Payments",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        ReferenceNumber = c.String(maxLength: 100),
                        SaleReferenceId = c.Long(nullable: false),
                        PaymentStatus = c.String(maxLength: 30),
                        IsSuccess = c.Boolean(nullable: false),
                        Amount = c.Decimal(nullable: false, storeType: "money"),
                        OrderId = c.Long(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Orders", t => t.OrderId, cascadeDelete: true)
                .Index(t => t.OrderId);
            
            CreateTable(
                "dbo.PaymentUniqueCodes",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        OrderId = c.Long(nullable: false),
                        Token = c.String(),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Orders", t => t.OrderId, cascadeDelete: true)
                .Index(t => t.OrderId);
            
            CreateTable(
                "dbo.ShipmentTypes",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 100),
                        Price = c.Decimal(precision: 18, scale: 2),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Provinces",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        Title = c.String(nullable: false, maxLength: 100),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.Inventories",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        ProductId = c.Long(nullable: false),
                        Stock = c.Int(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Products", t => t.ProductId, cascadeDelete: true)
                .Index(t => t.ProductId);
            
            CreateTable(
                "dbo.InventoryDetails",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        InventoryId = c.Long(nullable: false),
                        RefrenceId = c.Long(),
                        Stock = c.Int(nullable: false),
                        InventoryDetailType = c.Int(nullable: false),
                        TransactionDate = c.DateTime(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Inventories", t => t.InventoryId, cascadeDelete: true)
                .Index(t => t.InventoryId);
            
            CreateTable(
                "dbo.SliderItems",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        ImageUrl = c.String(maxLength: 500),
                        MobileImageUrl = c.String(),
                        Priority = c.String(nullable: false),
                        Season = c.String(nullable: false, maxLength: 50),
                        Title = c.String(nullable: false, maxLength: 200),
                        ButtonText = c.String(nullable: false, maxLength: 50),
                        ParentGroupId = c.Long(),
                        DisplayButtonText = c.Boolean(nullable: false),
                        ButtonLink = c.String(maxLength: 200),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.TextItems",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        Title = c.String(),
                        Body = c.String(),
                        Summery = c.String(),
                        Name = c.String(),
                        ImageUrl = c.String(),
                        TextTypeId = c.Long(),
                        Priority = c.Int(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.TextTypes", t => t.TextTypeId)
                .Index(t => t.TextTypeId);
            
            CreateTable(
                "dbo.TextTypes",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        Title = c.String(),
                        Name = c.String(),
                        ImageUrl = c.String(),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
            CreateTable(
                "dbo.UserRegisterRequests",
                c => new
                    {
                        Id = c.Long(nullable: false, identity: true),
                        PhoneNumber = c.String(nullable: false, maxLength: 12),
                        IsUsed = c.Boolean(nullable: false),
                        ActivationCode = c.String(nullable: false, maxLength: 8),
                        UsingDate = c.DateTime(),
                        IsActive = c.Boolean(nullable: false),
                        CreationDate = c.DateTime(nullable: false),
                        CreatorUserId = c.Long(),
                        LastModifierUserId = c.Long(),
                        LastModifiedDate = c.DateTime(),
                        IsDeleted = c.Boolean(nullable: false),
                        DeletionDate = c.DateTime(),
                        Description = c.String(),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.TextItems", "TextTypeId", "dbo.TextTypes");
            DropForeignKey("dbo.InventoryDetails", "InventoryId", "dbo.Inventories");
            DropForeignKey("dbo.Inventories", "ProductId", "dbo.Products");
            DropForeignKey("dbo.Cities", "ProvinceId", "dbo.Provinces");
            DropForeignKey("dbo.Orders", "City_Id", "dbo.Cities");
            DropForeignKey("dbo.Orders", "ShipmentTypeId", "dbo.ShipmentTypes");
            DropForeignKey("dbo.PaymentUniqueCodes", "OrderId", "dbo.Orders");
            DropForeignKey("dbo.Payments", "OrderId", "dbo.Orders");
            DropForeignKey("dbo.Orders", "PaymentGatewayId", "dbo.PaymentGateways");
            DropForeignKey("dbo.ProductTags", "TagId", "dbo.Tags");
            DropForeignKey("dbo.ProductTags", "ProductId", "dbo.Products");
            DropForeignKey("dbo.ProductImages", "ProductId", "dbo.Products");
            DropForeignKey("dbo.Products", "ProductGroupId", "dbo.ProductGroups");
            DropForeignKey("dbo.ProductGroups", "ParentId", "dbo.ProductGroups");
            DropForeignKey("dbo.ProductComments", "ProductGroup_Id", "dbo.ProductGroups");
            DropForeignKey("dbo.ProductComments", "ProductId", "dbo.Products");
            DropForeignKey("dbo.Products", "ParentId", "dbo.Products");
            DropForeignKey("dbo.OrderDetails", "ProductId", "dbo.Products");
            DropForeignKey("dbo.Products", "ColorId", "dbo.Colors");
            DropForeignKey("dbo.Products", "BrandId", "dbo.Brands");
            DropForeignKey("dbo.OrderDetails", "OrderId", "dbo.Orders");
            DropForeignKey("dbo.UserWalletItems", "UserId", "dbo.Users");
            DropForeignKey("dbo.Orders", "UserId", "dbo.Users");
            DropForeignKey("dbo.DiscountCodes", "UserId", "dbo.Users");
            DropForeignKey("dbo.Orders", "DiscountCodeId", "dbo.DiscountCodes");
            DropForeignKey("dbo.Blogs", "BlogGroupId", "dbo.BlogGroups");
            DropForeignKey("dbo.BlogComments", "BlogId", "dbo.Blogs");
            DropIndex("dbo.TextItems", new[] { "TextTypeId" });
            DropIndex("dbo.InventoryDetails", new[] { "InventoryId" });
            DropIndex("dbo.Inventories", new[] { "ProductId" });
            DropIndex("dbo.PaymentUniqueCodes", new[] { "OrderId" });
            DropIndex("dbo.Payments", new[] { "OrderId" });
            DropIndex("dbo.ProductTags", new[] { "ProductId" });
            DropIndex("dbo.ProductTags", new[] { "TagId" });
            DropIndex("dbo.ProductImages", new[] { "ProductId" });
            DropIndex("dbo.ProductGroups", new[] { "ParentId" });
            DropIndex("dbo.ProductComments", new[] { "ProductGroup_Id" });
            DropIndex("dbo.ProductComments", new[] { "ProductId" });
            DropIndex("dbo.Products", new[] { "BrandId" });
            DropIndex("dbo.Products", new[] { "ColorId" });
            DropIndex("dbo.Products", new[] { "ProductGroupId" });
            DropIndex("dbo.Products", new[] { "ParentId" });
            DropIndex("dbo.OrderDetails", new[] { "ProductId" });
            DropIndex("dbo.OrderDetails", new[] { "OrderId" });
            DropIndex("dbo.UserWalletItems", new[] { "UserId" });
            DropIndex("dbo.DiscountCodes", new[] { "UserId" });
            DropIndex("dbo.Orders", new[] { "City_Id" });
            DropIndex("dbo.Orders", new[] { "ShipmentTypeId" });
            DropIndex("dbo.Orders", new[] { "DiscountCodeId" });
            DropIndex("dbo.Orders", new[] { "PaymentGatewayId" });
            DropIndex("dbo.Orders", new[] { "UserId" });
            DropIndex("dbo.Cities", new[] { "ProvinceId" });
            DropIndex("dbo.Blogs", new[] { "BlogGroupId" });
            DropIndex("dbo.BlogComments", new[] { "BlogId" });
            DropTable("dbo.UserRegisterRequests");
            DropTable("dbo.TextTypes");
            DropTable("dbo.TextItems");
            DropTable("dbo.SliderItems");
            DropTable("dbo.InventoryDetails");
            DropTable("dbo.Inventories");
            DropTable("dbo.Provinces");
            DropTable("dbo.ShipmentTypes");
            DropTable("dbo.PaymentUniqueCodes");
            DropTable("dbo.Payments");
            DropTable("dbo.PaymentGateways");
            DropTable("dbo.Tags");
            DropTable("dbo.ProductTags");
            DropTable("dbo.ProductImages");
            DropTable("dbo.ProductGroups");
            DropTable("dbo.ProductComments");
            DropTable("dbo.Colors");
            DropTable("dbo.Products");
            DropTable("dbo.OrderDetails");
            DropTable("dbo.UserWalletItems");
            DropTable("dbo.Users");
            DropTable("dbo.DiscountCodes");
            DropTable("dbo.Orders");
            DropTable("dbo.Cities");
            DropTable("dbo.Brands");
            DropTable("dbo.BlogGroups");
            DropTable("dbo.Blogs");
            DropTable("dbo.BlogComments");
        }
    }
}
