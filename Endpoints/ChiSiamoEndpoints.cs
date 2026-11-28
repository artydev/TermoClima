namespace JsonServer.Endpoints
{
    /// <summary>
    /// Publishing/backup/restore for wwwroot/chi-siamo.html (same mechanism as promo and assistenza).
    /// </summary>
    public static class ChiSiamoEndpoints
    {
        public static void MapChiSiamoEndpoints(this IEndpointRouteBuilder app) =>
            app.MapPagePublisher("/api/chi-siamo", "chi-siamo.html", "ChiSiamoBackups", "chi-siamo");
    }
}
