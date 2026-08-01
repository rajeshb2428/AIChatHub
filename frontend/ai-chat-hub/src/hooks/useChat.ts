import { useState } from "react";
import { sendMessage as sendChatMessage } from "../services/ChatService";
import { streamMessage as streamMessage } from "../services/ChatService";
import type { Message } from "../models/Message";

export const useChat = () => {

    const [messages, setMessages] = useState<Message[]>([]);
    const [loading, setLoading] = useState(false);


    const sendMessage = async (message: string) => {

        if (loading) return;
        const userMessage: Message = {
            id: Date.now(),
            text: message,
            sender: "user"
        };

        // Create a unique ID for assistant message
        const assistantId = Date.now() + 1;

        const assistantMessage: Message = {
            id: assistantId,
            text: "",
            sender: "assistant"
        };

        setMessages(prev => [
            ...prev,
            userMessage,
            assistantMessage
        ]);


        setLoading(true);


        // try {

        //     const result = await sendChatMessage({
        //         message
        //     });


        //     const assistantMessage: Message = {
        //         id: Date.now() + 1,
        //         text: result.response,
        //         sender: "assistant"
        //     };


        //     setMessages(prev => [
        //         ...prev,
        //         assistantMessage
        //     ]);
            

        // }
           try {

                
                
const updatedMessages = [
    ...messages,
    userMessage
];
            const chatMessages = updatedMessages.map(msg => ({
    role: msg.sender,
    content: msg.text
}));

        await streamMessage(
            chatMessages,
            (chunk) => {
                console.log("Chunk:", chunk);

                setMessages(prev =>
                    prev.map(msg =>
                        msg.id === assistantId
                            ? {
                                ...msg,
                                text: msg.text + chunk
                            }
                            : msg
                    )
                );

            }
        );

    }
        catch (error) {

            setMessages(prev => [
                ...prev,
                {
                    id: Date.now(),
                    sender: "assistant",
                    text: "Sorry, something went wrong. Please try again."
                }
            ]);
        }
        finally {

            setLoading(false);

        }
    };


    return {
        messages,
        loading,
        sendMessage
    };
};