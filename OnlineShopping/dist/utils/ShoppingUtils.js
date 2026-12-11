export var ShoppingUtils;
(function (ShoppingUtils) {
    function calculateDiscount(price, discount) {
        return price - (price * discount / 100);
    }
    ShoppingUtils.calculateDiscount = calculateDiscount;
    function calculateTotal(price, quantity) {
        return price * quantity;
    }
    ShoppingUtils.calculateTotal = calculateTotal;
    function generateOrderId() {
        return Math.floor(Math.random() * 10000);
    }
    ShoppingUtils.generateOrderId = generateOrderId;
})(ShoppingUtils || (ShoppingUtils = {}));
//# sourceMappingURL=ShoppingUtils.js.map