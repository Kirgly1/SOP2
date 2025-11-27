
document.addEventListener("DOMContentLoaded", function() {
    
    const statusDiv = document.getElementById('status');
    const messagesDiv = document.getElementById('messages');

    function log(text, type = 'log') {
        const div = document.createElement('div');
        div.className = type;
        div.textContent = `[${new Date().toLocaleTimeString()}] ${text}`;
        messagesDiv.appendChild(div);
        messagesDiv.scrollTop = messagesDiv.scrollHeight;
    }

    const connection = new signalR.HubConnectionBuilder()
        .withUrl("https://localhost:7125/ws/notifications")
        .withAutomaticReconnect()
        .withKeepAliveInterval(15000)
        .build();
    connection.on("ReceiveMessage", (message) => {
        log(`Получено: ${message}`, 'msg');
    });
    
    connection.onreconnecting(error => {
        statusDiv.textContent = 'Status: Reconnecting...';
        statusDiv.style.color = 'orange';
        log('Соединение потеряно. Попытка переподключения...');
    });

    connection.onreconnected(connectionId => {
        statusDiv.textContent = 'Status: Connected';
        statusDiv.style.color = 'green';
        log('Соединение восстановлено.');
    });

    connection.onclose(error => {
        statusDiv.textContent = 'Status: Disconnected';
        statusDiv.style.color = 'red';
        log('Соединение закрыто.');
    });

    async function start() {
        try {
            await connection.start();
            console.assert(connection.state === signalR.HubConnectionState.Connected);
            statusDiv.textContent = 'Status: Connected';
            statusDiv.style.color = 'green';
            log('Соединение установлено');
        } catch (err) {
            console.assert(connection.state === signalR.HubConnectionState.Disconnected);
            log(`Ошибка подключения: ${err}`);
        }
    }

    start();

});