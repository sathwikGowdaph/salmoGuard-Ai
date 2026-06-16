from fastapi import FastAPI, File, UploadFile
from fastapi.responses import JSONResponse
from PIL import Image
import io, random, time

app = FastAPI(title="SalmoGuard AI Mock")

@app.post('/predict')
async def predict(file: UploadFile = File(...)):
    start = time.time()
    contents = await file.read()
    try:
        img = Image.open(io.BytesIO(contents)).convert('RGB')
    except Exception as e:
        return JSONResponse(status_code=400, content={"error":"Invalid image"})

    # Mock prediction: use average brightness to decide
    stat = img.resize((50,50)).convert('L')
    avg = sum(stat.getdata())/ (50*50)
    # brighter => healthy (mock), darker => abnormal
    confidence = max(50, min(99, int((avg/255)*100 + random.uniform(-10,10))))
    if avg > 100:
        pred = "Healthy"
        recommendation = "No action required"
    else:
        pred = "Abnormal Vent"
        recommendation = "Isolate bird and inspect further"

    elapsed = round((time.time() - start)*1000, 1)
    return {"prediction": pred, "confidence": float(confidence), "recommendation": recommendation, "analysis_time_ms": elapsed}

@app.get('/')
async def root():
    return {"status":"ok"}
