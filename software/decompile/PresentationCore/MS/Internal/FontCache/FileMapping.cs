using System;
using System.IO;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;
using MS.Internal.PresentationCore;
using MS.Win32;

namespace MS.Internal.FontCache
{
	// Token: 0x020002D5 RID: 725
	[FriendAccessAllowed]
	internal class FileMapping : UnmanagedMemoryStream
	{
		// Token: 0x06001EBC RID: 7868 RVA: 0x000E5954 File Offset: 0x000E3F54
		~FileMapping()
		{
			this.Dispose(false);
		}

		// Token: 0x06001EBD RID: 7869 RVA: 0x000E5984 File Offset: 0x000E3F84
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (!this._disposed)
			{
				if (disposing)
				{
					if (this._viewHandle != null)
					{
						this._viewHandle.Dispose();
					}
					if (this._mappingHandle != null)
					{
						this._mappingHandle.Dispose();
					}
				}
				Invariant.Assert(!this.CanWrite);
			}
			this._disposed = true;
		}

		// Token: 0x06001EBE RID: 7870 RVA: 0x000E59E0 File Offset: 0x000E3FE0
		internal unsafe void OpenFile(string fileName)
		{
			NativeMethods.SECURITY_ATTRIBUTES security_ATTRIBUTES = new NativeMethods.SECURITY_ATTRIBUTES();
			try
			{
				long quadPart;
				using (SafeFileHandle safeFileHandle = UnsafeNativeMethods.CreateFile(fileName, 2147483648U, 1U, null, 3, 0, IntPtr.Zero))
				{
					if (safeFileHandle.IsInvalid)
					{
						Util.ThrowWin32Exception(Marshal.GetLastWin32Error(), fileName);
					}
					UnsafeNativeMethods.LARGE_INTEGER large_INTEGER = default(UnsafeNativeMethods.LARGE_INTEGER);
					if (!UnsafeNativeMethods.GetFileSizeEx(safeFileHandle, ref large_INTEGER))
					{
						throw new IOException(SR.Get("IOExceptionWithFileName", new object[]
						{
							fileName
						}));
					}
					quadPart = large_INTEGER.QuadPart;
					if (quadPart == 0L)
					{
						throw new FileFormatException(new Uri(fileName));
					}
					this._mappingHandle = UnsafeNativeMethods.CreateFileMapping(safeFileHandle, security_ATTRIBUTES, 2, 0U, 0U, null);
				}
				if (this._mappingHandle.IsInvalid)
				{
					throw new IOException(SR.Get("IOExceptionWithFileName", new object[]
					{
						fileName
					}));
				}
				this._viewHandle = UnsafeNativeMethods.MapViewOfFileEx(this._mappingHandle, 4, 0, 0, IntPtr.Zero, IntPtr.Zero);
				if (this._viewHandle.IsInvalid)
				{
					throw new IOException(SR.Get("IOExceptionWithFileName", new object[]
					{
						fileName
					}));
				}
				base.Initialize((byte*)this._viewHandle.Memory, quadPart, quadPart, FileAccess.Read);
			}
			finally
			{
				security_ATTRIBUTES.Release();
				security_ATTRIBUTES = null;
			}
		}

		// Token: 0x040014DC RID: 5340
		private UnsafeNativeMethods.SafeViewOfFileHandle _viewHandle;

		// Token: 0x040014DD RID: 5341
		private UnsafeNativeMethods.SafeFileMappingHandle _mappingHandle;

		// Token: 0x040014DE RID: 5342
		private bool _disposed;
	}
}
