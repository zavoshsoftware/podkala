using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace BeautyEshop.Web.Controllers.Api
{
    public class BaseApiController : ApiController
    {
        public readonly ServiceCollections _service;
        public BaseApiController(ServiceCollections service)
        {
            _service = service;
        }
    }
}
