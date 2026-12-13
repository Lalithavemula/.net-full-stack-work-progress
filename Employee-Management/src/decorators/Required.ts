
const requiredProperties = new WeakMap<object, string[]>();

export function Required(
    target: object,
    propertyKey: string
): void {

    let properties = requiredProperties.get(target);

    if (!properties) {
        properties = [];
        requiredProperties.set(target, properties);
    }

    properties.push(propertyKey);
}

export function validateRequired(object: object): void {

    const properties = requiredProperties.get(
        Object.getPrototypeOf(object)
    ) || [];

    for (const property of properties) {

        const value = (object as any)[property];

        if (
            value === undefined ||
            value === null ||
            value === ""
        ) {
            throw new Error(`${property} is required`);
        }
    }

    console.log("Required property validation successful");
}
