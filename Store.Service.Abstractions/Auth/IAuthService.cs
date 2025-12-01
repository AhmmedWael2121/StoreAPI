using Store.Shared.DTOs.AuthModels;
namespace Store.Service.Abstractions.Auth
{
    public interface IAuthService
    {
        Task<UserResponse> LoginAsync(LoginRequest model);
        Task<UserResponse> RegisterAsync(RegisterRequest model);
        // check if User exist By Email
        Task<bool> CheckEmailExistAsync(string email);
        // Get Current User Address 
        Task<UserResponse?> GetCurrentUserAsync(string email);
        // Get Current User Address 
        Task<AddressDto?> GetCurrentAddressAsync(string email);
        // Update Current User Address
        Task<AddressDto?> UpdateCurrentAddressAsync(AddressDto request,string email);

    }
}
