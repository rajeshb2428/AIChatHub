import axios from "axios";
import type { ChatRequest } from "../models/ChatRequest";
import type { ChatResponse } from "../models/ChatResponse";
import type { ChatMessage } from "../models/ChatMessage";
// AIChatHub.API.Models
const api = axios.create({
    baseURL: "http://localhost:5123/api"
});

export async function sendMessage(
    request: ChatRequest
): Promise<ChatResponse> {

    const response = await api.post<ChatResponse>(
        "/chat",
        request
    );

    return response.data;
}

// New streaming method
export async function streamMessage(
    // message: string,
    messages: ChatMessage[],
    onChunk: (chunk: string) => void
) {

    const response = await fetch(
    "http://localhost:5123/api/chat/stream",
    {
        method: "POST",
        headers: {
            "Content-Type": "application/json",
            "Accept": "text/event-stream"
        },
        cache: "no-store",
        body: JSON.stringify({
            messages
        })
    }
);


    if (!response.body) {
        throw new Error("Streaming not supported");
    }


    const reader = response.body.getReader();

    const decoder = new TextDecoder();


    while (true) {

        const { value, done } = await reader.read();
    console.log("reader.read() called", { done, bytes: value?.length });

        if (done) {
            break;
        }


        const chunk = decoder.decode(
            value,
            {
                stream: true
            }
        );
    console.log("RAW CHUNK:", chunk);


        /*
          SSE format:

          data: Hello

          data: world

        */

        const lines = chunk.split("\n");
for (const line of lines) {

    if (!line.startsWith("data:"))
        continue;

    const text = line.replace("data:", "");

    onChunk(text);

    // Give React a chance to render
    await new Promise(resolve => setTimeout(resolve, 0));
}

        // for (const line of lines) {

        //     if (line.startsWith("data:")) {

        //         const text = line
        //             .replace("data:", "")
        //             .trim();


        //         if (text) {
        //             onChunk(text);
        //         }
        //     }
        // }
    }
}