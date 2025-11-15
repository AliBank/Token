using System.Threading.Tasks;

namespace Token.API.Services
{
    public interface ITokenManager
    {
        Task<string> GetAccessTokenAsync();
    }
}
