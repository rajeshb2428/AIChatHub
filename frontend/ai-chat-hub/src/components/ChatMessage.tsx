import type { Message } from "../models/Message";

interface ChatMessageProps {
    message: Message;
}

const ChatMessage = ({ message }: ChatMessageProps) => {

    const isUser = message.sender === "user";

    return (
        <div
            style={{
                display: "flex",
                justifyContent: isUser ? "flex-end" : "flex-start",
                marginBottom: "12px"
            }}
        >
            <div
                style={{
                    maxWidth: "70%",
                    padding: "12px",
                    borderRadius: "10px",
                    backgroundColor: isUser ? "#DCF8C6" : "#F1F0F0"
                }}
            >
                <strong>
                    {isUser ? "👤 You" : "🤖 AI"}
                </strong>

                <div style={{ marginTop: "8px" }}>
                    {message.text}
                </div>
            </div>
        </div>
    );
};

export default ChatMessage;