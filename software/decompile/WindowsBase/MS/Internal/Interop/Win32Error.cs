using System;
using System.Runtime.InteropServices;

namespace MS.Internal.Interop
{
	// Token: 0x02000084 RID: 132
	[StructLayout(LayoutKind.Explicit)]
	internal struct Win32Error
	{
		// Token: 0x0600052A RID: 1322 RVA: 0x00035BD0 File Offset: 0x000341D0
		public Win32Error(int i)
		{
			this._value = i;
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x00035BD9 File Offset: 0x000341D9
		public static explicit operator HRESULT(Win32Error error)
		{
			if (error._value <= 0)
			{
				return new HRESULT((uint)error._value);
			}
			return HRESULT.Make(true, Facility.Win32, error._value & 65535);
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x00035C03 File Offset: 0x00034203
		public HRESULT ToHRESULT()
		{
			return (HRESULT)this;
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x00035C10 File Offset: 0x00034210
		public static Win32Error GetLastError()
		{
			return new Win32Error(Marshal.GetLastWin32Error());
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x00035C1C File Offset: 0x0003421C
		public override bool Equals(object obj)
		{
			bool result;
			try
			{
				result = (((Win32Error)obj)._value == this._value);
			}
			catch (InvalidCastException)
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x00035C58 File Offset: 0x00034258
		public override int GetHashCode()
		{
			return this._value.GetHashCode();
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x00035C65 File Offset: 0x00034265
		public static bool operator ==(Win32Error errLeft, Win32Error errRight)
		{
			return errLeft._value == errRight._value;
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x00035C75 File Offset: 0x00034275
		public static bool operator !=(Win32Error errLeft, Win32Error errRight)
		{
			return !(errLeft == errRight);
		}

		// Token: 0x04000986 RID: 2438
		[FieldOffset(0)]
		private readonly int _value;

		// Token: 0x04000987 RID: 2439
		public static readonly Win32Error ERROR_SUCCESS = new Win32Error(0);

		// Token: 0x04000988 RID: 2440
		public static readonly Win32Error ERROR_INVALID_FUNCTION = new Win32Error(1);

		// Token: 0x04000989 RID: 2441
		public static readonly Win32Error ERROR_FILE_NOT_FOUND = new Win32Error(2);

		// Token: 0x0400098A RID: 2442
		public static readonly Win32Error ERROR_PATH_NOT_FOUND = new Win32Error(3);

		// Token: 0x0400098B RID: 2443
		public static readonly Win32Error ERROR_TOO_MANY_OPEN_FILES = new Win32Error(4);

		// Token: 0x0400098C RID: 2444
		public static readonly Win32Error ERROR_ACCESS_DENIED = new Win32Error(5);

		// Token: 0x0400098D RID: 2445
		public static readonly Win32Error ERROR_INVALID_HANDLE = new Win32Error(6);

		// Token: 0x0400098E RID: 2446
		public static readonly Win32Error ERROR_OUTOFMEMORY = new Win32Error(14);

		// Token: 0x0400098F RID: 2447
		public static readonly Win32Error ERROR_NO_MORE_FILES = new Win32Error(18);

		// Token: 0x04000990 RID: 2448
		public static readonly Win32Error ERROR_SHARING_VIOLATION = new Win32Error(32);

		// Token: 0x04000991 RID: 2449
		public static readonly Win32Error ERROR_INVALID_PARAMETER = new Win32Error(87);

		// Token: 0x04000992 RID: 2450
		public static readonly Win32Error ERROR_INSUFFICIENT_BUFFER = new Win32Error(122);

		// Token: 0x04000993 RID: 2451
		public static readonly Win32Error ERROR_NESTING_NOT_ALLOWED = new Win32Error(215);

		// Token: 0x04000994 RID: 2452
		public static readonly Win32Error ERROR_KEY_DELETED = new Win32Error(1018);

		// Token: 0x04000995 RID: 2453
		public static readonly Win32Error ERROR_NO_MATCH = new Win32Error(1169);

		// Token: 0x04000996 RID: 2454
		public static readonly Win32Error ERROR_BAD_DEVICE = new Win32Error(1200);

		// Token: 0x04000997 RID: 2455
		public static readonly Win32Error ERROR_CANCELLED = new Win32Error(1223);

		// Token: 0x04000998 RID: 2456
		public static readonly Win32Error ERROR_INVALID_WINDOW_HANDLE = new Win32Error(1400);

		// Token: 0x04000999 RID: 2457
		public static readonly Win32Error ERROR_TIMEOUT = new Win32Error(1460);

		// Token: 0x0400099A RID: 2458
		public static readonly Win32Error ERROR_INVALID_DATATYPE = new Win32Error(1804);
	}
}
