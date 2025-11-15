using Autofac;
using Autofac.Extensions.DependencyInjection;
using Cms.EntityFrameworkCore;
using Cms.WebApi.AutofaceDI;
using Cms.WebApi.Filters;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// 注入jwt的认证服务（这里采用默认的认证）
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    // 获取配置文件中存储的密钥
    var secretByte = Encoding.UTF8.GetBytes(builder.Configuration["Authentication:SecretKey"]!);
    options.TokenValidationParameters = new TokenValidationParameters()
    {
        // 验证token的发布者
        ValidateIssuer = true,
        ValidIssuer = builder.Configuration["Authentication:Issuer"],
        // 验证token的持有者
        ValidateAudience = true,
        ValidAudience = builder.Configuration["Authentication:Audience"],
        // 验证toen是否过期
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero, // ------------------------这里将ClockSkew属性的值设置为了0时，表示token有效时间到期后，立马生效。
        // 使用私钥
        IssuerSigningKey = new SymmetricSecurityKey(secretByte)

    };

    options.Events = new JwtBearerEvents
    {
        // 授权失败
        OnAuthenticationFailed = context =>
        {
            // 错误的类型是token过期
            if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
            {
                /* context.Response.Headers.Add();*/

                context.Response.Headers.Add("Access-Control-Expose-Headers", "act");
                context.HttpContext.Response.Headers.Add("act", "expired");
                context.Response.Headers.AccessControlAllowOrigin = "*"; // 防止出现跨域的问题
            }
            return Task.CompletedTask;
        }
    };


});


builder.Services.AddDbContext<MyDbContext>(opt =>
{
    var connStr = builder.Configuration.GetConnectionString("StrConn");
    opt.UseSqlServer(connStr);
});
builder.Services.Configure<MvcOptions>(opt =>
{
    opt.Filters.Add<UnitOfWorkFilter>();
});
//builder.Services.AddScoped<IUserInfoService, UserInfoService>();
//builder.Services.AddScoped<IUserInfoRepository, UserInfoRepository>();

// 替换容器，初始化一个Autofac的示例。
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory()).ConfigureContainer<ContainerBuilder>(builder =>
{
    builder.RegisterModule(new AutofacModuleRegister());
});

//跨域
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
                      });

});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseStaticFiles();// 处理静态资源文件的中间件
app.UseCors(MyAllowSpecificOrigins);
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
