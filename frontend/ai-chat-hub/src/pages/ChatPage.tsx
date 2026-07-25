import { useState } from "react";
import { sendMessage } from "../services/ChatService";
import type { Message } from "../models/Message";
import ChatWindow from "../components/ChatWindow";

const ChatPage = () => {
    const [message, setMessage] = useState("");
    // const [response, setResponse] = useState("");
    const [messages, setMessages] = useState<Message[]>([]);

    const handleSend = async () => {
        if (!message.trim()) return;

        const userMessage: Message = {
            id: Date.now(),
            text: message,
            sender: "user"
        };

        setMessages(prev => [...prev, userMessage]);

        const result = await sendMessage({
            message
        });

        const assistantMessage: Message = {
            id: Date.now() + 1,
            text: result.response,
            sender: "assistant"
        };

        setMessages(prev => [...prev, assistantMessage]);

        setMessage("");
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

            <div>
        <ChatWindow messages={messages} />
    {/* {messages.map(message => (

        <div
            key={message.id}
            style={{
                marginBottom: "20px",
                padding: "10px",
                border: "1px solid #ccc"
            }}
        >
            <strong>
                {message.sender === "user"
                    ? "👤 You"
                    : "🤖 AI"}
            </strong>

            <p>{message.text}</p>

        </div>

    ))} */}

</div>

        </div>
    );
};

export default ChatPage;