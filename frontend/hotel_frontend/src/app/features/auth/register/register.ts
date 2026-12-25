import { Component, inject } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService, RegisterRequest } from '../../../core/services/auth';

@Component({
  imports: [ReactiveFormsModule,RouterLink],
  selector: 'app-register',
  styleUrl: './register.css',
  templateUrl: './register.html',
})
export class Register {

  private authService = inject(AuthService);
  private router = inject(Router);

  message = '';

  registerForm = new FormGroup({
    fullName: new FormControl('', Validators.required),
    email: new FormControl('', [
      Validators.required,
      Validators.email
    ]),
    phoneNumber: new FormControl('', Validators.required),
    password: new FormControl('', [
      Validators.required,
      Validators.minLength(8)
    ]),
    confirmPassword: new FormControl('', Validators.required)
  });

  handleSubmit() {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    const data = this.registerForm.getRawValue() as RegisterRequest;

    if (data.password !== data.confirmPassword) {
      this.message = 'Passwords do not match';
      return;
    }

    this.authService.register(data).subscribe({
      next: () => {
        this.message = 'Registration successful!';
        this.router.navigate(['/login']);
      },
      error: (error) => {
        this.message =
          error.error?.message || 'Registration failed';
      }
    });
  }
}