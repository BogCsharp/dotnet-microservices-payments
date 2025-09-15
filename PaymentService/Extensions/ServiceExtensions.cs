using Microsoft.OpenApi.Models;
namespace PaymentService.Extensions
{
    public static class ServiceExtensions
    {
        public static WebApplicationBuilder AddSwagger(this WebApplicationBuilder builder)
        {
            builder.Services.AddSwaggerGen(option =>
            {
                option.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Payment Service API",
                    Version = "v1",
                    Description = "API для обработки платежных транзакций"
                });
            });
            return builder;

        }
    }
}