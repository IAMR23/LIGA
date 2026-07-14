import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import {
  CorregirPartidoEventoRequest,
  PartidoEvento,
  PartidoEventoRequest,
} from '../../../core/models/league.model';

@Injectable({ providedIn: 'root' })
export class PartidoEventosService {
  private readonly url = `${environment.apiUrl}/partido-eventos`;

  constructor(private readonly http: HttpClient) {}

  list(partidoId?: string): Observable<PartidoEvento[]> {
    const params = partidoId ? new HttpParams().set('partidoId', partidoId) : undefined;
    return this.http.get<PartidoEvento[]>(this.url, { params });
  }

  create(request: PartidoEventoRequest): Observable<PartidoEvento> {
    return this.http.post<PartidoEvento>(this.url, request);
  }

  correct(id: string, request: CorregirPartidoEventoRequest): Observable<PartidoEvento> {
    return this.http.post<PartidoEvento>(`${this.url}/${id}/corregir`, request);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
