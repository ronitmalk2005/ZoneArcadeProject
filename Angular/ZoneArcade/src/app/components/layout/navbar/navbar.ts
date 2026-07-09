import { Component } from '@angular/core';
import { RouterLink } from "@angular/router";
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { RouterModule } from '@angular/router';
import { isPlatformBrowser, NgIf } from '@angular/common';
import {  Inject, PLATFORM_ID } from '@angular/core';

@Component({
  selector: 'app-navbar',
  imports: [RouterLink,MatToolbarModule,
    MatButtonModule,
    RouterModule,NgIf],
  templateUrl: './navbar.html',
  styleUrl: './navbar.css',
})
export class Navbar {

  username:string = 'Guest';
  isadmin:boolean = true;
  constructor(
    @Inject(PLATFORM_ID) private platformId: Object
  ){}

  ngOnInit(){

    if(isPlatformBrowser(this.platformId)){

      const savedUser = localStorage.getItem('username');

      if(savedUser){
        this.username = savedUser;
      }

    }
  }
  isAdmin(): boolean {
  const user = localStorage.getItem('username'); 
  return user === 'pro'; 
}
  logout(){
    localStorage.clear();
    window.location.reload();
  }
}