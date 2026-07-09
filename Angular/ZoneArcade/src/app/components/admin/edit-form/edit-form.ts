import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { AdminService } from '../../../services/admin'; // Ajusta tu ruta
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-edit-form',
  templateUrl: './edit-form.html',
  imports: [CommonModule, ReactiveFormsModule],
  styleUrls: ['./edit-form.css'],
})
export class EditForm implements OnInit {
  editForm: FormGroup;
  productId: number=0;

  constructor(
    private fb: FormBuilder,
    private adminService: AdminService,
    private route: ActivatedRoute,
    private router: Router
  ) {
    this.editForm = this.fb.group({
      productId: [0],
      productName: ['', Validators.required],
      price: [0, Validators.required],
      stockQuantity: [0, Validators.required],
      description: [''],
      imageSrc: [''],
      categoryId: [1],
      categoryName: ['']
    });
  }

  ngOnInit() {
    // 1. Obtener el ID de la URL
    this.productId = Number(this.route.snapshot.paramMap.get('id'));
    
    // 2. Cargar los datos del producto para llenar el formulario
    this.adminService.getProductById(this.productId).subscribe(product => {
      this.editForm.patchValue(product);
    });
  }

  updateProduct() {
    if (this.editForm.valid) {
      this.adminService.updateProduct(this.editForm.value).subscribe(() => {
        alert('Product updated successfully');
        this.router.navigate(['/admin']);
      });
    }
  }
}