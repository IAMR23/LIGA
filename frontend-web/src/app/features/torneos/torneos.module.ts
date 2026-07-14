import { NgModule } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { SharedModule } from '../../shared/shared.module';
import { TorneosComponent } from './pages/torneos/torneos.component';
import { TorneosRoutingModule } from './torneos-routing.module';
@NgModule({ declarations: [TorneosComponent], imports: [SharedModule, FormsModule, TorneosRoutingModule] })
export class TorneosModule {}
