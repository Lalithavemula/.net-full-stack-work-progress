
import {
  Component,
  OnInit,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';

import { ActivatedRoute, RouterLink } from '@angular/router';

import { HttpErrorResponse } from '@angular/common/http';

import { ShowService } from '../../services/show';

import { Show } from '../../models/show';

import { RuntimeFormatPipe } from '../../pipes/runtime-format-pipe';

import { RatingStatusPipe } from '../../pipes/rating-status-pipe';

import { GenreFormatPipe } from '../../pipes/genre-format-pipe';

import { ShowStatusPipe } from '../../pipes/show-status-pipe';

import { ShortDescriptionPipe } from '../../pipes/short-description-pipe';

@Component({
  selector: 'app-show-details',
  standalone: true,
  imports: [
    CommonModule,
    RouterLink,
    RuntimeFormatPipe,
    RatingStatusPipe,
    GenreFormatPipe,
    ShowStatusPipe,
    ShortDescriptionPipe
  ],
  templateUrl: './show-details.html',
  styleUrl: './show-details.css'
})
export class ShowDetails implements OnInit {

  show: Show | null = null;

  loading = false;

  errorMessage = '';

  constructor(
    private route: ActivatedRoute,
    private showService: ShowService,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {

    const id = Number(this.route.snapshot.paramMap.get('id'));

    if (Number.isNaN(id) || id <= 0) {

      this.errorMessage = 'Invalid TV show ID.';

      return;
    }

    this.getShowDetails(id);
  }

  getShowDetails(id: number): void {

    this.loading = true;

    this.errorMessage = '';

    console.log('Show details API request started. ID:', id);

    this.showService.getShowById(id).subscribe({

      next: (data: Show) => {

        console.log('Show details received:', data);

        this.show = data;

        this.loading = false;

        this.cdr.markForCheck();

      },

      error: (error: HttpErrorResponse) => {

        console.error('Show details API error:', error);

        this.errorMessage = 'Unable to load show details.';

        this.loading = false;

        this.cdr.markForCheck();

      }

    });

  }

}
