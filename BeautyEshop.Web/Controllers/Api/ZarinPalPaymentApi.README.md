# API واسط پرداخت زرین‌پال

کنترلر: `BeautyEshop.Web/Controllers/Api/ZarinPalPaymentApiController.cs`
جدول: `ExternalPaymentTransactions` (به‌صورت خودکار با Automatic Migration ساخته می‌شود)

این پروژه نقش «واسط درگاه» را دارد. پروژه‌ی بیرونی تراکنش را می‌سازد، کاربر به زرین‌پال می‌رود،
بعد از پرداخت به این پروژه برمی‌گردد، اینجا verify می‌شود و کاربر با نتیجه به پروژه‌ی بیرونی ریدایرکت می‌شود.

## پیکربندی (web.config این پروژه)

```xml
<add key="MerchantId" value="69b5207a-f28d-4888-a2b9-999c77241e11" />
<add key="zarinPalApiCallbackUrl" value="https://www.zheenbeauty.com/api/zarinpal/callback" />
```

- محیط: Production (سندباکس غیرفعال است).
- واحد مبلغ: **تومان** (همان مقداری که به SDK زرین‌پال داده می‌شود).
- احراز هویت: ندارد. این endpoint عمومی است؛ اگر لازم شد بعداً می‌توان کلید API اضافه کرد.

---

## 1) ساخت درخواست پرداخت (server-to-server)

```
POST https://www.zheenbeauty.com/api/zarinpal/request
Content-Type: application/json

{
  "amount": 150000,
  "mobile": "09120000000",
  "description": "خرید اشتراک",
  "callbackUrl": "https://other-project.com/payment/return",
  "reference": "ORDER-4412"
}
```

پاسخ موفق:

```json
{
  "success": true,
  "authority": "A00000000000000000000000000123456789",
  "paymentUrl": "https://www.zheenbeauty.com/pay/A0000...",
  "gatewayUrl": "https://www.zarinpal.com/pg/StartPay/A0000...",
  "transactionId": 12
}
```

`paymentUrl` صفحه‌ی همین سایت است: کاربر مبلغ را می‌بیند و با دکمه‌ی «پرداخت آنلاین» به درگاه
زرین‌پال منتقل می‌شود. کاربر باید به `paymentUrl` ریدایرکت شود، نه `gatewayUrl`.

پاسخ ناموفق:

```json
{ "success": false, "message": "خطای زرین‌پال. کد وضعیت: -11" }
```

سپس پروژه‌ی بیرونی کاربر را به `paymentUrl` ریدایرکت می‌کند.

---

## 2) کال‌بک زرین‌پال (خودکار)

زرین‌پال کاربر را به `GET /api/zarinpal/callback?Authority=...&Status=OK` می‌فرستد.
این پروژه تراکنش را verify می‌کند و سپس کاربر را **۳۰۲ ریدایرکت** می‌کند به `callbackUrl`
پروژه‌ی بیرونی با این پارامترها:

```
https://other-project.com/payment/return
    ?status=success            // یا failed
    &authority=A0000...
    &ref_id=123456789          // فقط در حالت موفق
    &reference=ORDER-4412
    &transaction_id=12
```

کال‌بک idempotent است؛ فراخوانی دوباره همان نتیجه‌ی قبلی را برمی‌گرداند.

---

## 3) استعلام وضعیت (اختیاری، server-to-server)

برای اطمینان، پروژه‌ی بیرونی بعد از دریافت ریدایرکت می‌تواند وضعیت را دوباره از سرور بگیرد:

```
GET https://www.zheenbeauty.com/api/zarinpal/status?authority=A0000...
GET https://www.zheenbeauty.com/api/zarinpal/status?transactionId=12
```

پاسخ:

```json
{
  "success": true,
  "status": "Success",
  "authority": "A0000...",
  "refId": "123456789",
  "amount": 150000,
  "reference": "ORDER-4412",
  "transactionId": 12,
  "gatewayStatusCode": 100,
  "verifiedDate": "2026-09-08T12:00:00"
}
```

**توصیه‌ی امنیتی:** مبلغ/نتیجه‌ی نهایی را قبل از تحویل سرویس، سمت پروژه‌ی بیرونی با همین
endpoint `status` بررسی کنید و فقط به کوئری‌استرینگِ ریدایرکت اکتفا نکنید.
