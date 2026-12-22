
import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function nameValidator(): ValidatorFn {

  return (control: AbstractControl): ValidationErrors | null => {

    const value = control.value;

    if (!value) {
      return null;
    }

    const validName = /^[A-Za-z ]+$/.test(value) && value.trim().length > 0;

    return validName ? null : { invalidName: true };
  };
}
