import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { ApiResponse, PaginatedResponse, PaginationQuery } from '../../../shared/interfaces/general-interfaces';
import { Store, StoreRequest } from '../interfaces/store.interface';


@Injectable({ providedIn: 'root' })
export class StoresService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/stores`;

  getPaginated(query: PaginationQuery): Observable<PaginatedResponse<Store>> {
    let params = new HttpParams()
      .set('page', query.page)
      .set('limit', query.limit);

    const search = query.search?.trim();

    if (search) params = params.set('search', search);

    return this.http.get<PaginatedResponse<Store>>(this.apiUrl, { params });
  }

  getOptions(): Observable<Store[]> {
    return this.http.get<Store[]>(`${this.apiUrl}/options`);
  }

  create(request: StoreRequest): Observable<ApiResponse<Store>> {
    return this.http.post<ApiResponse<Store>>(this.apiUrl, request);
  }

  update(id: number, request: StoreRequest): Observable<ApiResponse<Store>> {
    return this.http.put<ApiResponse<Store>>(`${this.apiUrl}/${id}`, request);
  }

  delete(id: number): Observable<ApiResponse<null>> {
    return this.http.delete<ApiResponse<null>>(`${this.apiUrl}/${id}`);
  }
}