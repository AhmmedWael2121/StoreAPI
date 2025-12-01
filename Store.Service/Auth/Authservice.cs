using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Store.Domain.Entities.Identities;
using Store.Domain.Exceptions.BadRequest;
using Store.Domain.Exceptions.NotFound;
using Store.Domain.Exceptions.UnAuthorized;
using Store.Service.Abstractions.Auth;
using Store.Service.Token;
using Store.Shared.DTOs.AuthModels;
namespace Store.Service.Auth
{
    public class Authservice(UserManager<AppUser> _userManager,IMapper _mapper) : IAuthService
    {
        public async Task<bool> CheckEmailExistAsync(string email)
        {
            return await _userManager.FindByEmailAsync(email) != null;
        }
        public async Task<UserResponse?> GetCurrentUserAsync(string email)
        {
            var GetUser = await _userManager.FindByEmailAsync(email)?? throw new UserNotFoundException(email);

            return new UserResponse()
            {
                Displayname = GetUser.DisplayName,
                Email = GetUser.Email,
                Token = await AddCustomTokenGenerated.GenerateTokenAsync(GetUser)
            };
        }

        public async Task<AddressDto?> GetCurrentAddressAsync(string email)
        {
            var user = await _userManager.Users.Include(u => u.Address).
                FirstOrDefaultAsync(o=>o.Email.Equals(email,StringComparison.OrdinalIgnoreCase)) 
                ?? throw new UserNotFoundException(email);
            return _mapper.Map<AddressDto?>(user);
        }

        public async Task<AddressDto?> UpdateCurrentAddressAsync(AddressDto request, string email)
        {
            var User = await _userManager.Users.Include(u => u.Address)
                .FirstOrDefaultAsync(o => o.Email.Equals(email, StringComparison.OrdinalIgnoreCase)) ?? throw new UserNotFoundException(email);

            if(User.Address is null)
            {
                // Create new Address
                User.Address = _mapper.Map<Address>(User.Address);
            }
            else
            {
                User.Address.FirstName = request.FirstName;
                User.Address.LastName = request.LastName;
                User.Address.City= request.City;
                User.Address.Country= request.Country;
                User.Address.ZipCode= request.ZipCode;
            }
           var res =   await _userManager.UpdateAsync(User);
            if(!res.Errors.Any()) 
                return _mapper.Map<AddressDto>(User.Address);
            return null;

        }

        public async Task<UserResponse> LoginAsync(LoginRequest model)
        {
            var findUserByEmail = await _userManager.FindByEmailAsync(model.Email) ?? throw new UserNotFoundException(model.Email);
            var isPasswordValid = await _userManager.CheckPasswordAsync(findUserByEmail, model.Password);
            if (!isPasswordValid)
                throw new UnAuthorizedException();

            return new UserResponse()
            {
                Email = findUserByEmail.Email,
                Displayname = findUserByEmail.DisplayName,
                Token = await AddCustomTokenGenerated.GenerateTokenAsync(findUserByEmail) //TODO: Generate JWT Token
            };
        }

        public async Task<UserResponse> RegisterAsync(RegisterRequest model)
        {
            var newUser = new AppUser()
            {
                UserName = model.Username,
                DisplayName = model.Displayname,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber
            };
            var result = await _userManager.CreateAsync(newUser, model.Password);
            if (!result.Succeeded)
            {
                throw new RegistrationBadRequestException(result.Errors.Select(e => e.Description).ToList());
            }
            return new UserResponse()
            {
                Email = newUser.Email,
                Displayname = newUser.DisplayName,
                Token = await AddCustomTokenGenerated.GenerateTokenAsync(newUser) //TODO: Generate JWT Token  
            };
        }
    }
}
