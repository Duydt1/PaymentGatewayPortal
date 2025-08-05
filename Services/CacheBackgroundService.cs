namespace PaymentGatewayPortal.Services
{
    public class CacheBackgroundService(IServiceProvider serviceProvider) : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider = serviceProvider;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                await GetBanksAsync();
                await Task.Delay(TimeSpan.FromDays(9), stoppingToken);
            }
        }

        private async Task GetBanksAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var bankService = scope.ServiceProvider.GetRequiredService<IBankService>();
            await bankService.SynchronizeBankAsync();
        }
    }
}
