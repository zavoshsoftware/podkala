using BeautyEshop.Models.Entities;
using BeautyEshop.Models.Entities.Blog;
using BeautyEshop.Models.Entities.Content;
using BeautyEshop.Models.Entities.Inventory;
using BeautyEshop.Models.Entities.Order;
using BeautyEshop.Models.Entities.Payment;
using BeautyEshop.Models.Entities.Product;
using BeautyEshop.Models.Entities.User;
using Service.IService;
using Services.IService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BeautyEshop.Models.Entities.Sms;
using BeautyEshop.Models.Entities.Cost;
using BeautyEshop.Models.Entities.Snapp;
using BeautyEshop.Models.Entities.Digipay;
using BeautyEshop.Models.Entities.Message;

public class ServiceCollections
{
    public OperationResponse _response;
    //public readonly IMapper _mapper;
    public readonly IBaseService<Order> _order;
    public readonly IBaseService<OrderDetail> _orderDetail;
    public readonly IBaseService<Cart> _cart;
    public readonly IBaseService<CartItem> _cartItem;
    public readonly IBaseService<Payment> _payment;
    public readonly IBaseService<PaymentGateway> _paymentGateway;
    public readonly IBaseService<ShipmentType> _shipmenttype;
    public readonly IBaseService<PaymentUniqueCodes> _paymentUniqueCodes;
    public readonly IBaseService<Color> _color;
    public readonly IBaseService<Product> _product;
    public readonly IBaseService<Inventory> _inventory;
    public readonly IBaseService<InventoryDetail> _inventoryDetail;
    public readonly IBaseService<ProductGroup> _productGroup;
    public readonly IBaseService<ProductComment> _productComment;
    public readonly IBaseService<ProductImage> _productImage;
    public readonly IBaseService<User> _user;
    public readonly IBaseService<DiscountCode> _discountcode;
    public readonly IBaseService<Province> _province;
    public readonly IBaseService<City> _city;
    public readonly IBaseService<TextType> _textType;
    public readonly IBaseService<StorefrontRequest> _storefrontRequest;
    public readonly IBaseService<TextItem> _textItem;
    public readonly IBaseService<SliderItem> _sliderItem;
    public readonly IBaseService<Blog> _blog;
    public readonly IBaseService<BlogGroup> _blogGroup;
    public readonly IBaseService<BlogComment> _blogComment;
    public readonly IBaseService<Brand> _brand;
    public readonly IBaseService<Tag> _tag;
    public readonly IBaseService<ProductSpec> _productSpec;
    public readonly IProductService _productService;
    public readonly IBaseService<SettingValue> _settingValue;
    public readonly IBaseService<BrandGroup> _brandGroup;
    public readonly IBaseService<ProductTag> _productTag;
    public readonly IBaseService<UserAddress> _userAddress;
    public readonly IBaseService<ZarinpallAuthority> _zarinpallAuthority;
    public readonly IBaseService<ExternalPaymentTransaction> _externalPaymentTransaction;
    public readonly IBaseService<UserRegisterRequest> _userRegisterRequest;
    public readonly IBaseService<UserProductLike> _userProductLike;
    public readonly IBaseService<UsersProductVisit> _usersProductVisit;
    public readonly IBaseService<ProductPriceChangeHistory> _productPriceChangeHistory;
    public readonly IBaseService<Sms> _sms;
    public readonly IBaseService<SmsReciever> _smsReciever;
    public readonly IBaseService<CostType> _costType;
    public readonly IBaseService<Cost> _cost;
    public readonly IBaseService<PaymentSnappLog> _paymentSnappLog;
    public readonly IBaseService<UpdateSnapp> _updateSnapp;
    public readonly IBaseService<UnavailableProductForm> _unavailableProductForm;
    public readonly IBaseService<InventoryEntry> _inventoryEntry;
    public readonly IBaseService<BlogFaq> _blogFaq;
    public readonly IBaseService<SmsLog> _smslog;
    public readonly IBaseService<PaymentDigipayLog> _paymentDigipayLog;
    public readonly IBaseService<Video> _video;
    public readonly IBaseService<Pack> _pack;
    public readonly IBaseService<Conversation> _conversation;
    public readonly IBaseService<Message> _message;
    public readonly IBaseService<UserWalletHistory> _userWalletHistory;
    public ServiceCollections(
            IBaseService<Order> order,
            IBaseService<OrderDetail> orderDetail,
            IBaseService<Cart> cart,
            IBaseService<CartItem> cartItem,
            IBaseService<Payment> payment,
            IBaseService<PaymentUniqueCodes> paymentUniqueCodes,
            IBaseService<PaymentGateway> paymentGateway,
            IBaseService<Color> color,
            IBaseService<Product> product,
            IBaseService<ProductGroup> productGroup,
            IBaseService<ProductComment> productComment,
            IBaseService<ProductImage> productImage,
            IBaseService<User> user,
            IBaseService<DiscountCode> discountcode,
            IBaseService<Province> province,
            IBaseService<City> city,
            IBaseService<TextType> textType,
            IBaseService<StorefrontRequest> storefrontRequest,
            IBaseService<TextItem> textItem,
            IBaseService<SliderItem> sliderItem,
            IBaseService<Blog> blog,
            IBaseService<BlogGroup> blogGroup,
            IBaseService<Inventory> inventory,
            IBaseService<InventoryDetail> inventoryDetail,
            IBaseService<ShipmentType> shipmenttype,
            IBaseService<BlogComment> blogComment,
            IBaseService<Brand> brand,
            IBaseService<Tag> tag,
            IBaseService<ProductSpec> productSpec,
            IProductService productService, 
            IBaseService<SettingValue> settingValue,
            IBaseService<BrandGroup> brandGroup,
            IBaseService<ProductTag> productTag,
            IBaseService<UserAddress>  userAddress,
            IBaseService<ZarinpallAuthority> zarinpallAuthority,
            IBaseService<ExternalPaymentTransaction> externalPaymentTransaction,
            IBaseService<UserRegisterRequest> userRegisterRequest,
            IBaseService<UserProductLike> userProductLike,
            IBaseService<UsersProductVisit> usersProductVisit,
            IBaseService<ProductPriceChangeHistory> productPriceChangeHistory,
            IBaseService<Sms> sms,
            IBaseService<SmsReciever> smsReciever,
            IBaseService<CostType> costType,
            IBaseService<Cost> cost,
            IBaseService<PaymentSnappLog> paymentSnappLog,
            IBaseService<UpdateSnapp> updateSnapp,
            IBaseService<UnavailableProductForm> unavailableProductForm,
            IBaseService<InventoryEntry> inventoryEntry,
            IBaseService<BlogFaq> blogFaq,
            IBaseService<SmsLog> smslog,
            IBaseService<PaymentDigipayLog> paymentDigipayLog,
            IBaseService<Video> video,
            IBaseService<Pack> pack,
            IBaseService<Conversation> conversation,
            IBaseService<Message> message,
            IBaseService<UserWalletHistory> userWalletHistory
        )
    {
        //       _mapper = mapper;
        _order = order;
        _orderDetail = orderDetail;
        _cart = cart;
        _cartItem = cartItem;
        _payment = payment;
        _paymentUniqueCodes = paymentUniqueCodes;
        _color = color;
        _product = product;
        _productGroup = productGroup;
        _productComment = productComment;
        _productImage = productImage;
        _user = user;
        _discountcode = discountcode;
        _province = province;
        _city = city;
        _textType = textType;
        _storefrontRequest = storefrontRequest;
        _textItem = textItem;
        _sliderItem = sliderItem;
        _blog = blog;
        _blogGroup = blogGroup;
        _blogComment = blogComment;
        _paymentGateway = paymentGateway;
        _inventory = inventory;
        _inventoryDetail = inventoryDetail;
        _shipmenttype = shipmenttype;
        _brand = brand;
        _tag = tag;
        _productSpec = productSpec;
        _brandGroup = brandGroup;
        _productService = productService;
        _settingValue = settingValue;
        _productTag = productTag;
        _userAddress = userAddress;
        _zarinpallAuthority = zarinpallAuthority;
        _externalPaymentTransaction = externalPaymentTransaction;
        _userRegisterRequest = userRegisterRequest;
        _userProductLike = userProductLike;
        _usersProductVisit = usersProductVisit;
        _productPriceChangeHistory = productPriceChangeHistory;
        _sms = sms;
        _smsReciever = smsReciever;
        _costType = costType;
        _cost = cost;
        _paymentSnappLog = paymentSnappLog;
        _updateSnapp = updateSnapp;
        _unavailableProductForm = unavailableProductForm;
        _inventoryEntry = inventoryEntry;
        _blogFaq = blogFaq;
        _smslog = smslog;
        _paymentDigipayLog = paymentDigipayLog;
        _video = video;
        _pack = pack;
        _conversation = conversation;
        _message = message;
        _userWalletHistory = userWalletHistory;
    }
}

