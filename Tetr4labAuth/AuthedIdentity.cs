using System.Security.Claims;

namespace Tetr4lab.Auth;

/// <summary>ID</summary>
public class AuthedIdentity {
    /// <summary>ユーザ</summary>
    public ClaimsPrincipal User { get; init; }
    /// <summary>名前</summary>
    public string? Name { get; init; }
    /// <summary>メールアドレス</summary>
    public string? EmailAddress { get; init; }
    /// <summary>プロフィール写真</summary>
    public string? ImageUrl { get; init; }
    /// <summary>コンストラクタ</summary>
    /// <param name="user">ユーザ</param>
    public AuthedIdentity (ClaimsPrincipal user) {
        User = user;
        Name = user.Identity?.Name ?? user.FindFirst ("urn:google:name")?.Value;
        EmailAddress = user.FindFirst ("urn:google:email")?.Value;
        if (EmailAddress is null && user.Identity is ClaimsIdentity claimsIdentity) {
            foreach (var claim in claimsIdentity.Claims) {
                if (claim.Type.EndsWith ("emailaddress")) {
                    EmailAddress = claim.Value;
                    break;
                }
            }
        }
        ImageUrl = user.FindFirst ("urn:google:picture")?.Value;
    }
    /// <summary>識別子</summary>
    public string? Identifier => EmailAddress ?? Name;
}
