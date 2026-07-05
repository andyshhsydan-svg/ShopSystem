using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.IdentityModel.Tokens;
using ShopSystem.Actions;
using ShopSystem.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<DataContext>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<Methods>();
//builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme
//    ).AddJwtBearer(option =>
//    {
//        option.TokenValidationParameters = new TokenValidationParameters
//        {
//            ValidateIssuerSigningKey = true,
//            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("")),

//            ValidateIssuer=false,ValidateAudience=false
//        };
//    }
//    );
var app = builder.Build();
//app.UseAuthentication();
//app.UseAuthorization();
app.UseSwagger();
app.UseSwaggerUI();
app.UseRouting();
app.UseDefaultFiles();
app.UseStaticFiles();

//app.MapGet("/", () => "Hello World!");
app.MapControllers();

app.Run();
