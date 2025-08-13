using Owin;
using Microsoft.Owin;


[assembly: OwinStartupAttribute(typeof(MvcMovie.Startup))]
namespace MvcMovie
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // Authentication configuration
            app.UseCookieAuthentication(new Microsoft.Owin.Security.Cookies.CookieAuthenticationOptions
            {
                AuthenticationType = "ApplicationCookie",
                LoginPath = new PathString("/Account/Login")
            });

            // Use a cookie to temporarily store information about a user logging in with a third party login provider
            app.UseExternalSignInCookie("ExternalCookie");

            // Uncomment the following lines to enable logging in with third party login providers
            //ConfigureExternalAuthentication(app);
        }

        // This method replaces the missing ConfigureAuth method
        private void ConfigureExternalAuthentication(IAppBuilder app)
        {
            // Uncomment these lines to enable external authentication providers
            //app.UseMicrosoftAccountAuthentication(
            //    clientId: "",
            //    clientSecret: "");

            //app.UseTwitterAuthentication(
            //    consumerKey: "",
            //    consumerSecret: "");

            //app.UseFacebookAuthentication(
            //    appId: "",
            //    appSecret: "");

            //app.UseGoogleAuthentication(new Microsoft.Owin.Security.Google.GoogleOAuth2AuthenticationOptions
            //{
            //    ClientId = "",
            //    ClientSecret = ""
            //});
        }
    }
}