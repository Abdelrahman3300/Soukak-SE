document.addEventListener('DOMContentLoaded', () => {
    // --- 1. Helper Functions for Validation UI ---

    /**
     * Displays an error message and styles the input field as invalid.
     * @param {HTMLElement} element The input element with the error.
     * @param {string} message The error message to display.
     */
    const setError = (element, message) => {
        // For checkboxes, target the parent element for styling
        const targetElement = element.type === 'checkbox' ? element.parentElement : element;
        const inputGroup = targetElement.parentElement;
        let errorDisplay = inputGroup.querySelector('.error-message');

        targetElement.style.borderColor = 'red';

        // Create the error message element if it doesn't exist
        if (!errorDisplay) {
            errorDisplay = document.createElement('div');
            errorDisplay.classList.add('error-message');
            errorDisplay.style.color = 'red';
            errorDisplay.style.fontSize = '12px';
            errorDisplay.style.marginTop = '5px';
            inputGroup.appendChild(errorDisplay);
        }
        errorDisplay.innerText = message;
    };

    /**
     * Clears error messages and styles the input field as valid.
     * @param {HTMLElement} element The input element to mark as successful.
     */
    const setSuccess = (element) => {
        const targetElement = element.type === 'checkbox' ? element.parentElement : element;
        const inputGroup = targetElement.parentElement;
        const errorDisplay = inputGroup.querySelector('.error-message');

        targetElement.style.borderColor = 'green';

        // Remove the error message if it exists
        if (errorDisplay) {
            errorDisplay.remove();
        }
    };

    /**
     * Validates an email string format using a regular expression.
     * @param {string} email The email string to validate.
     * @returns {boolean} True if the email format is valid, false otherwise.
     */
    const isValidEmail = (email) => {
        const re = /^(([^<>()[\]\\.,;:\s@"]+(\.[^<>()[\]\\.,;:\s@"]+)*)|(".+"))@((\[[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\.[0-9]{1,3}\])|(([a-zA-Z\-0-9]+\.)+[a-zA-Z]{2,}))$/;
        return re.test(String(email).toLowerCase());
    };


    // --- 2. Core Validation Logic ---

    /**
     * Validates a single input element based on its ID and rules.
     * @param {HTMLElement} input The input element to validate.
     * @returns {boolean} True if validation passes, false otherwise.
     */
    const validateInput = (input) => {
        let isValid = false;
        // Use a switch statement to apply rules based on the input's ID
        switch (input.id) {
            case 'email':
                if (input.value.trim() === '') {
                    setError(input, 'Email is required.');
                } else if (!isValidEmail(input.value)) {
                    setError(input, 'Provide a valid email address.');
                } else {
                    setSuccess(input);
                    isValid = true;
                }
                break;

            case 'password':
                if (input.value.trim() === '') {
                    setError(input, 'Password is required.');
                } else if (input.value.length < 8) {
                    setError(input, 'Password must be at least 8 characters.');
                } else {
                    setSuccess(input);
                    isValid = true;
                }
                // Also re-validate the confirm password field if the user changes the password
                const confirmPass = document.getElementById('confirm-password');
                if (confirmPass && confirmPass.value.trim() !== '') {
                    validateInput(confirmPass);
                }
                break;

            case 'confirm-password':
                const password = document.getElementById('password');
                if (input.value.trim() === '') {
                    setError(input, 'Please confirm your password.');
                } else if (input.value !== password.value) {
                    setError(input, 'Passwords do not match.');
                } else {
                    setSuccess(input);
                    isValid = true;
                }
                break;

            case 'phone':
                if (input.value.trim() === '') {
                    setError(input, 'Phone number is required.');
                } else if (!/^01[0125]\d{8}$/.test(input.value.trim())) {
                    setError(input, 'Please enter a valid 11-digit Egyptian phone number.');
                } else {
                    setSuccess(input);
                    isValid = true;
                }
                break;

            case 'store-id':
                if (input.value.trim() === '') {
                    setError(input, 'Store ID is required.');
                } else if (!/^\d{5}$/.test(input.value.trim())) {
                    setError(input, 'Tax Number must be exactly 5 digits.');
                } else {
                    setSuccess(input);
                    isValid = true;
                }
                break;

            case 'terms':
                if (!input.checked) {
                    setError(input, 'You must accept the terms and conditions.');
                } else {
                    setSuccess(input);
                    isValid = true;
                }
                break;

            default:
                // A simple default check for any other required text inputs
                if (input.hasAttribute('required') && input.value.trim() === '') {
                    setError(input, 'This field is required.');
                } else {
                    setSuccess(input);
                    isValid = true;
                }
        }
        return isValid;
    };


    // --- 3. Main Execution: Attaching Event Listeners ---

    const form = document.querySelector('form');
    if (form) {
        const inputs = form.querySelectorAll('input');

        // Attach a real-time validation listener to every input
        inputs.forEach(input => {
            // Use 'change' for checkboxes and 'input' for text fields for better UX
            const eventType = input.type === 'checkbox' ? 'change' : 'input';
            input.addEventListener(eventType, () => {
                validateInput(input);
            });
        });

        // Attach a listener for the final form submission
        form.addEventListener('submit', (e) => {
            let isFormValid = true;

            // Validate each input one last time
            inputs.forEach(input => {
                // We must run validateInput on every field to show all current errors
                if (!validateInput(input)) {
                    isFormValid = false;
                }
            });

            // If any input is invalid, prevent the form from submitting
            if (!isFormValid) {
                console.log('Form submission stopped due to validation errors.');
                e.preventDefault();
            } else {
                console.log('Client-side validation passed. Submitting form...');
                // If valid, the form will submit as normal because we DON'T call e.preventDefault()
            }
        });
    }
});