export function LogMethod(target:object, propertyKey:string, descriptor: PropertyDescriptor): void{
    const originalMethod = descriptor.value;
    descriptor.value = function(...args: any[]){
       console.log(`Method ${propertyKey} is executed`);
        return originalMethod.apply(this, args);
    };
}
