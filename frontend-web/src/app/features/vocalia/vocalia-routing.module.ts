import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { VocaliaComponent } from './pages/vocalia/vocalia.component';

const routes: Routes = [{ path: '', component: VocaliaComponent }];

@NgModule({ imports: [RouterModule.forChild(routes)], exports: [RouterModule] })
export class VocaliaRoutingModule {}
