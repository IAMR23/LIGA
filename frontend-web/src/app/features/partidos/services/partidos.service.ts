import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { CambiarEstadoPartidoRequest, Partido, PartidoRequest } from '../../../core/models/league.model';

@Injectable({ providedIn: 'root' })
export class PartidosService {
  private readonly url = `${environment.apiUrl}/partidos`;
  constructor(private readonly http: HttpClient) {}
  list(): Observable<Partido[]> { return this.http.get<Partido[]>(this.url); }
  create(request: PartidoRequest): Observable<Partido> { return this.http.post<Partido>(this.url, request); }
  update(id: string, request: PartidoRequest): Observable<Partido> { return this.http.put<Partido>(`${this.url}/${id}`, request); }
  changeState(id: string, request: CambiarEstadoPartidoRequest): Observable<Partido> { return this.http.post<Partido>(`${this.url}/${id}/estado`, request); }
  delete(id: string): Observable<void> { return this.http.delete<void>(`${this.url}/${id}`); }
}
