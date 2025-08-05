using Microsoft.IdentityModel.Tokens;
using PaymentGatewayPortal.Commons;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models.Requests;
using PaymentGatewayPortal.Models.Responses;
using PaymentGatewayPortal.Repositories;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PaymentGatewayPortal.Services
{
	public interface IAuthService
	{
		Task<BaseApiResponse<string>> LoginAsync(LoginRequest request);
		Task<BaseApiResponse<string>> RegisterAsync(UserRequest request);
	}
	public class AuthService(IServiceProvider serviceProvider, ILogger<AuthService> logger) : IAuthService
	{
		private readonly IServiceProvider _serviceProvider = serviceProvider;
		private readonly ILogger<AuthService> _logger = logger;

		public async Task<BaseApiResponse<string>> LoginAsync(LoginRequest request)
		{
			var result = new BaseApiResponse<string>();
			var repo = _serviceProvider.GetService<IUserRepository>();
			var user = await repo.GetUserByEmailAsync(request.Email);
			if (user == null)
			{
				result.Status = ApiStatus.Unauthorized.ToString();
				result.Message = "Invalid username"; 
				_logger.LogWarning("Login failed: email not found - {Email}", request.Email);
				return result;
			}
			var valid = await repo.CheckPasswordAsync(user, request.Password);
			if (!valid)
			{
				result.Status = ApiStatus.Unauthorized.ToString();
				result.Message = "Invalid password";
				_logger.LogWarning("Login failed: invalid password for user {Email}", request.Email);
				return result;
			}
			var token = await GenerateTokenAsync(user);
			result.IsSuccess = true;
			result.Data = token;
			_logger.LogInformation("User logged in successfully: {Email}", request.Email);
			return result;
		}


		public async Task<BaseApiResponse<string>> RegisterAsync(UserRequest request)
		{
			var result = new BaseApiResponse<string>();
			var user = new AppUser
			{
				UserName = request.UserName,
				PhoneNumber = request.PhoneNumber,
				FullName = request.FullName,
				Email = request.Email,
			};
			var userRepo = _serviceProvider.GetService<IUserRepository>();
			var roleRepo = _serviceProvider.GetService<IRoleRepository>();
			var userCreationResult = await userRepo.CreateUserAsync(user, request.Password);
			if (!userCreationResult.Succeeded)
			{
				var error = userCreationResult.Errors.First().Description;
				result.Status = ApiStatus.Error.ToString();
				result.Message = error;
				_logger.LogError("Register failed for {Email}: {Error}", request.Email, error);
				return result;
			}
			var addToRoleResult = await userRepo.AddToRoleAsync(user, "Admin");
			if (!addToRoleResult.Succeeded)
			{
				var error = addToRoleResult.Errors.First().Description;
				result.Status = ApiStatus.Error.ToString();
				result.Message = error;
				_logger.LogError("Failed to assign 'Admin' role to {Email}: {Error}", request.Email, error);
				return result;
			}
			result.IsSuccess = true;
			_logger.LogInformation("User registered successfully: {Email}", request.Email);
			return result;
		}

		private async Task<string> GenerateTokenAsync(AppUser user)
		{
			var repoUser = _serviceProvider.GetService<IUserRepository>();
			var roles = await repoUser.GetRolesAsync(user);
			var config = _serviceProvider.GetService<IConfiguration>();

			List<Claim> claims =
			[
				new(JwtRegisteredClaimNames.NameId, user.Id ?? ""),
				new(JwtRegisteredClaimNames.Name, user.FullName ?? ""),
				new(JwtRegisteredClaimNames.Sid, user.MerchantId.ToString() ?? ""),
				new(JwtRegisteredClaimNames.Email, user.Email ?? ""),
				new(JwtRegisteredClaimNames.Aud,config.GetSection("JwtSetting:Audience").Value!),
				new(JwtRegisteredClaimNames.Iss,config.GetSection("JwtSetting:Issuer").Value!)
			];

			foreach (var role in roles)
			{
				claims.Add(new Claim(ClaimTypes.Role, role));
			}

			var tokenHandler = new JwtSecurityTokenHandler();
			var key = Encoding.ASCII.GetBytes(config.GetSection("JwtSetting:SecretKey").Value!);

			var tokenDescription = new SecurityTokenDescriptor()
			{
				Subject = new ClaimsIdentity(claims),
				Expires = DateTime.UtcNow.AddDays(1),
				SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)

			};

			var token = tokenHandler.CreateToken(tokenDescription);
			return tokenHandler.WriteToken(token);
		}

	}
}
