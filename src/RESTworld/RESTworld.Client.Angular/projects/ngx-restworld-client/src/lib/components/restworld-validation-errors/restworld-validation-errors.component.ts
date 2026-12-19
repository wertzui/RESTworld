import { Component, DoCheck, computed, effect, inject, input, signal } from '@angular/core';
import { AbstractControl, FormGroup, FormGroupDirective } from '@angular/forms';
import { Property, PropertyType, SimpleValue } from '@wertzui/ngx-hal-client';
import { MessageModule } from 'primeng/message';

/**
 * Displays validation errors either for one property or for a whole form.
 * If a property is given, only the validation errors for this property will be displayed.
 * If a form is given, all validation errors for all properties will be displayed.
 * Errors are only displayed when the control is touched.
 * @example
 * <rw-validation-errors [property]="property"></rw-validation-errors>
 * <rw-validation-errors [form]="form"></rw-validation-errors>
 */
@Component({
    selector: 'rw-validation-errors',
    templateUrl: './restworld-validation-errors.component.html',
    styleUrls: ['./restworld-validation-errors.component.css'],
    standalone: true,
    imports: [MessageModule]
})
export class RestWorldValidationErrorsComponent<T extends { [K in keyof T]: AbstractControl<any, any>; }> implements DoCheck {
    private readonly _formGroupDirective = inject(FormGroupDirective, { optional: true });
    private readonly _directiveForm = signal<FormGroup | undefined>(this._formGroupDirective?.form);
    // Bumped on every event of the observed controls, because the state of a control is not reactive on its own.
    private readonly _controlChanged = signal(0);

    /**
     * The form to display the validation errors for.
     * Either set this or the property input.
     */
    public readonly form = input<FormGroup<T>>();
    public readonly name = computed(() => this.property()?.name ?? null);
    public readonly prompt = computed(() => this.property()?.prompt ?? this.name() ?? null);
    /**
     * The property to display the validation errors for.
     * Either set this or the form input.
     */
    public readonly property = input<Property<SimpleValue, string, string>>();

    private readonly _propertyControl = computed(() => {
        const name = this.name();
        const property = this.property();

        return property && property.type !== PropertyType.Hidden && name !== null
            ? this._directiveForm()?.get(name) ?? undefined
            : undefined;
    });

    /**
     * The messages for the property.
     */
    public readonly propertyMessages = computed(() => {
        this._controlChanged();
        const control = this._propertyControl();
        const prompt = this.prompt();

        if (!control?.touched || !control.errors)
            return [];

        const errors = control.errors;
        const messages: string[] = [];

        if (errors['required'])
            messages.push(`The field '${prompt}' is required.`);
        if (errors['email'])
            messages.push(`'${prompt}' must be a valid email address.`);
        if (errors['min'])
            messages.push(`'${prompt}' must be greater than or equal to ${errors['min'].min}.`);
        if (errors['max'])
            messages.push(`'${prompt}' must be smaller than or equal to ${errors['max'].max}.`);
        if (errors['minlength'])
            messages.push(`The length of '${prompt}' must be equal or greater than or equal to ${errors['minlength'].requiredLength}.`);
        if (errors['maxlength'])
            messages.push(`The length of '${prompt}' must be shorter than or equal to ${errors['maxlength'].requiredLength}.`);
        if (errors['pattern'])
            messages.push(`The value for '${prompt}' does not match the pattern ${errors['pattern'].requiredPattern}.`);
        if (errors['remote'])
            messages.push(...RestWorldValidationErrorsComponent.getRemoteMessages(errors['remote']));

        return messages;
    });

    /**
     * The messages for the form itself.
     */
    public readonly formMessages = computed(() => {
        this._controlChanged();
        const form = this.form();

        return form?.touched && form.errors?.['remote']
            ? RestWorldValidationErrorsComponent.getRemoteMessages(form.errors['remote'])
            : [];
    });

    constructor() {
        effect(onCleanup => {
            const subscriptions = [this._propertyControl(), this.form()]
                .filter(control => control !== undefined)
                .map(control => control.events.subscribe(() => this._controlChanged.update(version => version + 1)));

            onCleanup(() => subscriptions.forEach(subscription => subscription.unsubscribe()));
        });
    }

    public ngDoCheck(): void {
        // The FormGroupDirective is not reactive, so a replaced form has to be picked up manually.
        const form = this._formGroupDirective?.form;
        if (form !== this._directiveForm())
            this._directiveForm.set(form);
    }

    private static getRemoteMessages(remote: unknown): string[] {
        return (Array.isArray(remote) ? remote : [remote]).map(String);
    }
}
