using Newtonsoft.Json;
using System;
using System.Globalization;
using System.IO;
using System.Net;
using System.Web.Configuration;

namespace BeautyEshop.Web.Helpers
{
    internal static class ZibalHelper
    {
        private const string Gateway = "https://gateway.zibal.ir/";
        private static string Merchant => WebConfigurationManager.AppSettings["ZibalMerchant"];
        private static string CallbackUrl => WebConfigurationManager.AppSettings["ZibalCallbackUrl"];

        public static bool IsConfigured => !string.IsNullOrWhiteSpace(Merchant) && !string.IsNullOrWhiteSpace(CallbackUrl)
            /*&& Uri.TryCreate(CallbackUrl, UriKind.Absolute, out var callback) && callback.Scheme == Uri.UriSchemeHttps*/;

        public static long RequestPayment(decimal amount, long orderId, string mobile)
        {
            decimal rials = amount * 10;
            if (!IsConfigured || rials <= 0 || rials != decimal.Truncate(rials))
                return 0;

            var response = Post("request", new
            {
                merchant = Merchant,
                amount = checked((long)rials),
                callbackUrl = CallbackUrl,
                orderId = orderId.ToString(CultureInfo.InvariantCulture),
                mobile
            });
            return response.Result == 100 ? response.TrackId : 0;
        }

        public static string PaymentUrl(long trackId)
        {
            return Gateway + "start/" + trackId.ToString(CultureInfo.InvariantCulture);
        }

        public static string VerifyPayment(long trackId, long orderId, decimal amount)
        {
            var payload = new { merchant = Merchant, trackId };
            var response = Post("verify", payload);
            if (response.Result == 201)
                response = Post("inquiry", payload);

            if (response.Result != 100 || response.Status != 1 || response.Amount != amount * 10
                || response.OrderId != orderId.ToString(CultureInfo.InvariantCulture)
                || (response.TrackId != 0 && response.TrackId != trackId))
                return null;

            return string.IsNullOrWhiteSpace(response.RefNumber)
                ? trackId.ToString(CultureInfo.InvariantCulture) : response.RefNumber;
        }

        private static GatewayResponse Post(string operation, object payload)
        {
            var request = (HttpWebRequest)WebRequest.Create(Gateway + "v1/" + operation);
            request.Method = "POST";
            request.ContentType = "application/json";
            request.AllowAutoRedirect = false;
            request.Timeout = request.ReadWriteTimeout = 20000;
            using (var writer = new StreamWriter(request.GetRequestStream()))
                writer.Write(JsonConvert.SerializeObject(payload));
            using (var response = request.GetResponse())
            using (var reader = new StreamReader(response.GetResponseStream()))
                return JsonConvert.DeserializeObject<GatewayResponse>(reader.ReadToEnd()) ?? new GatewayResponse();
        }

        private sealed class GatewayResponse
        {
            public int Result { get; set; }
            public int Status { get; set; }
            public long TrackId { get; set; }
            public string OrderId { get; set; }
            public decimal Amount { get; set; }
            public string RefNumber { get; set; }
        }
    }
}
