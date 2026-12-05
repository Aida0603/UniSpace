function avatarFallback(image) {
    image.classList.add("d-none");
    const fallback = image.parentElement?.querySelector(".initials");
    fallback?.classList.remove("d-none");
}

document.addEventListener("DOMContentLoaded", () => {
    const input = document.querySelector("[data-image-preview]");
    if (!input) return;
    input.addEventListener("change", () => {
        const file = input.files?.[0];
        const preview = document.getElementById("imagePreview");
        const fallback = document.getElementById("previewFallback");
        if (!file || !preview || !fallback) return;
        const reader = new FileReader();
        reader.addEventListener("load", () => {
            preview.src = reader.result;
            preview.classList.remove("d-none");
            fallback.classList.add("d-none");
        });
        reader.readAsDataURL(file);
    });
});
