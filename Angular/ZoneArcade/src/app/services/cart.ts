import { Injectable, Inject, PLATFORM_ID } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { Product } from '../clasess/product';

@Injectable({ providedIn: 'root' })
export class CartService {
  private cartItems: Product[] = [];

  constructor(@Inject(PLATFORM_ID) private platformId: Object) {
    this.cartItems = this.getCartItems(); // Carga lo que ya existe
  }

  addToCart(product: Product) {
    const existingItem = this.cartItems.find(p => p.productId === product.productId);
    
    if (existingItem) {
      if (existingItem.quantity < existingItem.stockQuantity) {
        existingItem.quantity++;
      } else {
        alert('¡No hay más stock disponible!');
      }
    } else {
      // Creamos una copia del producto y le asignamos cantidad 1
      const newItem = { ...product, quantity: 1 };
      this.cartItems.push(newItem);
    }
    this.saveCart();
  }

  getCartItems(): Product[] {
    if (isPlatformBrowser(this.platformId)) {
      const savedCart = localStorage.getItem('myCart');
      return savedCart ? JSON.parse(savedCart) : [];
    }
    return [];
  }

  increaseQuantity(productId: number) {
    const item = this.cartItems.find(p => p.productId === productId);
    if (item && item.quantity < item.stockQuantity) {
      item.quantity++;
      this.saveCart();
    }
    else{
      alert('not in stock')
    }
  }

  decreaseQuantity(productId: number) {
    const item = this.cartItems.find(p => p.productId === productId);
    if (item && item.quantity > 1) {
      item.quantity--;
      this.saveCart();
    } else if (item && item.quantity === 1) {
      this.removeItem(productId);
    }
  }

  removeItem(productId: number) {
    this.cartItems = this.cartItems.filter(p => p.productId !== productId);
    this.saveCart();
        window.location.reload();

  }

  private saveCart() {
    if (isPlatformBrowser(this.platformId)) {
      localStorage.setItem('myCart', JSON.stringify(this.cartItems));
    }
  }

 // En cart.service.ts
getTotal(): number {
  // Sumamos (precio * cantidad) de cada item
  return this.cartItems.reduce((sum, item) => sum + (item.price * item.quantity), 0);
}
}