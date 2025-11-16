namespace CleanArchitecture.Api.Options
{
    public sealed class CorsSettings
    {
        public string[] AllowedOrigins { get; set; } = Array.Empty<string>();
        public bool AllowCredentials { get; set; } = true;
        public string[] ExposedHeaders { get; set; } = Array.Empty<string>();
        public int PreflightMaxAgeHours { get; set; } = 1;
    }

}
