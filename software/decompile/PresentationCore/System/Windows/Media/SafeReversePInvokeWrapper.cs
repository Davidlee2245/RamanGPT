using System;
using Microsoft.Win32.SafeHandles;
using MS.Internal;
using MS.Win32.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x02000029 RID: 41
	internal class SafeReversePInvokeWrapper : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x06000083 RID: 131 RVA: 0x00084A75 File Offset: 0x00083075
		internal SafeReversePInvokeWrapper() : base(true)
		{
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00085B24 File Offset: 0x00084124
		internal SafeReversePInvokeWrapper(IntPtr delegatePtr) : base(true)
		{
			IntPtr handle;
			HRESULT.Check(UnsafeNativeMethods.MilCoreApi.MilCreateReversePInvokeWrapper(delegatePtr, out handle));
			base.SetHandle(handle);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x00085B4C File Offset: 0x0008414C
		protected override bool ReleaseHandle()
		{
			if (this.handle != IntPtr.Zero)
			{
				UnsafeNativeMethods.MilCoreApi.MilReleasePInvokePtrBlocking(this.handle);
			}
			UnsafeNativeMethods.MILUnknown.ReleaseInterface(ref this.handle);
			return true;
		}
	}
}
