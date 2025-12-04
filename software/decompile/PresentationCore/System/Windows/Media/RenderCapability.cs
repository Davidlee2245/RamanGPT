using System;

namespace System.Windows.Media
{
	// Token: 0x0200069D RID: 1693
	public static class RenderCapability
	{
		// Token: 0x17000EA2 RID: 3746
		// (get) Token: 0x0600434C RID: 17228 RVA: 0x0016AEBC File Offset: 0x001694BC
		public static int Tier
		{
			get
			{
				return MediaContext.CurrentMediaContext.Tier;
			}
		}

		// Token: 0x0600434D RID: 17229 RVA: 0x0016AEC8 File Offset: 0x001694C8
		public static bool IsPixelShaderVersionSupported(short majorVersionRequested, short minorVersionRequested)
		{
			bool result = false;
			if ((majorVersionRequested == 2 && minorVersionRequested == 0) || (majorVersionRequested == 3 && minorVersionRequested == 0))
			{
				MediaContext currentMediaContext = MediaContext.CurrentMediaContext;
				byte b = (byte)(currentMediaContext.PixelShaderVersion >> 8 & 255U);
				byte b2 = (byte)(currentMediaContext.PixelShaderVersion & 255U);
				if ((short)b >= majorVersionRequested)
				{
					result = true;
				}
				else if ((short)b == majorVersionRequested && (short)b2 >= minorVersionRequested)
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x0600434E RID: 17230 RVA: 0x0016AF1C File Offset: 0x0016951C
		public static bool IsPixelShaderVersionSupportedInSoftware(short majorVersionRequested, short minorVersionRequested)
		{
			bool result = false;
			if (majorVersionRequested == 2 && minorVersionRequested == 0)
			{
				result = MediaContext.CurrentMediaContext.HasSSE2Support;
			}
			return result;
		}

		// Token: 0x17000EA3 RID: 3747
		// (get) Token: 0x0600434F RID: 17231 RVA: 0x0016AF3E File Offset: 0x0016953E
		[Obsolete("IsShaderEffectSoftwareRenderingSupported property is deprecated.  Use IsPixelShaderVersionSupportedInSoftware static method instead.")]
		public static bool IsShaderEffectSoftwareRenderingSupported
		{
			get
			{
				return MediaContext.CurrentMediaContext.HasSSE2Support;
			}
		}

		// Token: 0x06004350 RID: 17232 RVA: 0x0016AF4A File Offset: 0x0016954A
		public static int MaxPixelShaderInstructionSlots(short majorVersionRequested, short minorVersionRequested)
		{
			if (majorVersionRequested == 2 && minorVersionRequested == 0)
			{
				return 96;
			}
			if (majorVersionRequested == 3 && minorVersionRequested == 0)
			{
				return (int)MediaContext.CurrentMediaContext.MaxPixelShader30InstructionSlots;
			}
			return 0;
		}

		// Token: 0x17000EA4 RID: 3748
		// (get) Token: 0x06004351 RID: 17233 RVA: 0x0016AF69 File Offset: 0x00169569
		public static Size MaxHardwareTextureSize
		{
			get
			{
				return MediaContext.CurrentMediaContext.MaxTextureSize;
			}
		}

		// Token: 0x140001C9 RID: 457
		// (add) Token: 0x06004352 RID: 17234 RVA: 0x0016AF75 File Offset: 0x00169575
		// (remove) Token: 0x06004353 RID: 17235 RVA: 0x0016AF82 File Offset: 0x00169582
		public static event EventHandler TierChanged
		{
			add
			{
				MediaContext.CurrentMediaContext.TierChanged += value;
			}
			remove
			{
				MediaContext.CurrentMediaContext.TierChanged -= value;
			}
		}

		// Token: 0x04002A9C RID: 10908
		private const string IsShaderEffectSoftwareRenderingSupported_Deprecated = "IsShaderEffectSoftwareRenderingSupported property is deprecated.  Use IsPixelShaderVersionSupportedInSoftware static method instead.";
	}
}
