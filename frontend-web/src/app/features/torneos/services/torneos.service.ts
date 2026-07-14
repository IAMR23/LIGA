import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { Torneo, TorneoRequest } from '../../../core/models/league.model';

@Injectable({ providedIn: 'root' })
export class TorneosService {
  private readonly url = `${environment.apiUrl}/torneos`;
  constructor(private readonly http: HttpClient) {}
  list(): Observable<Torneo[]> { return this.http.get<Torneo[]>(this.url); }
  create(request: TorneoRequest): Observable<Torneo> { return this.http.post<Torneo>(this.url, request); }
  update(id: string, request: TorneoRequest): Observable<Torneo> { return this.http.put<Torneo>(`${this.url}/${id}`, request); }
  delete(id: string): Observable<void> { return this.http.delete<void>(`${this.url}/${id}`); }
}
