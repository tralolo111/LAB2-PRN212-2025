using BusinessObjects.Models;
using DataAccessLayer;
using Repositories.Interfaces;

namespace Repositories.Implementations
{
    public class AccountRepository : IAccountRepository
    {
        private readonly AccountDAO _dao = new AccountDAO();

        public List<AccountMember> GetAccounts() => _dao.GetAccounts();

        public AccountMember? Login(string username, string password) => _dao.Login(username, password);
    }
}
