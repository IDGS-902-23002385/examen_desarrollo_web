import { ICategoria } from "../interfaces/Categoria";

export interface Juego {
  id: number;
  nombre: string;
  precio: number;
  img: string;
  idCategoria: number;
  categoria?: ICategoria;
}
