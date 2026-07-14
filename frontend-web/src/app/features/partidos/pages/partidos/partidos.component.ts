import { Component, OnInit } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { finalize, forkJoin } from 'rxjs';
import { Equipo, EstadoPartido, Partido, PartidoRequest, Torneo } from '../../../../core/models/league.model';
import { TokenStorageService } from '../../../../core/services/token-storage.service';
import { getApiErrorMessage } from '../../../../core/utils/http-error.util';
import { EquiposService } from '../../../equipos/services/equipos.service';
import { TorneosService } from '../../../torneos/services/torneos.service';
import { PartidosService } from '../../services/partidos.service';

@Component({ selector: 'app-partidos', standalone: false, templateUrl: './partidos.component.html', styleUrl: './partidos.component.css' })
export class PartidosComponent implements OnInit {
  partidos: Partido[] = []; equipos: Equipo[] = []; torneos: Torneo[] = []; search = ''; loading = false; saving = false; changingState = false; formOpen = false; stateFormOpen = false; editingId: string | null = null; stateItem: Partido | null = null; errorMessage = '';
  readonly canManage = this.tokenStorage.hasAnyRole(['SUPER_USUARIO', 'ADMIN']);
  readonly canChangeState = this.tokenStorage.hasAnyRole(['SUPER_USUARIO', 'ADMIN', 'ARBITRO']);
  private readonly allStates: { value: EstadoPartido; label: string }[] = [
    { value: 'PROGRAMADO', label: 'Programado' }, { value: 'EN_CURSO', label: 'En curso' }, { value: 'PENDIENTE_ACTA', label: 'Pendiente de acta' },
    { value: 'CERRADO', label: 'Cerrado' }, { value: 'OBSERVADO', label: 'Observado' }, { value: 'CORREGIDO', label: 'Corregido' }, { value: 'CANCELADO', label: 'Cancelado' },
  ];
  readonly form = this.formBuilder.nonNullable.group({ torneoId: ['', Validators.required], equipoLocalId: ['', Validators.required], equipoVisitanteId: ['', Validators.required], fechaProgramada: ['', Validators.required], cancha: [''] });
  readonly stateForm = this.formBuilder.nonNullable.group({ estado: ['PROGRAMADO' as EstadoPartido, Validators.required], observacion: [''] });
  constructor(private readonly formBuilder: FormBuilder, private readonly service: PartidosService, private readonly equiposService: EquiposService, private readonly torneosService: TorneosService, private readonly tokenStorage: TokenStorageService) {}
  ngOnInit(): void { this.load(); }
  get filtered(): Partido[] { const term = this.search.trim().toLowerCase(); return term ? this.partidos.filter((item) => `${item.equipoLocal?.nombre ?? ''} ${item.equipoVisitante?.nombre ?? ''} ${item.torneo?.nombre ?? ''} ${item.cancha ?? ''}`.toLowerCase().includes(term)) : this.partidos; }
  get tournamentTeams(): Equipo[] { const id = this.form.controls.torneoId.value; return this.equipos.filter((team) => team.torneoId === id); }
  get states(): { value: EstadoPartido; label: string }[] {
    if (this.tokenStorage.hasAnyRole(['SUPER_USUARIO', 'ADMIN'])) return this.allStates;
    const refereeStates: EstadoPartido[] = ['EN_CURSO', 'PENDIENTE_ACTA', 'CERRADO', 'OBSERVADO'];
    return this.allStates.filter((item) => refereeStates.includes(item.value));
  }
  load(): void { this.loading = true; this.errorMessage = ''; this.service.list().pipe(finalize(() => { this.loading = false; })).subscribe({ next: (partidos) => { this.partidos = partidos; }, error: (error: unknown) => { this.errorMessage = getApiErrorMessage(error, 'No se pudieron cargar los partidos.'); } }); }
  create(): void { this.ensureCatalogs(() => { const torneoId = this.torneos[0]?.id ?? ''; const teams = this.equipos.filter((item) => item.torneoId === torneoId); this.editingId = null; this.form.reset({ torneoId, equipoLocalId: teams[0]?.id ?? '', equipoVisitanteId: teams[1]?.id ?? '', fechaProgramada: '', cancha: '' }); this.formOpen = true; }); }
  edit(item: Partido): void { this.ensureCatalogs(() => { this.editingId = item.id; this.form.reset({ torneoId: item.torneoId, equipoLocalId: item.equipoLocalId, equipoVisitanteId: item.equipoVisitanteId, fechaProgramada: this.toLocalDateTime(item.fechaProgramada), cancha: item.cancha ?? '' }); this.formOpen = true; }); }
  tournamentChanged(): void { const teams = this.tournamentTeams; this.form.patchValue({ equipoLocalId: teams[0]?.id ?? '', equipoVisitanteId: teams[1]?.id ?? '' }); }
  closeForm(): void { this.formOpen = false; this.errorMessage = ''; }
  openState(item: Partido): void { this.stateItem = item; this.stateForm.reset({ estado: item.estado as EstadoPartido, observacion: item.observacion ?? '' }); this.stateFormOpen = true; }
  closeStateForm(): void { this.stateFormOpen = false; this.stateItem = null; this.errorMessage = ''; }
  save(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const value = this.form.getRawValue(); if (value.equipoLocalId === value.equipoVisitanteId) { this.errorMessage = 'Selecciona equipos diferentes.'; return; }
    const request: PartidoRequest = { ...value, fechaProgramada: new Date(value.fechaProgramada).toISOString(), cancha: value.cancha || null };
    const operation = this.editingId ? this.service.update(this.editingId, request) : this.service.create(request); this.saving = true; this.errorMessage = '';
    operation.pipe(finalize(() => { this.saving = false; })).subscribe({ next: () => { this.formOpen = false; this.load(); }, error: (error: unknown) => { this.errorMessage = getApiErrorMessage(error, 'No se pudo guardar el partido.'); } });
  }
  saveState(): void {
    if (!this.stateItem || this.stateForm.invalid) return;
    const value = this.stateForm.getRawValue(); this.changingState = true; this.errorMessage = '';
    this.service.changeState(this.stateItem.id, { estado: value.estado, observacion: value.observacion.trim() || null }).pipe(finalize(() => { this.changingState = false; })).subscribe({
      next: () => { this.stateFormOpen = false; this.stateItem = null; this.load(); },
      error: (error: unknown) => { this.errorMessage = getApiErrorMessage(error, 'No se pudo cambiar el estado del partido.'); },
    });
  }
  remove(item: Partido): void { if (!confirm(`Eliminar el partido ${item.equipoLocal?.nombre} vs ${item.equipoVisitante?.nombre}?`)) return; this.service.delete(item.id).subscribe({ next: () => this.load(), error: (error: unknown) => { this.errorMessage = getApiErrorMessage(error, 'No se pudo eliminar el partido.'); } }); }
  private ensureCatalogs(next: () => void): void {
    if (this.equipos.length && this.torneos.length) { next(); return; }
    forkJoin({ equipos: this.equiposService.list(), torneos: this.torneosService.list() }).subscribe({
      next: ({ equipos, torneos }) => { this.equipos = equipos; this.torneos = torneos; next(); },
      error: (error: unknown) => { this.errorMessage = getApiErrorMessage(error, 'No se pudieron cargar los catalogos del partido.'); },
    });
  }
  private toLocalDateTime(value: string): string { const date = new Date(value); const offset = date.getTimezoneOffset() * 60000; return new Date(date.getTime() - offset).toISOString().slice(0, 16); }
}
