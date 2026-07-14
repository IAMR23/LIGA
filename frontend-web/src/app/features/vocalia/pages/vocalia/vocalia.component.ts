import { Component, OnInit } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { finalize, forkJoin, Observable } from 'rxjs';
import {
  ActualizarVocaliaRequest,
  Partido,
  UsuarioResumen,
  Vocalia,
  VocaliaRequest,
} from '../../../../core/models/league.model';
import { TokenStorageService } from '../../../../core/services/token-storage.service';
import { getApiErrorMessage } from '../../../../core/utils/http-error.util';
import { PartidosService } from '../../../partidos/services/partidos.service';
import { VocaliaService } from '../../services/vocalia.service';

@Component({
  selector: 'app-vocalia',
  standalone: false,
  templateUrl: './vocalia.component.html',
  styleUrl: './vocalia.component.css',
})
export class VocaliaComponent implements OnInit {
  vocalias: Vocalia[] = [];
  partidos: Partido[] = [];
  vocales: UsuarioResumen[] = [];
  search = '';
  loading = false;
  saving = false;
  actionId: string | null = null;
  formOpen = false;
  editingId: string | null = null;
  errorMessage = '';
  private vocalesLoaded = false;

  readonly canManage = this.tokenStorage.hasAnyRole(['SUPER_USUARIO', 'ADMIN']);
  readonly isSuperUser = this.tokenStorage.hasAnyRole(['SUPER_USUARIO']);
  readonly form = this.formBuilder.nonNullable.group({
    partidoId: ['', Validators.required],
    vocalUsuarioId: [''],
    observaciones: [''],
  });

  constructor(
    private readonly formBuilder: FormBuilder,
    private readonly service: VocaliaService,
    private readonly partidosService: PartidosService,
    private readonly tokenStorage: TokenStorageService,
  ) {}

  ngOnInit(): void {
    this.load();
  }

  get filtered(): Vocalia[] {
    const term = this.search.trim().toLowerCase();
    if (!term) return this.vocalias;
    return this.vocalias.filter((item) =>
      `${this.matchName(item.partido)} ${item.vocalUsuario?.nombreCompleto ?? ''} ${item.observaciones ?? ''}`
        .toLowerCase()
        .includes(term),
    );
  }

  get availablePartidos(): Partido[] {
    const used = new Set(this.vocalias.map((item) => item.partidoId));
    return this.partidos.filter((item) => !used.has(item.id) && item.estado !== 'CERRADO' && item.estado !== 'CANCELADO');
  }

  load(): void {
    this.loading = true;
    this.errorMessage = '';
    forkJoin({
      vocalias: this.service.list(),
      partidos: this.partidosService.list(),
    }).pipe(finalize(() => { this.loading = false; })).subscribe({
      next: ({ vocalias, partidos }) => {
        this.vocalias = vocalias;
        this.partidos = partidos;
      },
      error: (error: unknown) => {
        this.errorMessage = getApiErrorMessage(error, 'No se pudieron cargar las vocalias.');
      },
    });
  }

  create(): void {
    const partido = this.availablePartidos[0];
    if (!partido) {
      this.errorMessage = 'No hay partidos disponibles para crear una vocalia.';
      return;
    }
    this.ensureVocales(() => {
      this.editingId = null;
      this.form.reset({
        partidoId: partido.id,
        vocalUsuarioId: this.canManage ? '' : (this.tokenStorage.session?.usuarioId ?? ''),
        observaciones: '',
      });
      this.formOpen = true;
    });
  }

  edit(item: Vocalia): void {
    this.ensureVocales(() => {
      this.editingId = item.id;
      this.form.reset({
        partidoId: item.partidoId,
        vocalUsuarioId: item.vocalUsuarioId ?? '',
        observaciones: item.observaciones ?? '',
      });
      this.formOpen = true;
    });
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
    const vocalUsuarioId = this.canManage
      ? value.vocalUsuarioId || null
      : this.tokenStorage.session?.usuarioId ?? null;
    const common = { vocalUsuarioId, observaciones: value.observaciones.trim() || null };
    const operation = this.editingId
      ? this.service.update(this.editingId, common as ActualizarVocaliaRequest)
      : this.service.create({ ...common, partidoId: value.partidoId } as VocaliaRequest);

    this.saving = true;
    this.errorMessage = '';
    operation.pipe(finalize(() => { this.saving = false; })).subscribe({
      next: () => {
        this.formOpen = false;
        this.load();
      },
      error: (error: unknown) => {
        this.errorMessage = getApiErrorMessage(error, 'No se pudo guardar la vocalia.');
      },
    });
  }

  sign(item: Vocalia): void {
    if (!confirm('Firmar esta vocalia? Luego solo podra editarse mientras permanezca abierta.')) return;
    this.runAction(item.id, this.service.sign(item.id), 'No se pudo firmar la vocalia.');
  }

  close(item: Vocalia): void {
    if (!confirm('Cerrar esta vocalia? Esta accion bloquea su edicion.')) return;
    this.runAction(item.id, this.service.close(item.id), 'No se pudo cerrar la vocalia.');
  }

  remove(item: Vocalia): void {
    if (!confirm(`Eliminar la vocalia de ${this.matchName(item.partido)}?`)) return;
    this.runAction(item.id, this.service.delete(item.id), 'No se pudo eliminar la vocalia.');
  }

  canOperate(item: Vocalia): boolean {
    return this.canManage || !item.vocalUsuarioId || item.vocalUsuarioId === this.tokenStorage.session?.usuarioId;
  }

  canRemove(item: Vocalia): boolean {
    return this.canManage && (!item.cerrada || this.isSuperUser);
  }

  matchName(partido?: Partido): string {
    if (!partido) return 'Partido';
    return `${partido.equipoLocal?.nombre ?? 'Local'} vs ${partido.equipoVisitante?.nombre ?? 'Visitante'}`;
  }

  matchNameById(partidoId: string): string {
    return this.matchName(this.partidos.find((item) => item.id === partidoId));
  }

  private runAction(id: string, operation: Observable<unknown>, fallback: string): void {
    this.actionId = id;
    this.errorMessage = '';
    operation.pipe(finalize(() => { this.actionId = null; })).subscribe({
      next: () => this.load(),
      error: (error: unknown) => {
        this.errorMessage = getApiErrorMessage(error, fallback);
      },
    });
  }

  private ensureVocales(next: () => void): void {
    if (!this.canManage || this.vocalesLoaded) { next(); return; }
    this.service.listVocales().subscribe({
      next: (vocales) => { this.vocales = vocales; this.vocalesLoaded = true; next(); },
      error: (error: unknown) => { this.errorMessage = getApiErrorMessage(error, 'No se pudo cargar el catalogo de vocales.'); },
    });
  }
}
