import type { Message } from "../models/Message";
import ChatMessage from "./ChatMessage";

interface ChatWindowProps {
    messages: Message[];
}

const ChatWindow = ({ messages }: ChatWindowProps) => {

    return (
        <div
            style={{
                height: "500px",
                overflowY: "auto",
                border: "1px solid #ccc",
                padding: "20px",
                marginBottom: "20px"
            }}
        >
            {messages.map(message => (
                <ChatMessage
                    key={message.id}
                    message={message}
                />
            ))}
        </div>
    );
};

export default ChatWindow;