using TrilhasCarreira.Dominio.Regras;
using TrilhasCarreira.Web.Autenticacao;
using TrilhasCarreira.Web.Servicos;

namespace TrilhasCarreira.Web.Api;

/// <summary>
/// API do painel de Indicadores (perfil RH). Consumida pelo front-end Angular.
/// Todas as rotas exigem o perfil RH Admin.
/// </summary>
public static class Endpoints
{
    public static IEndpointRouteBuilder MapApiIndicadores(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api").RequireAuthorization(Perfis.RhAdmin);

        api.MapGet("/indicadores", async (IndicadoresService s, CancellationToken ct) => Results.Ok(await s.MontarAsync(ct)));

        // Tela "Ações necessárias", aberta pelo card do painel: ?tag=SemTrilha|CadastroIncompleto|Desatualizado&pagina=1
        api.MapGet("/indicadores/acoes-necessarias", async (TagAcao? tag, int? pagina, int? itensPorPagina,
                IndicadoresService s, CancellationToken ct) =>
            Results.Ok(await s.ListarAcoesAsync(tag, Math.Max(1, pagina ?? 1), Math.Clamp(itensPorPagina ?? 10, 1, 100), ct)));

        return app;
    }
}
