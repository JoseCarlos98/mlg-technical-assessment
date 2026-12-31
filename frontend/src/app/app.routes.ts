import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: 'login',
    loadComponent: () => import('./auth/login/login').then(m => m.Login)
  },
  {
    path: 'catalogo',
    loadComponent: () => import('./pages/catalog/catalog').then(m => m.Catalog)
  },
  {
    path: '',
    redirectTo: 'catalogo',
    pathMatch: 'full'
  },
  {
    path: '**',
    redirectTo: 'catalogo'
  }
];