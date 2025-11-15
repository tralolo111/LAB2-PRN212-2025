using BusinessObjects.Models;

namespace Repositories.Interfaces
{
    public interface IAccountRepository
    {
        AccountMember? Login(string username, string password);
        List<AccountMember> GetAccounts();
    }
}
