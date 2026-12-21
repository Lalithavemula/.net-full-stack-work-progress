
import {
  Component,
  EventEmitter,
  Output,
  ViewChild,
  ElementRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule, NgForm } from '@angular/forms';

import { Appointment } from '../../models/appointment';

@Component({
  selector: 'app-appointment-form',
  imports: [CommonModule, FormsModule],
  templateUrl: './appointment-form.html',
  styleUrl: './appointment-form.css'
})
export class AppointmentForm {

  // Send appointment data to parent
  @Output() appointmentBooked =
    new EventEmitter<Omit<Appointment, 'id' | 'status'>>();

  // Access form and patient name input
  @ViewChild('appointmentForm')
  appointmentForm!: NgForm;

  @ViewChild('patientNameInput')
  patientNameInput!: ElementRef<HTMLInputElement>;

  // Patient details
  patient = {
    patientName: '',
    email: '',
    phone: '',
    age: null as number | null,
    gender: '',
    department: '',
    doctorName: '',
    appointmentDate: '',
    appointmentTime: '',
    reason: '',
    terms: false
  };

  // Department list
  departments: string[] = [
    'General Medicine',
    'Cardiology',
    'Dermatology',
    'Orthopedics',
    'Neurology'
  ];

  // Static doctor data
  doctors: { [key: string]: string[] } = {

    'General Medicine': [
      'Dr. Ravi',
      'Dr. Suresh'
    ],

    'Cardiology': [
      'Dr. Kumar',
      'Dr. Priya'
    ],

    'Dermatology': [
      'Dr. Anjali',
      'Dr. Meena'
    ],

    'Orthopedics': [
      'Dr. Ramesh',
      'Dr. Arjun'
    ],

    'Neurology': [
      'Dr. Kiran',
      'Dr. Divya'
    ]

  };

  availableDoctors: string[] = [];

  // Today's date
  today = this.getToday();

  getToday(): string {

    const date = new Date();

    const year = date.getFullYear();

    const month = String(date.getMonth() + 1).padStart(2, '0');

    const day = String(date.getDate()).padStart(2, '0');

    return `${year}-${month}-${day}`;
  }

  // Update doctors based on department
  departmentChanged() {

    this.availableDoctors =
      this.doctors[this.patient.department] || [];

    this.patient.doctorName = '';

  }

  // Submit appointment
  submitAppointment(form: NgForm) {

    if (
      form.invalid ||
      !this.patient.appointmentDate ||
      this.patient.appointmentDate < this.today
    ) {
      return;
    }

    const appointment = {

      patientName: this.patient.patientName,
      email: this.patient.email,
      phone: this.patient.phone,
      age: this.patient.age!,
      gender: this.patient.gender,
      department: this.patient.department,
      doctorName: this.patient.doctorName,
      appointmentDate: this.patient.appointmentDate,
      appointmentTime: this.patient.appointmentTime,
      reason: this.patient.reason

    };

    // Send data to parent component
    this.appointmentBooked.emit(appointment);

    // Reset form
    this.resetAppointmentForm();

  }

  // Reset form method
  resetAppointmentForm() {

    this.appointmentForm.resetForm();

    this.availableDoctors = [];

  }

  // Focus patient name input
  focusPatientName() {

    this.patientNameInput.nativeElement.focus();

  }

}
