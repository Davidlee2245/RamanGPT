using System;
using System.Runtime.InteropServices;
using System.Windows.Input;

namespace System.Windows.Interop
{
	// Token: 0x02000584 RID: 1412
	public static class CursorInteropHelper
	{
		// Token: 0x06003892 RID: 14482 RVA: 0x0014A919 File Offset: 0x00148F19
		public static Cursor Create(SafeHandle cursorHandle)
		{
			return CursorInteropHelper.CriticalCreate(cursorHandle);
		}

		// Token: 0x06003893 RID: 14483 RVA: 0x0014A921 File Offset: 0x00148F21
		internal static Cursor CriticalCreate(SafeHandle cursorHandle)
		{
			return new Cursor(cursorHandle);
		}
	}
}
