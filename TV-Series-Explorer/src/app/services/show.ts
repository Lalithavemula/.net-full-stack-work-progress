
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { timeout } from 'rxjs';
import { Show, SearchResult } from '../models/show';
import { Episode } from '../models/episode';

@Injectable({
  providedIn: 'root'
})

export class ShowService {

  private apiUrl = 'https://api.tvmaze.com';

  constructor(private http: HttpClient) {}

  // Get all TV shows
getAllShows(): Observable<Show[]> {
  return this.http
    .get<Show[]>(`${this.apiUrl}/shows?page=0`)
    .pipe(timeout(20000));
}

  // Get individual show details
  getShowById(id: number): Observable<Show> {
    return this.http.get<Show>(`${this.apiUrl}/shows/${id}`);
  }

  // Search TV shows
  searchShows(name: string): Observable<SearchResult[]> {
    return this.http.get<SearchResult[]>(
      `${this.apiUrl}/search/shows?q=${encodeURIComponent(name)}`
    );
  }

  // Get episodes of a particular show
  getEpisodesByShowId(id: number): Observable<Episode[]> {
    return this.http.get<Episode[]>(
      `${this.apiUrl}/shows/${id}/episodes`
    );
  }

}
