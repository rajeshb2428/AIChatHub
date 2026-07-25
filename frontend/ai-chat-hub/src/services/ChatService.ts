import axios from "axios";
import type { ChatRequest } from "../models/ChatRequest";
import type { ChatResponse } from "../models/ChatResponse";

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