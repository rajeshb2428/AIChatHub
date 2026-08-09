from fastapi import FastAPI
from pydantic import BaseModel
from sentence_transformers import SentenceTransformer


app = FastAPI()


model = SentenceTransformer(
    "all-MiniLM-L6-v2"
)


class EmbeddingRequest(BaseModel):
    text: str


@app.post("/embed")
def create_embedding(
    request: EmbeddingRequest
):
    vector = model.encode(
        request.text
    )

    return {
        "embedding": vector.tolist()
    }