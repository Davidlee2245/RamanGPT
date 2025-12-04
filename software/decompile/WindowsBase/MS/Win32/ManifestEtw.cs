using System;
using System.Runtime.InteropServices;
using MS.Utility;

namespace MS.Win32
{
	// Token: 0x02000008 RID: 8
	internal static class ManifestEtw
	{
		// Token: 0x06000144 RID: 324
		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		internal unsafe static extern uint EventRegister([In] ref Guid providerId, [In] ManifestEtw.EtwEnableCallback enableCallback, [In] void* callbackContext, [In] [Out] ref ulong registrationHandle);

		// Token: 0x06000145 RID: 325
		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		internal static extern uint EventUnregister([In] ulong registrationHandle);

		// Token: 0x06000146 RID: 326
		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
		internal unsafe static extern uint EventWrite([In] ulong registrationHandle, [In] ref ManifestEtw.EventDescriptor eventDescriptor, [In] uint userDataCount, [In] EventData* userData);

		// Token: 0x020002AE RID: 686
		// (Invoke) Token: 0x060014BF RID: 5311
		internal unsafe delegate void EtwEnableCallback([In] ref Guid sourceId, [In] int isEnabled, [In] byte level, [In] long matchAnyKeywords, [In] long matchAllKeywords, [In] ManifestEtw.EVENT_FILTER_DESCRIPTOR* filterData, [In] void* callbackContext);

		// Token: 0x020002AF RID: 687
		internal struct EVENT_FILTER_DESCRIPTOR
		{
			// Token: 0x0400178F RID: 6031
			public long Ptr;

			// Token: 0x04001790 RID: 6032
			public int Size;

			// Token: 0x04001791 RID: 6033
			public int Type;
		}

		// Token: 0x020002B0 RID: 688
		[StructLayout(LayoutKind.Explicit, Size = 16)]
		internal struct EventDescriptor
		{
			// Token: 0x04001792 RID: 6034
			[FieldOffset(0)]
			internal ushort Id;

			// Token: 0x04001793 RID: 6035
			[FieldOffset(2)]
			internal byte Version;

			// Token: 0x04001794 RID: 6036
			[FieldOffset(3)]
			internal byte Channel;

			// Token: 0x04001795 RID: 6037
			[FieldOffset(4)]
			internal byte Level;

			// Token: 0x04001796 RID: 6038
			[FieldOffset(5)]
			internal byte Opcode;

			// Token: 0x04001797 RID: 6039
			[FieldOffset(6)]
			internal ushort Task;

			// Token: 0x04001798 RID: 6040
			[FieldOffset(8)]
			internal long Keywords;
		}
	}
}
