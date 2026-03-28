using FrontEndCoreV2.Middleware.Messaging;


namespace FrontEndCoreV2
{
    public class MessagingMiddlewareStartup : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(Action<IApplicationBuilder> next)
        {
            return builder =>
            {
                builder.UseMiddleware<TestMessaging>();
                next(builder);
            };
        }
    }
}
