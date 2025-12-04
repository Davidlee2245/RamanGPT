"""
Image-to-Raman Agent
Automatically detects regions of interest from microscopy images and acquires spectra
"""

import numpy as np
import cv2
from typing import List, Dict, Tuple, Optional, Any
from dataclasses import dataclass
import asyncio

from hardware.dummy_camera import get_camera
from hardware.dummy_raonspec import get_raonspec, CCDSettings


@dataclass
class ROI:
    """Region of Interest"""
    x: float  # stage coordinates in micrometers
    y: float  # stage coordinates in micrometers
    confidence: float  # detection confidence (0-1)
    roi_type: str  # "sers_hotspot", "cell", "tissue", etc.
    image_coords: Tuple[int, int]  # pixel coordinates in image


class ImageToRamanAgent:
    """
    Agent for analyzing microscopy images and automatically selecting measurement points
    """
    
    def __init__(self):
        self.camera = get_camera()
        self.raonspec = get_raonspec()
        self.pixel_to_micron_ratio = 0.5  # Calibration factor (dummy value)
        
    async def process_command(self, command: str, context: Optional[Dict] = None) -> Dict[str, Any]:
        """Process natural language command"""
        command_lower = command.lower()
        
        if "analyze" in command_lower or "detect" in command_lower:
            # Capture and analyze current image
            if "hotspot" in command_lower or "sers" in command_lower:
                mode = "sers_hotspots"
            elif "cell" in command_lower:
                mode = "cells"
            elif "tissue" in command_lower:
                mode = "tissue"
            else:
                mode = "auto"
            
            result = await self.analyze_current_image(mode)
            
            return {
                "response": f"Detected {len(result['rois'])} regions of interest. Ready to acquire spectra.",
                "agent_used": "image-to-raman",
                "data": result
            }
        
        elif "acquire" in command_lower or "measure" in command_lower:
            # Acquire spectra at detected ROIs
            if context and "rois" in context:
                result = await self.acquire_at_rois(context["rois"])
                return {
                    "response": f"Acquired spectra at {len(result['spectra'])} locations.",
                    "agent_used": "image-to-raman",
                    "data": result
                }
        
        return {
            "response": "I can analyze microscopy images to detect ROIs or acquire spectra at detected positions. What would you like to do?",
            "agent_used": "image-to-raman",
            "data": None
        }
    
    async def analyze_current_image(self, mode: str = "auto") -> Dict[str, Any]:
        """Capture current image and detect ROIs"""
        # Capture image
        image = self.camera.capture_image()
        
        # Detect ROIs based on mode
        rois = await self.detect_rois(image, mode)
        
        return {
            "image_shape": image.shape,
            "detection_mode": mode,
            "rois": [self._roi_to_dict(roi) for roi in rois],
            "num_rois": len(rois)
        }
    
    async def analyze_image(self, image_path: str, mode: str = "sers_hotspots") -> Dict[str, Any]:
        """Analyze provided image file"""
        # Load image
        image = cv2.imread(image_path)
        if image is None:
            raise ValueError(f"Could not load image: {image_path}")
        
        # Detect ROIs
        rois = await self.detect_rois(image, mode)
        
        return {
            "image_path": image_path,
            "image_shape": image.shape,
            "detection_mode": mode,
            "rois": [self._roi_to_dict(roi) for roi in rois],
            "num_rois": len(rois)
        }
    
    async def detect_rois(self, image: np.ndarray, mode: str) -> List[ROI]:
        """
        Detect regions of interest using deep learning-based segmentation
        
        In production, this would use:
        - YOLO/Faster R-CNN for object detection
        - U-Net for segmentation
        - Custom trained models for SERS hotspots
        
        For now, uses classical CV techniques as dummy implementation
        """
        print(f"🔍 Detecting ROIs in image (mode: {mode})")
        
        if mode == "sers_hotspots":
            return self._detect_sers_hotspots(image)
        elif mode == "cells":
            return self._detect_cells(image)
        elif mode == "tissue":
            return self._detect_tissue_regions(image)
        else:  # auto
            return self._detect_auto(image)
    
    def _detect_sers_hotspots(self, image: np.ndarray) -> List[ROI]:
        """Detect bright SERS hotspots (gold nanoparticles, etc.)"""
        # Convert to grayscale
        gray = cv2.cvtColor(image, cv2.COLOR_BGR2GRAY) if len(image.shape) == 3 else image
        
        # Threshold for bright regions
        _, binary = cv2.threshold(gray, 200, 255, cv2.THRESH_BINARY)
        
        # Find contours
        contours, _ = cv2.findContours(binary, cv2.RETR_EXTERNAL, cv2.CHAIN_APPROX_SIMPLE)
        
        rois = []
        for contour in contours:
            area = cv2.contourArea(contour)
            if 10 < area < 1000:  # Filter by size
                M = cv2.moments(contour)
                if M["m00"] != 0:
                    cx = int(M["m10"] / M["m00"])
                    cy = int(M["m01"] / M["m00"])
                    
                    # Convert pixel coordinates to stage coordinates
                    stage_x, stage_y = self._pixels_to_stage(cx, cy)
                    
                    # Calculate confidence based on brightness
                    confidence = min(1.0, float(gray[cy, cx]) / 255.0)
                    
                    roi = ROI(
                        x=stage_x,
                        y=stage_y,
                        confidence=confidence,
                        roi_type="sers_hotspot",
                        image_coords=(cx, cy)
                    )
                    rois.append(roi)
        
        print(f"   Found {len(rois)} SERS hotspots")
        return rois
    
    def _detect_cells(self, image: np.ndarray) -> List[ROI]:
        """Detect cells using blob detection"""
        gray = cv2.cvtColor(image, cv2.COLOR_BGR2GRAY) if len(image.shape) == 3 else image
        
        # Apply Gaussian blur
        blurred = cv2.GaussianBlur(gray, (9, 9), 2)
        
        # Detect circles (cell-like structures)
        circles = cv2.HoughCircles(
            blurred,
            cv2.HOUGH_GRADIENT,
            dp=1,
            minDist=30,
            param1=50,
            param2=30,
            minRadius=10,
            maxRadius=100
        )
        
        rois = []
        if circles is not None:
            circles = np.uint16(np.around(circles))
            for circle in circles[0, :]:
                cx, cy, radius = circle
                
                stage_x, stage_y = self._pixels_to_stage(int(cx), int(cy))
                
                roi = ROI(
                    x=stage_x,
                    y=stage_y,
                    confidence=0.8,
                    roi_type="cell",
                    image_coords=(int(cx), int(cy))
                )
                rois.append(roi)
        
        print(f"   Found {len(rois)} cells")
        return rois
    
    def _detect_tissue_regions(self, image: np.ndarray) -> List[ROI]:
        """Detect distinct tissue regions"""
        gray = cv2.cvtColor(image, cv2.COLOR_BGR2GRAY) if len(image.shape) == 3 else image
        
        # Use adaptive thresholding
        binary = cv2.adaptiveThreshold(
            gray, 255,
            cv2.ADAPTIVE_THRESH_GAUSSIAN_C,
            cv2.THRESH_BINARY_INV,
            11, 2
        )
        
        # Find contours
        contours, _ = cv2.findContours(binary, cv2.RETR_EXTERNAL, cv2.CHAIN_APPROX_SIMPLE)
        
        rois = []
        for contour in contours:
            area = cv2.contourArea(contour)
            if area > 500:  # Filter large regions
                M = cv2.moments(contour)
                if M["m00"] != 0:
                    cx = int(M["m10"] / M["m00"])
                    cy = int(M["m01"] / M["m00"])
                    
                    stage_x, stage_y = self._pixels_to_stage(cx, cy)
                    
                    roi = ROI(
                        x=stage_x,
                        y=stage_y,
                        confidence=0.7,
                        roi_type="tissue",
                        image_coords=(cx, cy)
                    )
                    rois.append(roi)
        
        print(f"   Found {len(rois)} tissue regions")
        return rois
    
    def _detect_auto(self, image: np.ndarray) -> List[ROI]:
        """Auto-detect multiple types of features"""
        # Combine different detection methods
        hotspots = self._detect_sers_hotspots(image)
        cells = self._detect_cells(image)
        
        # Merge and remove duplicates
        all_rois = hotspots + cells
        
        print(f"   Auto-detected {len(all_rois)} total ROIs")
        return all_rois
    
    def _pixels_to_stage(self, px: int, py: int) -> Tuple[float, float]:
        """Convert pixel coordinates to stage coordinates"""
        # Get current stage position as reference
        current_pos = self.raonspec.stage.get_position()
        
        # Calculate offset from image center (assuming image is centered)
        image_center_x = 1024  # Half of 2048
        image_center_y = 1024
        
        offset_x = (px - image_center_x) * self.pixel_to_micron_ratio
        offset_y = (py - image_center_y) * self.pixel_to_micron_ratio
        
        stage_x = current_pos.x + offset_x
        stage_y = current_pos.y + offset_y
        
        return stage_x, stage_y
    
    def _roi_to_dict(self, roi: ROI) -> Dict:
        """Convert ROI to dictionary"""
        return {
            "x": roi.x,
            "y": roi.y,
            "confidence": roi.confidence,
            "type": roi.roi_type,
            "image_coords": roi.image_coords
        }
    
    async def acquire_at_rois(self, rois: List[Dict], 
                             ccd_settings: Optional[CCDSettings] = None) -> Dict[str, Any]:
        """Acquire Raman spectra at all detected ROIs"""
        if ccd_settings is None:
            ccd_settings = CCDSettings(exposure_time=1.0, num_accumulations=3)
        
        spectra = []
        
        for i, roi_dict in enumerate(rois):
            print(f"📊 Acquiring spectrum at ROI {i+1}/{len(rois)}")
            
            # Move stage and acquire
            current_z = self.raonspec.stage.get_position().z
            result = self.raonspec.acquire_at_position(
                roi_dict["x"],
                roi_dict["y"],
                current_z,
                ccd_settings
            )
            
            result["roi_info"] = roi_dict
            spectra.append(result)
            
            # Small delay to simulate realistic acquisition
            await asyncio.sleep(0.1)
        
        return {
            "num_spectra": len(spectra),
            "spectra": spectra
        }

