using System;
using System.Runtime.InteropServices;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32;
using MS.Win32.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x0200060E RID: 1550
	internal struct ColorContextHelper
	{
		// Token: 0x06003D65 RID: 15717 RVA: 0x00158C1B File Offset: 0x0015721B
		internal void OpenColorProfile(ref UnsafeNativeMethods.PROFILE profile)
		{
			this._profileHandle = UnsafeNativeMethods.Mscms.OpenColorProfile(ref profile, 1U, 1U, 3U);
		}

		// Token: 0x06003D66 RID: 15718 RVA: 0x00158C2C File Offset: 0x0015722C
		internal bool GetColorProfileHeader(out UnsafeNativeMethods.PROFILEHEADER header)
		{
			if (this.IsInvalid)
			{
				throw new InvalidOperationException(SR.Get("Image_ColorContextInvalid"));
			}
			return UnsafeNativeMethods.Mscms.GetColorProfileHeader(this._profileHandle, out header);
		}

		// Token: 0x06003D67 RID: 15719 RVA: 0x00158C54 File Offset: 0x00157254
		internal void GetColorProfileFromHandle(byte[] buffer, ref uint bufferSize)
		{
			Invariant.Assert(buffer == null || (ulong)bufferSize <= (ulong)((long)buffer.Length));
			if (this.IsInvalid)
			{
				throw new InvalidOperationException(SR.Get("Image_ColorContextInvalid"));
			}
			if (!UnsafeNativeMethods.Mscms.GetColorProfileFromHandle(this._profileHandle, buffer, ref bufferSize) && buffer != null)
			{
				HRESULT.Check(Marshal.GetHRForLastWin32Error());
			}
		}

		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x06003D68 RID: 15720 RVA: 0x00158CAC File Offset: 0x001572AC
		internal bool IsInvalid
		{
			get
			{
				return this._profileHandle == null || this._profileHandle.IsInvalid;
			}
		}

		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x06003D69 RID: 15721 RVA: 0x00158CC3 File Offset: 0x001572C3
		internal SafeProfileHandle ProfileHandle
		{
			get
			{
				return this._profileHandle;
			}
		}

		// Token: 0x040027F4 RID: 10228
		private SafeProfileHandle _profileHandle;
	}
}
