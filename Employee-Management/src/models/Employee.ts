
import { LogClass } from "../decorators/LogClass.js";
import { LogMethod } from "../decorators/LogMethod.js";
import { Required, validateRequired } from "../decorators/Required.js";

// Interface
export interface EmployeeDetails {
    employeeId: number;
    employeeName: string;
    email: string;
    salary: number;
    isActive: boolean;
}

// Type alias
export type EmployeeRole = "Developer" | "Tester" | "HR";

// Class decorator
@LogClass
export class Employee {

    // Required properties
    @Required
    employeeId!: number;

    @Required
    employeeName!: string;

    @Required
    email!: string;

    salary: number;
    isActive: boolean;

    // Optional property
    role?: EmployeeRole;

    // Constructor
    constructor(details: EmployeeDetails) {

        this.employeeId = details.employeeId;
        this.employeeName = details.employeeName;
        this.email = details.email;
        this.salary = details.salary;
        this.isActive = details.isActive;

        validateRequired(this);
    }

    // Method decorator
    @LogMethod
    addEmployee(): void {
        console.log("Employee added:", this.employeeName);
    }

    // Method decorator
    @LogMethod
    updateSalary(newSalary: number): void {

        this.salary = newSalary;

        console.log("Salary updated:", this.salary);
    }

    displayEmployee(): void {
        console.log(this);
    }
}
