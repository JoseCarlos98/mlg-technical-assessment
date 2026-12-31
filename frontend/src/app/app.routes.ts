import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: 'login',
    loadComponent: () => import('./auth/login/login').then((m) => m.Login),
  },
  {
    path: '',
    loadComponent: () => import('./layout/layout').then((m) => m.Layout),
    children: [
      {
        path: 'catalogo',
        loadComponent: () => import('./pages/catalog/catalog').then((m) => m.Catalog),
      },
      {
        path: 'tiendas',
        loadComponent: () => import('./pages/stores/stores').then((m) => m.Stores),
      },
      {
        path: 'articulos',
        loadComponent: () => import('./pages/products/products').then((m) => m.Products),
      },
      {
        path: 'clientes',
        loadComponent: () => import('./pages/customers/customers').then((m) => m.Customers),
      },
      {
        path: '',
        redirectTo: 'catalogo',
        pathMatch: 'full',
      },
      {
        path: '**',
        redirectTo: 'catalogo',
      },
    ],
  },
];
