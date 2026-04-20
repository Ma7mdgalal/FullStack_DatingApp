import { Component, OnInit } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { AppUserService } from '../Services/AppUser.service';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [RouterOutlet],
  templateUrl: './app.component.html',
  styleUrl: './app.component.css'
})
export class AppComponent implements OnInit {
  title = 'Client';
  // Constructor
  constructor(private appUserService: AppUserService) { }
  // OnInit lifecycle hook
  ngOnInit(): void {
  this.appUserService.getAllUsers().subscribe({
    next: (users) => {
      this.handleSuccess(users);
    },
    error: (error) => {
      this.handleError(error);}
  });
}
handleSuccess(response: any) {
  console.log('Success:', response);
}
handleError(error: any) {
  console.error('Error:', error);
}
}
