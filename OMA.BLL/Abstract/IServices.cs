using OMA.BLL.DTOs;

namespace OMA.BLL.Abstract;

public interface IProductService
{
    Task<IEnumerable<ProductDto>> GetAllAsync();
    Task<ProductDto?> GetByIdAsync(int id);
    Task<IEnumerable<ProductDto>> GetByCategoryAsync(int categoryId);
    Task<ProductDto> CreateAsync(ProductCreateDto dto);
    Task<bool> UpdateAsync(int id, ProductCreateDto dto);
    Task<bool> DeleteAsync(int id);
}

public interface ICategoryService
{
    Task<IEnumerable<CategoryDto>> GetAllAsync();
    Task<CategoryDto?> GetByIdAsync(int id);
    Task<CategoryDto> CreateAsync(string name, string? description);
    Task<bool> DeleteAsync(int id);
}

public interface IOrderService
{
    Task<IEnumerable<OrderDto>> GetAllAsync();
    Task<IEnumerable<OrderDto>> GetByUserAsync(int userId);
    Task<OrderDto?> GetByIdAsync(int id);
    Task<OrderDto> CreateAsync(int userId, OrderCreateDto dto);
    Task<bool> UpdateStatusAsync(int id, string status);
}

public interface IUserService
{
    Task<UserDto?> RegisterAsync(UserRegisterDto dto);
    Task<UserDto?> LoginAsync(UserLoginDto dto);
    Task<IEnumerable<UserDto>> GetAllAsync();
}
