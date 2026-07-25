import { useState } from "react";
import { sendMessage } from "../services/ChatService";

const ChatPage = () => {
    const [message, setMessage] = useState("");
    const [response, setResponse] = useState("");

    const handleSend = async () => {
        if (!message.trim()) return;

        const result = await sendMessage({
            message: message
        });

        setResponse(result.response);
    };

    return (
        <div style={{ padding: "40px" }}>
            <h2>AI Chat Hub</h2>

            <textarea
                rows={5}
                cols={60}
                value={message}
                onChange={(e) => setMessage(e.target.value)}
            />

            <br />
            <br />

            <button onClick={handleSend}>
                Send
            </button>

            <hr />

            <h3>Response</h3>

            <p>{response}</p>

        </div>
    );
};

export default ChatPage;