using Cms.Entity;
using Cms.IService;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Cms.WebApi.Models;
namespace Cms.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly IUserInfoService userInfoService;
        private readonly IConfiguration configuration;
        public LoginController(IUserInfoService userInfoService,IConfiguration configuration) 
        {
          this.userInfoService = userInfoService;
            this.configuration  = configuration;
        }
        [HttpPost]
        
        public async Task<IActionResult> UserLogin([FromBody] UserInfo userInfo )
        {
            if (string.IsNullOrEmpty(userInfo.UserPhone) || string.IsNullOrEmpty(userInfo.UserPassword))
            {
                return BadRequest("手机号码或密码不能为空");
            }
           var user = await userInfoService.LoadEntities(u=>u.UserPhone ==userInfo.UserPhone&&u.UserPassword==userInfo.UserPassword).FirstOrDefaultAsync();
            if (user == null)
            {
                return BadRequest("手机号码或密码错误");
            }
            // 2、创建JWT
            // 创建header,内部定义了JWT编码的算法
            var securityAlgorithm = SecurityAlgorithms.HmacSha256;
            // 创建payload,需要根据项目的需求来进行创建，例如可能会使用到用户的编号，用户名，邮箱等
            // 创建payload的内容，需要使用到Claim(每创建一个Claim对象，表示用户的一个信息)
            var claims = new[]
            {
                  // 第一项是，用户的ID，但是在JWT中，关于ID在JWT中有一个专用的名词叫做sub
                  new Claim(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub,user.Id.ToString())
              };
            // 创建签名，签名会使用到私钥，可以把私钥保存在配置文件中
            // 读取配置文件中的私钥，然后转成字节
            var secretByte = Encoding.UTF8.GetBytes(configuration["Authentication:SecretKey"]!);
            // 使用加密算法，对私钥进行加密
            var signingKey = new SymmetricSecurityKey(secretByte);
            // 构建数字签名
            var signingCredentials = new SigningCredentials(signingKey, securityAlgorithm);
            // 构建token 内容
            var token = new JwtSecurityToken(
                // 谁发布的token数据，一般是服务端的地址
                issuer: configuration["Authentication:Issuer"],
                 // 把token数据发布给谁，一般就是前端项目，这里也可以填写服务端的地址，或者不填写也可以
                 audience: configuration["Authentication:Audience"],
                claims,
                // 发布时间
                notBefore: DateTime.Now,
                // 有效期
                expires: DateTime.Now.AddDays(20),
                // 数字签名
                signingCredentials

                );
            // 将token生成字符串的形式进行输出
            var tokenStr = new JwtSecurityTokenHandler().WriteToken(token);
            //3、返回 200状态码和JWT内容
            return Ok(new ApiResult<string>() { Success=true,Message="登录成功", Data= tokenStr });

        }
    }
}
