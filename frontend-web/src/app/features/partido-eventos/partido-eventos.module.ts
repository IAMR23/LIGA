import { NgModule } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { SharedModule } from '../../shared/shared.module';
import { PartidoEventosRoutingModule } from './partido-eventos-routing.module';
import { PartidoEventosComponent } from './pages/partido-eventos/partido-eventos.component';

@NgModule({
  declarations: [PartidoEventosComponent],
  imports: [SharedModule, FormsModule, PartidoEventosRoutingModule],
})
export class PartidoEventosModule {}
