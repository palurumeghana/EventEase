using Blazored.LocalStorage;
using System;
using System.Threading.Tasks;

namespace EventEase.Services
{
    public class SessionService
    {
        private readonly ILocalStorageService _localStorage;

        public SessionService(ILocalStorageService localStorage)
        {
            _localStorage = localStorage;
        }

        // Event fired when the user changes (login/logout)
        public event Action? OnUserChanged;

        public async Task SetUser(string userName)
        {
            await _localStorage.SetItemAsync("UserName", userName);
            OnUserChanged?.Invoke();
        }

        public async Task<string?> GetUser()
        {
            return await _localStorage.GetItemAsync<string>("UserName");
        }

        public async Task Logout()
        {
            await _localStorage.RemoveItemAsync("UserName");
            OnUserChanged?.Invoke();
        }
    }
}
