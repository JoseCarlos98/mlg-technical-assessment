import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { ApiResponse, PaginatedResponse, PaginationQuery } from '../../../shared/interfaces/general-interfaces';
import { Customer, CustomerCreateRequest, CustomerRequest } from '../interfaces/customer.interface';
import { AuthService } from '../../../auth/services/auth.service';

@Injectable({ providedIn: 'root' })
export class CustomersService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/customers`;
private readonly authService = inject(AuthService);

  getPaginated(query: PaginationQuery): Observable<PaginatedResponse<Customer>> {
    let params = new HttpParams()
      .set('page', query.page)
      .set('limit', query.limit);

    const search = query.search?.trim();

    if (search) params = params.set('search', search);

    return this.http.get<PaginatedResponse<Customer>>(this.apiUrl, { params });
  }

  create(request: CustomerCreateRequest): Observable<ApiResponse<Customer>> {
    return this.http.post<ApiResponse<Customer>>(this.apiUrl, request);
  }

update(id: number, request: CustomerRequest): Observable<ApiResponse<Customer>> {
  return this.http.put<ApiResponse<Customer>>(`${this.apiUrl}/${id}`, request).pipe(
    tap(response => {
      if (response.success && response.data) this.authService.updateCurrentUser(response.data);
    })
  );
}

  delete(id: number): Observable<ApiResponse<null>> {
    return this.http.delete<ApiResponse<null>>(`${this.apiUrl}/${id}`);
  }
}