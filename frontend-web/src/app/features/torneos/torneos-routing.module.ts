import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { TorneosComponent } from './pages/torneos/torneos.component';
const routes: Routes = [{ path: '', component: TorneosComponent }];
@NgModule({ imports: [RouterModule.forChild(routes)], exports: [RouterModule] })
export class TorneosRoutingModule {}
