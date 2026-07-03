import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { IJuego as Juego } from '../interfaces/Juego';

@Injectable({
  providedIn: 'root'
})
export class JuegoService {
  private apiUrl = 'https://localhost:7076/api/Juegos';

  constructor(private http: HttpClient) { }

  getJuegos(): Observable<Juego[]> {
    return this.http.get<Juego[]>(this.apiUrl);
  }

  getJuego(id: number): Observable<Juego> {
    return this.http.get<Juego>(`${this.apiUrl}/${id}`);
  }

  createJuego(juego: Juego): Observable<Juego> {
    return this.http.post<Juego>(this.apiUrl, juego);
  }

  editJuego(id: number, juego: Juego): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/${id}`, juego);
  }

  deleteJuego(id: number): Observable<{ mensaje: string }> {
    return this.http.delete<{ mensaje: string }>(`${this.apiUrl}/${id}`);
  }
}
