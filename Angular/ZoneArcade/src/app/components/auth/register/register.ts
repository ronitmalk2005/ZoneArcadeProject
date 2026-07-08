import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Auth } from '../../../services/auth';

@Component({
  selector: 'app-register',
  imports: [FormsModule],
  templateUrl: './register.html',
  styleUrl: './register.css',
})
export class Register {
user = {
    Username: '',
    Email: '',
    Password: '',
    FirstName: '',
    LastName: '',
    Phone: '',
    Address: ''
  };

  constructor(private auth: Auth) {}

  onRegister() {
    this.auth.register(this.user).subscribe({
      next: (response:any) => {
        alert('User registered successfully'); // Mensaje en inglés
      },
      error: (err:any) => {
        console.error(err);
        alert('Error registering user');
      }
    });
  }
}
