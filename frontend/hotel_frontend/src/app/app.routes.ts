
import { Routes } from '@angular/router';

import { HotelList } from './features/hotels/hotel-list/hotel-list';

export const routes: Routes = [
  {
    path: '',
    component: HotelList
  },
  {
    path: 'login',
    loadChildren: () =>
      import('./features/auth/auth.routes')
        .then(m => m.AUTH_ROUTES)
  },
  {
    path: '**',
    redirectTo: ''
  }
];
