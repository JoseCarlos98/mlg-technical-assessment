import { Routes } from '@angular/router';
import { authGuard } from './guards/auth.guard';
import { adminGuard } from './guards/admin.guard';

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
        canActivate: [authGuard, adminGuard],
      },
      {
        path: 'articulos',
        loadComponent: () => import('./pages/products/products').then((m) => m.Products),
        canActivate: [authGuard, adminGuard],
      },
      {
        path: 'clientes',
        loadComponent: () => import('./pages/customers/customers').then((m) => m.Customers),
        canActivate: [authGuard, adminGuard],
      },
      {
        path: 'carrito',
        loadComponent: () => import('./pages/cart/cart').then((m) => m.Cart),
      },
      {
        path: 'mis-compras',
        canActivate: [authGuard],
        loadComponent: () => import('./pages/purchases/purchases').then((m) => m.Purchases),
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
