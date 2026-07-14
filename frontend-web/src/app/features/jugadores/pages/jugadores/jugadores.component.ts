import { Component, OnInit } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { Equipo, Jugador, JugadorRequest } from '../../../../core/models/league.model';
import { TokenStorageService } from '../../../../core/services/token-storage.service';
import { getApiErrorMessage } from '../../../../core/utils/http-error.util';
import { EquiposService } from '../../../equipos/services/equipos.service';
import { JugadoresService } from '../../services/jugadores.service';

@Component({ selector: 'app-jugadores', standalone: false, templateUrl: './jugadores.component.html', styleUrl: './jugadores.component.css' })
export class JugadoresComponent implements OnInit {
  jugadores: Jugador[] = []; equipos: Equipo[] = []; search = ''; loading = false; saving = false; formOpen = false; editingId: string | null = null; errorMessage = '';
  readonly canManage = this.tokenStorage.hasAnyRole(['SUPER_USUARIO', 'ADMIN']);
  readonly form = this.formBuilder.nonNullable.group({
    equipoId: ['', Validators.required], nombreCompleto: ['', Validators.required], documento: [''], numeroCamiseta: [null as number | null], posicion: [''], activo: [true],
  });
  constructor(private readonly formBuilder: FormBuilder, private readonly service: JugadoresService, private readonly equiposService: EquiposService, private readonly tokenStorage: TokenStorageService) {}
  ngOnInit(): void { this.load(); }
  get filtered(): Jugador[] { const term = this.search.trim().toLowerCase(); return term ? this.jugadores.filter((item) => `${item.nombreCompleto} ${item.documento ?? ''} ${item.equipo?.nombre ?? ''}`.toLowerCase().includes(term)) : this.jugadores; }
  load(): void { this.loading = true; this.errorMessage = ''; this.service.list().pipe(finalize(() => { this.loading = false; })).subscribe({ next: (jugadores) => { this.jugadores = jugadores; }, error: (error: unknown) => { this.errorMessage = getApiErrorMessage(error, 'No se pudieron cargar los jugadores.'); } }); }
  create(): void { this.ensureEquipos(() => { this.editingId = null; this.form.reset({ equipoId: this.equipos[0]?.id ?? '', nombreCompleto: '', documento: '', numeroCamiseta: null, posicion: '', activo: true }); this.formOpen = true; }); }
  edit(item: Jugador): void { this.ensureEquipos(() => { this.editingId = item.id; this.form.reset({ equipoId: item.equipoId, nombreCompleto: item.nombreCompleto, documento: item.documento ?? '', numeroCamiseta: item.numeroCamiseta ?? null, posicion: item.posicion ?? '', activo: item.activo }); this.formOpen = true; }); }
  closeForm(): void { this.formOpen = false; this.errorMessage = ''; }
  save(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const value = this.form.getRawValue(); const request: JugadorRequest = { ...value, usuarioId: null, documento: value.documento || null, posicion: value.posicion || null };
    const operation = this.editingId ? this.service.update(this.editingId, request) : this.service.create(request); this.saving = true; this.errorMessage = '';
    operation.pipe(finalize(() => { this.saving = false; })).subscribe({ next: () => { this.formOpen = false; this.load(); }, error: (error: unknown) => { this.errorMessage = getApiErrorMessage(error, 'No se pudo guardar el jugador.'); } });
  }
  remove(item: Jugador): void { if (!confirm(`Eliminar al jugador "${item.nombreCompleto}"?`)) return; this.service.delete(item.id).subscribe({ next: () => this.load(), error: (error: unknown) => { this.errorMessage = getApiErrorMessage(error, 'No se pudo eliminar el jugador.'); } }); }
  private ensureEquipos(next: () => void): void {
    if (this.equipos.length) { next(); return; }
    this.equiposService.list().subscribe({ next: (equipos) => { this.equipos = equipos; next(); }, error: (error: unknown) => { this.errorMessage = getApiErrorMessage(error, 'No se pudieron cargar los equipos.'); } });
  }
}
