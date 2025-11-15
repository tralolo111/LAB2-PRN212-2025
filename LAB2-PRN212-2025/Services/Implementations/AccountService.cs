using BusinessObjects.Models;
using Repositories.Implementations;
using Services.Interfaces;

namespace Services.Implementations
{
    public class AccountService : IAccountService
    {
        private readonly AccountRepository _repo = new AccountRepository();

        public AccountMember? Login(string username, string password) => _repo.Login(username, password);
    }
}
