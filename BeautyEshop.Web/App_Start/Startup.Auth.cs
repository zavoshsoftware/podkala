using System;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin;
using Microsoft.Owin.Security.Cookies; 
using Owin;
 

namespace BeautyEshop.Web
{
    public partial class Startup
    {
        // For more information on configuring authentication, please visit http://go.microsoft.com/fwlink/?LinkId=301864
        public void ConfigureAuth(IAppBuilder app)
        {
            
            app.UseCookieAuthentication(new CookieAuthenticationOptions
            {
                AuthenticationType = DefaultAuthenticationTypes.ApplicationCookie,
                LoginPath = new PathString("/login"),
                CookieHttpOnly = false,
                CookieSecure = CookieSecureOption.Always,
                CookieSameSite = SameSiteMode.Lax,   // ← همین خط که گفتی
                SlidingExpiration = true,
                ExpireTimeSpan = TimeSpan.FromHours(12)
            });

            app.UseExternalSignInCookie(DefaultAuthenticationTypes.ExternalCookie);
        }
    }
}