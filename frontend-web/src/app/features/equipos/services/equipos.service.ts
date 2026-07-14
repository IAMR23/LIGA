import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { Equipo, EquipoRequest } from '../../../core/models/league.model';

@Injectable({ providedIn: 'root' })
export class EquiposService {
  private readonly url = `${environment.apiUrl}/equipos`;
  constructor(private readonly http: HttpClient) {}
  list(): Observable<Equipo[]> { return this.http.get<Equipo[]>(this.url); }
  create(request: EquipoRequest): Observable<Equipo> { return this.http.post<Equipo>(this.url, request); }
  update(id: string, request: EquipoRequest): Observable<Equipo> { return this.http.put<Equipo>(`${this.url}/${id}`, request); }
  delete(id: string): Observable<void> { return this.http.delete<void>(`${this.url}/${id}`); }
}
