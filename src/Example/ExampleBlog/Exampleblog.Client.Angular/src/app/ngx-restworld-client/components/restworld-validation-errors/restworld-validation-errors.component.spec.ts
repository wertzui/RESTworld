import { Component } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { Property, PropertyType } from '@wertzui/ngx-hal-client';

import { RestWorldValidationErrorsComponent } from './restworld-validation-errors.component';

@Component({
  imports: [ReactiveFormsModule, RestWorldValidationErrorsComponent],
  template: `
    <form [formGroup]="form">
      <rw-validation-errors [form]="form"></rw-validation-errors>
      <rw-validation-errors [property]="property"></rw-validation-errors>
    </form>`
})
class HostComponent {
  public readonly control = new FormControl('');
  public readonly form = new FormGroup({ name: this.control });
  public readonly property = { name: 'name', prompt: 'Name', type: PropertyType.Text } as Property<any, string, string>;
}

describe('RestWorldValidationErrorsComponent', () => {
  let fixture: ComponentFixture<HostComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({ imports: [HostComponent] }).compileComponents();

    fixture = TestBed.createComponent(HostComponent);
    fixture.detectChanges();
  });

  const messages = () => Array.from((fixture.nativeElement as HTMLElement).querySelectorAll('p-message')).map(e => e.textContent?.trim());

  it('should create', () => {
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('should display errors which are set in code on a touched control', () => {
    fixture.componentInstance.control.setErrors({ remote: 'Remote error' });
    fixture.componentInstance.control.markAsTouched();
    fixture.detectChanges();

    expect(messages()).toEqual(['Remote error']);
  });

  it('should not display errors on an untouched control', () => {
    fixture.componentInstance.control.setErrors({ remote: 'Remote error' });
    fixture.detectChanges();

    expect(messages()).toEqual([]);
  });

  it('should display errors which are set in code on the form', () => {
    fixture.componentInstance.form.setErrors({ remote: 'Form error' });
    fixture.componentInstance.control.markAsTouched();
    fixture.detectChanges();

    expect(messages()).toEqual(['Form error']);
  });
});
