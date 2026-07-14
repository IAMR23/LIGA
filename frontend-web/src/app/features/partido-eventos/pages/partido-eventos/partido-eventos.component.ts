import { Component, OnInit } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { finalize, forkJoin } from 'rxjs';
import {
  CorregirPartidoEventoRequest,
  Equipo,
  Jugador,
  Partido,
  PartidoEvento,
  PartidoEventoRequest,
  TipoPartidoEvento,
} from '../../../../core/models/league.model';
import { TokenStorageService } from '../../../../core/services/token-storage.service';
import { getApiErrorMessage } from '../../../../core/utils/http-error.util';
import { EquiposService } from '../../../equipos/services/equipos.service';
import { JugadoresService } from '../../../jugadores/services/jugadores.service';
import { PartidosService } from '../../../partidos/services/partidos.service';
import { PartidoEventosService } from '../../services/partido-eventos.service';

@Component({
  selector: 'app-partido-eventos',
  standalone: false,
  templateUrl: './partido-eventos.component.html',
  styleUrl: './partido-eventos.component.css',
})
export class PartidoEventosComponent implements OnInit {
  eventos: PartidoEvento[] = [];
  partidos: Partido[] = [];
  equipos: Equipo[] = [];
  jugadores: Jugador[] = [];
  search = '';
  partidoFilter = '';
  loading = false;
  saving = false;
  formOpen = false;
  correctingId: string | null = null;
  errorMessage = '';
  private catalogsLoaded = false;

  readonly tipos: { value: TipoPartidoEvento; label: string }[] = [
    { value: 'GOL', label: 'Gol' },
    { value: 'TARJETA_AMARILLA', label: 'Tarjeta amarilla' },
    { value: 'TARJETA_ROJA', label: 'Tarjeta roja' },
    { value: 'SUSTITUCION', label: 'Sustitucion' },
    { value: 'OBSERVACION', label: 'Observacion' },
  ];
  readonly canCreate = this.tokenStorage.hasAnyRole(['SUPER_USUARIO', 'ADMIN', 'ARBITRO']);
  readonly canCorrect = this.tokenStorage.hasAnyRole(['SUPER_USUARIO']);
  readonly canDelete = this.tokenStorage.hasAnyRole(['SUPER_USUARIO', 'ADMIN']);
  readonly form = this.formBuilder.nonNullable.group({
    partidoId: ['', Validators.required],
    equipoId: [''],
    jugadorId: [''],
    tipo: ['GOL' as TipoPartidoEvento, Validators.required],
    minuto: [0, [Validators.required, Validators.min(0), Validators.max(150)]],
    descripcion: [''],
    motivo: [''],
  });

  constructor(
    private readonly formBuilder: FormBuilder,
    private readonly service: PartidoEventosService,
    private readonly partidosService: PartidosService,
    private readonly equiposService: EquiposService,
    private readonly jugadoresService: JugadoresService,
    private readonly tokenStorage: TokenStorageService,
  ) {}

  ngOnInit(): void {
    this.load();
  }

  get filtered(): PartidoEvento[] {
    const term = this.search.trim().toLowerCase();
    if (!term) return this.eventos;
    return this.eventos.filter((item) =>
      `${this.matchName(item.partido)} ${item.tipo} ${item.equipo?.nombre ?? ''} ${item.jugador?.nombreCompleto ?? ''} ${item.descripcion ?? ''}`
        .toLowerCase()
        .includes(term),
    );
  }

  get availablePartidos(): Partido[] {
    return this.partidos.filter((item) => item.estado !== 'CERRADO' && item.estado !== 'CANCELADO');
  }

  get participantTeams(): Equipo[] {
    const partido = this.partidos.find((item) => item.id === this.form.controls.partidoId.value);
    if (!partido) return [];
    return this.equipos.filter((item) => item.id === partido.equipoLocalId || item.id === partido.equipoVisitanteId);
  }

  get availablePlayers(): Jugador[] {
    const teamIds = this.form.controls.equipoId.value
      ? [this.form.controls.equipoId.value]
      : this.participantTeams.map((item) => item.id);
    return this.jugadores.filter((item) => item.activo && teamIds.includes(item.equipoId));
  }

  load(): void {
    this.loading = true;
    this.errorMessage = '';
    forkJoin({
      eventos: this.service.list(this.partidoFilter || undefined),
      partidos: this.partidosService.list(),
    }).pipe(finalize(() => { this.loading = false; })).subscribe({
      next: ({ eventos, partidos }) => {
        this.eventos = eventos;
        this.partidos = partidos;
      },
      error: (error: unknown) => {
        this.errorMessage = getApiErrorMessage(error, 'No se pudieron cargar los eventos.');
      },
    });
  }

  create(): void {
    const partido = this.availablePartidos[0];
    if (!partido) {
      this.errorMessage = 'No hay partidos abiertos para registrar eventos.';
      return;
    }
    this.ensureCatalogs(() => {
      this.correctingId = null;
      this.form.reset({
        partidoId: partido.id,
        equipoId: partido.equipoLocalId,
        jugadorId: '',
        tipo: 'GOL',
        minuto: 0,
        descripcion: '',
        motivo: '',
      });
      this.formOpen = true;
    });
  }

  correct(item: PartidoEvento): void {
    this.ensureCatalogs(() => {
      this.correctingId = item.id;
      this.form.reset({
        partidoId: item.partidoId,
        equipoId: item.equipoId ?? '',
        jugadorId: item.jugadorId ?? '',
        tipo: item.tipo,
        minuto: item.minuto,
        descripcion: item.descripcion ?? '',
        motivo: '',
      });
      this.formOpen = true;
    });
  }

  partidoChanged(): void {
    const firstTeam = this.participantTeams[0];
    this.form.patchValue({ equipoId: firstTeam?.id ?? '', jugadorId: '' });
  }

  equipoChanged(): void {
    this.form.patchValue({ jugadorId: '' });
  }

  closeForm(): void {
    this.formOpen = false;
    this.errorMessage = '';
  }

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const value = this.form.getRawValue();
    if (value.tipo === 'GOL' && !value.equipoId) {
      this.errorMessage = 'Selecciona el equipo que anoto el gol.';
      return;
    }
    if (this.correctingId && !value.motivo.trim()) {
      this.errorMessage = 'Indica el motivo de la correccion.';
      return;
    }

    const common = {
      equipoId: value.equipoId || null,
      jugadorId: value.jugadorId || null,
      tipo: value.tipo,
      minuto: value.minuto,
      descripcion: value.descripcion.trim() || null,
    };
    const operation = this.correctingId
      ? this.service.correct(this.correctingId, { ...common, motivo: value.motivo.trim() } as CorregirPartidoEventoRequest)
      : this.service.create({ ...common, partidoId: value.partidoId } as PartidoEventoRequest);

    this.saving = true;
    this.errorMessage = '';
    operation.pipe(finalize(() => { this.saving = false; })).subscribe({
      next: () => {
        this.formOpen = false;
        this.load();
      },
      error: (error: unknown) => {
        this.errorMessage = getApiErrorMessage(error, 'No se pudo guardar el evento.');
      },
    });
  }

  remove(item: PartidoEvento): void {
    if (!confirm(`Eliminar el evento del minuto ${item.minuto}?`)) return;
    this.service.delete(item.id).subscribe({
      next: () => this.load(),
      error: (error: unknown) => {
        this.errorMessage = getApiErrorMessage(error, 'No se pudo eliminar el evento.');
      },
    });
  }

  canRemove(item: PartidoEvento): boolean {
    return this.canDelete && (item.partido?.estado !== 'CERRADO' || this.canCorrect);
  }

  matchName(partido?: Partido): string {
    if (!partido) return 'Partido';
    return `${partido.equipoLocal?.nombre ?? 'Local'} vs ${partido.equipoVisitante?.nombre ?? 'Visitante'}`;
  }

  matchNameById(partidoId: string): string {
    return this.matchName(this.partidos.find((item) => item.id === partidoId));
  }

  typeLabel(tipo: TipoPartidoEvento): string {
    return this.tipos.find((item) => item.value === tipo)?.label ?? tipo;
  }

  private ensureCatalogs(next: () => void): void {
    if (this.catalogsLoaded) { next(); return; }
    forkJoin({ equipos: this.equiposService.list(), jugadores: this.jugadoresService.list() }).subscribe({
      next: ({ equipos, jugadores }) => {
        this.equipos = equipos;
        this.jugadores = jugadores;
        this.catalogsLoaded = true;
        next();
      },
      error: (error: unknown) => {
        this.errorMessage = getApiErrorMessage(error, 'No se pudieron cargar los catalogos del evento.');
      },
    });
  }
}
