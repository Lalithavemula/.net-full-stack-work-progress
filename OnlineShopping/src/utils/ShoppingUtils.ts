export namespace ShoppingUtils {

    export function calculateDiscount(price: number, discount: number): number {
        return price - (price * discount / 100);
    }

    export function calculateTotal(price: number, quantity: number): number {
        return price * quantity;
    }

    export function generateOrderId(): number {
        return Math.floor(Math.random() * 10000);
    }
}