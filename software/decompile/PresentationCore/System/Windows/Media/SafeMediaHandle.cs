using System;
using MS.Internal;
using MS.Win32.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x02000049 RID: 73
	internal class SafeMediaHandle : SafeMILHandle
	{
		// Token: 0x060000E4 RID: 228 RVA: 0x000849BA File Offset: 0x00082FBA
		internal SafeMediaHandle()
		{
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x000849C2 File Offset: 0x00082FC2
		internal SafeMediaHandle(IntPtr handle)
		{
			base.SetHandle(handle);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00085B91 File Offset: 0x00084191
		protected override bool ReleaseHandle()
		{
			HRESULT.Check(MILMedia.Shutdown(this.handle));
			UnsafeNativeMethods.MILUnknown.ReleaseInterface(ref this.handle);
			return true;
		}
	}
}
