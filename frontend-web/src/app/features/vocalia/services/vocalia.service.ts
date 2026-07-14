import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../../environments/environment';
import {
  ActualizarVocaliaRequest,
  UsuarioResumen,
  Vocalia,
  VocaliaRequest,
} from '../../../core/models/league.model';

@Injectable({ providedIn: 'root' })
export class VocaliaService {
  private readonly url = `${environment.apiUrl}/vocalia`;

  constructor(private readonly http: HttpClient) {}

  list(partidoId?: string): Observable<Vocalia[]> {
    const params = partidoId ? new HttpParams().set('partidoId', partidoId) : undefined;
    return this.http.get<Vocalia[]>(this.url, { params });
  }

  listVocales(): Observable<UsuarioResumen[]> {
    return this.http.get<UsuarioResumen[]>(`${this.url}/vocales`);
  }

  create(request: VocaliaRequest): Observable<Vocalia> {
    return this.http.post<Vocalia>(this.url, request);
  }

  update(id: string, request: ActualizarVocaliaRequest): Observable<Vocalia> {
    return this.http.put<Vocalia>(`${this.url}/${id}`, request);
  }

  sign(id: string): Observable<Vocalia> {
    return this.http.post<Vocalia>(`${this.url}/${id}/firmar`, {});
  }

  close(id: string): Observable<Vocalia> {
    return this.http.post<Vocalia>(`${this.url}/${id}/cerrar`, {});
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.url}/${id}`);
  }
}
