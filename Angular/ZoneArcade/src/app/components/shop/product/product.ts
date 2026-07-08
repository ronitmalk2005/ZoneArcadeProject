import { Component, Input } from '@angular/core';
import { Product } from '../../../clasess/product';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router'; 
import { Auth } from '../../../services/auth';
import { CartService } from '../../../services/cart';

@Component({
  selector: 'app-product',
  imports: [CommonModule],
  templateUrl: './product.html',
  styleUrl: './product.css',
})
export class product {

  @Input() product!: Product;
  constructor(private router: Router,private CartService:CartService) {}

onMoreDetails() {
  console.log('ID del producto:', this.product.productId);
  this.router.navigate(['/product', this.product.productId]);
}
 onAddToCart(product: Product) {
   const user=localStorage.getItem('username')
   if (user) {
     this.CartService.addToCart(product);
     alert('¡Product in the cart!');
  } else {
        alert('you need to login to buy');
 }
 }
}