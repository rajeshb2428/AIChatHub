
import ChatWindow from "../components/ChatWindow";
import { useChat } from "../hooks/useChat";
import ChatInput from "./ChatInput";


const ChatPage = () => {

    const {
        messages,
        loading,
        sendMessage
    } = useChat();


    return (
        <div style={{ padding: "40px" }}>

            <h2>
                AI Chat Hub
            </h2>


            <ChatWindow
                messages={messages}
            />


            <ChatInput
                onSend={sendMessage}
                disabled={loading}
            />

        </div>
    );
};


export default ChatPage;