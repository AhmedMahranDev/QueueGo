using QueueGo.BLL.Constants;

namespace QueueGo.BLL.Services;

public sealed class DemoIdentityStore
{
    private readonly object _sync = new();
    private readonly List<DemoAccount> _accounts = new()
    {
        new(1, "Demo Customer", "customer@queuego.demo", "Demo123!", BusinessRoles.Customer),
        new(2, "Demo Business Owner", "owner@queuego.demo", "Demo123!", BusinessRoles.BusinessOwner),
        new(3, "Demo Administrator", "admin@queuego.demo", "Demo123!", BusinessRoles.Admin)
    };

    public IReadOnlyList<DemoAccount> Accounts
    {
        get { lock (_sync) return _accounts.ToList(); }
    }

    public DemoAccount? Authenticate(string email, string password)
    {
        lock (_sync)
        {
            return _accounts.FirstOrDefault(account =>
                string.Equals(account.Email, email.Trim(), StringComparison.OrdinalIgnoreCase)
                && account.Password == password);
        }
    }

    public DemoAccount RegisterCustomer(string fullName, string email, string password)
    {
        lock (_sync)
        {
            if (_accounts.Any(account => string.Equals(account.Email, email.Trim(), StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("An account with this email already exists in the demo.");

            var account = new DemoAccount(
                _accounts.Max(existing => existing.UserId) + 1,
                fullName.Trim(),
                email.Trim(),
                password,
                BusinessRoles.Customer);
            _accounts.Add(account);
            return account;
        }
    }
}

public sealed record DemoAccount(
    int UserId,
    string FullName,
    string Email,
    string Password,
    string Role);
