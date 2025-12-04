using System;
using System.Runtime.InteropServices;
using MS.Utility;

namespace MS.Win32
{
	// Token: 0x02000009 RID: 9
	internal static class ClassicEtw
	{
		// Token: 0x06000147 RID: 327
		[DllImport("Advapi32.dll", CharSet = CharSet.Unicode)]
		internal static extern uint RegisterTraceGuidsW([In] ClassicEtw.ControlCallback cbFunc, [In] IntPtr context, [In] ref Guid providerGuid, [In] int taskGuidCount, [In] [Out] ref ClassicEtw.TRACE_GUID_REGISTRATION taskGuids, [In] string mofImagePath, [In] string mofResourceName, out ulong regHandle);

		// Token: 0x06000148 RID: 328
		[DllImport("Advapi32.dll")]
		internal static extern uint UnregisterTraceGuids(ulong regHandle);

		// Token: 0x06000149 RID: 329
		[DllImport("Advapi32.dll")]
		internal static extern int GetTraceEnableFlags(ulong traceHandle);

		// Token: 0x0600014A RID: 330
		[DllImport("Advapi32.dll")]
		internal static extern byte GetTraceEnableLevel(ulong traceHandle);

		// Token: 0x0600014B RID: 331
		[DllImport("Advapi32.dll")]
		internal unsafe static extern long GetTraceLoggerHandle(ClassicEtw.WNODE_HEADER* data);

		// Token: 0x0600014C RID: 332
		[DllImport("Advapi32.dll")]
		internal unsafe static extern uint TraceEvent(ulong traceHandle, ClassicEtw.EVENT_HEADER* header);

		// Token: 0x04000788 RID: 1928
		internal const int WNODE_FLAG_TRACED_GUID = 131072;

		// Token: 0x04000789 RID: 1929
		internal const int WNODE_FLAG_USE_MOF_PTR = 1048576;

		// Token: 0x0400078A RID: 1930
		internal const int MAX_MOF_FIELDS = 16;

		// Token: 0x020002B1 RID: 689
		internal struct TRACE_GUID_REGISTRATION
		{
			// Token: 0x04001799 RID: 6041
			internal unsafe Guid* Guid;

			// Token: 0x0400179A RID: 6042
			internal unsafe void* RegHandle;
		}

		// Token: 0x020002B2 RID: 690
		internal struct WNODE_HEADER
		{
			// Token: 0x0400179B RID: 6043
			public uint BufferSize;

			// Token: 0x0400179C RID: 6044
			public uint ProviderId;

			// Token: 0x0400179D RID: 6045
			public ulong HistoricalContext;

			// Token: 0x0400179E RID: 6046
			public ulong TimeStamp;

			// Token: 0x0400179F RID: 6047
			public Guid Guid;

			// Token: 0x040017A0 RID: 6048
			public uint ClientContext;

			// Token: 0x040017A1 RID: 6049
			public uint Flags;
		}

		// Token: 0x020002B3 RID: 691
		internal enum WMIDPREQUESTCODE
		{
			// Token: 0x040017A3 RID: 6051
			GetAllData,
			// Token: 0x040017A4 RID: 6052
			GetSingleInstance,
			// Token: 0x040017A5 RID: 6053
			SetSingleInstance,
			// Token: 0x040017A6 RID: 6054
			SetSingleItem,
			// Token: 0x040017A7 RID: 6055
			EnableEvents,
			// Token: 0x040017A8 RID: 6056
			DisableEvents,
			// Token: 0x040017A9 RID: 6057
			EnableCollection,
			// Token: 0x040017AA RID: 6058
			DisableCollection,
			// Token: 0x040017AB RID: 6059
			RegInfo,
			// Token: 0x040017AC RID: 6060
			ExecuteMethod
		}

		// Token: 0x020002B4 RID: 692
		// (Invoke) Token: 0x060014C3 RID: 5315
		internal unsafe delegate uint ControlCallback(ClassicEtw.WMIDPREQUESTCODE requestCode, IntPtr requestContext, IntPtr reserved, ClassicEtw.WNODE_HEADER* data);

		// Token: 0x020002B5 RID: 693
		internal struct EVENT_TRACE_HEADER
		{
			// Token: 0x040017AD RID: 6061
			public ushort Size;

			// Token: 0x040017AE RID: 6062
			public ushort FieldTypeFlags;

			// Token: 0x040017AF RID: 6063
			public byte Type;

			// Token: 0x040017B0 RID: 6064
			public byte Level;

			// Token: 0x040017B1 RID: 6065
			public ushort Version;

			// Token: 0x040017B2 RID: 6066
			public int ThreadId;

			// Token: 0x040017B3 RID: 6067
			public int ProcessId;

			// Token: 0x040017B4 RID: 6068
			public long TimeStamp;

			// Token: 0x040017B5 RID: 6069
			public Guid Guid;

			// Token: 0x040017B6 RID: 6070
			public uint ClientContext;

			// Token: 0x040017B7 RID: 6071
			public uint Flags;
		}

		// Token: 0x020002B6 RID: 694
		[StructLayout(LayoutKind.Explicit, Size = 304)]
		internal struct EVENT_HEADER
		{
			// Token: 0x040017B8 RID: 6072
			[FieldOffset(0)]
			public ClassicEtw.EVENT_TRACE_HEADER Header;

			// Token: 0x040017B9 RID: 6073
			[FieldOffset(48)]
			public EventData Data;
		}
	}
}
