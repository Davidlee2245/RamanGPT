using System;
using Microsoft.Win32.SafeHandles;
using MS.Win32.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x0200001C RID: 28
	internal class SafeMILHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x0600004A RID: 74 RVA: 0x00084A75 File Offset: 0x00083075
		internal SafeMILHandle() : base(true)
		{
		}

		// Token: 0x0600004B RID: 75 RVA: 0x00084A7E File Offset: 0x0008307E
		internal SafeMILHandle(IntPtr handle) : base(true)
		{
			base.SetHandle(handle);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x00084A8E File Offset: 0x0008308E
		internal void UpdateEstimatedSize(long estimatedSize)
		{
			if (this._gcPressure != null)
			{
				this._gcPressure.Release();
			}
			if (estimatedSize > 0L)
			{
				this._gcPressure = new SafeMILHandleMemoryPressure(estimatedSize);
				this._gcPressure.AddRef();
			}
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00084ABF File Offset: 0x000830BF
		internal void CopyMemoryPressure(SafeMILHandle original)
		{
			this._gcPressure = original._gcPressure;
			if (this._gcPressure != null)
			{
				this._gcPressure.AddRef();
			}
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00084AE0 File Offset: 0x000830E0
		protected override bool ReleaseHandle()
		{
			UnsafeNativeMethods.MILUnknown.ReleaseInterface(ref this.handle);
			if (this._gcPressure != null)
			{
				this._gcPressure.Release();
				this._gcPressure = null;
			}
			return true;
		}

		// Token: 0x04000051 RID: 81
		private SafeMILHandleMemoryPressure _gcPressure;
	}
}
