import { Component, signal, computed } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { Cabecera } from '../cabecera/cabecera';
import { Footer } from '../footer/footer';
import { IJuego } from '../interfaces/Juego';
import { ICategoria } from '../interfaces/Categoria';
import { JuegoService } from '../services/juego';
import { CategoriaService } from '../services/categoria';

@Component({
  selector: 'app-galeria',
  imports: [RouterOutlet,Cabecera, Footer, FormsModule],
  templateUrl: './galeria.html',
  styleUrl: './galeria.css',
})
export class Galeria {
  listaJuegos = signal<IJuego[]>([]);
  listaCategorias = signal<ICategoria[]>([]);
  isResultLoaded = signal<boolean>(false);

  busqueda = signal<string>('');
  categoriaSeleccionada = signal<number>(0);

    constructor(private _juegoService: JuegoService, private _categoriaService: CategoriaService) {
    this.getCategorias();
    this.obtenerJuegos();
  }

  juegosFiltrados = computed(() => {
    const texto = this.busqueda().toLowerCase().trim();
    const categoria = this.categoriaSeleccionada();

    return this.listaJuegos().filter(juego => {
      const coincideNombre = juego.nombre.toLowerCase().includes(texto);
      const coincideCategoria = categoria === 0 || juego.idCategoria === categoria;
      return coincideNombre && coincideCategoria;
    });
  });

  getCategorias() {
    this._categoriaService.getCategorias().subscribe({
      next: (data) => {
        this.listaCategorias.set(data);
      },
      error: (e) => { console.log(e); }
    });
  }

  obtenerJuegos() {
    this._juegoService.getJuegos().subscribe({
      next: (data) => {
        this.listaJuegos.set(data);
        this.isResultLoaded.set(true);
      },
      error: (e) => { console.log(e); }
    });
  }

  actualizarBusqueda(valor: string) {
    this.busqueda.set(valor);
  }

  seleccionarCategoria(idCategoria: number) {
    this.categoriaSeleccionada.set(idCategoria);
  }
}
