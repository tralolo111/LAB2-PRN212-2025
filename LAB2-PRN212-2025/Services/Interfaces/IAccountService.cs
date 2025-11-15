using BusinessObjects.Models;

namespace Services.Interfaces
{
    public interface IAccountService
    {
        AccountMember? Login(string username, string password);
    }
}
