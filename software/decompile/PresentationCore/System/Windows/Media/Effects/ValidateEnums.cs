using System;

namespace System.Windows.Media.Effects
{
	// Token: 0x0200089F RID: 2207
	internal static class ValidateEnums
	{
		// Token: 0x0600571E RID: 22302 RVA: 0x001A58CC File Offset: 0x001A3ECC
		public static bool IsShaderRenderModeValid(object valueObject)
		{
			ShaderRenderMode shaderRenderMode = (ShaderRenderMode)valueObject;
			return shaderRenderMode == ShaderRenderMode.Auto || shaderRenderMode == ShaderRenderMode.SoftwareOnly || shaderRenderMode == ShaderRenderMode.HardwareOnly;
		}

		// Token: 0x0600571F RID: 22303 RVA: 0x001A58F0 File Offset: 0x001A3EF0
		public static bool IsKernelTypeValid(object valueObject)
		{
			KernelType kernelType = (KernelType)valueObject;
			return kernelType == KernelType.Gaussian || kernelType == KernelType.Box;
		}

		// Token: 0x06005720 RID: 22304 RVA: 0x001A5910 File Offset: 0x001A3F10
		public static bool IsEdgeProfileValid(object valueObject)
		{
			EdgeProfile edgeProfile = (EdgeProfile)valueObject;
			return edgeProfile == EdgeProfile.Linear || edgeProfile == EdgeProfile.CurvedIn || edgeProfile == EdgeProfile.CurvedOut || edgeProfile == EdgeProfile.BulgedUp;
		}

		// Token: 0x06005721 RID: 22305 RVA: 0x001A5938 File Offset: 0x001A3F38
		public static bool IsRenderingBiasValid(object valueObject)
		{
			RenderingBias renderingBias = (RenderingBias)valueObject;
			return renderingBias == RenderingBias.Performance || renderingBias == RenderingBias.Quality;
		}
	}
}
