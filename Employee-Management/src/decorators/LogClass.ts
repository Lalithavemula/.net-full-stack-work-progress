export function LogClass(target:Function):void{
    console.log("class decorator executed");
    console.log("class name:", target.name);
}