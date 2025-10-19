namespace ApiProduct.Resources;

public class ApiProductOptions
{
    public const string SectionName = "ApiProduct";
    
    public RabbitMqOptions RabbitMq { get; set; } = new RabbitMqOptions();
    public ConnectionStringOptions ConnectionStrings { get; set; } = new ConnectionStringOptions();
    public AuthOptions Auth { get; set; } = new AuthOptions();
    public string JaegerHost { get; set; } = String.Empty;
    
    public class RabbitMqOptions
    {
        public const string SectionName = $"{ApiProductOptions.SectionName}:RabbitMq";
        public const string HostKey = nameof(Host);
        public const string VirtualHostKey = nameof(VirtualHost);
        public const string UsernameKey = nameof(Username);
        public const string PasswordKey = nameof(Password);
        public const string PortKey = nameof(Port);

        public string Host { get; set; } = String.Empty;
        public string VirtualHost { get; set; } = String.Empty;
        public string Username { get; set; } = String.Empty;
        public string Password { get; set; } = String.Empty;
        public string Port { get; set; } = String.Empty;
    }

    public class ConnectionStringOptions
    {
        public const string SectionName = $"{ApiProductOptions.SectionName}:ConnectionStrings";
        public const string ApiProductKey = nameof(ApiProduct); 
            
        public string ApiProduct { get; set; } = String.Empty;
    }
    
    
    public class AuthOptions
    {
        public const string SectionName = $"{ApiProductOptions.SectionName}:Auth";

        public string Audience { get; set; } = String.Empty;
        public string Authority { get; set; } = String.Empty;
        public string AuthorizationUrl { get; set; } = String.Empty;
        public string TokenUrl { get; set; } = String.Empty;
        public string ClientId { get; set; } = String.Empty;
        public string ClientSecret { get; set; } = String.Empty;
    }
}

public static class ApiProductOptionsExtensions
{
    public static ApiProductOptions GetApiProductOptions(this IConfiguration configuration)
    {
        return configuration
            .GetSection(ApiProductOptions.SectionName)
            .Get<ApiProductOptions>();
    }
    
    public static ApiProductOptions.RabbitMqOptions GetRabbitMqOptions(this IConfiguration configuration)
    {
        return configuration
            .GetSection(ApiProductOptions.RabbitMqOptions.SectionName)
            .Get<ApiProductOptions.RabbitMqOptions>();
    }
    
    public static ApiProductOptions.ConnectionStringOptions GetConnectionStringOptions(this IConfiguration configuration)
    {
        return configuration
            .GetSection(ApiProductOptions.ConnectionStringOptions.SectionName)
            .Get<ApiProductOptions.ConnectionStringOptions>();
    }
    
    public static ApiProductOptions.AuthOptions GetAuthOptions(this IConfiguration configuration)
    {
        return configuration
            .GetSection(ApiProductOptions.AuthOptions.SectionName)
            .Get<ApiProductOptions.AuthOptions>();
    }

    public static string GetJaegerHostValue(this IConfiguration configuration)
    {
        return configuration
            .GetSection(ApiProductOptions.SectionName)
            .GetSection(nameof(ApiProductOptions.JaegerHost)).Value;
    }
}