import { Component, OnInit } from '@angular/core';
import { ProductService } from '../../../services/product';
import { CommonModule } from '@angular/common';
import { ChangeDetectorRef } from '@angular/core';
import { product } from '../product/product';

@Component({
  selector: 'app-product-list',
  imports: [CommonModule, product],
  templateUrl: './product-list.html',
  styleUrl: './product-list.css',
})
export class ProductList implements OnInit{
products: any[] = []; 
constructor(
  private productService: ProductService,
  private cdr: ChangeDetectorRef
) { }
  ngOnInit(): void {
    this.productService.getProducts().subscribe(data => {
      this.products = data;
      this.cdr.detectChanges();
      console.log(this.products); 
      
})}
}