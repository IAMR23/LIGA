import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { PartidoEventosComponent } from './pages/partido-eventos/partido-eventos.component';

const routes: Routes = [{ path: '', component: PartidoEventosComponent }];

@NgModule({ imports: [RouterModule.forChild(routes)], exports: [RouterModule] })
export class PartidoEventosRoutingModule {}
