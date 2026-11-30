// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll('input[type="number"]').forEach((input) => {
        input.addEventListener("keydown", (event) => {
            if (event.key === "-" || event.key === "e" || event.key === "E") {
                event.preventDefault();
            }
        });

        input.addEventListener("input", () => {
            const min = Number(input.min || 0);
            const max = Number(input.max || Number.MAX_SAFE_INTEGER);
            const value = Number(input.value);
            if (!Number.isNaN(value)) {
                input.value = String(Math.min(max, Math.max(min, value)));
            }
        });
    });

    document.querySelectorAll("form").forEach((form) => {
        // Chặn gửi lặp biểu mẫu để tránh tạo trùng đơn hoặc gửi trùng yêu cầu thanh toán.
        form.addEventListener("submit", () => {
            const submit = form.querySelector('button[type="submit"]');
            if (!submit || form.dataset.submitted === "true") {
                return;
            }

            form.dataset.submitted = "true";
            submit.disabled = true;
            submit.dataset.originalText = submit.textContent;
            submit.textContent = "Đang xử lý...";
        });
    });
});
