using System.Text;
using library_managemnet_system.src.Application.Users;
using library_managemnet_system.src.Application.Users.DTO;
using library_managemnet_system.src.Application.Books;
using library_managemnet_system.src.Application.Books.DTOs;
using library_managemnet_system.src.Application.Loan;
using library_managemnet_system.src.Application.Loan.DTO;
using library_managemnet_system.src.Application.utils;
using library_managemnet_system.src.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using DotNetEnv;

Env.Load();

var builder = WebApplication.CreateBuilder(args);

// register dbContext
builder.Services.AddDbContext<LibraryDbContext>(
	options =>
	options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection").Replace("${DB_PASSWORD}", Environment.GetEnvironmentVariable("DB_PASSWORD")))
);

builder.Services.AddCors(options => {
	options.AddPolicy("AllowFrontend", 
	policy => policy.WithOrigins("http://localhost:3000").AllowAnyHeader().AllowAnyMethod());
});

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<ILoanService, LoanService>();
builder.Services.AddScoped<JwtService>();

builder.Services.AddControllers();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
	.AddJwtBearer(options =>
	{
		options.TokenValidationParameters = new TokenValidationParameters
		{
			ValidateIssuer = true,
			ValidateAudience = true,
			ValidateLifetime = true,
			ValidateIssuerSigningKey = true,
			ValidIssuer = builder.Configuration["Jwt:Issuer"],
			ValidAudience = builder.Configuration["Jwt:Audience"],
			IssuerSigningKey = new SymmetricSecurityKey(
				Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]))
		};
	});

builder.Services.AddAuthentication();

var app = builder.Build();

app.UseCors("AllowFrontend");

app.UseAuthentication(); 
app.UseAuthorization();


app.MapControllers();

app.MapGet("/", () => "Library Management System API");

app.Run();
