
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class ApplicationService {

  // Stores all submitted applications
  private applications: any[] = [];

  // Generates unique application IDs
  private nextId: number = 1;

  // ADD APPLICATION
  addApplication(data: any): any {

    // Remove password fields before saving
    const {
      password,
      confirmPassword,
      ...safeAccountInformation
    } = data.accountInformation;

    // Create application without passwords
    const savedApplication = {

      id: this.nextId++,

      ...data,

      accountInformation: safeAccountInformation,

      submittedAt: new Date()

    };

    // Store application
    this.applications.push(savedApplication);

    return savedApplication;
  }

  // GET ALL APPLICATIONS
  getApplications(): any[] {

    return this.applications;

  }

  // GET APPLICATION BY ID
  getApplicationById(id: number): any {

    return this.applications.find(
      application => application.id === id
    );

  }

}
