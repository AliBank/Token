using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Options;
using Token.API.Models;
using Token.API.Settings;

namespace Token.API.Services
{
    public class TokenManager : ITokenManager
    {
        private string _accessToken;
        private DateTime _expiresAtUtc;
        private int _requestsInCurrentWindow;
        private DateTime _currentWindowStartUtc;

        public TokenManager()
        {
            _currentWindowStartUtc = DateTime.UtcNow;
            _requestsInCurrentWindow = 0;
        }

        public Task<string> GetAccessTokenAsync()
        {
            if (!string.IsNullOrEmpty(_accessToken) && DateTime.UtcNow < _expiresAtUtc)
                return Task.FromResult(_accessToken);

            RefreshWindow();

            if (_requestsInCurrentWindow >= 5)
                throw new Exception("Saatlik token üretme limiti aşıldı.");

            _requestsInCurrentWindow++;

            _accessToken = CreateToken();
            _expiresAtUtc = DateTime.UtcNow.AddMinutes(30);

            return Task.FromResult(_accessToken);
        }

        private void RefreshWindow()
        {
            if ((DateTime.UtcNow - _currentWindowStartUtc).TotalHours >= 1)
            {
                _currentWindowStartUtc = DateTime.UtcNow;
                _requestsInCurrentWindow = 0;
            }
        }

        private string CreateToken()
        {
            return Convert.ToBase64String(Guid.NewGuid().ToByteArray());
        }
    }

}
