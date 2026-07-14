import { Component, OnInit } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { Equipo, EquipoRequest, Torneo } from '../../../../core/models/league.model';
import { TokenStorageService } from '../../../../core/services/token-storage.service';
import { getApiErrorMessage } from '../../../../core/utils/http-error.util';
import { TorneosService } from '../../../torneos/services/torneos.service';
import { EquiposService } from '../../services/equipos.service';

@Component({ selector: 'app-equipos', standalone: false, templateUrl: './equipos.component.html', styleUrl: './equipos.component.css' })
export class EquiposComponent implements OnInit {
  equipos: Equipo[] = []; torneos: Torneo[] = []; search = ''; loading = false; saving = false; formOpen = false; editingId: string | null = null; errorMessage = '';
  readonly canManage = this.tokenStorage.hasAnyRole(['SUPER_USUARIO', 'ADMIN']);
  readonly form = this.formBuilder.nonNullable.group({
    torneoId: ['', Validators.required], nombre: ['', Validators.required], siglas: [''], colorPrincipal: ['#16765c'], activo: [true],
  });

  constructor(private readonly formBuilder: FormBuilder, private readonly service: EquiposService, private readonly torneosService: TorneosService, private readonly tokenStorage: TokenStorageService) {}
  ngOnInit(): void { this.load(); }
  get filtered(): Equipo[] { const term = this.search.trim().toLowerCase(); return term ? this.equipos.filter((item) => `${item.nombre} ${item.siglas ?? ''} ${item.torneo?.nombre ?? ''}`.toLowerCase().includes(term)) : this.equipos; }

  load(): void {
    this.loading = true; this.errorMessage = '';
    this.service.list().pipe(finalize(() => { this.loading = false; })).subscribe({
      next: (equipos) => { this.equipos = equipos; },
      error: (error: unknown) => { this.errorMessage = getApiErrorMessage(error, 'No se pudieron cargar los equipos.'); },
    });
  }
  create(): void { this.ensureTorneos(() => { this.editingId = null; this.form.reset({ torneoId: this.torneos[0]?.id ?? '', nombre: '', siglas: '', colorPrincipal: '#16765c', activo: true }); this.formOpen = true; }); }
  edit(item: Equipo): void { this.ensureTorneos(() => { this.editingId = item.id; this.form.reset({ torneoId: item.torneoId, nombre: item.nombre, siglas: item.siglas ?? '', colorPrincipal: item.colorPrincipal ?? '#16765c', activo: item.activo }); this.formOpen = true; }); }
  closeForm(): void { this.formOpen = false; this.errorMessage = ''; }
  save(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const value = this.form.getRawValue(); const request: EquipoRequest = { ...value, siglas: value.siglas || null, colorPrincipal: value.colorPrincipal || null };
    const operation = this.editingId ? this.service.update(this.editingId, request) : this.service.create(request);
    this.saving = true; this.errorMessage = '';
    operation.pipe(finalize(() => { this.saving = false; })).subscribe({ next: () => { this.formOpen = false; this.load(); }, error: (error: unknown) => { this.errorMessage = getApiErrorMessage(error, 'No se pudo guardar el equipo.'); } });
  }
  remove(item: Equipo): void { if (!confirm(`Eliminar el equipo "${item.nombre}"?`)) return; this.service.delete(item.id).subscribe({ next: () => this.load(), error: (error: unknown) => { this.errorMessage = getApiErrorMessage(error, 'No se pudo eliminar el equipo.'); } }); }
  private ensureTorneos(next: () => void): void {
    if (this.torneos.length) { next(); return; }
    this.torneosService.list().subscribe({ next: (torneos) => { this.torneos = torneos; next(); }, error: (error: unknown) => { this.errorMessage = getApiErrorMessage(error, 'No se pudieron cargar los torneos.'); } });
  }
}
