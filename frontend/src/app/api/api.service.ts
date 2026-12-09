import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { PaginaAcoes, PainelIndicadores, TagAcao } from './modelos';

/** API do painel de Indicadores. Em desenvolvimento, /api passa pelo proxy (proxy.conf.json). */
@Injectable({ providedIn: 'root' })
export class Api {
  private readonly http = inject(HttpClient);
  private readonly base = '/api';

  indicadores(): Observable<PainelIndicadores> {
    return this.http.get<PainelIndicadores>(`${this.base}/indicadores`);
  }

  /** Cargos com ações pendentes, filtrados pela tag (null = todas) e paginados. */
  acoesNecessarias(tag: TagAcao | null, pagina = 1, itensPorPagina = 10): Observable<PaginaAcoes> {
    let params = new HttpParams().set('pagina', pagina).set('itensPorPagina', itensPorPagina);
    if (tag) params = params.set('tag', tag);
    return this.http.get<PaginaAcoes>(`${this.base}/indicadores/acoes-necessarias`, { params });
  }
}
