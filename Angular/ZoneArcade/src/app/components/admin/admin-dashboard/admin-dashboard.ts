import { Component, OnInit } from '@angular/core';
import { AdminService } from '../../../services/admin';
import { RouterLink } from "@angular/router";
import { CommonModule } from '@angular/common';
@Component({
  selector: 'app-admin-dashboard',
  imports: [RouterLink, CommonModule],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css',
})
export class AdminDashboard implements OnInit {
  products: any[] = [];

  constructor(private adminService: AdminService) {}

  ngOnInit() {
    this.loadProducts();
  }

  loadProducts() {
console.log("Intentando cargar productos...");
    this.adminService.getAll().subscribe((data: any) => {
      console.log("Productos recibidos:", data);
      this.products = data;
    });
  }

 delete(productId: number) {
  if (confirm('Are you sure you want to delete this product?')) {
    this.adminService.deleteProduct(productId).subscribe(() => {
      // Filtramos el producto borrado de la lista actual para actualizar la tabla
      this.products = this.products.filter(p => p.productId !== productId);
    });
  
    }
  }
}