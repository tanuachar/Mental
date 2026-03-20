function sendMessage() {
    let input = document.getElementById("userInput").value;

    fetch("/api/chat", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(input)
    })
    .then(response => response.text())
    .then(data => {
        let chatBox = document.getElementById("chatBox");

        chatBox.innerHTML += "<p><b>You:</b> " + input + "</p>";
        chatBox.innerHTML += "<p><b>Bot:</b> " + data + "</p>";
    });
}