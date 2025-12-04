"""
Raman/SERS RAG Optimization Agent
Uses Retrieval-Augmented Generation to recommend optimal experimental parameters
"""

import numpy as np
from typing import Optional, Dict, Any, List
import asyncio

from hardware.dummy_raonspec import GratingType, SpectrometerSettings, CCDSettings


class RAGOptimizerAgent:
    """
    Agent for optimizing Raman/SERS experimental parameters using RAG
    
    In production, this would:
    - Use ChromaDB/Pinecone for vector storage
    - Index scientific papers, manuals, experimental notes
    - Use OpenAI/Anthropic for reasoning
    - Implement Bayesian optimization for parameter tuning
    """
    
    def __init__(self):
        # In production: initialize vector store and LLM
        self.knowledge_base = self._initialize_dummy_knowledge_base()
        self.optimization_history = []
        
    def _initialize_dummy_knowledge_base(self) -> Dict[str, Any]:
        """Initialize dummy knowledge base"""
        return {
            "sample_types": {
                "cell": {
                    "description": "Biological cells",
                    "typical_laser_power": 5.0,  # mW
                    "typical_exposure": 2.0,  # seconds
                    "typical_accumulations": 5,
                    "recommended_grating": GratingType.GR_1200,
                    "key_peaks": [1003, 1450, 1655, 2900],  # cm-1
                    "notes": "Low laser power to avoid photodamage"
                },
                "sers_substrate": {
                    "description": "SERS substrates with gold/silver nanostructures",
                    "typical_laser_power": 10.0,
                    "typical_exposure": 1.0,
                    "typical_accumulations": 3,
                    "recommended_grating": GratingType.GR_1800,
                    "key_peaks": [1000, 1580, 2900],
                    "notes": "Higher power possible due to enhancement"
                },
                "tissue": {
                    "description": "Biological tissue samples",
                    "typical_laser_power": 8.0,
                    "typical_exposure": 3.0,
                    "typical_accumulations": 10,
                    "recommended_grating": GratingType.GR_1200,
                    "key_peaks": [1003, 1260, 1450, 1655],
                    "notes": "Longer exposure and more accumulations for better SNR"
                },
                "polymer": {
                    "description": "Polymer materials",
                    "typical_laser_power": 15.0,
                    "typical_exposure": 1.5,
                    "typical_accumulations": 5,
                    "recommended_grating": GratingType.GR_1200,
                    "key_peaks": [800, 1450, 2900],
                    "notes": "Can use higher laser power"
                },
                "graphene": {
                    "description": "Graphene and carbon materials",
                    "typical_laser_power": 5.0,
                    "typical_exposure": 2.0,
                    "typical_accumulations": 5,
                    "recommended_grating": GratingType.GR_1800,
                    "key_peaks": [1350, 1580, 2700],
                    "notes": "Watch for laser-induced damage"
                }
            },
            "purposes": {
                "qualitative": {
                    "description": "Quick identification/comparison",
                    "priority": "speed",
                    "accumulation_multiplier": 1.0
                },
                "quantitative": {
                    "description": "Precise measurements for quantification",
                    "priority": "accuracy",
                    "accumulation_multiplier": 2.0
                },
                "mapping": {
                    "description": "Spatial mapping over large area",
                    "priority": "speed_and_consistency",
                    "accumulation_multiplier": 0.8
                }
            }
        }
    
    async def process_command(self, command: str, context: Optional[Dict] = None) -> Dict[str, Any]:
        """Process natural language command"""
        command_lower = command.lower()
        
        if "optimize" in command_lower or "recommend" in command_lower or "parameter" in command_lower:
            # Extract sample type from command
            sample_type = self._extract_sample_type(command_lower)
            purpose = self._extract_purpose(command_lower)
            
            if sample_type:
                result = await self.recommend_parameters(sample_type, None, purpose)
                return {
                    "response": f"Recommended parameters for {sample_type}: {result['summary']}",
                    "agent_used": "rag-optimizer",
                    "data": result
                }
            else:
                return {
                    "response": "Please specify the sample type (e.g., cell, tissue, SERS substrate, polymer, graphene)",
                    "agent_used": "rag-optimizer",
                    "data": {"available_types": list(self.knowledge_base["sample_types"].keys())}
                }
        
        elif "refine" in command_lower or "improve" in command_lower:
            # Iterative optimization based on feedback
            if context and "spectrum" in context:
                result = await self.refine_parameters(context["spectrum"], context.get("issue"))
                return {
                    "response": f"Refined parameters: {result['changes']}",
                    "agent_used": "rag-optimizer",
                    "data": result
                }
        
        return {
            "response": "I can recommend optimal experimental parameters for various sample types. What sample are you working with?",
            "agent_used": "rag-optimizer",
            "data": {"available_types": list(self.knowledge_base["sample_types"].keys())}
        }
    
    def _extract_sample_type(self, text: str) -> Optional[str]:
        """Extract sample type from natural language"""
        for sample_type in self.knowledge_base["sample_types"].keys():
            if sample_type in text:
                return sample_type
        return None
    
    def _extract_purpose(self, text: str) -> str:
        """Extract measurement purpose"""
        if "map" in text or "mapping" in text:
            return "mapping"
        elif "quantit" in text or "precise" in text or "accurate" in text:
            return "quantitative"
        else:
            return "qualitative"
    
    async def recommend_parameters(self,
                                  sample_type: str,
                                  target_peaks: Optional[List[float]] = None,
                                  purpose: str = "qualitative") -> Dict[str, Any]:
        """
        Recommend optimal parameters based on sample type and purpose
        
        In production, this would:
        1. Query vector database for relevant literature
        2. Use LLM to synthesize recommendations
        3. Apply Bayesian optimization based on historical data
        """
        print(f"🔬 Recommending parameters for sample type: {sample_type}, purpose: {purpose}")
        
        if sample_type not in self.knowledge_base["sample_types"]:
            return {
                "error": f"Unknown sample type: {sample_type}",
                "available_types": list(self.knowledge_base["sample_types"].keys())
            }
        
        sample_info = self.knowledge_base["sample_types"][sample_type]
        purpose_info = self.knowledge_base["purposes"][purpose]
        
        # Calculate recommended parameters
        base_laser_power = sample_info["typical_laser_power"]
        base_exposure = sample_info["typical_exposure"]
        base_accumulations = sample_info["typical_accumulations"]
        
        # Adjust based on purpose
        accumulation_multiplier = purpose_info["accumulation_multiplier"]
        recommended_accumulations = int(base_accumulations * accumulation_multiplier)
        
        # Create parameter recommendations
        spectrometer_settings = SpectrometerSettings(
            grating=sample_info["recommended_grating"],
            center_wavelength=520.0,
            laser_power=base_laser_power,
            filter_angle=0.0,
            nd_filter=1.0 if base_laser_power > 10 else 0.0
        )
        
        ccd_settings = CCDSettings(
            exposure_time=base_exposure,
            num_accumulations=recommended_accumulations,
            readout_mode="full_vertical_binning",
            temperature=-70.0
        )
        
        # Generate RAG-style reasoning
        reasoning = self._generate_reasoning(sample_type, purpose, sample_info, purpose_info)
        
        # Create summary
        summary = (f"Laser: {base_laser_power}mW, "
                  f"Exposure: {base_exposure}s, "
                  f"Accumulations: {recommended_accumulations}, "
                  f"Grating: {sample_info['recommended_grating'].value}gr/mm")
        
        result = {
            "sample_type": sample_type,
            "purpose": purpose,
            "summary": summary,
            "spectrometer_settings": {
                "grating": sample_info["recommended_grating"].value,
                "laser_power_mw": base_laser_power,
                "filter_angle": spectrometer_settings.filter_angle,
                "nd_filter": spectrometer_settings.nd_filter
            },
            "ccd_settings": {
                "exposure_time_s": base_exposure,
                "num_accumulations": recommended_accumulations,
                "readout_mode": "full_vertical_binning",
                "temperature_c": -70.0
            },
            "expected_peaks": sample_info["key_peaks"],
            "reasoning": reasoning,
            "notes": sample_info["notes"]
        }
        
        # Store in optimization history
        self.optimization_history.append(result)
        
        print(f"✅ Parameters recommended: {summary}")
        
        return result
    
    def _generate_reasoning(self, sample_type: str, purpose: str, 
                          sample_info: Dict, purpose_info: Dict) -> List[str]:
        """Generate RAG-style reasoning for recommendations"""
        reasoning = []
        
        reasoning.append(
            f"For {sample_type} samples, literature recommends "
            f"{sample_info['typical_laser_power']}mW laser power to "
            f"{'avoid photodamage' if sample_type == 'cell' else 'achieve good signal'}."
        )
        
        reasoning.append(
            f"Using {sample_info['recommended_grating'].value} gr/mm grating "
            f"provides optimal spectral resolution for this sample type."
        )
        
        reasoning.append(
            f"For {purpose} measurements, priority is on {purpose_info['priority']}, "
            f"so accumulations are {'increased' if purpose_info['accumulation_multiplier'] > 1 else 'reduced' if purpose_info['accumulation_multiplier'] < 1 else 'kept standard'} "
            f"accordingly."
        )
        
        reasoning.append(
            f"Expected key peaks at {', '.join(map(str, sample_info['key_peaks']))} cm⁻¹."
        )
        
        return reasoning
    
    async def refine_parameters(self, 
                               current_spectrum: Dict[str, Any],
                               issue: Optional[str] = None) -> Dict[str, Any]:
        """
        Iteratively refine parameters based on acquired spectrum
        Uses Bayesian optimization approach
        """
        print(f"🔧 Refining parameters based on spectrum quality")
        
        # Analyze spectrum quality
        quality_analysis = self._analyze_spectrum_quality(current_spectrum)
        
        # Determine what needs adjustment
        adjustments = {}
        changes_description = []
        
        if quality_analysis["snr"] < 10:
            # Poor SNR - increase exposure or accumulations
            adjustments["exposure_time"] = current_spectrum.get("exposure_time", 1.0) * 1.5
            adjustments["num_accumulations"] = current_spectrum.get("num_accumulations", 1) + 2
            changes_description.append("Increased exposure and accumulations to improve SNR")
        
        if quality_analysis["saturation"]:
            # Saturation detected - reduce laser power or exposure
            adjustments["laser_power"] = current_spectrum.get("laser_power", 10.0) * 0.7
            changes_description.append("Reduced laser power to prevent saturation")
        
        if quality_analysis["weak_signal"]:
            # Weak signal - increase laser power
            adjustments["laser_power"] = min(
                100.0, 
                current_spectrum.get("laser_power", 10.0) * 1.3
            )
            changes_description.append("Increased laser power to boost signal")
        
        if not adjustments:
            changes_description.append("Spectrum quality is good, no adjustments needed")
        
        result = {
            "quality_analysis": quality_analysis,
            "adjustments": adjustments,
            "changes": ", ".join(changes_description)
        }
        
        print(f"✅ Parameter refinement: {result['changes']}")
        
        return result
    
    def _analyze_spectrum_quality(self, spectrum: Dict[str, Any]) -> Dict[str, Any]:
        """Analyze spectrum quality metrics"""
        # Dummy analysis - in production, would analyze actual spectrum data
        
        # Simulate random quality metrics
        snr = np.random.uniform(5, 30)
        saturation = np.random.random() > 0.9
        weak_signal = np.random.random() > 0.8
        baseline_quality = np.random.uniform(0.6, 1.0)
        
        return {
            "snr": snr,
            "saturation": saturation,
            "weak_signal": weak_signal,
            "baseline_quality": baseline_quality,
            "overall_quality": "good" if snr > 15 and not saturation else "needs_improvement"
        }
    
    async def bayesian_optimization_loop(self,
                                        sample_type: str,
                                        num_iterations: int = 5) -> Dict[str, Any]:
        """
        Run iterative Bayesian optimization to find optimal parameters
        
        This is a simplified version - production would use proper BO library
        like scikit-optimize or Ax
        """
        print(f"🔄 Starting Bayesian optimization loop ({num_iterations} iterations)")
        
        # Get initial parameters
        current_params = await self.recommend_parameters(sample_type)
        
        optimization_log = []
        best_score = 0
        best_params = current_params
        
        for i in range(num_iterations):
            print(f"   Iteration {i+1}/{num_iterations}")
            
            # Simulate acquiring spectrum with current parameters
            # In production: actually acquire and analyze spectrum
            score = np.random.uniform(0.5, 1.0)  # Dummy score
            
            optimization_log.append({
                "iteration": i + 1,
                "params": current_params["summary"],
                "score": score
            })
            
            if score > best_score:
                best_score = score
                best_params = current_params
                print(f"   New best score: {score:.3f}")
            
            # Update parameters for next iteration (dummy Bayesian update)
            # In production: use GP surrogate model
            await asyncio.sleep(0.1)
        
        print(f"✅ Optimization complete. Best score: {best_score:.3f}")
        
        return {
            "num_iterations": num_iterations,
            "best_score": best_score,
            "best_parameters": best_params,
            "optimization_log": optimization_log
        }

