
import { Employee } from "./Employee.js";

export class Department {

    departmentId: number;
    departmentName: string;

    employees: Employee[] = [];

    constructor(
        departmentId: number,
        departmentName: string
    ) {
        this.departmentId = departmentId;
        this.departmentName = departmentName;
    }

    addEmployee(employee: Employee): void {

        this.employees.push(employee);

        console.log(
            employee.employeeName,
            "added to",
            this.departmentName
        );
    }

    displayDepartment(): void {

        console.log("Department ID:", this.departmentId);
        console.log("Department Name:", this.departmentName);
        console.log("Employees:", this.employees);
    }
}

// Default export
export default Department;
