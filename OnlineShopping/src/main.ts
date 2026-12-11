
import { Admin } from "./models/Admin.js";
import { Customer } from "./models/Customer.js";
import { Product } from "./models/Product.js";
import { Storage } from "./generics/Storage.js";
import { ShoppingUtils } from "./utils/ShoppingUtils.js";

// 1. Create Admin object
let admin = new Admin(1, "Lalitha", "admin@gmail.com");

admin.login();
admin.displayRole();

// Admin product operations
admin.addProduct();
admin.updateProduct();
admin.deleteProduct();

console.log("----------------------------");

// 2. Create Customer object
let customer = new Customer(2, "Sai", "sai@gmail.com");

customer.login();
customer.displayRole();

// 3. Method Overloading
customer.placeOrder("Laptop");

customer.placeOrder("Mobile", 2);

customer.placeOrder("Headphones", 1, "SAVE10");

console.log("----------------------------");

// 4. Create Product object
let product1 = new Product(101, "Laptop", 50000);

product1.displayProduct();

// Update product details
product1.setProductName("HP Laptop");
product1.setPrice(55000);

product1.displayProduct();

// Check negative price
product1.setPrice(-100);

console.log("----------------------------");

// 5. Generic Storage - Products
let productStorage = new Storage<Product>();

productStorage.addItem(product1);

console.log("Product:", productStorage.getItem(0));
console.log("All Products:", productStorage.getAllItems());

console.log("----------------------------");

// 6. Generic Storage - Customers
let customerStorage = new Storage<Customer>();

customerStorage.addItem(customer);

console.log("Customer:", customerStorage.getItem(0));
console.log("All Customers:", customerStorage.getAllItems());

console.log("----------------------------");

// 7. Generic Storage - Orders
interface Order {
    orderId: number;
    productName: string;
    quantity: number;
}

let orderStorage = new Storage<Order>();

let order: Order = {
    orderId: ShoppingUtils.generateOrderId(),
    productName: "Laptop",
    quantity: 2
};

orderStorage.addItem(order);

console.log("Order:", orderStorage.getItem(0));
console.log("All Orders:", orderStorage.getAllItems());

console.log("----------------------------");

// 8. Namespace methods
let total = ShoppingUtils.calculateTotal(50000, 2);

console.log("Total Amount:", total);

let discountPrice = ShoppingUtils.calculateDiscount(total, 10);

console.log("Price after 10% discount:", discountPrice);
