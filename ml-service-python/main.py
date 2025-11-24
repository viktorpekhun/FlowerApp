import numpy as np
from fastapi import FastAPI, File, UploadFile, HTTPException
from logic import prepare_image, load_labels, load_flower_model

app = FastAPI()

MODEL_PATH = 'models/flower_model_finetuned.h5'
model = None
class_names = []

@app.on_event("startup")
def startup_event():
    global model, class_names
    print("Starting service...")
    try:
        model = load_flower_model(MODEL_PATH)
        class_names = load_labels()
        print(f"Model loaded successfully. Classes: {class_names}")
    except Exception as e:
        print(f"Critical error loading model: {e}")


@app.post("/predict")
async def predict(file: UploadFile = File(...)):
    if model is None:
        raise HTTPException(status_code=500, detail="Model is not ready yet.")

    try:
        image_bytes = await file.read()
        processed_image = prepare_image(image_bytes)
        predictions = model.predict(processed_image)
        score = predictions[0]

        predicted_index = np.argmax(score)

        if predicted_index < len(class_names):
            name = class_names[predicted_index]
        else:
            name = "Unknown"

        confidence = float(np.max(score))

        return {
            "flower_name": name,
            "confidence": confidence
        }

    except Exception as e:
        print(f"Error: {e}")
        raise HTTPException(status_code=500, detail=str(e))