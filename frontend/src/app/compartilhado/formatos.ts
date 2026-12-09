import { HttpErrorResponse } from '@angular/common/http';
import { TagAcao } from '../api/modelos';

export const fmt = {
  tag(tag: TagAcao): string {
    return { SemTrilha: 'Cargo sem trilha vinculada', CadastroIncompleto: 'Cadastro incompleto', Desatualizado: 'Desatualizado' }[tag];
  },

  classeTag(tag: TagAcao): string {
    return { SemTrilha: 'tag tag-info', CadastroIncompleto: 'tag tag-alerta', Desatualizado: 'tag tag-perigo' }[tag];
  },

  /** DateOnly "aaaa-mm-dd" → "dd/mm/aaaa". */
  data(valor: string | null | undefined): string {
    if (!valor) return 'Sem data registrada';
    const [a, m, d] = valor.substring(0, 10).split('-');
    return `${d}/${m}/${a}`;
  },

  /** Largura da barra em %, proporcional ao maior valor. */
  largura(valor: number, maximo: number): string {
    return maximo <= 0 ? '0%' : `${Math.max(2, Math.round((valor * 100) / maximo))}%`;
  },
};

/** Converte a resposta de erro da API em mensagens para a tela. */
export function errosDaApi(erro: unknown): string[] {
  if (erro instanceof HttpErrorResponse) {
    if (erro.status === 0) return ['Não foi possível falar com a API. Confira se ela está rodando em http://localhost:5080.'];
    if (erro.status === 401 || erro.status === 403) return ['Você não tem o perfil RH Admin para ver os indicadores.'];
    return [`A API respondeu com erro ${erro.status}.`];
  }
  return ['Erro inesperado. Tente de novo.'];
}
