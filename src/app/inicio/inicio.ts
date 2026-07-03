import { Component, signal  } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IJuego } from '../interfaces/Juego';
import { JuegoService } from '../services/juego';

@Component({
  selector: 'app-inicio',
  imports: [CommonModule],
  templateUrl: './inicio.html',
  styleUrl: './inicio.css',
})
export class Inicio {
  listaJuegos = signal<IJuego[]>([]);
  isResultLoaded = signal<boolean>(false);

  constructor(private _juegoService: JuegoService) {
    this.obtenerJuegos();
  }

  obtenerJuegos() {
    this._juegoService.getJuegos().subscribe({
      next: (data) => {
        const juegosFiltrados = this.filtrarPorMismaCategoria(data);
        this.listaJuegos.set(juegosFiltrados);
        this.isResultLoaded.set(true);
      },
      error: (e) => { console.log(e); }
    });
  }

  private filtrarPorMismaCategoria(juegos: IJuego[]): IJuego[] {
    if (juegos.length == 0) return [];

    const categoriaBase = juegos[0].idCategoria;

    return juegos
      .filter(j => j.idCategoria === categoriaBase)
      .slice(0, 3);
  }
}
