# ZheanBeauty — Project Context

این فایل برای ادامه‌دادن کار روی پروژه در یک گفتگو یا اکانت جدید تهیه شده است. تاریخ آخرین به‌روزرسانی: 2026-11-18.

## هدف کلی پروژه

فروشگاه اینترنتی محصولات زیبایی با نام `BeautyEshop` است. پروژه قدیمی ASP.NET MVC روی .NET Framework 4.8 و Entity Framework 6 است و Solution اصلی آن `BeautyEshop.sln` است.

پروژه‌های Solution:

- `BeautyEshop.Core`: enumها و کلاس‌های عمومی
- `BeautyEshop.Models`: Entityها، `DatabaseContext` و Migrationها
- `BeautyEshop.Services`: سرویس‌ها و Repository عمومی
- `BeautyEshop.Web`: سایت اصلی و پنل Admin
- `BeautyEshop.Redirect`: پروژه Redirect

کتابخانه پردازش Excel در پروژه Web، `ClosedXML 0.104.2` است.

## مدل محصول و قیمت

Entity اصلی محصول:

`BeautyEshop.Models/Entities/Product/Product.cs`

فیلدهای مهم:

- `Id`: شناسه محصول
- `ParentId`: اگر مقدار داشته باشد، محصول Child است.
- `Products`: Childهای Parent
- `ColorId` و `Color`: رنگ Child
- `ImageUrl`: تصویر محصول؛ برای Childها در صفحه انبارگردانی تصویر Parent استفاده می‌شود.
- `Amount`: قیمت اصلی، به تومان
- `DiscountAmount`: قیمت نهایی بعد از تخفیف، با وجود نام گمراه‌کننده فیلد
- `DiscountPercent`: درصد تخفیف
- `IsInPromotion`: فعال‌بودن تخفیف
- `Quantity`: موجودی قابل خرید سایت
- `IsAvailable`: وضعیت موجود بودن
- `IsActive` و `IsDeleted`: وضعیت فعال و حذف منطقی

قاعده پروژه این است که موجودی Parent برابر مجموع موجودی Childهای حذف‌نشده باشد.

## قابلیت آپلود قیمت بلک‌فرایدی

مسیر پنل:

`/Admin/ExcelData/ImportProductPriceChangeExcel`

فایل‌های اصلی:

- `BeautyEshop.Web/Areas/Admin/Controllers/ExcelDataController.cs`
- `BeautyEshop.Web/Areas/Admin/Views/ExcelData/ImportProductPriceChangeExcel.cshtml`

### فرمت Excel

فقط فایل `.xlsx` پذیرفته می‌شود. اطلاعات از اولین Sheet خوانده می‌شود. ترتیب و عنوان ستون‌ها باید دقیقاً این باشد:

| ستون | عنوان | مفهوم |
| --- | --- | --- |
| A | `ParentProductId` | شناسه محصول Parent |
| B | `Price` | قیمت اصلی جدید به تومان |
| C | `DiscountedPrice` | قیمت نهایی پس از تخفیف به تومان |
| D | `DiscountPercent` | درصد واردشده برای کنترل |

ردیف اول Header و داده‌ها از ردیف دوم هستند.

تصمیم قطعی کسب‌وکار:

- `Price` و `DiscountedPrice` منبع حقیقت هستند.
- درصد واقعی از روی این دو قیمت محاسبه و ذخیره می‌شود.
- تفاوت `DiscountPercent` فایل با درصد محاسبه‌شده باعث رد ردیف نمی‌شود و فقط هشدار می‌دهد.
- اگر `DiscountedPrice == Price` باشد، تخفیف حذف می‌شود:
  - `IsInPromotion = false`
  - `DiscountAmount = null`
  - `DiscountPercent = null`
- Parent و همه Childهای آن، شامل فعال، غیرفعال و حذف‌شده، آپدیت می‌شوند.

### روند Import

1. فایل و Headerها اعتبارسنجی می‌شوند.
2. قیمت نامعتبر، شناسه نامعتبر، Parent ناموجود، قیمت نهایی بیشتر از قیمت اصلی و Parent تکراری خطا هستند.
3. پیش‌نمایش نمایش داده می‌شود.
4. اگر قیمت اصلی جدید از قیمت فعلی Parent کمتر باشد، ردیف پیش‌نمایش قرمز می‌شود.
5. اختلاف درصد به‌تنهایی ردیف را زرد می‌کند.
6. با تأیید مدیر، همه تغییرات در یک Transaction ذخیره می‌شوند.
7. قیمت قبلی برای `ProductPriceChangeHistory` از دیتابیس خوانده می‌شود، نه از Excel.
8. در صورت خطا کل عملیات Rollback می‌شود.

Actionهای مرتبط:

- `ImportProductPriceChangeExcel`: خواندن و پیش‌نمایش
- `ConfirmProductPriceChangeExcel`: اعمال تراکنشی
- `DownloadProductPriceTemplate`: ساخت فایل نمونه

اطلاعات موقت پیش‌نمایش با Token در Session ذخیره می‌شوند.

## قابلیت انبارگردانی سریع

مسیر پنل:

`/Admin/Inventories/Stocktaking`

از منوی «مدیریت انبارها → انبارگردانی سریع» قابل دسترسی است. این منو فقط در بخشی قرار دارد که فعلاً برای نقش `SuperAdmin` نمایش داده می‌شود.

فایل‌های اصلی:

- `BeautyEshop.Web/Areas/Admin/Controllers/InventoriesController.cs`
- `BeautyEshop.Web/Areas/Admin/Views/Inventories/Stocktaking.cshtml`
- `BeautyEshop.Core/Enums/InventoryDetailType.cs`
- `BeautyEshop.Web/Areas/Admin/Views/Shared/layouts/_app-sidebar.cshtml`
- `BeautyEshop.Web/BeautyEshop.Web.csproj`

### رفتار صفحه

- فقط Childها (`ParentId != null`) نمایش داده می‌شوند.
- Childهای فعال و غیرفعال نمایش داده می‌شوند.
- Childها و Parentهای `IsDeleted=true` نمایش داده نمی‌شوند.
- تصویر از `Parent.ImageUrl` می‌آید.
- عنوان از Parent می‌آید.
- رنگ از `Child.Color.Title` می‌آید.
- قیمت اصلی و قیمت بعد تخفیف هر دو نمایش داده می‌شوند.
- Child غیرفعال با Badge و ظاهر متفاوت مشخص می‌شود.
- جست‌وجوی لحظه‌ای فقط روی عنوان Parent است و در مرورگر انجام می‌شود.
- موجودی فقط عدد صحیح غیرمنفی می‌پذیرد.
- با خروج از فیلد (`blur`) یا زدن Enter ذخیره انجام می‌شود.
- وضعیت «در حال ذخیره»، موفقیت یا خطا در همان ردیف نمایش داده می‌شود.
- درخواست AJAX دارای Anti-forgery token است.

### منطق ذخیره موجودی

Action مربوطه:

`InventoriesController.UpdateStocktakingQuantity`

هر تغییر در یک Transaction انجام می‌شود:

1. `Child.Product.Quantity` تغییر می‌کند.
2. `Child.Product.IsAvailable` براساس `Quantity > 0` تنظیم می‌شود.
3. رکورد متناظر `Inventory.Stock` همگام می‌شود؛ اگر وجود نداشته باشد ساخته می‌شود.
4. اگر مقدار واقعاً تغییر کرده باشد، اختلاف در `InventoryDetail` ثبت می‌شود.
5. موجودی Parent از مجموع همه Childهای حذف‌نشده دوباره محاسبه می‌شود.
6. `Parent.IsAvailable` براساس مجموع جدید تنظیم می‌شود.

نوع جدید تاریخچه:

```csharp
InventoryDetailType.Stocktaking = 3
```

عنوان فارسی آن «اصلاح موجودی انبارگردانی» است. این enum به‌صورت عدد در دیتابیس ذخیره می‌شود و افزودن مقدار 3 به Migration ساختاری نیاز ندارد.

`InventoryDetail.Stock` برای انبارگردانی اختلاف موجودی را به‌صورت signed نگه می‌دارد. مثال: تغییر 10 به 7 مقدار `-3` ثبت می‌کند. توضیح رکورد نیز مقدار قبل و بعد را نگه می‌دارد.

تصمیم کاربر این بوده که هم‌زمانی دو مدیر برای این صفحه لازم نیست مدیریت شود.

## Encoding فایل‌های View

این پروژه Viewهای فارسی قدیمی دارد که برای نمایش صحیح متن به UTF-8 BOM وابسته‌اند. فایل زیر عمداً با BOM ذخیره شده است:

`BeautyEshop.Web/Areas/Admin/Views/Inventories/Stocktaking.cshtml`

سه Byte اول فایل باید این‌ها باشند:

`EF BB BF`

اگر متن فارسی به شکل `Ø§Ù†...` نمایش داده شد، قبل از تغییر متن Encoding فایل را بررسی کنید. BOM را حذف نکنید.

## Build و بررسی

فرمان Build استفاده‌شده:

```powershell
& 'C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\MSBuild.exe' BeautyEshop.sln /t:Build /p:Configuration=Debug /m /v:minimal
```

آخرین Build موفق بوده و هر پنج پروژه Build شده‌اند. پروژه از قبل Warningهایی مانند using تکراری، متغیر استفاده‌نشده و API منسوخ‌شده دارد؛ این Warningها مرتبط با قابلیت‌های جدید نیستند.

`git diff --check` نیز پس از اصلاح whitespace بدون خطا بوده است.

## نکات مهم برای ادامه کار

- قیمت‌ها در این پروژه به تومان هستند.
- نام `DiscountAmount` گمراه‌کننده است؛ این فیلد مبلغ تخفیف نیست، قیمت نهایی بعد از تخفیف است.
- خرید سایت موجودی را از `Product.Quantity` بررسی می‌کند، بنابراین همگام‌سازی این فیلد حیاتی است.
- تغییر موجودی Parent باید همیشه از مجموع Childها محاسبه شود و نباید با افزایش/کاهش دستی Parent انجام شود.
- Query مجموع Parent باید مقادیر تغییرکرده داخل EF Context را لحاظ کند. در پیاده‌سازی فعلی Childها ابتدا `ToList()` می‌شوند و سپس در حافظه `Sum` می‌شوند؛ آن را به SQL `Sum` قبل از `SaveChanges` تبدیل نکنید، چون مقدار جدید Child هنوز در دیتابیس نیست.
- محصولات حذف‌شده در انبارگردانی نادیده گرفته می‌شوند، اما در Import قیمت بلک‌فرایدی طبق تصمیم کاربر آپدیت می‌شوند.
- فایل `.claude/` در Workspace از قبل وجود داشته و متعلق به کاربر است؛ بدون درخواست صریح تغییرش ندهید.
- اطلاعات اتصال دیتابیس یا Secretها را در مستندات و خروجی گفتگو منتشر نکنید.

## وضعیت احتمالی Git

در آخرین بررسی، فایل‌های قابلیت‌های فوق در Working Tree به‌عنوان تغییر ثبت‌نشده نمایش داده نشدند و فقط `.claude/` به‌صورت untracked دیده شد؛ ممکن است تغییرات توسط کاربر یا محیط Commit شده باشند. قبل از هر کار جدید حتماً این فرمان‌ها را اجرا کنید:

```powershell
git status --short
git log -5 --oneline
```

از `git reset --hard` یا پاک‌کردن تغییرات کاربر استفاده نکنید.

## پیشنهاد برای اولین پیام در اکانت جدید

می‌توان این متن را همراه فایل برای Agent جدید ارسال کرد:

> این فایل context پروژه ZheanBeauty است. ابتدا `PROJECT_CONTEXT.md` را کامل بخوان، سپس `git status --short` و فایل‌های مرتبط با درخواست جدید را بررسی کن. قابلیت Import قیمت بلک‌فرایدی و انبارگردانی سریع قبلاً پیاده‌سازی شده‌اند؛ رفتارهای ثبت‌شده در این فایل را حفظ کن.
