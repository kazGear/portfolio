using Repository.User;
using CSLib.Lib;
using WebApi.Private.Contracts;
using WebApi.Private.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Private.Controllers
{
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly AuthService _service;

        /// <summary>
        /// コンストラクタ
        /// </summary>
        public AuthController(IConfiguration configuration, AuthService service)
        {
            _configuration = configuration;
            _service = service;
        }

        /// <summary>
        /// ログイン実行
        /// </summary>
        [HttpPost("api/auth/login")]
        public async Task<IActionResult> Login([FromBody] LoginReq req)
        {
            string loginId  = req.loginId.Trim();
            string password = req.password.Trim();

            // ユーザの認証
            UserRow? user = await _service.AuthenticateUser(loginId, password);

            // 認証失敗
            if (user == null) return StatusCode(HttpStatus.Unauthorized);

            // トークン発行
            string token = Jwt.GenerateJwtToken(user.LoginId, _configuration);
            user.Token = token;

            return StatusCode(HttpStatus.OK, user);
        }

        /// <summary>
        /// トークンが有効か確認する
        /// </summary>
        [HttpPost("api/auth/checkToken")]
        public IActionResult IsValidToken()
        {
            string? token = Request.Headers["Authorization"].ToString();

            if (string.IsNullOrEmpty(token))
            {
                return StatusCode(HttpStatus.Unauthorized);
            }
            bool isValid = Jwt.IsValidToken(token);

            if (isValid)
            {
                return StatusCode(HttpStatus.OK);
            }
            else
            {
                return StatusCode(HttpStatus.Unauthorized);
            }
        }
    }
}
