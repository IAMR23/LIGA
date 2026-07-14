import { Component, OnInit } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { Torneo, TorneoRequest } from '../../../../core/models/league.model';
import { getApiErrorMessage } from '../../../../core/utils/http-error.util';
import { TorneosService } from '../../services/torneos.service';

@Component({ selector: 'app-torneos', standalone: false, templateUrl: './torneos.component.html', styleUrl: './torneos.component.css' })
export class TorneosComponent implements OnInit {
  torneos: Torneo[] = [];
  search = '';
  loading = false;
  saving = false;
  formOpen = false;
  editingId: string | null = null;
  errorMessage = '';

  readonly form = this.formBuilder.nonNullable.group({
    nombre: ['', Validators.required],
    descripcion: [''],
    fechaInicio: ['', Validators.required],
    fechaFin: [''],
    activo: [true],
  });

  constructor(private readonly formBuilder: FormBuilder, private readonly service: TorneosService) {}

  ngOnInit(): void { this.load(); }

  get filtered(): Torneo[] {
    const term = this.search.trim().toLowerCase();
    return term ? this.torneos.filter((item) => `${item.nombre} ${item.descripcion ?? ''}`.toLowerCase().includes(term)) : this.torneos;
  }

  load(): void {
    this.loading = true; this.errorMessage = '';
    this.service.list().pipe(finalize(() => { this.loading = false; })).subscribe({
      next: (items) => { this.torneos = items; },
      error: (error: unknown) => { this.errorMessage = getApiErrorMessage(error, 'No se pudieron cargar los torneos.'); },
    });
  }

  create(): void {
    this.editingId = null;
    this.form.reset({ nombre: '', descripcion: '', fechaInicio: '', fechaFin: '', activo: true });
    this.formOpen = true;
  }

  edit(item: Torneo): void {
    this.editingId = item.id;
    this.form.reset({ nombre: item.nombre, descripcion: item.descripcion ?? '', fechaInicio: item.fechaInicio, fechaFin: item.fechaFin ?? '', activo: item.activo });
    this.formOpen = true;
  }

  closeForm(): void { this.formOpen = false; this.errorMessage = ''; }

  save(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const value = this.form.getRawValue();
    const request: TorneoRequest = { ...value, descripcion: value.descripcion || null, fechaFin: value.fechaFin || null };
    const operation = this.editingId ? this.service.update(this.editingId, request) : this.service.create(request);
    this.saving = true; this.errorMessage = '';
    operation.pipe(finalize(() => { this.saving = false; })).subscribe({
      next: () => { this.formOpen = false; this.load(); },
      error: (error: unknown) => { this.errorMessage = getApiErrorMessage(error, 'No se pudo guardar el torneo.'); },
    });
  }

  remove(item: Torneo): void {
    if (!confirm(`Eliminar el torneo "${item.nombre}"?`)) return;
    this.service.delete(item.id).subscribe({
      next: () => this.load(),
      error: (error: unknown) => { this.errorMessage = getApiErrorMessage(error, 'No se pudo eliminar el torneo.'); },
    });
  }
}
