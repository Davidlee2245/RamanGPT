"""
Troubleshooting Agent
Diagnoses issues and provides step-by-step solutions using RAG
"""

from typing import Optional, Dict, Any, List
import asyncio
import os

from hardware.dummy_raonspec import get_raonspec
from hardware.dummy_camera import get_camera


class TroubleshootingAgent:
    """
    Agent for diagnosing and solving Raman spectroscopy issues
    
    Uses RAG database of:
    - Instrument manuals
    - FAQs
    - Common issues database
    - Technical support documents
    
    Provides:
    - Root cause analysis
    - Diagnostic checklists
    - Step-by-step fixes
    """
    
    def __init__(self):
        self.raonspec = get_raonspec()
        self.camera = get_camera()
        self.knowledge_base = self._initialize_troubleshooting_kb()
        self.diagnostic_history = []
        
    def _initialize_troubleshooting_kb(self) -> Dict[str, Any]:
        """Initialize troubleshooting knowledge base"""
        return {
            "weak_signal": {
                "symptoms": ["low intensity", "weak signal", "barely visible peaks"],
                "possible_causes": [
                    {
                        "cause": "Insufficient laser power",
                        "probability": 0.4,
                        "diagnostics": [
                            "Check laser power setting",
                            "Verify laser is enabled",
                            "Check ND filters are not blocking too much power"
                        ],
                        "fixes": [
                            "Increase laser power gradually",
                            "Remove or reduce ND filter",
                            "Verify laser alignment"
                        ]
                    },
                    {
                        "cause": "Poor focus",
                        "probability": 0.3,
                        "diagnostics": [
                            "Check if optical image is sharp",
                            "Verify Z-position",
                            "Check objective lens is clean"
                        ],
                        "fixes": [
                            "Run auto-focus routine",
                            "Manually adjust Z-position",
                            "Clean objective lens"
                        ]
                    },
                    {
                        "cause": "Short exposure time",
                        "probability": 0.2,
                        "diagnostics": [
                            "Check current exposure setting",
                            "Review typical exposure for this sample type"
                        ],
                        "fixes": [
                            "Increase exposure time",
                            "Increase number of accumulations"
                        ]
                    },
                    {
                        "cause": "Sample has low Raman cross-section",
                        "probability": 0.1,
                        "diagnostics": [
                            "Verify sample type",
                            "Check if SERS substrate is being used where needed"
                        ],
                        "fixes": [
                            "Use SERS enhancement",
                            "Increase concentration",
                            "Use resonance Raman if applicable"
                        ]
                    }
                ]
            },
            "ccd_noise": {
                "symptoms": ["noisy spectrum", "high baseline", "spikes"],
                "possible_causes": [
                    {
                        "cause": "CCD temperature not stable",
                        "probability": 0.5,
                        "diagnostics": [
                            "Check CCD temperature reading",
                            "Verify cooling system is working",
                            "Check if temperature has stabilized"
                        ],
                        "fixes": [
                            "Wait for CCD to reach target temperature",
                            "Check cooling system connections",
                            "Verify thermoelectric cooler is functioning"
                        ]
                    },
                    {
                        "cause": "Cosmic ray hits",
                        "probability": 0.2,
                        "diagnostics": [
                            "Look for sharp spikes in spectrum",
                            "Check if spikes change between acquisitions"
                        ],
                        "fixes": [
                            "Use multiple accumulations with outlier rejection",
                            "Apply spike removal algorithm in post-processing"
                        ]
                    },
                    {
                        "cause": "Electrical interference",
                        "probability": 0.2,
                        "diagnostics": [
                            "Check for periodic noise pattern",
                            "Verify grounding connections",
                            "Check for nearby electrical equipment"
                        ],
                        "fixes": [
                            "Improve grounding",
                            "Shield cables",
                            "Move away from interference sources"
                        ]
                    },
                    {
                        "cause": "Excessive ambient light",
                        "probability": 0.1,
                        "diagnostics": [
                            "Check room lighting",
                            "Verify instrument covers are in place"
                        ],
                        "fixes": [
                            "Turn off room lights",
                            "Ensure instrument is properly enclosed",
                            "Check for light leaks"
                        ]
                    }
                ]
            },
            "peak_position_incorrect": {
                "symptoms": ["peaks shifted", "wrong wavenumber", "calibration off"],
                "possible_causes": [
                    {
                        "cause": "Spectrometer not calibrated",
                        "probability": 0.6,
                        "diagnostics": [
                            "Measure known calibration standard (e.g., silicon at 520 cm⁻¹)",
                            "Check calibration date",
                            "Verify grating position"
                        ],
                        "fixes": [
                            "Run wavelength calibration routine",
                            "Use neon or mercury lamp for calibration",
                            "Measure silicon wafer and apply correction"
                        ]
                    },
                    {
                        "cause": "Temperature drift",
                        "probability": 0.2,
                        "diagnostics": [
                            "Check if shift is time-dependent",
                            "Verify instrument temperature stability"
                        ],
                        "fixes": [
                            "Allow instrument to temperature-stabilize",
                            "Control room temperature",
                            "Recalibrate after warmup"
                        ]
                    },
                    {
                        "cause": "Grating position error",
                        "probability": 0.2,
                        "diagnostics": [
                            "Check grating turret position",
                            "Verify correct grating is selected"
                        ],
                        "fixes": [
                            "Re-home grating turret",
                            "Verify grating selection matches configuration",
                            "Contact manufacturer if mechanical issue suspected"
                        ]
                    }
                ]
            },
            "saturation": {
                "symptoms": ["flat-topped peaks", "maxed out signal", "clipping"],
                "possible_causes": [
                    {
                        "cause": "Excessive laser power",
                        "probability": 0.5,
                        "diagnostics": [
                            "Check laser power setting",
                            "Look for flat-topped peaks in spectrum"
                        ],
                        "fixes": [
                            "Reduce laser power",
                            "Add ND filter",
                            "Reduce exposure time"
                        ]
                    },
                    {
                        "cause": "Too long exposure time",
                        "probability": 0.3,
                        "diagnostics": [
                            "Check current exposure setting",
                            "Verify CCD is not saturating"
                        ],
                        "fixes": [
                            "Reduce exposure time",
                            "Reduce number of accumulations"
                        ]
                    },
                    {
                        "cause": "SERS substrate too efficient",
                        "probability": 0.2,
                        "diagnostics": [
                            "Verify using SERS substrate",
                            "Check enhancement factor"
                        ],
                        "fixes": [
                            "Reduce laser power significantly",
                            "Use much shorter exposure",
                            "Dilute sample"
                        ]
                    }
                ]
            },
            "no_signal": {
                "symptoms": ["no peaks", "flat spectrum", "only noise"],
                "possible_causes": [
                    {
                        "cause": "Laser not enabled",
                        "probability": 0.4,
                        "diagnostics": [
                            "Check laser status indicator",
                            "Verify laser power setting",
                            "Check laser safety interlocks"
                        ],
                        "fixes": [
                            "Enable laser",
                            "Check and reset safety interlocks",
                            "Verify laser key is in position"
                        ]
                    },
                    {
                        "cause": "Completely out of focus",
                        "probability": 0.3,
                        "diagnostics": [
                            "Check optical image",
                            "Verify Z-position is reasonable",
                            "Check if objective is in place"
                        ],
                        "fixes": [
                            "Re-establish focus using optical image",
                            "Run coarse Z-scan",
                            "Verify correct objective is mounted"
                        ]
                    },
                    {
                        "cause": "Wrong sample position",
                        "probability": 0.2,
                        "diagnostics": [
                            "Check stage position",
                            "Verify sample is present",
                            "Check if measuring correct location"
                        ],
                        "fixes": [
                            "Move stage to sample location",
                            "Use camera to locate sample",
                            "Run image-to-Raman agent"
                        ]
                    },
                    {
                        "cause": "Optical path blocked",
                        "probability": 0.1,
                        "diagnostics": [
                            "Check all optical elements are in place",
                            "Verify no caps on lenses",
                            "Check filter positions"
                        ],
                        "fixes": [
                            "Remove lens caps",
                            "Check filter wheel positions",
                            "Verify optical path is clear"
                        ]
                    }
                ]
            },
            "focus_problems": {
                "symptoms": ["can't focus", "blurry image", "unstable focus"],
                "possible_causes": [
                    {
                        "cause": "Cover glass thickness mismatch",
                        "probability": 0.3,
                        "diagnostics": [
                            "Check objective specifications",
                            "Verify sample cover glass thickness",
                            "Check correction collar setting"
                        ],
                        "fixes": [
                            "Adjust correction collar on objective",
                            "Use correct cover glass thickness",
                            "Switch to appropriate objective"
                        ]
                    },
                    {
                        "cause": "Z-stage drift",
                        "probability": 0.3,
                        "diagnostics": [
                            "Monitor Z-position over time",
                            "Check for thermal expansion",
                            "Verify stage mechanical integrity"
                        ],
                        "fixes": [
                            "Allow system to thermally stabilize",
                            "Enable Z-drift compensation",
                            "Check stage mounting"
                        ]
                    },
                    {
                        "cause": "Objective lens dirty",
                        "probability": 0.2,
                        "diagnostics": [
                            "Visually inspect objective lens",
                            "Check for oil residue",
                            "Look for dust or fingerprints"
                        ],
                        "fixes": [
                            "Clean objective with lens paper and ethanol",
                            "Remove immersion oil properly",
                            "Use air blower for dust"
                        ]
                    },
                    {
                        "cause": "Sample not flat",
                        "probability": 0.2,
                        "diagnostics": [
                            "Check sample mounting",
                            "Verify sample flatness",
                            "Check for tilt"
                        ],
                        "fixes": [
                            "Remount sample flat",
                            "Use lower magnification objective",
                            "Focus on specific plane of interest"
                        ]
                    }
                ]
            }
        }
    
    async def process_command(self, command: str, context: Optional[Dict] = None) -> Dict[str, Any]:
        """Process troubleshooting request"""
        command_lower = command.lower()
        
        # Identify issue from command
        issue_type = self._identify_issue_type(command_lower)
        
        if issue_type:
            result = await self.diagnose(command, issue_type)
            
            summary = result["diagnosis"]["summary"]
            top_cause = result["recommendations"][0] if result["recommendations"] else None
            
            response = f"**Issue identified**: {summary}\n\n"
            if top_cause:
                response += f"**Most likely cause**: {top_cause['cause']}\n\n"
                response += f"**Quick fix**: {top_cause['fixes'][0]}"
            
            return {
                "response": response,
                "agent_used": "troubleshooting",
                "data": result
            }
        else:
            return {
                "response": "I can help diagnose issues like: weak signal, CCD noise, incorrect peak positions, saturation, no signal, or focus problems. What issue are you experiencing?",
                "agent_used": "troubleshooting",
                "data": {
                    "available_diagnostics": list(self.knowledge_base.keys())
                }
            }
    
    def _identify_issue_type(self, text: str) -> Optional[str]:
        """Identify issue type from description"""
        for issue_type, info in self.knowledge_base.items():
            # Check if any symptom keyword matches
            if any(symptom in text for symptom in info["symptoms"]):
                return issue_type
            # Check issue type directly
            if issue_type.replace("_", " ") in text:
                return issue_type
        return None
    
    async def diagnose(self, issue_description: str, 
                      issue_type: Optional[str] = None) -> Dict[str, Any]:
        """
        Diagnose issue and provide recommendations
        
        Returns:
            - List of possible causes (sorted by probability)
            - Diagnostic checklist for each cause
            - Specific fixes
        """
        print(f"🔍 Diagnosing issue: {issue_description}")
        
        # Identify issue type if not provided
        if issue_type is None:
            issue_type = self._identify_issue_type(issue_description.lower())
        
        if issue_type is None:
            return {
                "diagnosis": {
                    "summary": "Could not identify specific issue type",
                    "issue_type": "unknown"
                },
                "recommendations": [],
                "system_status": await self._get_system_status()
            }
        
        # Get issue information from knowledge base
        issue_info = self.knowledge_base.get(issue_type, {})
        possible_causes = issue_info.get("possible_causes", [])
        
        # Sort by probability
        sorted_causes = sorted(possible_causes, key=lambda x: x["probability"], reverse=True)
        
        # Get current system status
        system_status = await self._get_system_status()
        
        # Build diagnostic report
        diagnosis = {
            "summary": f"Analyzing '{issue_type.replace('_', ' ')}' issue",
            "issue_type": issue_type,
            "symptoms": issue_info.get("symptoms", []),
            "num_possible_causes": len(sorted_causes)
        }
        
        recommendations = []
        for i, cause_info in enumerate(sorted_causes, 1):
            recommendations.append({
                "rank": i,
                "cause": cause_info["cause"],
                "probability": cause_info["probability"],
                "diagnostics": cause_info["diagnostics"],
                "fixes": cause_info["fixes"],
                "automated_check": await self._automated_diagnostic_check(
                    issue_type, 
                    cause_info["cause"],
                    system_status
                )
            })
        
        # Store in history
        self.diagnostic_history.append({
            "issue": issue_description,
            "type": issue_type,
            "diagnosis": diagnosis,
            "timestamp": "now"
        })
        
        print(f"✅ Diagnosis complete. Found {len(recommendations)} possible causes")
        
        return {
            "diagnosis": diagnosis,
            "recommendations": recommendations,
            "system_status": system_status
        }

    async def diagnose_from_file(self, file_path: str, filename: str, description: str = "") -> Dict[str, Any]:
        """Diagnose issue based on an uploaded file (image, Excel, CSV, etc.).

        This is a simplified, domain-agnostic implementation:
        - Uses filename / description keywords (e.g. 'noise', 'weak', 'saturation')
        - Falls back to text description if provided
        - Otherwise runs generic diagnosis with 'weak signal' description
        """
        print(f"🩻 Troubleshooting from file: {filename} ({file_path})")

        # In a real system, here we would:
        # - Parse spectra from CSV/Excel
        # - Run image analysis on spectrum screenshots
        # - Extract numeric metrics (SNR, baseline, saturation, etc.)

        text = f"{filename} {description}".lower()
        if any(k in text for k in ["noise", "noisy", "baseline"]):
            issue_hint = "ccd noise in spectrum"
        elif any(k in text for k in ["weak", "low", "poor"]):
            issue_hint = "signal is very weak"
        elif any(k in text for k in ["shift", "offset", "position"]):
            issue_hint = "peak positions look incorrect"
        elif any(k in text for k in ["saturat", "clipping", "overflow"]):
            issue_hint = "signal appears saturated"
        elif any(k in text for k in ["focus", "blur", "out of focus"]):
            issue_hint = "cannot get good focus"
        else:
            issue_hint = description or "unknown issue from uploaded file"

        return await self.diagnose(issue_hint)
    
    async def _get_system_status(self) -> Dict[str, Any]:
        """Get comprehensive system status for diagnostics"""
        raonspec_status = self.raonspec.get_system_status()
        camera_info = self.camera.get_image_info()
        
        return {
            "raonspec": raonspec_status,
            "camera": camera_info,
            "timestamp": "now"
        }
    
    async def _automated_diagnostic_check(self, 
                                         issue_type: str,
                                         cause: str,
                                         system_status: Dict) -> Dict[str, Any]:
        """
        Perform automated diagnostic checks
        Returns status and potential automatic fixes
        """
        checks = {}
        
        # Check laser status
        if "laser" in cause.lower():
            laser_on = system_status["raonspec"]["spectrometer"]["laser_on"]
            laser_power = system_status["raonspec"]["spectrometer"]["laser_power"]
            
            checks["laser"] = {
                "enabled": laser_on,
                "power_mw": laser_power,
                "status": "OK" if laser_on and laser_power > 0 else "Issue detected"
            }
        
        # Check CCD temperature
        if "ccd" in cause.lower() or "temperature" in cause.lower():
            ccd_temp = system_status["raonspec"]["ccd"]["temperature"]
            ccd_stable = system_status["raonspec"]["ccd"]["stable"]
            
            checks["ccd_temperature"] = {
                "current_temp_c": ccd_temp,
                "stable": ccd_stable,
                "status": "OK" if ccd_stable else "Waiting for stabilization"
            }
        
        # Check focus (simplified check)
        if "focus" in cause.lower():
            current_z = system_status["raonspec"]["stage"]["position"]["z"]
            
            checks["focus"] = {
                "z_position_um": current_z,
                "status": "Manual check recommended"
            }
        
        return checks
    
    async def run_diagnostic_wizard(self, issue_type: str) -> Dict[str, Any]:
        """
        Interactive diagnostic wizard
        Walks through checks step-by-step
        """
        print(f"🧙 Starting diagnostic wizard for: {issue_type}")
        
        issue_info = self.knowledge_base.get(issue_type, {})
        if not issue_info:
            return {"error": "Unknown issue type"}
        
        wizard_steps = []
        
        # Get system status first
        system_status = await self._get_system_status()
        wizard_steps.append({
            "step": 1,
            "action": "System status check",
            "result": system_status,
            "passed": system_status["raonspec"]["initialized"]
        })
        
        # Go through each possible cause
        for i, cause_info in enumerate(issue_info["possible_causes"], 2):
            step_result = {
                "step": i,
                "action": f"Checking: {cause_info['cause']}",
                "diagnostics": cause_info["diagnostics"],
                "automated_check": await self._automated_diagnostic_check(
                    issue_type,
                    cause_info["cause"],
                    system_status
                )
            }
            
            wizard_steps.append(step_result)
            
            # Simulate checking
            await asyncio.sleep(0.1)
        
        print(f"✅ Diagnostic wizard complete ({len(wizard_steps)} steps)")
        
        return {
            "issue_type": issue_type,
            "wizard_steps": wizard_steps,
            "total_steps": len(wizard_steps)
        }

