using BusinessObjects.Models;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer
{
    public class AccountDAO
    {
        public AccountMember? Login(string username, string password)
        {
            using var context = new MyStoreContext();
            return context.AccountMembers.AsNoTracking().FirstOrDefault(a => a.Username == username && a.Password == password);
        }

        public List<AccountMember> GetAccounts()
        {
            using var context = new MyStoreContext();
            return context.AccountMembers.AsNoTracking().ToList();
        }
    }
}
