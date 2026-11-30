using SmsIrRestful;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Web;
using BeautyEshop.Web.ViewModels.Sms;
using RestSharp;
using BeautyEshop.Models.Entities.Order;
using BeautyEshop.Models.Entities.Sms;
using Core.Enums;

namespace Helpers
{
    public class SendSms
    {
        static string apiKey = "hawWB4ASZdW4kmRXlZSrmEPbLrGq9nry0NojCMItTZgYo02apFontNvdYBIJcvYG";
        static string username = "alibabaei";
        static string line = "300049830014";

        //Sms.ir V2
        public static SmsLog SendOtp(string cellNumber, string code)
        {
            var client = new RestClient("https://api.sms.ir/v1/send/verify");

            List<UserParameter> parameters = new List<UserParameter>()
            {
                new UserParameter()
                {
                    name = "VERIFYCODE",
                    value = code
                }
            };

            SMSIRViewModel res = new SMSIRViewModel()
            {
                mobile = cellNumber,
                templateId = 435237,
                parameters = parameters
            };

            var request = new RestRequest(Method.POST);
            request.AddHeader("content-type", "application/json");
            request.AddHeader("Accept", "text/plain");
            request.AddHeader("x-api-key", apiKey);
            request.RequestFormat = DataFormat.Json;
            request.AddBody(res);
            IRestResponse response = client.Execute(request);

            var result = response.Content;
            SmsIrResult token = Newtonsoft.Json.JsonConvert.DeserializeObject<SmsIrResult>(result);

            return new SmsLog()
            {
                CreationDate = DateTime.Now,
                IsActive = true,
                IsDeleted = false,
                SmsType = SmsType.OTP,
                SmsCount = 2,
                SmsPatternCode = 435237,
                PhoneNumber = cellNumber
            };
        }

        public static void SendCommonSms(string cellNumber, string message)
        {


            var client = new RestClient("https://api.sms.ir/v1/send");

            // ایجاد یک درخواست از نوع GET
            var request = new RestRequest(Method.GET);

            // اضافه کردن پارامترها به درخواست
            request.AddParameter("username", username);
            request.AddParameter("password", apiKey);
            request.AddParameter("mobile", cellNumber);
            request.AddParameter("line", line);
            request.AddParameter("text", message);

            // ارسال درخواست و دریافت پاسخ
            IRestResponse response = client.Execute(request);
        }

        public static SmsLog SendThanksSmsV2(string cellNumber, string code)
        {
            var client = new RestClient("https://api.sms.ir/v1/send/verify");

            List<UserParameter> parameters = new List<UserParameter>()
            {
                new UserParameter()
                {
                    name = "code",
                    value = code
                }
            };

            SMSIRViewModel res = new SMSIRViewModel()
            {
                mobile = cellNumber,
                templateId = 928818,
                parameters = parameters
            };

            var request = new RestRequest(Method.POST);
            request.AddHeader("content-type", "application/json");
            request.AddHeader("Accept", "text/plain");
            request.AddHeader("x-api-key", apiKey);
            request.RequestFormat = DataFormat.Json;
            request.AddBody(res);
            IRestResponse response = client.Execute(request);

            var result = response.Content;
            SmsIrResult token = Newtonsoft.Json.JsonConvert.DeserializeObject<SmsIrResult>(result);

            return new SmsLog()
            {
                CreationDate = DateTime.Now,
                IsActive = true,
                IsDeleted = false,
                SmsType = SmsType.OrderSuccess,
                SmsCount = 2,
                SmsPatternCode = 928818,
                PhoneNumber = cellNumber
            };
        }

        public static void SendAdsByPattern(string cellNumber, string name)
        {
            var client = new RestClient("https://api.sms.ir/v1/send/verify");

            List<UserParameter> parameters = new List<UserParameter>()
            {
                new UserParameter()
                {
                    name = "NAME",
                    value = name
                }
                //,
                //new UserParameter()
                //{
                //    name = "EXPIREDATE",
                //    value = "40 درصد تخفیف"
                //}
            };

            SMSIRViewModel res = new SMSIRViewModel()
            {
                mobile = cellNumber,
                templateId = 704742,
                parameters = parameters
            };

            var request = new RestRequest(Method.POST);
            request.AddHeader("content-type", "application/json");
            request.AddHeader("Accept", "text/plain");
            request.AddHeader("x-api-key", apiKey);
            request.RequestFormat = DataFormat.Json;
            request.AddBody(res);
            IRestResponse response = client.Execute(request);

            var result = response.Content;
            SmsIrResult token = Newtonsoft.Json.JsonConvert.DeserializeObject<SmsIrResult>(result);
        }



        public static SmsLog SendOrderSms(Order order)
        {

            var client = new RestClient("https://api.sms.ir/v1/send/verify");
            List<UserParameter> parameters = new List<UserParameter>();
            if (order.ShipmentType.HasSms == true)
            {
                parameters.Add(new UserParameter()
                {
                    name = "NAME",
                    value = order.User.FullName
                });
                parameters.Add(new UserParameter()
                {
                    name = "CODE",
                    value = order.Id.ToString()
                });
                parameters.Add(new UserParameter()
                {
                    name = "SHIPMENTTYPE",
                    value = order.ShipmentType.Title
                });
                parameters.Add(new UserParameter()
                {
                    name = "SHIPPMENTCODE",
                    value = order.ReferenceId
                });
            }
            else
            {
                parameters.Add(new UserParameter()
                {
                    name = "NAME",
                    value = order.User.FullName
                });
                parameters.Add(new UserParameter()
                {
                    name = "CODE",
                    value = order.Id.ToString()
                });
                parameters.Add(new UserParameter()
                {
                    name = "SHIPMENTTYPE",
                    value = order.ShipmentType.Title
                });
            }
            int templateId = order.ShipmentType.HasSms == true ? 743815 : 507349;
            SMSIRViewModel res = new SMSIRViewModel()
            {
                mobile = order.User.PhoneNumber,
                templateId = templateId,
                parameters = parameters
            };

            var request = new RestRequest(Method.POST);
            request.AddHeader("content-type", "application/json");
            request.AddHeader("Accept", "text/plain");
            request.AddHeader("x-api-key", apiKey);
            request.RequestFormat = DataFormat.Json;
            request.AddBody(res);
            IRestResponse response = client.Execute(request);

            var result = response.Content;
            SmsIrResult token = Newtonsoft.Json.JsonConvert.DeserializeObject<SmsIrResult>(result);

            return new SmsLog()
            {
                CreationDate = DateTime.Now,
                IsActive = true,
                IsDeleted = false,
                SmsType = SmsType.OrerSent,
                SmsCount = 3,
                SmsPatternCode = templateId,
                PhoneNumber = order.User.PhoneNumber
            };
        }


        public static SmsLog SendFollowBasketSms(string cellNumber, string discountcode,string name)
        {
            var client = new RestClient("https://api.sms.ir/v1/send/verify");

            List<UserParameter> parameters = new List<UserParameter>()
            {
                new UserParameter()
                {
                    name = "DISCOUNT",
                    value = discountcode
                },  new UserParameter()
                {
                    name = "NAME",
                    value = name
                }
            };

            SMSIRViewModel res = new SMSIRViewModel()
            {
                mobile = cellNumber,
                templateId = 286897,
                parameters = parameters
            };

            var request = new RestRequest(Method.POST);
            request.AddHeader("content-type", "application/json");
            request.AddHeader("Accept", "text/plain");
            request.AddHeader("x-api-key", apiKey);
            request.RequestFormat = DataFormat.Json;
            request.AddBody(res);
            IRestResponse response = client.Execute(request);

            var result = response.Content;
            SmsIrResult token = Newtonsoft.Json.JsonConvert.DeserializeObject<SmsIrResult>(result);

            return new SmsLog()
            {
                CreationDate = DateTime.Now,
                IsActive = true,
                IsDeleted = false,
                SmsType = SmsType.FollowBasket,
                SmsCount = 3,
                SmsPatternCode = 286897,
                PhoneNumber = cellNumber
            };
        }

    }


}