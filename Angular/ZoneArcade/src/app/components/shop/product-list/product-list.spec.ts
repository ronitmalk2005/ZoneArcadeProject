import { Component, OnInit } from '@angular/core';
import { ProductService } from '../../../services/product';
import { Product } from '../../../clasess/product';

@Component({
  selector: 'app-product-list',
  standalone: true,
  templateUrl: './product-list.html',
  styleUrls: ['./product-list.css']
})
export class ProductListComponent implements OnInit {
  products: Product[] = []; // Aquí guardaremos los productos

  constructor(private productService: ProductService) {}

  ngOnInit(): void {
    // Aquí llamamos a la API
    this.productService.getProducts().subscribe({
      next: (data) => {
        this.products = data;
        console.log('Productos cargados:', this.products);
      },
      error: (err) => console.error('Error al cargar productos:', err)
    });
  }
}