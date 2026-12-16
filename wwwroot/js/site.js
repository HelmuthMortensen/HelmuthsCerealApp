// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
const audio = document.getElementById("backgroundAudio");
const prompt = document.getElementById("audioPrompt");
const enableButton = document.getElementById("enableAudio");
const dismissButton = document.getElementById("dismissAudio");
const errorMessage = document.getElementById("audioError");

if (audio && prompt && enableButton && dismissButton) {
    const accepted = sessionStorage.getItem("backgroundAudioAccepted") === "true";
    const dismissed = sessionStorage.getItem("backgroundAudioDismissed") === "true";

    if (accepted) {
        audio.play().catch(error => {
            console.warn("The browser blocked audio autoplay:", error);
        });
    } else if (sessionStorage.getItem("backgroundAudioDismissed") !== "true") {
        prompt.showModal();
    }

    enableButton.addEventListener("click", async () => {
        try {
            await audio.play();
            sessionStorage.setItem("backgroundAudioAccepted", "true");
            prompt.close();
        } catch {
            if (errorMessage) {
                errorMessage.hidden = false;
            }
        }
    });

    dismissButton.addEventListener("click", () => {
        sessionStorage.setItem("backgroundAudioDismissed", "true");
        prompt.close();
    });
}

(() => {
    const preview = document.getElementById("cereal-image-preview");
    const previewImage = preview?.querySelector("img");
    if (!preview || !previewImage) return;

    const extensions = [".jpg", ".jpeg", ".png", ".webp"];
    let activeRow = null;
    let pointerX = 0;
    let pointerY = 0;

    function positionPreview() {
        const gap = 12;
        const left = Math.max(
            gap,
            Math.min(pointerX + gap, window.innerWidth - preview.offsetWidth - gap));
        const top = Math.max(
            gap,
            Math.min(pointerY + gap, window.innerHeight - preview.offsetHeight - gap));

        preview.style.left = `${left}px`;
        preview.style.top = `${top}px`;
    }

    function hidePreview() {
        activeRow = null;
        preview.hidden = true;
    }

    function showPreview(row, event) {
        activeRow = row;
        pointerX = event.clientX;
        pointerY = event.clientY;

        if (row.dataset.imageUrl) {
            previewImage.src = row.dataset.imageUrl;
            preview.hidden = false;
            positionPreview();
            return;
        }

        if (row.dataset.imageState) return;
        row.dataset.imageState = "loading";

        let extensionIndex = 0;

        function tryNextExtension() {
            if (extensionIndex >= extensions.length) {
                row.dataset.imageState = "missing";
                if (activeRow === row) hidePreview();
                return;
            }

            const imageUrl = row.dataset.imageBase + extensions[extensionIndex++];
            const candidate = new Image();

            candidate.onload = () => {
                row.dataset.imageUrl = imageUrl;
                row.dataset.imageState = "found";

                if (activeRow === row) {
                    previewImage.src = imageUrl;
                    preview.hidden = false;
                    positionPreview();
                }
            };

            candidate.onerror = tryNextExtension;
            candidate.src = imageUrl;
        }

        tryNextExtension();
    }

    document.querySelectorAll(".cereal-data-row[data-image-base]").forEach(row => {
        row.addEventListener("pointerenter", event => showPreview(row, event));
        row.addEventListener("pointermove", event => {
            pointerX = event.clientX;
            pointerY = event.clientY;
            if (activeRow === row && !preview.hidden) positionPreview();
        });
        row.addEventListener("pointerleave", hidePreview);
    });
})();