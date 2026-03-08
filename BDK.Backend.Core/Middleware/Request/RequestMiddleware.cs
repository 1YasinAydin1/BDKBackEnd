using BDK.Backend.Core.Entities.Dtos;
using BDK.Backend.Core.Middleware.Error;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace BDK.Backend.Core.Middleware.Request
{
    public class RequestMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IMemoryCache _cache;

        public RequestMiddleware(RequestDelegate next, IMemoryCache cache)
        {
            _next = next ?? throw new ArgumentNullException(nameof(next));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (ShouldHandleRequest(context, out var cacheKey, out var cacheDurationSeconds, out var enableBuffering))
            {
                if (enableBuffering)
                {
                    await RestoreOriginalRequestBody(context);
                }

                if (await TryHandleRequest(context, cacheKey, cacheDurationSeconds))
                {
                    await _next(context);
                    return;
                }
                else
                {
                    return;
                }
            }

            await _next(context);
        }

        private static bool ShouldHandleRequest(HttpContext context, out string cacheKey, out int cacheDurationSeconds, out bool enableBuffering)
        {
            cacheKey = null;
            cacheDurationSeconds = 0;
            enableBuffering = true;  // Varsayılan olarak buffering etkinleştirilsin

            if (IsSpecificRequest(context, "/api/ErpAccountTransaction", "POST"))
            {
                cacheKey = GetCacheKeyFromRequestBody(context.Request, false);
                cacheDurationSeconds = 10;
            }
            else if (IsSpecificRequest(context, "/api/ErpDbsInvoice/ErpDbsInvoicesAddFromNetsis", "POST"))
            {
                var tenant = (AuthUserDto)context.Items["ParaticUser"];
                if (tenant is not null)
                {
                    cacheKey = $"{tenant.TenantId}/api/ErpDbsInvoice/ErpDbsInvoicesAddFromNetsis";
                    cacheDurationSeconds = 120;
                    enableBuffering = false;  // Bu durumda buffering etkinleştirilmesin
                }
            }
            else if (IsSpecificRequest(context, "/api/DbsBank/Add", "POST"))
            {
                cacheKey = GetCacheKeyFromRequestBody(context.Request, true);
                cacheDurationSeconds = 60;
            }
            else if (IsSpecificRequest(context, "/api/DbsBank/UpdateInvoicesSendingStatus", "POST"))
            {
                cacheKey = GetCacheKeyFromRequestBody(context.Request, true);
                cacheKey = cacheKey + "UpdateInvoicesSendingStatus";
                cacheDurationSeconds = 60;
            }
            else
            {
                return false;
            }

            return true;
        }

        private static bool IsSpecificRequest(HttpContext context, string path, string method)
        {
            return context.Request.Path == path && context.Request.Method == method;
        }

        private static async Task RestoreOriginalRequestBody(HttpContext context)
        {
            context.Request.EnableBuffering();
            var originalStreamCopy = new MemoryStream();
            await context.Request.Body.CopyToAsync(originalStreamCopy);
            context.Request.Body.Position = 0;
        }

        private static string GetCacheKeyFromRequestBody(HttpRequest request, bool cacheFromAllBody)
        {
            if (cacheFromAllBody)
            {
                return JsonDocument.Parse(request.Body).RootElement.ToString();
            }

            var idToken = JsonDocument.Parse(request.Body).RootElement.EnumerateArray().FirstOrDefault().GetProperty("id");
            return idToken.GetString();
        }

        private async Task<bool> TryHandleRequest(HttpContext context, string cacheKey, int cacheDurationSeconds)
        {
            if (!_cache.TryGetValue(cacheKey, out _))
            {
                _cache.Set(cacheKey, true, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromSeconds(cacheDurationSeconds)
                });
                _cache.Set($"{cacheKey}_expiration", DateTime.UtcNow.AddSeconds(cacheDurationSeconds));
                return true;
            }
            else
            {
                double remainingSeconds = 30;
                if (_cache.TryGetValue($"{cacheKey}_expiration", out DateTime expirationTime))
                {
                    remainingSeconds = (expirationTime - DateTime.UtcNow).TotalSeconds;
                }
                var message = $"Bu işlem kısa süre içinde zaten yapıldı. Lütfen {Math.Truncate(remainingSeconds)} saniye sonra tekrar deneyin.";
                context.Response.StatusCode = StatusCodes.Status409Conflict;
                await context.Response.WriteAsync(new ErrorDetails
                {
                    Success = false,
                    StatusCode = StatusCodes.Status409Conflict,
                    Message = message,
                    Data = message
                }.ToString());
                return false;
            }
        }
    }
}
