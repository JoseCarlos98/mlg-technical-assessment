import { computed, inject, Injectable, signal } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { catchError, map, Observable, of, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { LoginRequest, LoginResponse } from '../interfaces/auth.interface';
import { ApiResponse } from '../../shared/interfaces/general-interfaces';
import { Customer } from '../../pages/customers/interfaces/customer.interface';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/auth`;
  private readonly TOKEN_KEY = 'mlg_token';

  private readonly token = signal<string | null>(localStorage.getItem(this.TOKEN_KEY));
  private readonly user = signal<Customer | null>(null);

  readonly currentUser = this.user.asReadonly();
  readonly isLoggedIn = computed(() => !!this.token() && !!this.user());
  readonly isAdmin = computed(() => this.isLoggedIn() && this.user()?.isAdmin === true);

  getToken(): string | null {
    return this.token();
  }

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http.post<ApiResponse<LoginResponse>>(`${this.apiUrl}/login`, request).pipe(
      map((response) => {
        if (!response.success || !response.data)
          throw new Error(response.message || 'No se pudo iniciar sesión.');

        return response.data;
      }),
      tap(({ accessToken, user }) => {
        localStorage.setItem(this.TOKEN_KEY, accessToken);
        this.token.set(accessToken);
        this.user.set(user);
      }),
    );
  }

  restoreSession(): Observable<boolean> {
    if (!this.token()) return of(false);

    return this.http.get<Customer>(`${this.apiUrl}/me`).pipe(
      tap((customer) => this.user.set(customer)),
      map(() => true),
      catchError((error: HttpErrorResponse) => {
        if (error.status === 401) this.logout();
        else this.user.set(null);

        return of(false);
      }),
    );
  }

  updateCurrentUser(customer: Customer) {
    if (this.user()?.id === customer.id) this.user.set(customer);
  }

  logout() {
    localStorage.removeItem(this.TOKEN_KEY);
    this.token.set(null);
    this.user.set(null);
  }
}
