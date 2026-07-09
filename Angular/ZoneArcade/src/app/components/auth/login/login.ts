import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms'; 
import { Auth } from '../../../services/auth'; 
import { isPlatformBrowser } from '@angular/common';
import { Inject, PLATFORM_ID } from '@angular/core';
import { log } from 'node:console';
@Component({
  selector: 'app-login',
  imports: [FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {
  username = '';
  password = '';
constructor(private auth: Auth,  @Inject(PLATFORM_ID) private platformId: Object) {}
onLogin() {

  const credentials = {
    username: this.username,
    password: this.password
  };

  this.auth.login(credentials).subscribe({

    next: (response) => {

      console.log('Login exitoso:', response);

      if(isPlatformBrowser(this.platformId)){
  localStorage.setItem('username', response.username);

   window.location.reload();
}

    },

    error: (err) => {

      console.error('Error en el login:', err);

      alert('Credenciales incorrectas');
    }

  });
}
 

}