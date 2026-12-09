import { Routes } from '@angular/router';

/**
 * Rotas do módulo de Indicadores. No repositório principal, importe `rotasIndicadores`
 * (ou o componente IndicadoresPagina) dentro das rotas de lá, que têm o menu e as demais telas.
 */
export const rotasIndicadores: Routes = [
  {
    path: 'indicadores',
    title: 'Indicadores · Trilhas de carreira',
    loadComponent: () => import('./paginas/indicadores').then((m) => m.IndicadoresPagina),
  },
  {
    // Aberta pelo card "Ações necessárias" do painel.
    path: 'indicadores/acoes-necessarias',
    title: 'Ações necessárias · Trilhas de carreira',
    loadComponent: () => import('./paginas/acoes-necessarias').then((m) => m.AcoesNecessariasPagina),
  },
];

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'indicadores' },
  ...rotasIndicadores,
];
