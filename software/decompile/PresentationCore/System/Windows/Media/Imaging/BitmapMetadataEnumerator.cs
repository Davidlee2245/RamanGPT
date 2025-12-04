using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using MS.Internal;
using MS.Internal.PresentationCore;
using MS.Win32.PresentationCore;

namespace System.Windows.Media.Imaging
{
	// Token: 0x0200088F RID: 2191
	internal struct BitmapMetadataEnumerator : IEnumerator<string>, IEnumerator, IDisposable
	{
		// Token: 0x17001234 RID: 4660
		// (get) Token: 0x060056AE RID: 22190 RVA: 0x001A3B55 File Offset: 0x001A2155
		object IEnumerator.Current
		{
			get
			{
				return this.Current;
			}
		}

		// Token: 0x060056AF RID: 22191 RVA: 0x001A3B60 File Offset: 0x001A2160
		public bool MoveNext()
		{
			if (this._fStarted && this._current == null)
			{
				return false;
			}
			this._fStarted = true;
			IntPtr zero = IntPtr.Zero;
			int num = 0;
			try
			{
				int hr = UnsafeNativeMethods.EnumString.Next(this._enumeratorHandle, 1, ref zero, ref num);
				if (HRESULT.IsWindowsCodecError(hr))
				{
					this._current = null;
					return false;
				}
				HRESULT.Check(hr);
				if (num == 0)
				{
					this._current = null;
					return false;
				}
				this._current = Marshal.PtrToStringUni(zero);
			}
			finally
			{
				if (zero != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(zero);
					zero = IntPtr.Zero;
				}
			}
			return true;
		}

		// Token: 0x060056B0 RID: 22192 RVA: 0x001A3C04 File Offset: 0x001A2204
		public void Reset()
		{
			HRESULT.Check(UnsafeNativeMethods.EnumString.Reset(this._enumeratorHandle));
			this._current = null;
			this._fStarted = false;
		}

		// Token: 0x17001235 RID: 4661
		// (get) Token: 0x060056B1 RID: 22193 RVA: 0x001A3C24 File Offset: 0x001A2224
		public string Current
		{
			get
			{
				if (this._current != null)
				{
					return this._current;
				}
				if (!this._fStarted)
				{
					throw new InvalidOperationException(SR.Get("Enumerator_NotStarted"));
				}
				throw new InvalidOperationException(SR.Get("Enumerator_ReachedEnd"));
			}
		}

		// Token: 0x060056B2 RID: 22194 RVA: 0x00087B63 File Offset: 0x00086163
		void IDisposable.Dispose()
		{
		}

		// Token: 0x060056B3 RID: 22195 RVA: 0x001A3C5C File Offset: 0x001A225C
		internal BitmapMetadataEnumerator(SafeMILHandle metadataHandle)
		{
			HRESULT.Check(UnsafeNativeMethods.WICMetadataQueryReader.GetEnumerator(metadataHandle, out this._enumeratorHandle));
			this._current = null;
			this._fStarted = false;
		}

		// Token: 0x0400301F RID: 12319
		private SafeMILHandle _enumeratorHandle;

		// Token: 0x04003020 RID: 12320
		private string _current;

		// Token: 0x04003021 RID: 12321
		private bool _fStarted;
	}
}
