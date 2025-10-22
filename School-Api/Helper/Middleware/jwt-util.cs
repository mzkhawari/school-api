namespace SchoolApi.Helper.AttributeFilter;

using SchoolApi.dbModels.domain.Website;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

public interface IJwtUtils
{
    public string GenerateToken(User user);
    public int? ValidateToken(string token, string type);
}

public class JwtUtils : IJwtUtils
{
    //private readonly AppSettings _appSettings;
    private readonly IConfiguration ConfigAppSetting;
    private string _secretKey="";
    public JwtUtils(IConfiguration config)
    {
        //_appSettings = appSettings.Value;

        ConfigAppSetting = config;
        _secretKey = ConfigAppSetting.GetValue<string>("Jwt:Key")??"";
        //_configIssuer = ConfigAppSetting.GetValue<string>("Jwt:Issuer")??"";
    }

    public string GenerateToken(User user)
    {
        // generate token that is valid for 7 days
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_secretKey);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[] { new Claim("id", user.Id.ToString()) }),
            Expires = DateTime.UtcNow.AddDays(7),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    public int? ValidateToken(string token, string type)
    {
        if (token == null) 
            return null;

        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_secretKey);
        try
        {
            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false,
                // set clockskew to zero so tokens expire exactly at token expiration time (instead of 5 minutes later)
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            var jwtToken = (JwtSecurityToken)validatedToken;
            var resultValue = int.Parse(jwtToken.Claims.First(x => x.Type == type).Value);

            // return user id from JWT token if validation successful
            return resultValue;
        }
        catch(Exception ex)
        {
            // return null if validation fails
            return null;
        }
    }
}