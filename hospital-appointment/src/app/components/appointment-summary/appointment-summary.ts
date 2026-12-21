
import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Appointment } from '../../models/appointment';

@Component({
  selector: 'app-appointment-summary',
  imports: [CommonModule],
  templateUrl: './appointment-summary.html',
  styleUrl: './appointment-summary.css'
})
export class AppointmentSummary {

  @Input() appointments: Appointment[] = [];

  get totalAppointments() {
    return this.appointments.length;
  }

  get confirmedAppointments() {
    return this.appointments.filter(
      appointment => appointment.status === 'Confirmed'
    ).length;
  }

  get cancelledAppointments() {
    return this.appointments.filter(
      appointment => appointment.status === 'Cancelled'
    ).length;
  }

}
