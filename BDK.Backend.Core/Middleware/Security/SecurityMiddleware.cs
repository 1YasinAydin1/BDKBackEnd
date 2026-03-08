using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDK.Backend.Core.Middleware.Security
{
    public sealed class SecurityMiddleware
    {
        private readonly RequestDelegate _next;

        public SecurityMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            context.Response.Headers.Add("X-Xss-Protection", "1; mode=block");
            context.Response.Headers.Add("X-Content-Type-Options", "nosniff");

            if (!context.Request.Path.StartsWithSegments("/api/PosCollection"))
            {
                context.Response.Headers.Add("Content-Security-Policy",
                                             "default-src 'self'; " +
                                             "script-src 'self'; " + //örnek dış kaynak "script-src 'self' https://cdnjs.cloudflare.com;
                                             "style-src 'self';");

                context.Response.Headers.Add("X-Frame-Options", "DENY");
            }

            context.Response.Headers.Add("Referrer-Policy", "no-referrer");

            context.Response.Headers.Add("Feature-Policy",
                                         "camera 'none'; " +
                                         "accelerometer 'none'; " +
                                         "geolocation 'none'; " +
                                         "magnetometer 'none'; " +
                                         "microphone 'none'; " +
                                         "usb 'none'");

           context.Response.Headers.Add("X-Permitted-Cross-Domain-Policies", "none");

            await _next.Invoke(context);
        }
    }
}
