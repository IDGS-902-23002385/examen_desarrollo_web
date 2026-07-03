import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Cabecera } from './cabecera/cabecera';
import { Inicio } from './inicio/inicio';
import { Footer } from './footer/footer';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet, Cabecera, Inicio, Footer],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App { }
