import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs/internal/Observable';

@Injectable({ providedIn: 'root' })
export class AdminService {
  private apiUrl = 'http://localhost:5030/api/product'; // Cambia XXXX por el puerto de tu API
getAll() {
  return this.http.get(this.apiUrl);
}
getProductById(id: number): Observable<any> {
  return this.http.get(`${this.apiUrl}/${id}`);
}
updateProduct(product: any): Observable<any> {
  return this.http.put(`${this.apiUrl}/`, product);
}
  constructor(private http: HttpClient) {}

  addProduct(product: any) { return this.http.post(this.apiUrl, product); }
deleteProduct(productId: number): Observable<any> {
  return this.http.delete(`${this.apiUrl}/${productId}`);
  
}}