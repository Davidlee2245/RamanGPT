using System;
using System.Runtime.InteropServices;

namespace MS.Win32.Penimc
{
	// Token: 0x02000085 RID: 133
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[Guid("75C6AAEE-2BA4-4008-B523-4F1E033FF049")]
	[ComImport]
	internal interface IPimcContext3
	{
		// Token: 0x06000196 RID: 406
		void ShutdownComm();

		// Token: 0x06000197 RID: 407
		void GetPacketDescriptionInfo(out int cProps, out int cButtons);

		// Token: 0x06000198 RID: 408
		void GetPacketPropertyInfo(int iProp, out Guid guid, out int iMin, out int iMax, out int iUnits, out float flResolution);

		// Token: 0x06000199 RID: 409
		void GetPacketButtonInfo(int iButton, out Guid guid);

		// Token: 0x0600019A RID: 410
		void GetLastSystemEventData(out int evt, out int modifier, out int character, out int x, out int y, out int stylusMode, out int buttonState);
	}
}
