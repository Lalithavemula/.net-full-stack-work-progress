import { User } from "./User.js";
export class Customer extends User {
    displayRole() {
        console.log(this.name + " is a Customer");
    }
    placeOrder(productName, quantity, couponCode) {
        console.log("Product:", productName);
        console.log("Quantity:", quantity ?? 1);
        if (couponCode) {
            console.log("Coupon Code:", couponCode);
        }
        console.log("Order placed successfully");
    }
}
//# sourceMappingURL=Customer.js.map