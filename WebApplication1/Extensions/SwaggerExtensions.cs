using Microsoft.AspNetCore.Builder;

namespace WebApplication1.Extensions
{
    public static class SwaggerExtensions
    {
        public static WebApplication UseSwaggerDocs(this WebApplication app)
        {
            app.UseSwagger();

            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Education System API v1");
                c.RoutePrefix = "swagger";
                c.DisplayRequestDuration();
            });

            return app;
        }
    }
}
