const userId = parseInt(document.body.dataset.userid); // Gán từ layout
const connection = new signalR.HubConnectionBuilder()
    .withUrl("/chathub")
    .build();

connection.on("ReceiveMessage", function (senderRole, message, time) {
    if (!window.location.href.includes("Conversation")) {
        const audio = new Audio('/audio/message-notify.mp3');
        audio.play();

        const messengerIcon = document.querySelector('#messenger-badge');
        if (messengerIcon) messengerIcon.classList.add("has-notify");

        const toast = document.createElement("div");
        toast.innerText = `💬 Tin nhắn mới từ ${senderRole}`;
        toast.style.cssText = "position:fixed;bottom:20px;right:20px;background:#333;color:#fff;padding:10px;border-radius:8px;z-index:9999;";
        document.body.appendChild(toast);
        setTimeout(() => toast.remove(), 5000);
    }
});

connection.start().catch(err => console.error(err));


