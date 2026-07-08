export class Product {
    constructor(
        public productId: number,
        public productName: string,
        public categoryId: number,
        public description: string,
        public price: number,
        public stockQuantity: number,
        public imageSrc: string,
        public quantity: number = 1 // Agrega esta línea
    ) { }
}
