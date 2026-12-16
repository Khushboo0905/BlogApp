using Blog.Web.Repositories;

namespace Blog.Web.Services
{
    public class ScheduledBlogPublisher : BackgroundService
    {
        private static readonly TimeSpan Interval = TimeSpan.FromMinutes(2);
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ScheduledBlogPublisher> _logger;

        public ScheduledBlogPublisher(IServiceScopeFactory scopeFactory, ILogger<ScheduledBlogPublisher> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await PublishDueAsync(stoppingToken);

            using var timer = new PeriodicTimer(Interval);
            while (await timer.WaitForNextTickAsync(stoppingToken))
            {
                await PublishDueAsync(stoppingToken);
            }
        }

        private async Task PublishDueAsync(CancellationToken stoppingToken)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var repository = scope.ServiceProvider.GetRequiredService<IBlogPostRepository>();
                var published = await repository.PublishDueScheduledAsync(DateTime.UtcNow, stoppingToken);

                foreach (var heading in published)
                {
                    _logger.LogInformation("Published scheduled blog post \"{Heading}\".", heading);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Scheduled blog publication failed.");
            }
        }
    }
}
