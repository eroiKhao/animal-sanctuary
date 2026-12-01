(function () {
    "use strict";

    var ALLOWED_PHOTO_EXTENSIONS = ["jpg", "jpeg", "png"];
    var MAX_PHOTO_BYTES = 2 * 1024 * 1024;

    function registerFutureDateRule() {
        if (typeof $ === "undefined" || !$.validator || !$.validator.unobtrusive) {
            return;
        }

        $.validator.addMethod("futuredate", function (value) {
            if (!value) {
                return true;
            }

            var entered = new Date(value);
            if (isNaN(entered.getTime())) {
                return true;
            }

            var today = new Date();
            today.setHours(0, 0, 0, 0);
            entered.setHours(0, 0, 0, 0);

            return entered.getTime() >= today.getTime();
        });

        $.validator.unobtrusive.adapters.addBool("futuredate");
    }

    function photoError(input) {
        var file = input.files && input.files.length ? input.files[0] : null;
        if (!file) {
            return null;
        }

        var parts = file.name.split(".");
        var extension = parts.length > 1 ? parts.pop().toLowerCase() : "";

        if (ALLOWED_PHOTO_EXTENSIONS.indexOf(extension) === -1) {
            return input.getAttribute("data-photo-extension-error");
        }

        if (file.size > MAX_PHOTO_BYTES) {
            return input.getAttribute("data-photo-size-error");
        }

        return null;
    }

    function setupPhotoInputs() {
        var inputs = document.querySelectorAll("input[type=file][data-photo-input]");

        Array.prototype.forEach.call(inputs, function (input) {
            var message = document.createElement("div");
            message.className = "field-validation-error d-block";
            message.style.display = "none";
            input.parentNode.insertBefore(message, input.nextSibling);

            input.addEventListener("change", function () {
                var error = photoError(input);

                if (error) {
                    message.textContent = error;
                    message.style.display = "block";
                    input.classList.add("input-validation-error");
                    input.value = "";
                } else {
                    message.textContent = "";
                    message.style.display = "none";
                    input.classList.remove("input-validation-error");
                }
            });

            var form = input.form;
            if (form) {
                form.addEventListener("submit", function (event) {
                    var error = photoError(input);
                    if (error) {
                        event.preventDefault();
                        message.textContent = error;
                        message.style.display = "block";
                        input.classList.add("input-validation-error");
                    }
                });
            }
        });
    }

    function setupPasswordToggles() {
        var buttons = document.querySelectorAll("[data-password-toggle]");

        Array.prototype.forEach.call(buttons, function (button) {
            button.addEventListener("click", function () {
                var field = button.parentNode.querySelector("input");
                if (!field) {
                    return;
                }

                var icon = button.querySelector("i");
                var hidden = field.getAttribute("type") === "password";

                field.setAttribute("type", hidden ? "text" : "password");

                if (icon) {
                    icon.className = hidden ? "bi bi-eye-slash" : "bi bi-eye";
                }
            });
        });
    }

    function setupAutoDismissAlerts() {
        var alerts = document.querySelectorAll(".alert-auto-dismiss");

        Array.prototype.forEach.call(alerts, function (alert) {
            window.setTimeout(function () {
                alert.classList.add("alert-fade-out");
            }, 6000);
        });
    }

    document.addEventListener("DOMContentLoaded", function () {
        registerFutureDateRule();
        setupPhotoInputs();
        setupPasswordToggles();
        setupAutoDismissAlerts();
    });
})();
