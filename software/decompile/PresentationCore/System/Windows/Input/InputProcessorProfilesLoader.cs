using System;
using MS.Win32;

namespace System.Windows.Input
{
	// Token: 0x020004AD RID: 1197
	internal static class InputProcessorProfilesLoader
	{
		// Token: 0x06003191 RID: 12689 RVA: 0x00131078 File Offset: 0x0012F678
		internal static UnsafeNativeMethods.ITfInputProcessorProfiles Load()
		{
			UnsafeNativeMethods.ITfInputProcessorProfiles result;
			if (UnsafeNativeMethods.TF_CreateInputProcessorProfiles(out result) == 0)
			{
				return result;
			}
			return null;
		}
	}
}
