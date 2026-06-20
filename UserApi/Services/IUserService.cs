using UserApi.Models;

namespace UserApi.Services;

public interface IUserService
{
    IReadOnlyList<User> GetAll();
    User? GetById(int id);
    User Create(CreateUserRequest request);
    User? Update(int id, UpdateUserRequest request);
    bool Delete(int id);
    bool EmailExists(string email, int? excludeUserId = null);
}
