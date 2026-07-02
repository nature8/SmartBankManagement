
using System.Net.Http.Json;

namespace TransactionService.Services
{
    public class AccountClient
    {
        private readonly HttpClient _httpClient;
        public AccountClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task DepositAsync(int accountId, decimal amount)
        {
            await _httpClient.PutAsJsonAsync("http://localhost:5273/api/account/deposit",
                new
                {
                    accountId,
                    amount
                });
        }

    }
}
