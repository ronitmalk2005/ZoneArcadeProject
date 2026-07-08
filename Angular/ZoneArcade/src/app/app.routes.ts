import { Routes } from '@angular/router';
import { HomePage } from './components/layout/home-page/home-page';
import { Login } from './components/auth/login/login';
import { Register } from './components/auth/register/register';
import { ProductDetail } from './components/shop/product-detail/product-detail';
import { Cart } from './components/shop/cart/cart';
import { AdminDashboard } from './components/admin/admin-dashboard/admin-dashboard';
import { Error } from './components/layout/error/error';
import { ProductList } from './components/shop/product-list/product-list';

export const routes: Routes = [


{path:'',component: HomePage},
{path:'login',component: Login},
{path:'register',component: Register},
{path:'products',component: ProductList},
{path:'product/:id',component: ProductDetail},
{path:'cart',component: Cart},
{path:'admin',component: AdminDashboard},
{path:'**',component: Error},


];
