
import { Employee } from "./models/Employee.js";

import Department from "./models/Department.js";

import Manager from "./models/Manager.js";

import EmployeeService from "./services/EmployeeService.js";

// Create EmployeeService object
const employeeService = new EmployeeService();

// Create employee 1
const employee1 = new Employee({
    employeeId: 101,
    employeeName: "Ravi",
    email: "ravi@gmail.com",
    salary: 25000,
    isActive: true
});

// Create employee 2
const employee2 = new Employee({
    employeeId: 102,
    employeeName: "Priya",
    email: "priya@gmail.com",
    salary: 30000,
    isActive: true
});

// Assign employee roles
employee1.role = "Developer";
employee2.role = "HR";

// Add employees
employeeService.addEmployee(employee1);
employeeService.addEmployee(employee2);

// Display all employees
console.log("\n----- Employee List -----");

console.log(employeeService.getAllEmployees());

// Update salary
console.log("\n----- Update Salary -----");

employeeService.updateSalary(101, 35000);

// Create Department
const department = new Department(1, "IT");

// Add employees to department
department.addEmployee(employee1);
department.addEmployee(employee2);

// Display department
console.log("\n----- Department Details -----");

department.displayDepartment();

// Create Manager
const manager = new Manager(
    501,
    "Suresh",
    "IT"
);

// Display manager
console.log("\n----- Manager Details -----");

manager.displayManager();

// Update employee status
employeeService.updateStatus(102, "Inactive");

// Find employee
console.log("\n----- Find Employee -----");

console.log(employeeService.findEmployee(101));

// Delete employee
console.log("\n----- Delete Employee -----");

employeeService.deleteEmployee(102);

// Display final employee list
console.log("\n----- Final Employee List -----");

console.log(employeeService.getAllEmployees());
