using FrontEndCoreV2.Middleware.Messaging;
using IApplicationLifetime = Microsoft.AspNetCore.Hosting.IApplicationLifetime;

namespace FrontEndCoreV2
{
    public class Startup
    {
        public IConfiguration configRoot
        {
            get;
        }
        public Startup(IConfiguration configuration)
        {
            configRoot = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton<TestMessaging>();
            services.AddSingleton<SendNewPost>();
        }


        public void Configure(IApplicationBuilder app)
        {
            app.UseDota2RabbitMQReciver();
        }
    }

    public static class ApplicationBuilderExtentions
    {
        //the simplest way to store a single long-living object, just for example.
        private static TestMessaging _listener { get; set; }
        private static SendNewPost _sender { get; set; }

        public static IApplicationBuilder UseDota2RabbitMQReciver(this IApplicationBuilder app)
        {
            _listener = app.ApplicationServices.GetService<TestMessaging>();
            _sender = app.ApplicationServices.GetService<SendNewPost>();

            var lifetime = app.ApplicationServices.GetService<IApplicationLifetime>();

            lifetime.ApplicationStarted.Register(OnStarted);

            //press Ctrl+C to reproduce if your app runs in Kestrel as a console app

            return app;
        }

        private static void OnStarted()
        {
            //_listener.CallAsync();
        }
    }
}
