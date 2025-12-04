using System;
using System.Runtime.InteropServices;

namespace MS.Win32.Penimc
{
	// Token: 0x02000084 RID: 132
	[Guid("CEB1EF24-BB4E-498B-9DF7-12887ED0EB24")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	internal interface IPimcTablet3
	{
		// Token: 0x06000185 RID: 389
		void GetKey(out int key);

		// Token: 0x06000186 RID: 390
		void GetName([MarshalAs(UnmanagedType.LPWStr)] out string name);

		// Token: 0x06000187 RID: 391
		void GetPlugAndPlayId([MarshalAs(UnmanagedType.LPWStr)] out string plugAndPlayId);

		// Token: 0x06000188 RID: 392
		void GetTabletAndDisplaySize(out int tabletWidth, out int tabletHeight, out int displayWidth, out int displayHeight);

		// Token: 0x06000189 RID: 393
		void GetHardwareCaps(out int caps);

		// Token: 0x0600018A RID: 394
		void GetDeviceType(out int devType);

		// Token: 0x0600018B RID: 395
		void RefreshCursorInfo();

		// Token: 0x0600018C RID: 396
		void GetCursorCount(out int cCursors);

		// Token: 0x0600018D RID: 397
		void GetCursorInfo(int iCursor, [MarshalAs(UnmanagedType.LPWStr)] out string sName, out int id, [MarshalAs(UnmanagedType.Bool)] out bool fInverted);

		// Token: 0x0600018E RID: 398
		void GetCursorButtonCount(int iCursor, out int cButtons);

		// Token: 0x0600018F RID: 399
		void GetCursorButtonInfo(int iCursor, int iButton, [MarshalAs(UnmanagedType.LPWStr)] out string sName, out Guid guid);

		// Token: 0x06000190 RID: 400
		void IsPropertySupported(Guid guid, [MarshalAs(UnmanagedType.Bool)] out bool fSupported);

		// Token: 0x06000191 RID: 401
		void GetPropertyInfo(Guid guid, out int min, out int max, out int units, out float resolution);

		// Token: 0x06000192 RID: 402
		void CreateContext(IntPtr handle, [MarshalAs(UnmanagedType.Bool)] bool fEnable, uint timeout, out IPimcContext3 IPimcContext, out int key, out long commHandle);

		// Token: 0x06000193 RID: 403
		void GetPacketDescriptionInfo(out int cProps, out int cButtons);

		// Token: 0x06000194 RID: 404
		void GetPacketPropertyInfo(int iProp, out Guid guid, out int iMin, out int iMax, out int iUnits, out float flResolution);

		// Token: 0x06000195 RID: 405
		void GetPacketButtonInfo(int iButton, out Guid guid);
	}
}
