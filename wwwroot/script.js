const form = document.getElementById("emailForm");
const button = document.getElementById("sendButton");
const statusMessage = document.getElementById("status");
const result = document.getElementById("result");
const resultJson = document.getElementById("resultJson");

function parseAddresses(value) {
    return [...new Set(value.split(/[,;\s]+/).filter(Boolean))];
}

function formatAddresses(addresses) {
    return addresses.length > 1
        ? `${addresses.join("; ")};`
        : addresses.join("");
}

form.addEventListener("submit", async (event) => {
    event.preventDefault();

    const fields = form.elements;
    const email = {
        from: fields.namedItem("From").value.trim(),
        to: parseAddresses(fields.namedItem("To").value),
        copy: parseAddresses(fields.namedItem("Copy").value),
        blindCopy: parseAddresses(fields.namedItem("BlindCopy").value),
        title: fields.namedItem("Title").value.trim(),
        body: fields.namedItem("Body").value
    };

    button.disabled = true;
    statusMessage.textContent = "Filtering…";
    result.hidden = true;

    try {
        const response = await fetch("/Email", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(email)
        });

        const data = await response.json();

        if (!response.ok) {
            const details = data.errors
                ? Object.values(data.errors).flat().join(" ")
                : data.title;

            throw new Error(
                details || `Request failed (${response.status}).`
            );
        }

        fields.namedItem("From").value = data.from;
        fields.namedItem("To").value = formatAddresses(data.to);
        fields.namedItem("Copy").value = formatAddresses(data.copy);
        fields.namedItem("BlindCopy").value = formatAddresses(data.blindCopy);
        fields.namedItem("Title").value = data.title;
        fields.namedItem("Body").value = data.body;

        resultJson.textContent = JSON.stringify(data, null, 2);
        result.hidden = false;
        statusMessage.textContent = "Email corrected. No email was sent.";
    }
    catch (error) {
        statusMessage.textContent = `Unable to filter email: ${error.message}`;
    }
    finally {
        button.disabled = false;
    }
});