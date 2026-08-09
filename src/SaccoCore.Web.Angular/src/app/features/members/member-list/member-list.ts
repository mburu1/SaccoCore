import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Members } from '../members';
import { Member } from '../member.model';
import { extractErrorMessages } from '../../../core/utils/http-error.util';

@Component({
  selector: 'app-member-list',
  imports: [ReactiveFormsModule],
  templateUrl: './member-list.html',
  styleUrl: './member-list.scss',
})
export class MemberList {
  private readonly fb = inject(FormBuilder);
  private readonly membersService = inject(Members);

  protected readonly registerForm = this.fb.nonNullable.group({
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    nationalId: ['', Validators.required],
    phoneNumber: ['', Validators.required],
    email: [''],
    dateOfBirth: ['', Validators.required],
  });

  protected readonly lookupForm = this.fb.nonNullable.group({
    memberId: ['', Validators.required],
  });

  protected readonly registering = signal(false);
  protected readonly registerErrors = signal<string[]>([]);
  protected readonly registeredMemberId = signal<string | null>(null);

  protected readonly lookingUp = signal(false);
  protected readonly lookupErrors = signal<string[]>([]);
  protected readonly foundMember = signal<Member | null>(null);

  protected register(): void {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    const value = this.registerForm.getRawValue();
    this.registering.set(true);
    this.registerErrors.set([]);
    this.registeredMemberId.set(null);

    this.membersService
      .create({
        firstName: value.firstName,
        lastName: value.lastName,
        nationalId: value.nationalId,
        phoneNumber: value.phoneNumber,
        email: value.email || null,
        dateOfBirth: value.dateOfBirth,
      })
      .subscribe({
        next: (id) => {
          this.registeredMemberId.set(id);
          this.registerForm.reset();
          this.registering.set(false);
        },
        error: (error) => {
          this.registerErrors.set(extractErrorMessages(error));
          this.registering.set(false);
        },
      });
  }

  protected lookup(): void {
    if (this.lookupForm.invalid) {
      this.lookupForm.markAllAsTouched();
      return;
    }

    const { memberId } = this.lookupForm.getRawValue();
    this.lookingUp.set(true);
    this.lookupErrors.set([]);
    this.foundMember.set(null);

    this.membersService.getById(memberId).subscribe({
      next: (member) => {
        this.foundMember.set(member);
        this.lookingUp.set(false);
      },
      error: (error) => {
        this.lookupErrors.set(extractErrorMessages(error));
        this.lookingUp.set(false);
      },
    });
  }
}
