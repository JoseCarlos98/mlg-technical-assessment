import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { ApiResponse, PaginatedResponse, PaginationQuery } from '../../../shared/interfaces/general-interfaces';
import { Purchase, PurchaseRequest } from '../interfaces/purchase.interface';

@Injectable({ providedIn: 'root' })
export class PurchasesService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/purchases`;

  getPaginated(query: PaginationQuery): Observable<PaginatedResponse<Purchase>> {
    let params = new HttpParams()
      .set('page', query.page)
      .set('limit', query.limit);

    const search = query.search?.trim();

    if (search) params = params.set('search', search);

    return this.http.get<PaginatedResponse<Purchase>>(this.apiUrl, { params });
  }

  create(request: PurchaseRequest): Observable<ApiResponse<null>> {
    return this.http.post<ApiResponse<null>>(this.apiUrl, request);
  }
}