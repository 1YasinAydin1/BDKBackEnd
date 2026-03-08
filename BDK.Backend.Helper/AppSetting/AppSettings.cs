using Microsoft.Extensions.Configuration;

namespace BDK.Backend.Helper.AppSetting
{
    public static class AppSettings
    {
        private static IConfiguration _configuration;

        private static IConfiguration Configuration => _configuration ??= new ConfigurationBuilder()
               .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
               .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
               .Build();

        public static string FrontEndUrl => Configuration.GetSection("FrontEndUrl").Value;
        public static string BackEndUrl => Configuration.GetSection("BackEndUrl").Value;
        public static string SecurityKey => Configuration.GetSection("TokenOptions:SecurityKey").Value;
        public static string TenantLogoUrl => Configuration.GetSection("TenantLogoUrl").Value;
        public static string Environment => Configuration.GetSection("Application:Environment").Value;
       }
}
