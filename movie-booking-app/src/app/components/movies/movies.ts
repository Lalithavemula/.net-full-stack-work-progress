
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Movie } from '../../models/movie.model';
import { movies } from '../../data/movie-data';
import { MovieCard } from '../movie-card/movie-card';

@Component({
  selector: 'app-movies',
  standalone: true,
  imports: [CommonModule, MovieCard],
  templateUrl: './movies.html',
  styleUrl: './movies.css'
})
export class Movies {
  movieList: Movie[] = movies;
}
