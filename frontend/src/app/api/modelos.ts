// Tipos da API de Indicadores (src/TrilhasCarreira.Web/Api/Endpoints.cs).
// A API serializa em camelCase e os enums como texto.

export type TagAcao = 'SemTrilha' | 'CadastroIncompleto' | 'Desatualizado';

export interface ContagemPorItem {
  id: number;
  nome: string;
  quantidade: number;
}

export interface ResumoAcoes {
  totalCargos: number;
  semTrilha: number;
  cadastroIncompleto: number;
  desatualizado: number;
}

export interface PainelIndicadores {
  trilhasCadastradas: number;
  colaboradoresEmTrilhas: number;
  cargosCadastrados: number;
  colaboradoresEmCargos: number;
  cargosSemTrilha: number;
  acoes: ResumoAcoes;
  colaboradoresPorTrilha: ContagemPorItem[];
  colaboradoresPorCargo: ContagemPorItem[];
  cargosMaisVistos: ContagemPorItem[];
  cargosMaisFavoritados: ContagemPorItem[];
  diasCargosMaisVistos: number;
}

/** Cargo com ações pendentes (GET /api/indicadores/acoes-necessarias). */
export interface ItemAcao {
  cargoId: number;
  cargo: string;
  area: string | null;
  setor: string | null;
  /** DateOnly: "aaaa-mm-dd". */
  dataUltimaAtualizacao: string | null;
  tags: TagAcao[];
  camposFaltantes: string[];
}

export interface PaginaAcoes {
  itens: ItemAcao[];
  pagina: number;
  totalPaginas: number;
  totalFiltrado: number;
  resumo: ResumoAcoes;
}
