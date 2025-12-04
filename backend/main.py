"""
Raman-GPT Backend Server
Main FastAPI application entry point
"""

from fastapi import FastAPI, HTTPException, UploadFile, File, Form
from fastapi.middleware.cors import CORSMiddleware
from pydantic import BaseModel
from typing import Optional, List, Dict, Any
import uvicorn
import os
import uuid

from agents.image_to_raman import ImageToRamanAgent
from agents.autofocus import AutoFocusAgent
from agents.rag_optimizer import RAGOptimizerAgent
from agents.hardware_control import HardwareControlAgent
from agents.troubleshooting import TroubleshootingAgent

app = FastAPI(
    title="Raman-GPT API",
    description="AI-powered Raman spectroscopy system with intelligent agents",
    version="1.0.0"
)

# CORS middleware
app.add_middleware(
    CORSMiddleware,
    allow_origins=["http://localhost:3000"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)

# Initialize agents
image_agent = ImageToRamanAgent()
autofocus_agent = AutoFocusAgent()
rag_optimizer = RAGOptimizerAgent()
hardware_control = HardwareControlAgent()
troubleshoot_agent = TroubleshootingAgent()


# Request/Response models
class ChatRequest(BaseModel):
    message: str
    agent: Optional[str] = None
    context: Optional[Dict[str, Any]] = None


class ChatResponse(BaseModel):
    response: str
    agent_used: str
    data: Optional[Dict[str, Any]] = None


class ImageAnalysisRequest(BaseModel):
    image_path: str
    detection_mode: str = "sers_hotspots"  # or "cells", "tissue", "auto"


class AutoFocusRequest(BaseModel):
    initial_z: float
    z_range: float = 100.0  # microns
    z_step: float = 5.0  # microns


class OptimizationRequest(BaseModel):
    sample_type: str
    target_peaks: Optional[List[float]] = None
    purpose: str = "qualitative"  # or "quantitative", "mapping"


class HardwareCommandRequest(BaseModel):
    command: str
    parameters: Optional[Dict[str, Any]] = None


# API Routes
@app.get("/")
async def root():
    return {
        "message": "Raman-GPT API",
        "version": "1.0.0",
        "status": "online"
    }


@app.get("/api/status")
async def get_status():
    """Get system status"""
    return {
        "microscope": "Olympus BX - Connected",
        "spectrometer": "RAONSpec - Ready",
        "ccd": "Online - Temperature OK",
        "stage": "Motorized XYZ - Ready",
        "laser": "532nm - Standby"
    }


@app.post("/api/chat", response_model=ChatResponse)
async def chat(request: ChatRequest):
    """Main chat endpoint - routes to appropriate agent"""
    try:
        # Route to specific agent or use intelligent routing
        if request.agent == "image-raman":
            response = await image_agent.process_command(request.message, request.context)
        elif request.agent == "autofocus":
            response = await autofocus_agent.process_command(request.message, request.context)
        elif request.agent == "optimization":
            response = await rag_optimizer.process_command(request.message, request.context)
        elif request.agent == "hardware":
            response = await hardware_control.process_command(request.message, request.context)
        elif request.agent == "troubleshoot":
            response = await troubleshoot_agent.process_command(request.message, request.context)
        else:
            # Intelligent routing based on message content
            response = await route_message(request.message, request.context)
        
        return ChatResponse(**response)
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))


@app.post("/api/analyze-image")
async def analyze_image(request: ImageAnalysisRequest):
    """Analyze microscopy image and detect ROIs"""
    try:
        result = await image_agent.analyze_image(
            request.image_path,
            request.detection_mode
        )
        return result
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))


@app.post("/api/autofocus")
async def run_autofocus(request: AutoFocusRequest):
    """Run auto-focus optimization"""
    try:
        result = await autofocus_agent.optimize_focus(
            request.initial_z,
            request.z_range,
            request.z_step
        )
        return result
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))


@app.post("/api/optimize-parameters")
async def optimize_parameters(request: OptimizationRequest):
    """Get optimized acquisition parameters"""
    try:
        result = await rag_optimizer.recommend_parameters(
            request.sample_type,
            request.target_peaks,
            request.purpose
        )
        return result
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))


@app.post("/api/hardware-command")
async def execute_hardware_command(request: HardwareCommandRequest):
    """Execute natural language hardware command"""
    try:
        result = await hardware_control.execute_command(
            request.command,
            request.parameters
        )
        return result
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))


@app.get("/api/troubleshoot")
async def troubleshoot(issue: str):
    """Get troubleshooting guidance from text description"""
    try:
        result = await troubleshoot_agent.diagnose(issue)
        return result
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))


@app.post("/api/troubleshoot/upload")
async def troubleshoot_from_file(
    file: UploadFile = File(...),
    description: Optional[str] = Form(None),
):
    """
    Troubleshoot using an uploaded file (spectrum image, Excel/CSV log, etc.).

    This is a dummy implementation that stores the file temporarily and lets the
    TroubleshootingAgent infer an issue type based on the filename and description.
    """
    try:
        contents = await file.read()
        os.makedirs("data/uploads", exist_ok=True)
        file_id = str(uuid.uuid4())
        ext = os.path.splitext(file.filename or "")[1]
        saved_path = os.path.join("data/uploads", f"{file_id}{ext}")

        with open(saved_path, "wb") as f:
            f.write(contents)

        result = await troubleshoot_agent.diagnose_from_file(
            file_path=saved_path,
            filename=file.filename or "uploaded_file",
            description=description or "",
        )
        return result
    except Exception as e:
        raise HTTPException(status_code=500, detail=str(e))


async def route_message(message: str, context: Optional[Dict] = None):
    """Intelligently route message to appropriate agent"""
    message_lower = message.lower()
    
    # Simple keyword-based routing (can be enhanced with LLM)
    if any(word in message_lower for word in ["image", "detect", "hotspot", "analyze picture"]):
        return await image_agent.process_command(message, context)
    elif any(word in message_lower for word in ["focus", "z-stack", "sharp"]):
        return await autofocus_agent.process_command(message, context)
    elif any(word in message_lower for word in ["optimize", "parameter", "recommend", "laser power"]):
        return await rag_optimizer.process_command(message, context)
    elif any(word in message_lower for word in ["map", "move", "acquire", "scan", "stage"]):
        return await hardware_control.process_command(message, context)
    elif any(word in message_lower for word in ["problem", "issue", "weak signal", "noise", "help"]):
        return await troubleshoot_agent.process_command(message, context)
    else:
        # Default to hardware control for general commands
        return await hardware_control.process_command(message, context)


if __name__ == "__main__":
    uvicorn.run(
        "main:app",
        host="0.0.0.0",
        port=8000,
        reload=True
    )

