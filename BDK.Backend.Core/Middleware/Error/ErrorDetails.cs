using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace BDK.Backend.Core.Middleware.Error
{
    public class ErrorDetails
    {
        public string Message { get; set; }
        public int StatusCode { get; set; }

        public object Data { get; set; }

        public bool Success { get; set; }

        public override string ToString()
        {
            DefaultContractResolver contractResolver = new DefaultContractResolver
            {
                NamingStrategy = new CamelCaseNamingStrategy()
            };
            return JsonConvert.SerializeObject(this, new JsonSerializerSettings()
            {
                ContractResolver = contractResolver
            });
        }
    }
}
