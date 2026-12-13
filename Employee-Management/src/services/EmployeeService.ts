
import { Employee } from "../models/Employee.js";

// Type alias with union type
export type EmployeeStatus = "Active" | "Inactive";

export class EmployeeService {

    // Array of Employee objects
    employees: Employee[] = [];

    // Add employee
    addEmployee(employee: Employee): void {

        this.employees.push(employee);

        console.log("Employee successfully added");
    }

    // Display employees
    getAllEmployees(): Employee[] {

        return this.employees;
    }

    // Find employee
    findEmployee(id: number): Employee | undefined {

        return this.employees.find(
            employee => employee.employeeId === id
        );
    }

    // Update salary
    updateSalary(id: number, salary: number): void {

        const employee = this.findEmployee(id);

        if (employee) {

            employee.updateSalary(salary);

        } else {

            console.log("Employee not found");
        }
    }

    // Delete employee
    deleteEmployee(id: number): void {

        this.employees = this.employees.filter(
            employee => employee.employeeId !== id
        );

        console.log("Employee deleted successfully");
    }

    // Update employee status
    updateStatus(
        id: number,
        status: EmployeeStatus
    ): void {

        const employee = this.findEmployee(id);

        if (employee) {

            employee.isActive = status === "Active";

            console.log("Employee status updated");

        } else {

            console.log("Employee not found");
        }
    }
}

// Default export
export default EmployeeService;
