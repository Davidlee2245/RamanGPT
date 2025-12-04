using System;
using Microsoft.Win32.SafeHandles;
using MS.Win32.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x02000047 RID: 71
	internal class SafeProfileHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060000DD RID: 221 RVA: 0x00084A75 File Offset: 0x00083075
		internal SafeProfileHandle() : base(true)
		{
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00084A7E File Offset: 0x0008307E
		internal SafeProfileHandle(IntPtr profile) : base(true)
		{
			base.SetHandle(profile);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00085B84 File Offset: 0x00084184
		protected override bool ReleaseHandle()
		{
			return UnsafeNativeMethods.Mscms.CloseColorProfile(this.handle);
		}
	}
}
