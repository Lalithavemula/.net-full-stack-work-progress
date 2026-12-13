
export class Manager {

    managerId: number;
    managerName: string;
    departmentName: string;

    constructor(
        managerId: number,
        managerName: string,
        departmentName: string
    ) {
        this.managerId = managerId;
        this.managerName = managerName;
        this.departmentName = departmentName;
    }

    displayManager(): void {

        console.log("Manager ID:", this.managerId);
        console.log("Manager Name:", this.managerName);
        console.log("Department:", this.departmentName);
    }
}

// Default export
export default Manager;
