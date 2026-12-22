
import { Component, OnInit } from '@angular/core';

import {
  FormBuilder,
  FormGroup,
  FormArray,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import { ApplicationService } from '../../services/application';

// Custom Validators
import { nameValidator } from '../../validators/name.validator';
import { emailDomainValidator } from '../../validators/email-domain.validator';
import { passwordStrengthValidator } from '../../validators/password-strength.validator';
import { passwordMatchValidator } from '../../validators/password-match.validator';
import { minimumAgeValidator } from '../../validators/age.validator';
import { usernameValidator } from '../../validators/username.validator';

@Component({
  selector: 'app-job-application',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './job-application.html',
  styleUrl: './job-application.css'
})
export class JobApplication implements OnInit {

  applicationForm!: FormGroup;

  constructor(
    private fb: FormBuilder,
    private applicationService: ApplicationService
  ) {}

  ngOnInit(): void {

    this.applicationForm = this.fb.group({

      // SECTION A: PERSONAL INFORMATION
      personalInformation: this.fb.group({

        fullName: ['', [
          Validators.required,
          Validators.minLength(3),
          nameValidator()
        ]],

        email: ['', [
          Validators.required,
          Validators.email,
          emailDomainValidator([
            'gmail.com',
            'outlook.com',
            'yahoo.com'
          ])
        ]],

        phone: ['', [
          Validators.required,
          Validators.pattern(/^[0-9]{10}$/)
        ]],

        dateOfBirth: ['', [
          Validators.required,
          minimumAgeValidator(18)
        ]],

        gender: ['', Validators.required],

        address: ['', [
          Validators.required,
          Validators.minLength(10)
        ]],

        city: ['', Validators.required],

        pinCode: ['', [
          Validators.required,
          Validators.pattern(/^[0-9]{6}$/)
        ]]

      }),

      // SECTION B: EDUCATIONAL INFORMATION
      educationalInformation: this.fb.group({

        qualification: ['', Validators.required],

        specialization: ['', Validators.required],

        collegeName: ['', Validators.required],

        graduationYear: ['', [
          Validators.required,
          Validators.pattern(/^[0-9]{4}$/),
          Validators.max(new Date().getFullYear())
        ]],

        percentage: ['', [
          Validators.required,
          Validators.min(0),
          Validators.max(100)
        ]]

      }),

      // SECTION C: PROFESSIONAL INFORMATION
      professionalInformation: this.fb.group({

        jobRole: ['', Validators.required],

        experienceType: ['Fresher', Validators.required],

        yearsOfExperience: [''],

        previousCompany: [''],

        expectedSalary: ['', [
          Validators.required,
          Validators.min(15000)
        ]],

        preferredLocation: ['', Validators.required],

        noticePeriod: ['']

      }),

      // SECTION D: ACCOUNT INFORMATION
      accountInformation: this.fb.group({

        username: ['', [
          Validators.required,
          Validators.minLength(5),
          usernameValidator()
        ]],

        password: ['', [
          Validators.required,
          passwordStrengthValidator()
        ]],

        confirmPassword: ['', Validators.required],

        terms: [false, Validators.requiredTrue]

      }, {
        validators: passwordMatchValidator()
      }),

      // SECTION E: TECHNICAL SKILLS
      skills: this.fb.array([
        this.createSkill()
      ]),

      // SECTION F: PROJECT DETAILS
      projects: this.fb.array([
        this.createProject()
      ])

    });

    this.setupExperienceValidation();
  }

  // SKILLS

  createSkill(): FormGroup {
    return this.fb.group({
      skillName: ['', Validators.required],
      proficiency: ['', Validators.required]
    });
  }

  get skills(): FormArray {
    return this.applicationForm.get('skills') as FormArray;
  }

  addSkill(): void {
    if (this.skills.length < 10) {
      this.skills.push(this.createSkill());
    }
  }

  removeSkill(index: number): void {
    if (this.skills.length > 1) {
      this.skills.removeAt(index);
    }
  }

  hasDuplicateSkills(): boolean {

    const skillNames = this.skills.controls
      .map(skill =>
        skill.get('skillName')?.value?.trim().toLowerCase()
      )
      .filter(name => !!name);

    return new Set(skillNames).size !== skillNames.length;
  }

  // PROJECTS

  createProject(): FormGroup {
    return this.fb.group({

      projectTitle: ['', Validators.required],

      technologiesUsed: ['', Validators.required],

      projectDescription: ['', [
        Validators.required,
        Validators.minLength(20)
      ]],

      githubUrl: ['', Validators.pattern(
        /^https?:\/\/(www\.)?github\.com\/[A-Za-z0-9_-]+\/[A-Za-z0-9_.-]+\/?$/
      )]

    });
  }

  get projects(): FormArray {
    return this.applicationForm.get('projects') as FormArray;
  }

  addProject(): void {
    this.projects.push(this.createProject());
  }

  removeProject(index: number): void {
    if (this.projects.length > 1) {
      this.projects.removeAt(index);
    }
  }

  // CONDITIONAL EXPERIENCE VALIDATION

  setupExperienceValidation(): void {

    this.applicationForm
      .get('professionalInformation.experienceType')
      ?.valueChanges.subscribe(value => {

        const professional = this.applicationForm.get(
          'professionalInformation'
        ) as FormGroup;

        const previousCompany =
          professional.get('previousCompany');

        const yearsOfExperience =
          professional.get('yearsOfExperience');

        const noticePeriod =
          professional.get('noticePeriod');

        if (value === 'Experienced') {

          previousCompany?.setValidators([
            Validators.required
          ]);

          yearsOfExperience?.setValidators([
            Validators.required,
            Validators.min(0.1)
          ]);

          noticePeriod?.setValidators([
            Validators.required
          ]);

        } else {

          previousCompany?.clearValidators();
          yearsOfExperience?.clearValidators();
          noticePeriod?.clearValidators();

          previousCompany?.reset('');
          yearsOfExperience?.reset('');
          noticePeriod?.reset('');

        }

        previousCompany?.updateValueAndValidity();
        yearsOfExperience?.updateValueAndValidity();
        noticePeriod?.updateValueAndValidity();

      });

  }

  // ACCESS NESTED CONTROLS

  getControl(groupName: string, controlName: string) {
    return this.applicationForm.get(groupName)?.get(controlName);
  }

  // SET VALUE

  fillSampleData(): void {

    this.applicationForm.get('personalInformation')?.setValue({

      fullName: 'Lalitha Vemula',
      email: 'lalitha@gmail.com',
      phone: '9876543210',
      dateOfBirth: '2004-05-10',
      gender: 'Female',
      address: 'Vijayawada, Andhra Pradesh',
      city: 'Vijayawada',
      pinCode: '520001'

    });

  }

  // PATCH VALUE

  updateCity(): void {

    this.applicationForm.get('personalInformation')?.patchValue({
      city: 'Guntur'
    });

  }

  // GET RAW VALUE

  viewFormData(): void {

    const data = this.applicationForm.getRawValue();

    console.log('Complete Form Data:', data);

    alert('Form data displayed in browser console. Press F12 to view.');

  }

  // RESET FORM

  resetForm(): void {

    this.applicationForm.reset();

    this.applicationForm
      .get('professionalInformation.experienceType')
      ?.setValue('Fresher');

    this.skills.clear();
    this.skills.push(this.createSkill());

    this.projects.clear();
    this.projects.push(this.createProject());

  }

  // SUBMIT FORM

  submitForm(): void {

    this.applicationForm.markAllAsTouched();

    if (
      this.applicationForm.invalid ||
      this.hasDuplicateSkills()
    ) {

      alert('Please correct all validation errors.');

      return;

    }

    const applicationData = this.applicationForm.getRawValue();

    const savedApplication =
      this.applicationService.addApplication(applicationData);

    console.log('Saved Application:', savedApplication);

    alert(
      'Application Submitted Successfully!\nApplication ID: ' +
      savedApplication.id
    );

    this.resetForm();

  }

}
