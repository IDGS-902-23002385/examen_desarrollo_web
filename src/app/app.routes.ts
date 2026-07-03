import { Routes } from '@angular/router';
import { Galeria } from './galeria/galeria';
import { Inicio } from './inicio/inicio';

export const routes: Routes = [
  { path: '', component: Inicio },
  { path: 'productos', component: Galeria }
];
