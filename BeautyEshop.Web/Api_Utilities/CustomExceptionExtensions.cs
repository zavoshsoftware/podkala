using Api_ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Api_Utilities
{
    public static class CustomExceptionExtensions
    {
        public static CustomResponseViewModel ToCustomException(this Exception e, int Code = 0, object extra = null,
            List<MessageViewModel> message = null)
        {
            if (extra == null)
                extra = new object();
            if (e.Message.ToLower().Contains("parentalcontrol"))
                Code = 410;
            if (message == null)
            {
                message = new List<MessageViewModel>();

                message.Add(
                    new MessageViewModel() { Code = Code, Description = e.Message }
                );
            }
            while (e.InnerException != null)
            {
                e = e.InnerException;
                message.Add(
                    new MessageViewModel() { Code = Code, Description = e.Message }
                );
            }
            return (new CustomResponseViewModel()
            {
                Ok = false,
                Extra = extra,
                Messages = message
            });
        }
    }
}
