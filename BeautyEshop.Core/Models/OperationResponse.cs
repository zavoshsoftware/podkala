using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



    public class OperationResponse
    {
        public OperationResponse(bool success, string message, int statusCode, string stackTrace = "", object data = null)
        {
            Success = success;
            Message = message;
            Code = statusCode;
            StackTrace = stackTrace;
            Data = data;
        }
        public bool Success { get; set; }
        public string Message { get; set; }
        public string Status
        {
            get
            {
                return Success ? "success" : "error";
            }
        }
        public string StackTrace { get; set; }
        public int Code { get; set; }
        public object Data { get; set; }

    }
