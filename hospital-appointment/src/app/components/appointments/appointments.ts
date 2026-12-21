
import { Component, ViewChild } from '@angular/core';
import { CommonModule } from '@angular/common';

import { Appointment } from '../../models/appointment';

import { AppointmentForm } from
  '../appointment-form/appointment-form';

import { AppointmentList } from
  '../appointment-list/appointment-list';

import { AppointmentSummary } from
  '../appointment-summary/appointment-summary';

@Component({
  selector: 'app-appointments',
  imports: [
    CommonModule,
    AppointmentForm,
    AppointmentList,
    AppointmentSummary
  ],
  templateUrl: './appointments.html',
  styleUrl: './appointments.css'
})
export class Appointments {

  // Access Appointment Form component
  @ViewChild(AppointmentForm)
  appointmentForm!: AppointmentForm;

  // Store appointment information
  appointments: Appointment[] = [];

  // Generate appointment ID
  nextId = 1;

  // Receive new appointment from form
  addAppointment(
    appointment: Omit<Appointment, 'id' | 'status'>
  ) {

    const newAppointment: Appointment = {

      id: this.nextId++,

      ...appointment,

      status: 'Confirmed'

    };

    this.appointments = [
      ...this.appointments,
      newAppointment
    ];

    alert('Appointment booked successfully!');

  }

  // Cancel appointment
  cancelAppointment(id: number) {

    this.appointments = this.appointments.map(appointment => {

      if (appointment.id === id) {

        return {
          ...appointment,
          status: 'Cancelled' as const
        };

      }

      return appointment;

    });

  }

  // Clear child form
  clearForm() {

    this.appointmentForm.resetAppointmentForm();

  }

  // Focus patient name
  focusPatientName() {

    this.appointmentForm.focusPatientName();

  }

}
