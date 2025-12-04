using System;
using Microsoft.Win32.SafeHandles;
using MS.Win32.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x02000046 RID: 70
	internal class ColorTransformHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060000DA RID: 218 RVA: 0x00084A75 File Offset: 0x00083075
		internal ColorTransformHandle() : base(true)
		{
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00084A7E File Offset: 0x0008307E
		internal ColorTransformHandle(IntPtr profile) : base(true)
		{
			base.SetHandle(profile);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00085B77 File Offset: 0x00084177
		protected override bool ReleaseHandle()
		{
			return UnsafeNativeMethods.Mscms.DeleteColorTransform(this.handle);
		}
	}
}
