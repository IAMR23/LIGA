import { NgModule } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { SharedModule } from '../../shared/shared.module';
import { VocaliaComponent } from './pages/vocalia/vocalia.component';
import { VocaliaRoutingModule } from './vocalia-routing.module';

@NgModule({
  declarations: [VocaliaComponent],
  imports: [SharedModule, FormsModule, VocaliaRoutingModule],
})
export class VocaliaModule {}
