using CourseManagementSystem.BusinessAccessLayer.Helpers;
using System.IdentityModel.Tokens.Jwt;

namespace CourseManagementSystem.Api.Middleware
{
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;

        public JwtMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context, JwtHelper jwtHelper)
        {
            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

            if (token != null)
            {
                AttachUserToContext(context, jwtHelper, token);
            }

            await _next(context);
        }

        private void AttachUserToContext(HttpContext context, JwtHelper jwtHelper, string token)
        {
            try
            {
                var principal = jwtHelper.ValidateToken(token);
                if (principal != null)
                {
                    context.User = principal;
                }
            }
            catch
            {
                // Token validation failed - do nothing
            }
        }
    }
}