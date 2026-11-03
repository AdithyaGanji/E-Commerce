using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json;

namespace ECommerce.ProductService.Middlewares {
    public class DecryptAndValidateJWT(
        RequestDelegate _next,
        IConfiguration _configuration
    ) {
        public async Task InvokeAsync(HttpContext context) {
            // Skip JWT decryption and validation for authentication endpoints
            if (context.Request.Path.StartsWithSegments("/api/auth")) {
                await _next(context);
                return;
            }

            var header = context.Request.Headers.Authorization.ToString();
            if (header.StartsWith("Bearer ")) {
                try {
                    // Decrypt JWT
                    var encryptionKeyString = _configuration["Jwt:EncryptionKey"];
                    var keyBytes = Convert.FromBase64String(encryptionKeyString!);
                    var encryptionKey = new SymmetricSecurityKey(keyBytes);

                    var handler = new JsonWebTokenHandler();
                    var encryptedToken = handler.ReadJsonWebToken(header[7..]);

                    var jwt = handler.DecryptToken(
                        encryptedToken,
                        new TokenValidationParameters {
                            TokenDecryptionKey = encryptionKey
                        });

                    // Validate JWT Expiration
                    var innerToken = handler.ReadJsonWebToken(jwt);
                    if (DateTime.UtcNow >= innerToken.ValidTo) {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        context.Response.ContentType = "application/json";

                        await context.Response.WriteAsync(
                            JsonSerializer.Serialize(new {
                                code = "JWT_EXPIRED"
                            })
                        );

                        return;
                    }

                    // Replace the Authorization header with the decrypted JWT
                    context.Request.Headers.Authorization = $"Bearer {jwt}";
                } catch {
                    context.Response.StatusCode = 401;
                    return;
                }
            }

            await _next(context);
        }
    }
}
