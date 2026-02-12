import { Component, inject, signal, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { RouterOutlet } from '@angular/router';

interface WeatherForecast {
  date: string;
  temperatureC: number;
  temperatureF: number;
  summary: string;
}

@Component({
  selector: 'app-root',
  imports: [RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  protected readonly title = signal('MessagingApp');
  protected readonly forecasts = signal<WeatherForecast[]>([]);
  protected readonly loading = signal(false);
  protected readonly error = signal('');

  private readonly http = inject(HttpClient);

  ngOnInit(): void {
    this.loadWeather();
  }

  protected loadWeather(): void {
    this.loading.set(true);
    this.error.set('');
    this.http.get<WeatherForecast[]>('/api/WeatherForecast').subscribe({
      next: (data) => {
        this.forecasts.set(data);
        this.loading.set(false);
      },
      error: (err) => {
        this.error.set('Failed to load weather data: ' + err.message);
        this.loading.set(false);
      }
    });
  }
}
