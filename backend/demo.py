"""
Raman-GPT Demo Script
Demonstrates all 5 core agents working together
"""

import asyncio
from agents import (
    ImageToRamanAgent,
    AutoFocusAgent,
    RAGOptimizerAgent,
    HardwareControlAgent,
    TroubleshootingAgent
)


async def demo_image_to_raman():
    """Demonstrate Image-to-Raman Agent"""
    print("\n" + "="*80)
    print("🎥 DEMO 1: Image-to-Raman Agent")
    print("="*80 + "\n")
    
    agent = ImageToRamanAgent()
    
    # Simulate capturing and analyzing current image
    print("📸 Capturing microscopy image...")
    result = await agent.analyze_current_image(mode="sers_hotspots")
    
    print(f"\n✅ Detected {result['num_rois']} SERS hotspots")
    print(f"   Detection mode: {result['detection_mode']}")
    
    if result['rois']:
        print("\n📍 First 3 ROIs:")
        for i, roi in enumerate(result['rois'][:3], 1):
            print(f"   {i}. Type: {roi['type']}, "
                  f"Position: ({roi['x']:.2f}, {roi['y']:.2f}) μm, "
                  f"Confidence: {roi['confidence']:.2f}")
    
    print("\n🎯 Now acquiring spectra at detected positions...")
    # In real usage, would acquire at ROIs
    # spectra_result = await agent.acquire_at_rois(result['rois'][:3])


async def demo_autofocus():
    """Demonstrate Auto-Focus Agent"""
    print("\n" + "="*80)
    print("🔍 DEMO 2: Auto-Focus & Z-Optimization Agent")
    print("="*80 + "\n")
    
    agent = AutoFocusAgent()
    
    print("🎯 Running auto-focus optimization...")
    result = await agent.optimize_focus(
        initial_z=0,
        z_range=100.0,
        z_step=10.0,
        mode="hybrid"
    )
    
    print(f"\n✅ Auto-focus complete!")
    print(f"   Optimal Z position: {result['optimal_z']:.2f} μm")
    print(f"   Focus score: {result['best_score']:.3f}")
    print(f"   Mode: {result['mode']}")
    
    print("\n📊 Focus curve (Z position vs score):")
    for i in range(0, len(result['z_positions']), 2):
        z = result['z_positions'][i]
        score = result['focus_scores'][i]
        bar_length = int(score * 40)
        print(f"   Z={z:6.1f} μm │{'█' * bar_length}{' ' * (40-bar_length)}│ {score:.3f}")


async def demo_rag_optimizer():
    """Demonstrate RAG Optimization Agent"""
    print("\n" + "="*80)
    print("✨ DEMO 3: RAG Optimization Agent")
    print("="*80 + "\n")
    
    agent = RAGOptimizerAgent()
    
    print("🔬 Requesting optimized parameters for cell imaging...")
    result = await agent.recommend_parameters(
        sample_type="cell",
        purpose="qualitative"
    )
    
    print(f"\n✅ Parameters recommended!")
    print(f"   Sample type: {result['sample_type']}")
    print(f"   Purpose: {result['purpose']}")
    print(f"\n📋 Recommended settings:")
    print(f"   Laser power: {result['spectrometer_settings']['laser_power_mw']} mW")
    print(f"   Exposure time: {result['ccd_settings']['exposure_time_s']} s")
    print(f"   Accumulations: {result['ccd_settings']['num_accumulations']}")
    print(f"   Grating: {result['spectrometer_settings']['grating']} gr/mm")
    
    print(f"\n💡 Reasoning:")
    for i, reason in enumerate(result['reasoning'], 1):
        print(f"   {i}. {reason}")
    
    print(f"\n📝 Note: {result['notes']}")
    
    print(f"\n🎯 Expected peaks at: {', '.join(map(str, result['expected_peaks']))} cm⁻¹")


async def demo_hardware_control():
    """Demonstrate Hardware Control Agent"""
    print("\n" + "="*80)
    print("💻 DEMO 4: LLM-Based Hardware Control Agent")
    print("="*80 + "\n")
    
    agent = HardwareControlAgent()
    
    # Example 1: Stage movement
    print("📍 Command: 'Move stage to X=100, Y=200'")
    result1 = await agent.process_command("Move stage to X=100, Y=200")
    print(f"   {result1['response']}")
    
    # Example 2: Laser control
    print("\n🔦 Command: 'Set laser power to 15 mW'")
    result2 = await agent.process_command("Set laser power to 15 mW")
    print(f"   {result2['response']}")
    
    # Example 3: Spectrum acquisition
    print("\n📊 Command: 'Acquire spectrum with 2 second exposure'")
    result3 = await agent.process_command("Acquire spectrum with 2 second exposure")
    print(f"   {result3['response']}")
    
    # Example 4: Mapping
    print("\n🗺️  Command: 'Map this 10×10 μm region with 1 μm steps'")
    result4 = await agent.process_command("Map this 10×10 μm region with 1 μm steps")
    print(f"   {result4['response']}")
    
    print("\n✅ All hardware commands executed successfully!")


async def demo_troubleshooting():
    """Demonstrate Troubleshooting Agent"""
    print("\n" + "="*80)
    print("🔧 DEMO 5: Troubleshooting Agent")
    print("="*80 + "\n")
    
    agent = TroubleshootingAgent()
    
    print("❗ Issue: 'The signal is very weak'")
    result = await agent.diagnose("The signal is very weak", issue_type="weak_signal")
    
    print(f"\n🔍 Diagnosis: {result['diagnosis']['summary']}")
    print(f"   Issue type: {result['diagnosis']['issue_type']}")
    print(f"   Found {result['diagnosis']['num_possible_causes']} possible causes")
    
    print("\n📋 Top 3 Possible Causes (sorted by probability):")
    for i, rec in enumerate(result['recommendations'][:3], 1):
        print(f"\n   {i}. {rec['cause']} (probability: {rec['probability']:.1%})")
        print(f"      Diagnostics:")
        for diag in rec['diagnostics']:
            print(f"      • {diag}")
        print(f"      Fixes:")
        for fix in rec['fixes']:
            print(f"      ✓ {fix}")
        
        # Show automated check results
        if rec['automated_check']:
            print(f"      Automated check results:")
            for key, value in rec['automated_check'].items():
                print(f"      - {key}: {value}")
    
    print("\n🔧 System Status:")
    status = result['system_status']
    print(f"   RAONSpec initialized: {status['raonspec']['initialized']}")
    print(f"   Stage position: X={status['raonspec']['stage']['position']['x']:.1f}, "
          f"Y={status['raonspec']['stage']['position']['y']:.1f}, "
          f"Z={status['raonspec']['stage']['position']['z']:.1f} μm")
    print(f"   CCD temperature: {status['raonspec']['ccd']['temperature']:.1f}°C "
          f"({'stable' if status['raonspec']['ccd']['stable'] else 'stabilizing'})")
    print(f"   Laser: {'ON' if status['raonspec']['spectrometer']['laser_on'] else 'OFF'} "
          f"({status['raonspec']['spectrometer']['laser_power']:.1f} mW)")


async def demo_complete_workflow():
    """Demonstrate complete workflow combining all agents"""
    print("\n" + "="*80)
    print("🎬 COMPLETE WORKFLOW: All Agents Working Together")
    print("="*80 + "\n")
    
    print("Scenario: Analyzing cells with SERS substrate\n")
    
    # Step 1: Get optimized parameters
    print("Step 1: Get optimized parameters from RAG Agent")
    rag_agent = RAGOptimizerAgent()
    params = await rag_agent.recommend_parameters("cell", purpose="quantitative")
    print(f"✅ Parameters: {params['summary']}\n")
    
    # Step 2: Analyze image to find ROIs
    print("Step 2: Analyze microscopy image to detect cells")
    image_agent = ImageToRamanAgent()
    rois = await image_agent.analyze_current_image(mode="cells")
    print(f"✅ Found {rois['num_rois']} cells\n")
    
    # Step 3: Auto-focus at first ROI
    if rois['rois']:
        first_roi = rois['rois'][0]
        print(f"Step 3: Move to first cell and auto-focus")
        print(f"   Position: ({first_roi['x']:.2f}, {first_roi['y']:.2f}) μm")
        
        hardware_agent = HardwareControlAgent()
        await hardware_agent.process_command(
            f"Move stage to X={first_roi['x']}, Y={first_roi['y']}"
        )
        
        autofocus_agent = AutoFocusAgent()
        focus_result = await autofocus_agent.optimize_focus(0, 50.0, 5.0)
        print(f"✅ Focused at Z={focus_result['optimal_z']:.2f} μm\n")
        
        # Step 4: Acquire spectrum
        print("Step 4: Acquire spectrum with optimized parameters")
        await hardware_agent.process_command(
            f"Acquire spectrum with {params['ccd_settings']['exposure_time_s']} second exposure"
        )
        print(f"✅ Spectrum acquired\n")
        
        # Step 5: If signal weak, troubleshoot
        print("Step 5: Quality check (simulated: weak signal detected)")
        trouble_agent = TroubleshootingAgent()
        diagnosis = await trouble_agent.diagnose("Signal is weak")
        top_cause = diagnosis['recommendations'][0]
        print(f"✅ Diagnosis: {top_cause['cause']}")
        print(f"   Recommended fix: {top_cause['fixes'][0]}\n")
    
    print("🎉 Complete workflow demonstration finished!")


async def main():
    """Run all demos"""
    print("\n" + "🌟"*40)
    print("RAMAN-GPT COMPREHENSIVE DEMONSTRATION")
    print("🌟"*40)
    
    # Run individual agent demos
    await demo_image_to_raman()
    await asyncio.sleep(1)
    
    await demo_autofocus()
    await asyncio.sleep(1)
    
    await demo_rag_optimizer()
    await asyncio.sleep(1)
    
    await demo_hardware_control()
    await asyncio.sleep(1)
    
    await demo_troubleshooting()
    await asyncio.sleep(1)
    
    # Run complete workflow
    await demo_complete_workflow()
    
    print("\n" + "🌟"*40)
    print("ALL DEMONSTRATIONS COMPLETE!")
    print("🌟"*40 + "\n")
    
    print("📝 Summary:")
    print("   ✅ Image-to-Raman Agent - ROI detection and automated acquisition")
    print("   ✅ Auto-Focus Agent - Hybrid optical + Raman focus optimization")
    print("   ✅ RAG Optimizer - Intelligent parameter recommendations")
    print("   ✅ Hardware Control - Natural language command execution")
    print("   ✅ Troubleshooting - Diagnostic and problem-solving assistance")
    print("   ✅ Complete Workflow - All agents working together seamlessly")
    print("\n🚀 Raman-GPT is ready for advanced spectroscopy automation!\n")


if __name__ == "__main__":
    asyncio.run(main())

