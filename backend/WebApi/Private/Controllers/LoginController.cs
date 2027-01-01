using Repository.User;
using CSLib.Lib;
using CSLib.Middleware;
using Microsoft.AspNetCore.Mvc;
using WebApi.Private.Contracts;

namespace WebApi.Private.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly LoginRepository _service;

        public LoginController(LoginRepository service)
        {
            _service = service;
        }

        // ユーザ一覧を取得する
        [HttpPost("FetchLoginUsers")]
        public async Task<IActionResult> FetchLoginUsers([FromBody] FetchLoginUsersReq? request)
        {
            if (request == null) return StatusCode(HttpStatus.BadRequest);

            // パスワード暗号化
            request.Password = Aes.AesEncrypt(request.Password);

            IEnumerable<IUser> users =
                await _service.SelectLoginUsers(request.UserName, request.Password);

            IList<string> userNames = new List<string>();

            // ユーザー名一覧作成
            foreach (IUser user in users)
                userNames.Add(user.UserName);

            return StatusCode(HttpStatus.OK, userNames);
        }
    }
}
