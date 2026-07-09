import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { AdminService } from '../../../services/admin';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule } from '@angular/forms'; // <--- Import this
@Component({
  selector: 'app-product-form',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './product-form.html',
  styleUrl: './product-form.css',
})
export class ProductForm implements OnInit {
  productForm: FormGroup;

  constructor(private fb: FormBuilder, private adminService: AdminService, private router: Router) {
    this.productForm = this.fb.group({
      productName: ['', Validators.required],
      categoryId: [1], // Valor por defecto necesario para el DTO
      categoryName: ['General'], // Valor por defecto
      description: [''],
      price: [0, Validators.required],
      stockQuantity: [0, Validators.required],
    imageSrc: ['']
});
  }
  ngOnInit(): void {
  }

  saveProduct() {
    if (this.productForm.valid) {
      this.adminService.addProduct(this.productForm.value).subscribe(() => {
        this.router.navigate(['/admin']); // Volver al dashboard al guardar
      });
    }
  }
}
