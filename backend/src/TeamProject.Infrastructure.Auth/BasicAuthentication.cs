using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;

namespace TeamProject.Infrastructure.Auth
{
    internal static class BasicAuthentication
    {
        public const string AuthenticationScheme‌​ = "Basic";

        public const string CLAIM_TYPE_USERNAME = "Username";
        public const string CLAIM_TYPE_PASSWORD = "Password";

        /// <summary>
        /// Реализация BasicAuth
        /// </summary>
        /// <see cref="https://dotnettutorials.net/lesson/basic-authentication-in-asp-net-core-web-api/"/>
        public class Handler(
            IOptionsMonitor<AuthenticationSchemeOptions> options,
            ILoggerFactory logger,
            UrlEncoder encoder) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
        {
            protected override Task<AuthenticateResult> HandleAuthenticateAsync()
            {
                AuthenticateResult authenticateResult = AuthenticateResult.NoResult();

                if (Request.Headers.TryGetValue("Authorization", out var value))
                {
                    try
                    {
                        if (AuthenticationHeaderValue.TryParse(value, out var authHeader))
                        {
                            if (authHeader.Scheme == AuthenticationScheme‌​)
                            {
                                if (TryBuildAuthenticationTicket(authHeader.Parameter, out var ticket))
                                {
                                    authenticateResult = AuthenticateResult.Success(ticket);
                                }
                            }
                        }
                    }
                    catch
                    {
                        // Игнорируем, просто считаем, что аутентификации нет (401)
                        // Иначе логи забиваются мусорными сообщениями
                        // authenticateResult = AuthenticateResult.Fail("Error Processing Authorization Header");
                    }
                }
                return Task.FromResult(authenticateResult);
            }

            // Method to handle the authentication challenge
            protected override async Task HandleChallengeAsync(AuthenticationProperties properties)
            {
                // Set the WWW-Authenticate header in the response. This instructs the client
                // (usually a web browser) to prompt the user with a login dialog for username and password.
                // "Basic realm=\"BasicAuthenticationDemo\"" describes the authentication method (Basic)
                // and the realm. The realm can be used to describe the protected area or to prompt
                // the user with a more specific identifier about what they are accessing.
                // "charset=\"UTF-8\"" ensures that the characters entered by the user are encoded correctly.
                Response.Headers["WWW-Authenticate"] = "Basic realm=\"BasicAuthenticationDemo\", charset=\"UTF-8\"";

                // Set the HTTP status code to 401 Unauthorized to indicate that the request has failed
                // authentication and needs proper credentials to proceed.
                Response.StatusCode = 401;

                // Send a custom message in the response body. This message can be seen by the client if they
                // access the raw HTTP response. It's a clear indicator as to why the request was rejected.
                await Response.WriteAsync("You need to authenticate to access this resource.");
            }

            protected override Task HandleForbiddenAsync(AuthenticationProperties properties)
            {
                return base.HandleForbiddenAsync(properties);
            }

            private bool TryBuildAuthenticationTicket(string? headerValue, [NotNullWhen(true)] out AuthenticationTicket? ticket)
            {
                ticket = null;

                if (!string.IsNullOrWhiteSpace(headerValue))
                {
                    var credentialBytes = Convert.FromBase64String(headerValue);

                    var credentials = Encoding.UTF8.GetString(credentialBytes).Split(':', 2);

                    if (credentials.Length == 2)
                    {
                        ticket = BuildAuthenticationTicket(credentials[0], credentials[1]);
                        return true;
                    }
                }

                return false;
            }

            private AuthenticationTicket BuildAuthenticationTicket(string username, string password)
            {
                var claims = new[]
                {
                    new Claim(CLAIM_TYPE_USERNAME, username),
                    new Claim(CLAIM_TYPE_PASSWORD, password),
                };

                var claimsIdentity = new ClaimsIdentity(claims, Scheme.Name);

                var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                return new AuthenticationTicket(claimsPrincipal, Scheme.Name);
            }
        }
    }
}
