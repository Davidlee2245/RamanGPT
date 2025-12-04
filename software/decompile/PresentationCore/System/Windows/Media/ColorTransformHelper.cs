using System;
using System.Runtime.InteropServices;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x02000610 RID: 1552
	internal class ColorTransformHelper
	{
		// Token: 0x06003D70 RID: 15728 RVA: 0x00084533 File Offset: 0x00082B33
		internal ColorTransformHelper()
		{
		}

		// Token: 0x06003D71 RID: 15729 RVA: 0x00158E40 File Offset: 0x00157440
		internal void CreateTransform(SafeProfileHandle sourceProfile, SafeProfileHandle destinationProfile)
		{
			if (sourceProfile == null || sourceProfile.IsInvalid)
			{
				throw new ArgumentNullException("sourceProfile");
			}
			if (destinationProfile == null || destinationProfile.IsInvalid)
			{
				throw new ArgumentNullException("destinationProfile");
			}
			IntPtr[] array = new IntPtr[2];
			bool flag = true;
			sourceProfile.DangerousAddRef(ref flag);
			destinationProfile.DangerousAddRef(ref flag);
			try
			{
				array[0] = sourceProfile.DangerousGetHandle();
				array[1] = destinationProfile.DangerousGetHandle();
				uint[] array2 = new uint[2];
				this._transformHandle = UnsafeNativeMethods.Mscms.CreateMultiProfileTransform(array, (uint)array.Length, array2, (uint)array2.Length, 131075U, 0U);
			}
			finally
			{
				sourceProfile.DangerousRelease();
				destinationProfile.DangerousRelease();
			}
			if (this._transformHandle == null || this._transformHandle.IsInvalid)
			{
				HRESULT.Check(Marshal.GetHRForLastWin32Error());
			}
		}

		// Token: 0x06003D72 RID: 15730 RVA: 0x00158F04 File Offset: 0x00157504
		internal void TranslateColors(IntPtr paInputColors, uint numColors, uint inputColorType, IntPtr paOutputColors, uint outputColorType)
		{
			if (this._transformHandle == null || this._transformHandle.IsInvalid)
			{
				throw new InvalidOperationException(SR.Get("Image_ColorTransformInvalid"));
			}
			HRESULT.Check(UnsafeNativeMethods.Mscms.TranslateColors(this._transformHandle, paInputColors, numColors, inputColorType, paOutputColors, outputColorType));
		}

		// Token: 0x040027F5 RID: 10229
		private ColorTransformHandle _transformHandle;

		// Token: 0x040027F6 RID: 10230
		private const uint INTENT_PERCEPTUAL = 0U;

		// Token: 0x040027F7 RID: 10231
		private const uint INTENT_RELATIVE_COLORIMETRIC = 1U;

		// Token: 0x040027F8 RID: 10232
		private const uint INTENT_SATURATION = 2U;

		// Token: 0x040027F9 RID: 10233
		private const uint INTENT_ABSOLUTE_COLORIMETRIC = 3U;

		// Token: 0x040027FA RID: 10234
		private const uint PROOF_MODE = 1U;

		// Token: 0x040027FB RID: 10235
		private const uint NORMAL_MODE = 2U;

		// Token: 0x040027FC RID: 10236
		private const uint BEST_MODE = 3U;

		// Token: 0x040027FD RID: 10237
		private const uint ENABLE_GAMUT_CHECKING = 65536U;

		// Token: 0x040027FE RID: 10238
		private const uint USE_RELATIVE_COLORIMETRIC = 131072U;

		// Token: 0x040027FF RID: 10239
		private const uint FAST_TRANSLATE = 262144U;
	}
}
