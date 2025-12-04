"""
LLM-Based Hardware Control Agent
Converts natural language commands to RAONSpec API calls
"""

import re
from typing import Optional, Dict, Any, List
import asyncio

from hardware.dummy_raonspec import (
    get_raonspec, 
    GratingType, 
    SpectrometerSettings, 
    CCDSettings,
    AcquisitionMode
)


class HardwareControlAgent:
    """
    Agent for natural language hardware control
    
    Converts commands like:
    - "Map this 10×10 μm region with 0.5 μm step size"
    - "Lower the laser power and re-acquire"
    - "Move stage 50 microns to the right"
    
    Into structured RAONSpec API calls
    """
    
    def __init__(self):
        self.raonspec = get_raonspec()
        self.command_history = []
        
    async def process_command(self, command: str, context: Optional[Dict] = None) -> Dict[str, Any]:
        """Process natural language command and execute hardware actions"""
        print(f"🎮 Processing command: {command}")
        
        command_lower = command.lower()
        
        # Parse command type and parameters
        action_type = self._identify_action_type(command_lower)
        
        try:
            if action_type == "mapping":
                result = await self._handle_mapping_command(command_lower, context)
            elif action_type == "stage_movement":
                result = await self._handle_stage_command(command_lower, context)
            elif action_type == "laser_control":
                result = await self._handle_laser_command(command_lower, context)
            elif action_type == "acquisition":
                result = await self._handle_acquisition_command(command_lower, context)
            elif action_type == "configuration":
                result = await self._handle_configuration_command(command_lower, context)
            else:
                result = {
                    "success": False,
                    "message": "I couldn't understand that command. Try something like 'Map 10×10 μm with 1 μm steps' or 'Move stage to X=100, Y=200'",
                    "suggestions": [
                        "Map this 10×10 μm region",
                        "Move stage 50 μm to the right",
                        "Set laser power to 10 mW",
                        "Acquire spectrum with 2 second exposure"
                    ]
                }
            
            # Store in history
            self.command_history.append({
                "command": command,
                "action_type": action_type,
                "result": result
            })
            
            response = result.get("message", "Command executed successfully")
            
            return {
                "response": response,
                "agent_used": "hardware-control",
                "data": result
            }
            
        except Exception as e:
            return {
                "response": f"Error executing command: {str(e)}",
                "agent_used": "hardware-control",
                "data": {"error": str(e)}
            }
    
    def _identify_action_type(self, command: str) -> str:
        """Identify the type of action from command"""
        if any(word in command for word in ["map", "mapping", "scan", "grid"]):
            return "mapping"
        elif any(word in command for word in ["move", "go to", "position", "stage"]):
            return "stage_movement"
        elif any(word in command for word in ["laser", "power"]):
            return "laser_control"
        elif any(word in command for word in ["acquire", "measure", "spectrum", "spectra"]):
            return "acquisition"
        elif any(word in command for word in ["set", "configure", "grating", "filter", "exposure"]):
            return "configuration"
        else:
            return "unknown"
    
    async def _handle_mapping_command(self, command: str, context: Optional[Dict]) -> Dict[str, Any]:
        """Handle mapping commands"""
        print("🗺️  Handling mapping command")
        
        # Extract parameters using regex
        # Look for patterns like "10x10", "10×10", "10 by 10"
        size_pattern = r'(\d+\.?\d*)\s*[x×by]\s*(\d+\.?\d*)'
        size_match = re.search(size_pattern, command)
        
        # Look for step size
        step_pattern = r'(\d+\.?\d*)\s*[μu]?m?\s*step'
        step_match = re.search(step_pattern, command)
        
        if size_match:
            x_size = float(size_match.group(1))
            y_size = float(size_match.group(2))
        else:
            # Default values
            x_size = 10.0
            y_size = 10.0
        
        step_size = float(step_match.group(1)) if step_match else 1.0
        
        # Get current position as starting point
        current_pos = self.raonspec.stage.get_position()
        
        # Set up CCD settings
        ccd_settings = CCDSettings(
            exposure_time=1.0,
            num_accumulations=2
        )
        
        # Run mapping
        results = self.raonspec.run_mapping(
            x_start=current_pos.x,
            y_start=current_pos.y,
            z=current_pos.z,
            x_size=x_size,
            y_size=y_size,
            step_size=step_size,
            ccd_settings=ccd_settings
        )
        
        num_points = len(results)
        
        return {
            "success": True,
            "action": "mapping",
            "message": f"Completed 2D mapping: {x_size}×{y_size} μm with {step_size} μm steps ({num_points} points)",
            "parameters": {
                "x_size": x_size,
                "y_size": y_size,
                "step_size": step_size,
                "num_points": num_points
            },
            "data": results
        }
    
    async def _handle_stage_command(self, command: str, context: Optional[Dict]) -> Dict[str, Any]:
        """Handle stage movement commands"""
        print("🎯 Handling stage movement command")
        
        # Extract coordinates
        # Patterns: "X=100", "to X 100", "100 microns right"
        x_pattern = r'x[=:\s]+(\d+\.?\d*)'
        y_pattern = r'y[=:\s]+(\d+\.?\d*)'
        z_pattern = r'z[=:\s]+(\d+\.?\d*)'
        
        x_match = re.search(x_pattern, command)
        y_match = re.search(y_pattern, command)
        z_match = re.search(z_pattern, command)
        
        # Check for relative movements
        if "right" in command or "left" in command or "up" in command or "down" in command:
            # Relative movement
            distance_pattern = r'(\d+\.?\d*)\s*[μu]?m?'
            distance_match = re.search(distance_pattern, command)
            distance = float(distance_match.group(1)) if distance_match else 10.0
            
            dx, dy, dz = 0, 0, 0
            
            if "right" in command:
                dx = distance
            elif "left" in command:
                dx = -distance
            
            if "up" in command:
                dy = distance
            elif "down" in command:
                dy = -distance
            
            if "forward" in command:
                dz = distance
            elif "backward" in command or "back" in command:
                dz = -distance
            
            self.raonspec.stage.move_relative(dx=dx, dy=dy, dz=dz)
            
            message = f"Moved stage by: dX={dx}, dY={dy}, dZ={dz} μm"
        else:
            # Absolute movement
            x = float(x_match.group(1)) if x_match else None
            y = float(y_match.group(1)) if y_match else None
            z = float(z_match.group(1)) if z_match else None
            
            self.raonspec.stage.move_absolute(x=x, y=y, z=z)
            
            coords = []
            if x is not None:
                coords.append(f"X={x}")
            if y is not None:
                coords.append(f"Y={y}")
            if z is not None:
                coords.append(f"Z={z}")
            
            message = f"Moved stage to: {', '.join(coords)} μm"
        
        current_pos = self.raonspec.stage.get_position()
        
        return {
            "success": True,
            "action": "stage_movement",
            "message": message,
            "current_position": {
                "x": current_pos.x,
                "y": current_pos.y,
                "z": current_pos.z
            }
        }
    
    async def _handle_laser_command(self, command: str, context: Optional[Dict]) -> Dict[str, Any]:
        """Handle laser control commands"""
        print("🔬 Handling laser command")
        
        # Extract power value
        power_pattern = r'(\d+\.?\d*)\s*m?w'
        power_match = re.search(power_pattern, command)
        
        if "on" in command or "enable" in command:
            self.raonspec.spectrometer.laser_enable(True)
            message = "Laser enabled"
        elif "off" in command or "disable" in command:
            self.raonspec.spectrometer.laser_enable(False)
            message = "Laser disabled"
        elif power_match:
            power = float(power_match.group(1))
            self.raonspec.spectrometer.set_laser_power(power)
            message = f"Laser power set to {power} mW"
        elif "lower" in command or "decrease" in command or "reduce" in command:
            current_power = self.raonspec.spectrometer.settings.laser_power
            new_power = max(1.0, current_power * 0.7)
            self.raonspec.spectrometer.set_laser_power(new_power)
            message = f"Laser power reduced to {new_power:.1f} mW"
        elif "higher" in command or "increase" in command or "boost" in command:
            current_power = self.raonspec.spectrometer.settings.laser_power
            new_power = min(100.0, current_power * 1.3)
            self.raonspec.spectrometer.set_laser_power(new_power)
            message = f"Laser power increased to {new_power:.1f} mW"
        else:
            message = "Please specify laser power or on/off"
        
        return {
            "success": True,
            "action": "laser_control",
            "message": message,
            "laser_power": self.raonspec.spectrometer.settings.laser_power,
            "laser_on": self.raonspec.spectrometer.laser_on
        }
    
    async def _handle_acquisition_command(self, command: str, context: Optional[Dict]) -> Dict[str, Any]:
        """Handle spectrum acquisition commands"""
        print("📊 Handling acquisition command")
        
        # Extract parameters
        exposure_pattern = r'(\d+\.?\d*)\s*s(?:ec)?(?:ond)?'
        accum_pattern = r'(\d+)\s*accum'
        
        exposure_match = re.search(exposure_pattern, command)
        accum_match = re.search(accum_pattern, command)
        
        exposure = float(exposure_match.group(1)) if exposure_match else 1.0
        accumulations = int(accum_match.group(1)) if accum_match else 1
        
        # Set up CCD settings
        ccd_settings = CCDSettings(
            exposure_time=exposure,
            num_accumulations=accumulations
        )
        
        # Acquire spectrum
        wavenumbers, intensities = self.raonspec.spectrometer.acquire_spectrum(ccd_settings)
        
        current_pos = self.raonspec.stage.get_position()
        
        message = f"Acquired spectrum (exposure: {exposure}s, accumulations: {accumulations})"
        
        return {
            "success": True,
            "action": "acquisition",
            "message": message,
            "settings": {
                "exposure_time": exposure,
                "num_accumulations": accumulations
            },
            "position": {
                "x": current_pos.x,
                "y": current_pos.y,
                "z": current_pos.z
            },
            "spectrum": {
                "wavenumbers": wavenumbers.tolist()[:10],  # First 10 points for preview
                "intensities": intensities.tolist()[:10],
                "num_points": len(wavenumbers)
            }
        }
    
    async def _handle_configuration_command(self, command: str, context: Optional[Dict]) -> Dict[str, Any]:
        """Handle configuration commands"""
        print("⚙️  Handling configuration command")
        
        changes = []
        
        # Check for grating change
        if "600" in command or "gr 600" in command:
            self.raonspec.spectrometer.set_grating(GratingType.GR_600)
            changes.append("Grating: 600 gr/mm")
        elif "1200" in command or "gr 1200" in command:
            self.raonspec.spectrometer.set_grating(GratingType.GR_1200)
            changes.append("Grating: 1200 gr/mm")
        elif "1800" in command or "gr 1800" in command:
            self.raonspec.spectrometer.set_grating(GratingType.GR_1800)
            changes.append("Grating: 1800 gr/mm")
        
        # Check for CCD temperature
        temp_pattern = r'(-?\d+)\s*[°c]?'
        temp_match = re.search(temp_pattern, command)
        if temp_match and "temp" in command:
            temp = float(temp_match.group(1))
            self.raonspec.ccd.set_temperature(temp)
            changes.append(f"CCD temperature: {temp}°C")
        
        if changes:
            message = "Configuration updated: " + ", ".join(changes)
        else:
            message = "No configuration changes detected"
        
        return {
            "success": True,
            "action": "configuration",
            "message": message,
            "changes": changes
        }
    
    async def execute_command(self, command: str, parameters: Optional[Dict] = None) -> Dict[str, Any]:
        """Alias for process_command"""
        result = await self.process_command(command, parameters)
        return result.get("data", {})

