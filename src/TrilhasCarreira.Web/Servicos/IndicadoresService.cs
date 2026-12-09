using Microsoft.Extensions.Options;
using TrilhasCarreira.Dominio.Regras;
using TrilhasCarreira.Dominio.Repositorios;

namespace TrilhasCarreira.Web.Servicos;

public record PainelIndicadores(
    int TrilhasCadastradas,
    int ColaboradoresEmTrilhas,
    int CargosCadastrados,
    int ColaboradoresEmCargos,
    int CargosSemTrilha,
    ResumoAcoes Acoes,
    IReadOnlyList<ContagemPorItem> ColaboradoresPorTrilha,
    IReadOnlyList<ContagemPorItem> ColaboradoresPorCargo,
    IReadOnlyList<ContagemPorItem> CargosMaisVistos,
    IReadOnlyList<ContagemPorItem> CargosMaisFavoritados,
    int DiasCargosMaisVistos);

/// <summary>Cargos publicados com pelo menos uma tag de ação necessária, e a contagem por tag.</summary>
public record ResumoAcoes(int TotalCargos, int SemTrilha, int CadastroIncompleto, int Desatualizado);

/// <summary>Cargo com ações pendentes, na tela "Ações necessárias".</summary>
public record ItemAcao(
    int CargoId,
    string Cargo,
    string? Area,
    string? Setor,
    DateOnly? DataUltimaAtualizacao,
    IReadOnlyList<TagAcao> Tags,
    IReadOnlyList<string> CamposFaltantes);

/// <summary>Uma página da lista de ações necessárias, com o resumo geral (para os filtros).</summary>
public record PaginaAcoes(IReadOnlyList<ItemAcao> Itens, int Pagina, int TotalPaginas, int TotalFiltrado, ResumoAcoes Resumo);

public class IndicadoresService
{
    private readonly ITrilhaRepository _trilhas;
    private readonly ICargoRepository _cargos;
    private readonly IIndicadoresQuery _consultas;
    private readonly TimeProvider _relogio;
    private readonly IndicadoresOptions _opcoes;
    private readonly RegrasAcoesOptions _regrasAcoes;

    public IndicadoresService(ITrilhaRepository trilhas, ICargoRepository cargos, IIndicadoresQuery consultas,
        TimeProvider relogio, IOptions<IndicadoresOptions> opcoes, IOptions<RegrasAcoesOptions> regrasAcoes)
    {
        _trilhas = trilhas;
        _cargos = cargos;
        _consultas = consultas;
        _relogio = relogio;
        _opcoes = opcoes.Value;
        _regrasAcoes = regrasAcoes.Value;
    }

    public async Task<PainelIndicadores> MontarAsync(CancellationToken ct = default)
    {
        var desde = _relogio.GetUtcNow().UtcDateTime.AddDays(-_opcoes.DiasCargosMaisVistos);
        var trilhas = await _trilhas.ListarAtivasAsync(ct);
        var publicados = (await _cargos.ListarAtivosAsync(ct)).Where(c => c.Publicado).ToList();

        // Cargos publicados que não estão em nenhuma trilha ativa (pendência de construção de trilha).
        var semTrilha = publicados.Where(c => !RegrasAcoes.EstaEmTrilha(c, trilhas)).ToList();

        var acoes = Resumir(Avaliar(publicados, trilhas));

        return new PainelIndicadores(
            TrilhasCadastradas: trilhas.Count,
            ColaboradoresEmTrilhas: await _consultas.ColaboradoresEmTrilhasAsync(ct),
            CargosCadastrados: publicados.Count,
            ColaboradoresEmCargos: await _consultas.ColaboradoresComCargoAsync(ct),
            CargosSemTrilha: semTrilha.Count,
            Acoes: acoes,
            ColaboradoresPorTrilha: await _consultas.ColaboradoresPorTrilhaAsync(ct),
            ColaboradoresPorCargo: await _consultas.ColaboradoresPorCargoAsync(10, ct),
            CargosMaisVistos: await _consultas.CargosMaisVistosAsync(desde, 10, ct),
            CargosMaisFavoritados: await _consultas.CargosMaisFavoritadosAsync(10, ct),
            DiasCargosMaisVistos: _opcoes.DiasCargosMaisVistos);
    }

    /// <summary>
    /// Cargos publicados com pelo menos uma tag, filtrados pela tag (ou todos) e paginados.
    /// Os cargos com mais pendências e os atualizados há mais tempo aparecem primeiro.
    /// </summary>
    public async Task<PaginaAcoes> ListarAcoesAsync(TagAcao? filtro, int pagina, int itensPorPagina, CancellationToken ct = default)
    {
        var trilhas = await _trilhas.ListarAtivasAsync(ct);
        var publicados = (await _cargos.ListarAtivosAsync(ct)).Where(c => c.Publicado).ToList();
        var avaliacoes = Avaliar(publicados, trilhas);

        var pendentes = avaliacoes
            .Where(a => a.Tags.Count > 0)
            .Where(a => filtro is null || a.Tags.Contains(filtro.Value))
            .OrderByDescending(a => a.Tags.Count)
            .ThenBy(a => a.Cargo.DataUltimaAtualizacao ?? DateOnly.MinValue)
            .ThenBy(a => a.Cargo.Titulo)
            .ToList();

        var totalPaginas = Math.Max(1, (int)Math.Ceiling(pendentes.Count / (double)itensPorPagina));
        pagina = Math.Clamp(pagina, 1, totalPaginas);

        var itens = pendentes
            .Skip((pagina - 1) * itensPorPagina)
            .Take(itensPorPagina)
            .Select(a => new ItemAcao(a.Cargo.Id, a.Cargo.Titulo, a.Cargo.Area, a.Cargo.Setor,
                a.Cargo.DataUltimaAtualizacao, a.Tags, a.CamposFaltantes))
            .ToList();

        return new PaginaAcoes(itens, pagina, totalPaginas, pendentes.Count, Resumir(avaliacoes));
    }

    private List<AvaliacaoCargo> Avaliar(IEnumerable<Dominio.Entidades.Cargo> cargos, IReadOnlyCollection<Dominio.Entidades.Trilha> trilhas)
    {
        var hoje = _relogio.Hoje();
        return cargos.Select(c => RegrasAcoes.Avaliar(c, trilhas, hoje, _regrasAcoes.MesesParaDesatualizado)).ToList();
    }

    private static ResumoAcoes Resumir(IReadOnlyCollection<AvaliacaoCargo> avaliacoes) => new(
        avaliacoes.Count(a => a.Tags.Count > 0),
        avaliacoes.Count(a => a.Tags.Contains(TagAcao.SemTrilha)),
        avaliacoes.Count(a => a.Tags.Contains(TagAcao.CadastroIncompleto)),
        avaliacoes.Count(a => a.Tags.Contains(TagAcao.Desatualizado)));
}
