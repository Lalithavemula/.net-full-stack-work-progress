import { User } from "./User.js";
export class Admin extends User {
    displayRole() {
        console.log(this.name + " is an Admin");
    }
    addProduct() {
        console.log("Admin added a product");
    }
    updateProduct() {
        console.log("Admin updated a product");
    }
    deleteProduct() {
        console.log("Admin deleted a product");
    }
}
//# sourceMappingURL=Admin.js.map