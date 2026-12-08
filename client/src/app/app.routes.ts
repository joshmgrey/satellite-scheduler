import { Routes } from '@angular/router';
import { authGuard } from './core/auth.guard';
import { LoginComponent } from './login/login.component';
import { SatellitesComponent } from './satellites/satellites.component';

export const routes: Routes = [
  { path: 'login', component: LoginComponent },
  { path: 'satellites', component: SatellitesComponent },
  { path: '', pathMatch: 'full', redirectTo: 'satellites'},
  { path: '*', redirectTo: 'satellites'}
];
