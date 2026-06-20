using UserApi.Models;

namespace UserApi.Services;

public class UserService : IUserService
{
    private readonly List<User> _users = [];
    private int _nextId = 1;

    public UserService()
    {
        _users.Add(new User
        {
            Id = _nextId++,
            Name = "Jane Doe",
            Email = "jane.doe@example.com",
            Age = 28,
            CreatedAt = DateTime.UtcNow
        });
    }

    public IReadOnlyList<User> GetAll() => _users.AsReadOnly();

    public User? GetById(int id) => _users.FirstOrDefault(u => u.Id == id);

    public User Create(CreateUserRequest request)
    {
        var user = new User
        {
            Id = _nextId++,
            Name = request.Name.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            Age = request.Age,
            CreatedAt = DateTime.UtcNow
        };

        _users.Add(user);
        return user;
    }

    public User? Update(int id, UpdateUserRequest request)
    {
        var user = GetById(id);
        if (user is null)
        {
            return null;
        }

        user.Name = request.Name.Trim();
        user.Email = request.Email.Trim().ToLowerInvariant();
        user.Age = request.Age;
        return user;
    }

    public bool Delete(int id)
    {
        var user = GetById(id);
        if (user is null)
        {
            return false;
        }

        _users.Remove(user);
        return true;
    }

    public bool EmailExists(string email, int? excludeUserId = null)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        return _users.Any(u =>
            u.Email.Equals(normalizedEmail, StringComparison.OrdinalIgnoreCase) &&
            u.Id != excludeUserId);
    }
}
