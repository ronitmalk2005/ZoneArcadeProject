import { ChangeDetectorRef, Component, OnInit } from '@angular/core'; // Elimina ChangeDetectorRef de aquí
import { ActivatedRoute } from '@angular/router';
import { ProductService } from '../../../services/product';
import { Product } from '../../../clasess/product';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button'; 
import { Location } from '@angular/common'; 

@Component({
  selector: 'app-product-detail',
  imports: [CommonModule, MatCardModule, MatButtonModule],
  templateUrl: './product-detail.html',
  styleUrl: './product-detail.css',
})
export class ProductDetail implements OnInit {
product: any = null;
id: number =0;
  constructor(
    private route: ActivatedRoute,
    private productService: ProductService,
    private location: Location ,
     private cd: ChangeDetectorRef
  ) {}

ngOnInit() {
  // En lugar de usar snapshot (que es estático), nos suscribimos al cambio de la URL
  this.route.paramMap.subscribe(params => {
    this.id = Number(params.get('id'));
    console.log('Navegación detectada al ID:', this.id);

  });  
    if (this.id) {
      this.productService.getProductById(this.id).subscribe( data => {
  
          this.product = data;
          this.cd.detectChanges();
        }
      );
    }

}

  goBack(): void {
    this.location.back();
  }
}