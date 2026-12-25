import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { map, Observable } from 'rxjs';
export const API_BASE_URL = '/api';
export interface Hotel { hotelId?: string|number; name: string; description?: string; address?: string; city?: string; }
@Injectable({providedIn:'root'}) export class HotelService { private http=inject(HttpClient); readonly baseUrl=API_BASE_URL; getHotels():Observable<Hotel[]> { return this.http.get<Hotel[]|{hotels?:Hotel[];data?:Hotel[]}>(`${API_BASE_URL}/Hotels`).pipe(map(r=>Array.isArray(r)?r:r.hotels??r.data??[])); } }
