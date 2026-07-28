import type { Message } from "../types/Message";

interface MessageBubbleProps {
    message: Message;
}

const MessageBubble = ({ message }: MessageBubbleProps) => {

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
                    borderRadius: "12px",
                    backgroundColor: isUser ? "#DCF8C6" : "#F1F0F0",
                    whiteSpace: "pre-wrap",
                    wordBreak: "break-word"
                }}
            >
                <strong>
                    {isUser ? "👤 You" : "🤖 AI"}
                </strong>

                <div style={{ marginTop: "6px" }}>
                    {message.text}
                </div>
            </div>
        </div>
    );
};

export default MessageBubble;