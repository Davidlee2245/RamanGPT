"""
Auto-Focus & Z-Optimization Agent
Automatically finds optimal focus position using hybrid optical + Raman metrics
"""

import numpy as np
from typing import Optional, Dict, Any, List, Tuple
import asyncio

from hardware.dummy_camera import get_camera
from hardware.dummy_raonspec import get_raonspec, CCDSettings


class AutoFocusAgent:
    """
    Agent for automatic focusing using hybrid optical image sharpness + Raman intensity
    """
    
    def __init__(self):
        self.camera = get_camera()
        self.raonspec = get_raonspec()
        
    async def process_command(self, command: str, context: Optional[Dict] = None) -> Dict[str, Any]:
        """Process natural language command"""
        command_lower = command.lower()
        
        if "focus" in command_lower or "sharp" in command_lower:
            # Extract parameters from context or use defaults
            initial_z = context.get("z", 0) if context else 0
            z_range = context.get("z_range", 100.0) if context else 100.0
            z_step = context.get("z_step", 5.0) if context else 5.0
            
            result = await self.optimize_focus(initial_z, z_range, z_step)
            
            return {
                "response": f"Auto-focus complete. Optimal Z position: {result['optimal_z']:.2f} μm (score: {result['best_score']:.3f})",
                "agent_used": "autofocus",
                "data": result
            }
        
        elif "z-stack" in command_lower or "z stack" in command_lower:
            # Run Z-stack scan
            initial_z = context.get("z", 0) if context else 0
            z_range = context.get("z_range", 100.0) if context else 100.0
            z_step = context.get("z_step", 2.0) if context else 2.0
            
            result = await self.run_z_stack(initial_z, z_range, z_step)
            
            return {
                "response": f"Z-stack scan complete. Acquired {len(result['images'])} images.",
                "agent_used": "autofocus",
                "data": result
            }
        
        return {
            "response": "I can perform auto-focus optimization or run Z-stack scans. What would you like to do?",
            "agent_used": "autofocus",
            "data": None
        }
    
    async def optimize_focus(self, 
                           initial_z: float,
                           z_range: float = 100.0,
                           z_step: float = 5.0,
                           mode: str = "hybrid") -> Dict[str, Any]:
        """
        Find optimal focus position
        
        Args:
            initial_z: Starting Z position (micrometers)
            z_range: Total Z range to scan (micrometers)
            z_step: Step size for Z scan (micrometers)
            mode: "optical", "raman", or "hybrid"
        
        Returns:
            Dictionary with optimal Z position and focus metrics
        """
        print(f"🔍 Starting auto-focus optimization")
        print(f"   Initial Z: {initial_z} μm, Range: ±{z_range/2} μm, Step: {z_step} μm")
        
        # Calculate Z positions to scan
        z_start = initial_z - z_range / 2
        z_end = initial_z + z_range / 2
        z_positions = np.arange(z_start, z_end + z_step, z_step)
        
        focus_scores = []
        z_data = []
        
        # Scan through Z positions
        for z in z_positions:
            # Move to Z position
            self.raonspec.stage.move_absolute(z=z)
            
            # Calculate focus score
            if mode == "optical":
                score = await self._calculate_optical_focus_score()
            elif mode == "raman":
                score = await self._calculate_raman_focus_score()
            else:  # hybrid
                score = await self._calculate_hybrid_focus_score()
            
            focus_scores.append(score)
            z_data.append({
                "z": z,
                "score": score
            })
            
            print(f"   Z={z:.2f} μm, score={score:.3f}")
            
            await asyncio.sleep(0.05)  # Simulate acquisition time
        
        # Find optimal Z position
        best_idx = np.argmax(focus_scores)
        optimal_z = z_positions[best_idx]
        best_score = focus_scores[best_idx]
        
        # Move to optimal position
        self.raonspec.stage.move_absolute(z=optimal_z)
        
        print(f"✅ Optimal focus found at Z={optimal_z:.2f} μm")
        
        return {
            "optimal_z": optimal_z,
            "best_score": best_score,
            "z_positions": z_positions.tolist(),
            "focus_scores": focus_scores,
            "z_data": z_data,
            "mode": mode
        }
    
    async def _calculate_optical_focus_score(self) -> float:
        """
        Calculate focus score from optical image sharpness
        Uses variance of Laplacian as focus metric
        """
        # Capture image
        image = self.camera.capture_image()
        
        # Convert to grayscale
        import cv2
        gray = cv2.cvtColor(image, cv2.COLOR_BGR2GRAY)
        
        # Calculate Laplacian variance (focus metric)
        laplacian = cv2.Laplacian(gray, cv2.CV_64F)
        score = laplacian.var()
        
        # Normalize to 0-1 range (dummy normalization)
        score = min(1.0, score / 10000.0)
        
        return float(score)
    
    async def _calculate_raman_focus_score(self) -> float:
        """
        Calculate focus score from Raman peak intensity
        Higher peak intensity indicates better focus
        """
        # Acquire quick Raman spectrum
        ccd_settings = CCDSettings(exposure_time=0.5, num_accumulations=1)
        wavenumbers, intensities = self.raonspec.spectrometer.acquire_spectrum(ccd_settings)
        
        # Calculate score from peak intensity
        # Use max intensity as simple metric
        peak_intensity = np.max(intensities)
        
        # Normalize (dummy normalization)
        score = min(1.0, (peak_intensity - 1000) / 2000.0)
        score = max(0.0, score)
        
        return float(score)
    
    async def _calculate_hybrid_focus_score(self) -> float:
        """
        Hybrid focus score combining optical sharpness and Raman intensity
        """
        optical_score = await self._calculate_optical_focus_score()
        raman_score = await self._calculate_raman_focus_score()
        
        # Weighted combination (adjust weights based on application)
        optical_weight = 0.6
        raman_weight = 0.4
        
        hybrid_score = optical_weight * optical_score + raman_weight * raman_score
        
        return float(hybrid_score)
    
    async def run_z_stack(self,
                         center_z: float,
                         z_range: float = 100.0,
                         z_step: float = 2.0) -> Dict[str, Any]:
        """
        Acquire Z-stack of images and/or spectra
        Useful for 3D reconstruction or extended depth of field
        """
        print(f"📚 Running Z-stack scan")
        print(f"   Center Z: {center_z} μm, Range: ±{z_range/2} μm, Step: {z_step} μm")
        
        z_start = center_z - z_range / 2
        z_end = center_z + z_range / 2
        z_positions = np.arange(z_start, z_end + z_step, z_step)
        
        images_data = []
        
        for i, z in enumerate(z_positions):
            # Move to Z position
            self.raonspec.stage.move_absolute(z=z)
            
            # Capture image
            image = self.camera.capture_image()
            
            # Calculate focus score
            focus_score = await self._calculate_optical_focus_score()
            
            images_data.append({
                "z": z,
                "slice_index": i,
                "focus_score": focus_score,
                "image_shape": image.shape
            })
            
            if (i + 1) % 10 == 0:
                print(f"   Progress: {i + 1}/{len(z_positions)}")
            
            await asyncio.sleep(0.05)
        
        print("✅ Z-stack complete")
        
        return {
            "num_slices": len(z_positions),
            "z_range": [float(z_positions[0]), float(z_positions[-1])],
            "z_step": z_step,
            "images": images_data
        }
    
    async def compensate_z_drift(self,
                                duration_minutes: float = 60.0,
                                check_interval_minutes: float = 5.0) -> Dict[str, Any]:
        """
        Monitor and compensate for Z-drift during long measurements
        Useful for maintaining focus during 2D/3D mapping
        """
        print(f"🔧 Starting Z-drift compensation")
        print(f"   Duration: {duration_minutes} min, Check interval: {check_interval_minutes} min")
        
        # Get initial optimal Z
        initial_result = await self.optimize_focus(
            self.raonspec.stage.get_position().z,
            z_range=50.0,
            z_step=2.0
        )
        
        optimal_z = initial_result["optimal_z"]
        drift_log = [{
            "time_min": 0,
            "z_position": optimal_z,
            "drift": 0
        }]
        
        # Monitor drift (in production, this would run in background)
        num_checks = int(duration_minutes / check_interval_minutes)
        
        for i in range(1, num_checks + 1):
            await asyncio.sleep(check_interval_minutes * 0.1)  # Simulated time
            
            # Re-optimize focus
            current_result = await self.optimize_focus(
                optimal_z,
                z_range=30.0,
                z_step=1.0
            )
            
            new_optimal_z = current_result["optimal_z"]
            drift = new_optimal_z - optimal_z
            
            drift_log.append({
                "time_min": i * check_interval_minutes,
                "z_position": new_optimal_z,
                "drift": drift
            })
            
            print(f"   Check {i}/{num_checks}: drift = {drift:.2f} μm")
            
            optimal_z = new_optimal_z
        
        total_drift = drift_log[-1]["drift"]
        print(f"✅ Drift compensation complete. Total drift: {total_drift:.2f} μm")
        
        return {
            "total_drift_um": total_drift,
            "drift_log": drift_log,
            "duration_minutes": duration_minutes
        }

