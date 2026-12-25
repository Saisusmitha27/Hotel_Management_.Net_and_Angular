import { Component, inject, signal } from '@angular/core';
import { Hotel, HotelService } from '../../../hotel.service';

@Component({
  imports: [],
  selector: 'app-hotel-list',
  styleUrl: './hotel-list.css',
  templateUrl: './hotel-list.html',
})
export class HotelList {
  private readonly hotelService = inject(HotelService);
  readonly hotels = signal<Hotel[]>([]);
  readonly loading = signal(true);
  readonly error = signal('');

  constructor() {
    this.hotelService.getHotels().subscribe({
      next: hotels => { this.hotels.set(hotels); this.loading.set(false); },
      error: () => { this.error.set('Unable to load hotels. Please try again later.'); this.loading.set(false); },
    });
  }
}
