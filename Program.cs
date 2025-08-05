using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using PaymentGatewayPortal.Commons;
using PaymentGatewayPortal.Datas;
using PaymentGatewayPortal.Datas.Entities;
using PaymentGatewayPortal.Models;
using PaymentGatewayPortal.Repositories;
using PaymentGatewayPortal.Services;
using Serilog;
using Serilog.Events;
using System.Text;

var builder = WebApplication.CreateBuilder(args);


// Đăng ký DbContext với chuỗi kết nối
builder.Services.AddDbContext<PaymentGatewayDbContext>(options =>
	options.UseMySql(builder.Configuration.GetConnectionString("DefaultConnection"),
		new MySqlServerVersion(new Version(8, 0, 28))
	));

builder.Services.Configure<ApiSetting>(builder.Configuration.GetSection("ApiSetting"));
builder.Services.AddAuthorization();
builder.Services.AddStackExchangeRedisCache(options =>
{
	var redisConfig = builder.Configuration.GetSection("Redis");
	options.Configuration = redisConfig["Configuration"];
	options.InstanceName = redisConfig["InstanceName"];
});
builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
{
	options.Password.RequiredLength = 5;
}).AddEntityFrameworkStores<PaymentGatewayDbContext>()
.AddDefaultTokenProviders();

//Add Repositories
builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
builder.Services.AddScoped<IMerchantRepository, MerchantRepository>();
builder.Services.AddScoped<ITerminalRepository, TerminalRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IUnpaidOrderRepository, UnpaidOrderRepository>();
builder.Services.AddScoped<IOrderDetailRepository, OrderDetailRepository>();
builder.Services.AddScoped<IBankRepository, BankRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<ITransactionLogRepository, TransactionLogRepository>();
builder.Services.AddScoped<IPaymentAccountRepository, PaymentAccountRepository>();
builder.Services.AddScoped<IReceiptTemplateRepository, ReceiptTemplateRepository>();
builder.Services.AddScoped<ISmsLogRepository, SmsLogRepository>();
builder.Services.AddScoped<ISettingRepository, SettingRepository>();

//Add Services
builder.Services.AddScoped<IRedisCacheService, RedisCacheService>();
builder.Services.AddScoped<IMBApiService, MBApiService>();
builder.Services.AddScoped<IBankService, BankService>();
builder.Services.AddScoped<IMerchantService, MerchantService>();
builder.Services.AddScoped<ITerminalService, TerminalService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IUnpaidOrderService, UnpaidOrderService>();
builder.Services.AddScoped<IOrderDetailService, OrderDetailService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITransactionLogService, TransactionLogService>();
builder.Services.AddScoped<IReceiptTemplateService, ReceiptTemplateService>();
builder.Services.AddScoped<IPaymentAccountService, PaymentAccountService>();
builder.Services.AddScoped<ISmsLogService, SmsLogService>();
builder.Services.AddScoped<ISettingService, SettingService>();
builder.Services.AddScoped<IPdfService, PdfService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<UserContext>();

// Setup Serilog
var logConfig = builder.Configuration.GetSection("LogSettings");
var infoPath = logConfig["InfoLogPath"];
var warningPath = logConfig["WarningLogPath"];
var errorPath = logConfig["ErrorLogPath"];
var outputTemplate = logConfig["OutputTemplate"];
Log.Logger = new LoggerConfiguration()
	.MinimumLevel.Debug()
	.WriteTo.Console()
	.WriteTo.File(infoPath,
		restrictedToMinimumLevel: LogEventLevel.Information,
		rollingInterval: RollingInterval.Day,
		outputTemplate: outputTemplate)
	.WriteTo.File(warningPath,
		restrictedToMinimumLevel: LogEventLevel.Warning,
		rollingInterval: RollingInterval.Day,
		outputTemplate: outputTemplate)
	.WriteTo.File(errorPath,
		restrictedToMinimumLevel: LogEventLevel.Error,
		rollingInterval: RollingInterval.Day,
		outputTemplate: outputTemplate)
	.Enrich.FromLogContext()
	.CreateLogger();

builder.Host.UseSerilog();

var jwtSetting = builder.Configuration.GetSection("JwtSetting");

//Configure Jwt Authentication
builder.Services.AddAuthentication(options =>
{
	options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
	options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
	options.TokenValidationParameters = new TokenValidationParameters
	{
		ValidateIssuer = true,
		ValidateAudience = true,
		ValidateLifetime = true,
		ValidateIssuerSigningKey = true,
		RequireExpirationTime = true,

		ValidIssuer = builder.Configuration["JwtSetting:Issuer"],
		ValidAudience = builder.Configuration["JwtSetting:Audience"],
		IssuerSigningKey = new SymmetricSecurityKey(
			Encoding.UTF8.GetBytes(builder.Configuration["JwtSetting:SecretKey"]!))
	};
});

builder.Services.AddAuthorization();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen(c =>
{
	c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
	{
		Description = @"JWT Authorization Example: 'Bearer asdkjhasdkjahsdjk'",
		Name = "Authorization",
		In = ParameterLocation.Header,
		Type = SecuritySchemeType.ApiKey,
		Scheme = "Bearer"
	});
	c.AddSecurityRequirement(new OpenApiSecurityRequirement(){
		{
			new OpenApiSecurityScheme
			{
				Reference = new OpenApiReference
				{
					Type = ReferenceType.SecurityScheme,
					Id = "Bearer"
				},
				Scheme = "auth2",
				Name = "Bearer",
				In = ParameterLocation.Header, 
				Type = SecuritySchemeType.ApiKey,
				
			},
			new List<string>()
		}

	});
});
builder.Services.AddHttpClient();


var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
app.UseSwaggerUI();
//}
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.UseCors(options =>
{
	options.AllowAnyHeader();
	options.AllowAnyMethod();
	options.AllowAnyOrigin();
});

app.MapControllers();

app.Run();
