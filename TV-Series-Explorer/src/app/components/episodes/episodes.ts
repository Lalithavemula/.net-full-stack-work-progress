
import {
  Component,
  OnInit,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { FormsModule } from '@angular/forms';

import { ShowService } from '../../services/show';
import { Episode } from '../../models/episode';
import { RuntimeFormatPipe } from '../../pipes/runtime-format-pipe';
import { ShortDescriptionPipe } from '../../pipes/short-description-pipe';

@Component({
  selector: 'app-episodes',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    RuntimeFormatPipe,
    ShortDescriptionPipe,
    FormsModule
  ],
  templateUrl: './episodes.html',
  styleUrl: './episodes.css'
})
export class Episodes implements OnInit {

  episodes: Episode[] = [];
  filteredEpisodes: Episode[] = [];

  seasons: number[] = [];
  selectedSeason: string = 'all';

  searchText: string = '';

  loading = false;
  errorMessage = '';
  showId = 0;

  constructor(
    private route: ActivatedRoute,
    private showService: ShowService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {

    this.showId = Number(this.route.snapshot.paramMap.get('id'));

    console.log('Show ID:', this.showId);

    if (Number.isNaN(this.showId) || this.showId <= 0) {
      this.errorMessage = 'Invalid show ID.';
      return;
    }

    this.getEpisodes();
  }

  getEpisodes(): void {

    this.loading = true;
    this.errorMessage = '';

    console.log('Episodes API request started');

    this.showService.getEpisodesByShowId(this.showId).subscribe({

      next: (data: Episode[]) => {

        console.log('Episodes received:', data);

        this.episodes = data;
        this.seasons = [...new Set(data.map(episode => episode.season))];

        this.loading = false;

        this.filterEpisodes();

        this.cdr.markForCheck();

        console.log('Loading:', this.loading);
        console.log('Total Episodes:', this.episodes.length);
      },

      error: (error: HttpErrorResponse) => {

        console.error('Episodes API Error:', error);

        this.errorMessage = 'Unable to load episodes.';
        this.loading = false;
        this.cdr.markForCheck();
      }
    });
  }

  filterEpisodes(): void {

    this.filteredEpisodes = this.episodes.filter(episode => {

      const matchesSeason =
        this.selectedSeason === 'all' ||
        episode.season === Number(this.selectedSeason);

      const matchesSearch =
        episode.name.toLowerCase().includes(
          this.searchText.toLowerCase().trim()
        );

      return matchesSeason && matchesSearch;
    });
  }

  filterBySeason(): void {
    this.filterEpisodes();
  }

  searchEpisodes(): void {
    this.filterEpisodes();
  }
  clearFilters(): void {
  this.searchText = '';
  this.selectedSeason = 'all';
  this.filterEpisodes();
}
}
