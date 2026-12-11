export class Storage {
    constructor() {
        this.items = [];
    }
    addItem(item) {
        this.items.push(item);
    }
    getItem(index) {
        return this.items[index];
    }
    getAllItems() {
        return this.items;
    }
}
//# sourceMappingURL=Storage.js.map