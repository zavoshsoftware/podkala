using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Configuration;
using BeautyEshop.Models.Entities.Order;
using BeautyEshop.Models.Entities.Payment;
using ZarinPal;

namespace Helpers
{
    public class ZarinPalHelper
    {
        private String MerchantId = WebConfigurationManager.AppSettings["MerchantId"];

        public readonly ServiceCollections _service;


        public string GetMerchantId()
        {
            return MerchantId;
        }
        //public string ZarinPalRedirect(Order order, decimal amount,string phoneNumber)
        //{
        //    ZarinPal.ZarinPal zarinpal = ZarinPal.ZarinPal.Get();

        //    //String CallbackURL = "http://localhost:21745/callback/zp";
        //    String CallbackURL = WebConfigurationManager.AppSettings["callBackUrlZaringPal"];

        //    long Amount = Convert.ToInt64(amount);

        //   // List<OrderDetail> orderDetails = _service._orderDetail.GetActiveEntites(current => current.OrderId == order.Id).ToList();
        //    //string productDesc = null;
        //    //foreach (OrderDetail orderDetail in orderDetails)
        //    //{
        //    //    productDesc = productDesc + orderDetail.Product.Code + ",";
        //    //}

        //    String description = "خرید محصول" ;

        //   // ZarinPal.PaymentRequest pr = new ZarinPal.PaymentRequest(MerchantId, Amount, CallbackURL, description);
        //    ZarinPal.PaymentRequest pr2 = new ZarinPal.PaymentRequest(MerchantId, Amount, CallbackURL, description)
        //    {
        //        Description = description,
        //        Amount = Amount,
        //        CallbackURL = CallbackURL,
        //        Email = "babaei.aho@gmail.com",
        //        MerchantID = MerchantId,
        //        Mobile = phoneNumber
        //    };

        //    zarinpal.DisableSandboxMode();
        //  // zarinpal.EnableSandboxMode();
        //    try
        //    {
        //        var res = zarinpal.InvokePaymentRequest(pr2);
        //        if (res.Status == 100)
        //        {
        //            InsertToAuthority(order.Id, res.Authority, amount);
        //            return res.PaymentURL;
        //        }
        //        else
        //            return "false";
        //    }
        //    catch (Exception e)
        //    {
        //        return "zarrin";
        //    }
        //}
        public PaymentResponse ZarinPalRedirect(Order order, decimal amount,string phoneNumber)
        {
            ZarinPal.ZarinPal zarinpal = ZarinPal.ZarinPal.Get();

            //String CallbackURL = "http://localhost:21745/callback/zp";
            String CallbackURL = WebConfigurationManager.AppSettings["callBackUrlZaringPal"];

            long Amount = Convert.ToInt64(amount);

           // List<OrderDetail> orderDetails = _service._orderDetail.GetActiveEntites(current => current.OrderId == order.Id).ToList();
            //string productDesc = null;
            //foreach (OrderDetail orderDetail in orderDetails)
            //{
            //    productDesc = productDesc + orderDetail.Product.Code + ",";
            //}

            String description = "خرید محصول" ;

           // ZarinPal.PaymentRequest pr = new ZarinPal.PaymentRequest(MerchantId, Amount, CallbackURL, description);
            ZarinPal.PaymentRequest pr2 = new ZarinPal.PaymentRequest(MerchantId, Amount, CallbackURL, description)
            {
                Description = description,
                Amount = Amount,
                CallbackURL = CallbackURL,
                Email = "babaei.aho@gmail.com",
                MerchantID = MerchantId,
                Mobile = phoneNumber
            };

            zarinpal.DisableSandboxMode();
          // zarinpal.EnableSandboxMode();
            try
            {
                var res = zarinpal.InvokePaymentRequest(pr2);
                return res;
                //if (res.Status == 100)
                //{

                //    InsertToAuthority(order.Id, res.Authority, amount);
                //    return res.PaymentURL;
                //}
                //else
                //    return "false";
            }
            catch (Exception e)
            {
                return null;
            }
        }

        public void InsertToAuthority(long orderId, string authority, decimal amount)
        {
            ZarinpallAuthority zarinpallAuthority = new ZarinpallAuthority()
            {
                OrderId = orderId,
                Authority = authority,
                Amount = amount,
                CreationDate = DateTime.Now,
                IsDeleted = false,
                IsActive = true
            };

           _service._zarinpallAuthority.Add(zarinpallAuthority);
        }

        public long GetAmountByAuthority(string authority)
        {
            ZarinpallAuthority zarinpallAuthority =
               _service._zarinpallAuthority.GetActiveEntites(current => current.Authority == authority).FirstOrDefault();

            if (zarinpallAuthority != null)
                return Convert.ToInt64(zarinpallAuthority.Amount);

            return 0;
        }

        public Order GetOrderByAuthority(string authority)
        {
            ZarinpallAuthority zarinpallAuthority =
                _service._zarinpallAuthority.GetActiveEntites(current => current.Authority == authority).FirstOrDefault();

            if (zarinpallAuthority != null)
                return
                    _service._order.GetById(zarinpallAuthority.OrderId);
            else
                return null;
        }
    }
}