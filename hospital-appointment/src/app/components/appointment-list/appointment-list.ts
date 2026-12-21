import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { Appointment } from '../../models/appointment';
import { AppointmentCard } from '../appointment-card/appointment-card';

@Component({
  selector: 'app-appointment-list',
  imports: [CommonModule, FormsModule, AppointmentCard],
  templateUrl: './appointment-list.html',
  styleUrl: './appointment-list.css'
})
export class AppointmentList {

  @Input() appointments: Appointment[] = [];

  @Output() cancelAppointment = new EventEmitter<number>();

  searchName = '';
  selectedDepartment = '';

  get departments(): string[] {
    return [...new Set(this.appointments.map(a => a.department))];
  }

  get filteredAppointments(): Appointment[] {
    return this.appointments.filter(appointment => {

      const nameMatch = appointment.patientName
        .toLowerCase()
        .includes(this.searchName.toLowerCase());

      const departmentMatch =
        this.selectedDepartment === '' ||
        appointment.department === this.selectedDepartment;

      return nameMatch && departmentMatch;
    });
  }

  forwardCancellation(id: number) {
    this.cancelAppointment.emit(id);
  }
}