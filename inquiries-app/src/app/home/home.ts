import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-home',
  imports: [
    RouterLink,
    MatIconModule,
    MatButtonModule,
    MatCardModule
  ],
  templateUrl: './home.html',
  styleUrl: './home.scss'
})
export class Home {

}
