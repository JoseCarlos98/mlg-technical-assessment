import { inject, Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { ApiResponse, PaginatedResponse } from '../../../shared/interfaces/general-interfaces';
import { Product, ProductQuery, ProductRequest } from '../interfaces/product.interface';

@Injectable({ providedIn: 'root' })
export class ProductsService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/products`;

  getPaginated(query: ProductQuery): Observable<PaginatedResponse<Product>> {
    let params = new HttpParams().set('page', query.page).set('limit', query.limit);

    const search = query.search?.trim();

    if (search) params = params.set('search', search);
    if (query.storeId != null) params = params.set('storeId', query.storeId);
    if (query.inStock != null) params = params.set('inStock', query.inStock);

    return this.http.get<PaginatedResponse<Product>>(this.apiUrl, { params });
  }

  create(request: ProductRequest): Observable<ApiResponse<Product>> {
    return this.http.post<ApiResponse<Product>>(this.apiUrl, this.toFormData(request));
  }

  update(id: number, request: ProductRequest): Observable<ApiResponse<Product>> {
    return this.http.put<ApiResponse<Product>>(`${this.apiUrl}/${id}`, this.toFormData(request));
  }

  delete(id: number): Observable<ApiResponse<null>> {
    return this.http.delete<ApiResponse<null>>(`${this.apiUrl}/${id}`);
  }

  private toFormData(request: ProductRequest): FormData {
    const formData = new FormData();

    formData.append('code', request.code);
    formData.append('description', request.description);
    formData.append('price', String(request.price));
    formData.append('stock', String(request.stock));

    request.storeIds.forEach((id) => formData.append('storeIds', String(id)));

    if (request.image) formData.append('image', request.image);

    return formData;
  }

  getImageUrl(imageUrl: string): string {
  return imageUrl.startsWith('/uploads/products/')
    ? new URL(imageUrl, environment.apiUrl).href
    : imageUrl;
}
}
