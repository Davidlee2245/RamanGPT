using System;
using MS.Internal.Interop;
using MS.Internal.PresentationCore;

namespace MS.Win32
{
	// Token: 0x02000009 RID: 9
	[FriendAccessAllowed]
	internal sealed class SafeSystemMetrics
	{
		// Token: 0x06000011 RID: 17 RVA: 0x00084533 File Offset: 0x00082B33
		private SafeSystemMetrics()
		{
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000846EE File Offset: 0x00082CEE
		internal static int DoubleClickDeltaX
		{
			get
			{
				return UnsafeNativeMethods.GetSystemMetrics(SM.CXDOUBLECLK);
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000013 RID: 19 RVA: 0x000846F7 File Offset: 0x00082CF7
		internal static int DoubleClickDeltaY
		{
			get
			{
				return UnsafeNativeMethods.GetSystemMetrics(SM.CYDOUBLECLK);
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00084700 File Offset: 0x00082D00
		internal static int DragDeltaX
		{
			get
			{
				return UnsafeNativeMethods.GetSystemMetrics(SM.CXDRAG);
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00084709 File Offset: 0x00082D09
		internal static int DragDeltaY
		{
			get
			{
				return UnsafeNativeMethods.GetSystemMetrics(SM.CYDRAG);
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00084712 File Offset: 0x00082D12
		internal static bool IsImmEnabled
		{
			get
			{
				return UnsafeNativeMethods.GetSystemMetrics(SM.IMMENABLED) != 0;
			}
		}
	}
}
