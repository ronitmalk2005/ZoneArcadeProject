import { Component, OnInit } from '@angular/core';
import { Product } from '../../../clasess/product';
import { CommonModule } from '@angular/common';
import { CartService } from '../../../services/cart';

@Component({
  selector: 'app-cart',
  imports: [CommonModule],
  templateUrl: './cart.html',
  styleUrl: './cart.css',
})
export class Cart implements OnInit {
  items: Product[] = [];
total: number = 0; // <--- Esta es la variable
  constructor(public cartService: CartService) {}

  ngOnInit() {
    this.updateCart();
  }
updateCart(){
  this.items = this.cartService.getCartItems();
    this.total = this.cartService.getTotal();
}
  increase(productId: number) {
    this.cartService.increaseQuantity(productId);
    this.updateCart();
  }

decrease(productId: number) {
    this.cartService.decreaseQuantity(productId);
    this.updateCart();
}
  removeItem(productId: number) {
    this.cartService.removeItem(productId);
    this.updateCart();
}}