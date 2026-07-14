import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import { Jugador, JugadorRequest } from '../../../core/models/league.model';

@Injectable({ providedIn: 'root' })
export class JugadoresService {
  private readonly url = `${environment.apiUrl}/jugadores`;
  constructor(private readonly http: HttpClient) {}
  list(): Observable<Jugador[]> { return this.http.get<Jugador[]>(this.url); }
  create(request: JugadorRequest): Observable<Jugador> { return this.http.post<Jugador>(this.url, request); }
  update(id: string, request: JugadorRequest): Observable<Jugador> { return this.http.put<Jugador>(`${this.url}/${id}`, request); }
  delete(id: string): Observable<void> { return this.http.delete<void>(`${this.url}/${id}`); }
}
