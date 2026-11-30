using Microsoft.AspNet.Identity;
using Microsoft.Owin;
using Microsoft.Owin.Security.Cookies;
using Owin;

[assembly: OwinStartupAttribute(typeof(BeautyEshop.Web.Startup))]
namespace BeautyEshop.Web

{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }

        //public void ConfigureAuth(IAppBuilder app)
        //{
        //    app.UseCookieAuthentication(new CookieAuthenticationOptions
        //    {
        //        AuthenticationType = DefaultAuthenticationTypes.ApplicationCookie,
        //        LoginPath = new PathString("/Account/Login"),
        //        //CookieSecure = CookieSecureOption.None,         // اگر HTTPS نداری
        //        CookieHttpOnly = false,
        //        //CookieSameSite = Microsoft.Owin.SameSiteMode.None
        //    });
        //}
    }
}
