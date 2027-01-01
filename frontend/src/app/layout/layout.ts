import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { BreakpointObserver } from '@angular/cdk/layout';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatListModule } from '@angular/material/list';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { map } from 'rxjs';
import { AuthService } from '../auth/services/auth.service';

@Component({
  selector: 'app-layout',
  imports: [
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    MatSidenavModule,
    MatToolbarModule,
    MatListModule,
    MatButtonModule,
    MatIconModule
  ],
  templateUrl: './layout.html',
  styleUrl: './layout.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class Layout {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly breakpointObserver = inject(BreakpointObserver);

  readonly currentUser = this.authService.currentUser;
  readonly isLoggedIn = this.authService.isLoggedIn;
  readonly menuOpen = signal(false);
  readonly isAdmin = this.authService.isAdmin;

  readonly isMobile = toSignal(
    this.breakpointObserver.observe('(max-width: 959px)').pipe(
      map(result => result.matches)
    ),
    { initialValue: this.breakpointObserver.isMatched('(max-width: 959px)') }
  );

 readonly navigation = [
  {
    label: 'Compras',
    adminOnly: false,
    items: [
      { label: 'Catálogo', icon: 'storefront', route: '/catalogo' },
      { label: 'Carrito', icon: 'shopping_cart', route: '/carrito' },
      { label: 'Mis compras', icon: 'receipt_long', route: '/mis-compras' }
    ]
  },
  {
    label: 'Gestión',
    adminOnly: true,
    items: [
      { label: 'Tiendas', icon: 'store', route: '/tiendas' },
      { label: 'Artículos', icon: 'inventory_2', route: '/articulos' },
      { label: 'Clientes', icon: 'groups', route: '/clientes' }
    ]
  }
];

  toggleMenu() { this.menuOpen.update(value => !value); }

  closeMenu() { this.menuOpen.set(false); }

  onMenuOpenedChange(opened: boolean) {
    if (this.isMobile()) this.menuOpen.set(opened);
  }

  logout() {
    this.authService.logout();
    this.closeMenu();

     this.router.navigateByUrl('/catalogo');
  }
}