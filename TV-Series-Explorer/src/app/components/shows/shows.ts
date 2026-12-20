
import {
  Component,
  OnInit,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ShowService } from '../../services/show';
import { Show } from '../../models/show';
import { HttpErrorResponse } from '@angular/common/http';
import { ShowCard } from '../show-card/show-card';

@Component({
  selector: 'app-shows',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    ShowCard
  ],
  templateUrl: './shows.html',
  styleUrl: './shows.css'
})
export class Shows implements OnInit {

  shows: Show[] = [];
  filteredShows: Show[] = [];

  searchText = '';

  languages: string[] = [];
  selectedLanguage = 'all';

  genres: string[] = [];
  selectedGenre = 'all';

  selectedRating = 'all';

  selectedStatus = 'all';

  loading = false;
  errorMessage = '';

  constructor(
    private showService: ShowService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this.getShows();
  }

  getShows(): void {

    this.loading = true;
    this.errorMessage = '';

    this.showService.getAllShows().subscribe({

      next: (data: Show[]) => {

        this.shows = data;

        this.languages = [
          ...new Set(
            data
              .map(show => show.language)
              .filter((language): language is string => !!language)
          )
        ].sort();

        this.genres = [
          ...new Set(data.flatMap(show => show.genres || []))
        ].sort();

        this.loading = false;
        this.filterShows();

        this.cdr.markForCheck();

        console.log('Total shows:', this.shows.length);

      },

      error: (error: HttpErrorResponse) => {

        console.error('API Error:', error);

        this.errorMessage =
          'Unable to load TV shows. Please try again.';

        this.loading = false;
        this.cdr.markForCheck();

      }

    });

  }

  filterShows(): void {

    const searchValue = this.searchText.toLowerCase().trim();

    this.filteredShows = this.shows.filter(show => {

      const matchesSearch =
        show.name.toLowerCase().includes(searchValue);

      const matchesLanguage =
        this.selectedLanguage === 'all' ||
        show.language === this.selectedLanguage;

      const matchesGenre =
        this.selectedGenre === 'all' ||
        (show.genres || []).includes(this.selectedGenre);

      const rating = show.rating?.average;

      const matchesRating =
        this.selectedRating === 'all' ||
        (
          rating !== null &&
          rating !== undefined &&
          rating >= Number(this.selectedRating)
        );

      const matchesStatus =
        this.selectedStatus === 'all' ||
        show.status === this.selectedStatus;

      return matchesSearch &&
             matchesLanguage &&
             matchesGenre &&
             matchesRating &&
             matchesStatus;

    });

  }

  searchShows(): void {
    this.filterShows();
  }

  filterByLanguage(): void {
    this.filterShows();
  }

  filterByGenre(): void {
    this.filterShows();
  }

  filterByRating(): void {
    this.filterShows();
  }

  filterByStatus(): void {
    this.filterShows();
  }

  clearSearch(): void {
    this.searchText = '';
    this.filterShows();
  }

  clearFilters(): void {

    this.searchText = '';
    this.selectedLanguage = 'all';
    this.selectedGenre = 'all';
    this.selectedRating = 'all';
    this.selectedStatus = 'all';

    this.filterShows();

  }

}
