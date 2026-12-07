using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Restaurant.WebApi.Infrastructure
{
    /// <summary>
    /// OpenAPI dokumentum-transzformátor, amely regisztrálja a JWT Bearer hitelesítési sémát a generált specifikációban.
    /// </summary>
    /// <param name="authenticationSchemeProvider">A regisztrált hitelesítési sémákat lekérdező szolgáltatás.</param>
    public sealed class BearerSecuritySchemeTransformer(IAuthenticationSchemeProvider authenticationSchemeProvider) : IOpenApiDocumentTransformer
    {
        /// <summary>
        /// Kiegészíti az OpenAPI dokumentumot a Bearer biztonsági sémával és követelménnyel, amennyiben a JWT hitelesítés engedélyezve van.
        /// </summary>
        /// <param name="document">A módosítandó OpenAPI dokumentum.</param>
        /// <param name="context">A dokumentum-transzformáció kontextusa.</param>
        /// <param name="cancellationToken">A művelet megszakítását jelző token.</param>
        /// <returns>Aszinkron feladat, amely a transzformáció befejeztét jelzi.</returns>
        public async Task TransformAsync(OpenApiDocument document, OpenApiDocumentTransformerContext context,CancellationToken cancellationToken)
        {
            var schemes = await authenticationSchemeProvider.GetAllSchemesAsync();
            if (schemes.All(scheme => scheme.Name != JwtBearerDefaults.AuthenticationScheme))
                return;

            document.Components ??= new OpenApiComponents();
            document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>();
            document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "JWT Authorization header using the Bearer scheme. "
                              + "Enter your token in the text input below."
            };

            document.Security ??= [];
            document.Security.Add(new OpenApiSecurityRequirement
            {
                { new OpenApiSecuritySchemeReference("Bearer", document), new List<string>() }
            });
        }
    }
}