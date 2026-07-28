import { useState } from "react";

interface ChatInputProps {
    onSend: (message:string) => void;
    disabled?: boolean;
}

const ChatInput=({onSend, disabled = false}: ChatInputProps)=>{

    const [message, setMessage] = useState("");
    const handleSend = () => {
        const trimmedMessage = message.trim();
        if(!trimmedMessage || disabled)
        {
            return;
        }
        onSend(trimmedMessage);
        setMessage("");
    }

    const handleKeyDown = (event: KeyboardEvent<HTMLTextAreaElement>) => {

    // Press Enter to send
    // Shift + Enter for new line
    if (event.key === "Enter" && !event.shiftKey) {
        event.preventDefault();
        handleSend();
    }
    };

 return (
        <div>
            <textarea
                rows={5}
                cols={60}
                value={message}
                disabled={disabled}
                placeholder="Ask something..."
                onChange={(e) => setMessage(e.target.value)}
                onKeyDown={handleKeyDown}
            />

            <br />
            <br />

            <button
                onClick={handleSend}
                disabled={disabled || !message.trim()}
            >
                {disabled ? "Sending..." : "Send"}
            </button>
        </div>
    );
};

export default ChatInput;