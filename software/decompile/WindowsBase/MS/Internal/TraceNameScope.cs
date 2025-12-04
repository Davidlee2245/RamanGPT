using System;
using System.Diagnostics;

namespace MS.Internal
{
	// Token: 0x02000049 RID: 73
	internal static class TraceNameScope
	{
		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x00031072 File Offset: 0x0002F672
		public static AvTraceDetails RegisterName
		{
			get
			{
				if (TraceNameScope._RegisterName == null)
				{
					TraceNameScope._RegisterName = new AvTraceDetails(1, new string[]
					{
						"Name has been registered on INameScope"
					});
				}
				return TraceNameScope._RegisterName;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x00031099 File Offset: 0x0002F699
		public static AvTraceDetails UnregisterName
		{
			get
			{
				if (TraceNameScope._UnregisterName == null)
				{
					TraceNameScope._UnregisterName = new AvTraceDetails(2, new string[]
					{
						"Name has been un-registered on INameScope"
					});
				}
				return TraceNameScope._UnregisterName;
			}
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x000310C0 File Offset: 0x0002F6C0
		public static void Trace(TraceEventType type, AvTraceDetails traceDetails, params object[] parameters)
		{
			TraceNameScope._avTrace.Trace(type, traceDetails.Id, traceDetails.Message, traceDetails.Labels, parameters);
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x000310E1 File Offset: 0x0002F6E1
		public static void Trace(TraceEventType type, AvTraceDetails traceDetails)
		{
			TraceNameScope._avTrace.Trace(type, traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[0]);
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00031108 File Offset: 0x0002F708
		public static void Trace(TraceEventType type, AvTraceDetails traceDetails, object p1)
		{
			TraceNameScope._avTrace.Trace(type, traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1
			});
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00031140 File Offset: 0x0002F740
		public static void Trace(TraceEventType type, AvTraceDetails traceDetails, object p1, object p2)
		{
			TraceNameScope._avTrace.Trace(type, traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1,
				p2
			});
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x0003117C File Offset: 0x0002F77C
		public static void Trace(TraceEventType type, AvTraceDetails traceDetails, object p1, object p2, object p3)
		{
			TraceNameScope._avTrace.Trace(type, traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1,
				p2,
				p3
			});
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x000311BA File Offset: 0x0002F7BA
		public static void TraceActivityItem(AvTraceDetails traceDetails, params object[] parameters)
		{
			TraceNameScope._avTrace.TraceStartStop(traceDetails.Id, traceDetails.Message, traceDetails.Labels, parameters);
		}

		// Token: 0x060003BA RID: 954 RVA: 0x000311D9 File Offset: 0x0002F7D9
		public static void TraceActivityItem(AvTraceDetails traceDetails)
		{
			TraceNameScope._avTrace.TraceStartStop(traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[0]);
		}

		// Token: 0x060003BB RID: 955 RVA: 0x000311FD File Offset: 0x0002F7FD
		public static void TraceActivityItem(AvTraceDetails traceDetails, object p1)
		{
			TraceNameScope._avTrace.TraceStartStop(traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1
			});
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00031225 File Offset: 0x0002F825
		public static void TraceActivityItem(AvTraceDetails traceDetails, object p1, object p2)
		{
			TraceNameScope._avTrace.TraceStartStop(traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1,
				p2
			});
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00031251 File Offset: 0x0002F851
		public static void TraceActivityItem(AvTraceDetails traceDetails, object p1, object p2, object p3)
		{
			TraceNameScope._avTrace.TraceStartStop(traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1,
				p2,
				p3
			});
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060003BE RID: 958 RVA: 0x00031281 File Offset: 0x0002F881
		public static bool IsEnabled
		{
			get
			{
				return TraceNameScope._avTrace != null && TraceNameScope._avTrace.IsEnabled;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060003BF RID: 959 RVA: 0x00031296 File Offset: 0x0002F896
		public static bool IsEnabledOverride
		{
			get
			{
				return TraceNameScope._avTrace.IsEnabledOverride;
			}
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x000312A2 File Offset: 0x0002F8A2
		public static void Refresh()
		{
			TraceNameScope._avTrace.Refresh();
		}

		// Token: 0x04000894 RID: 2196
		private static AvTrace _avTrace = new AvTrace(() => PresentationTraceSources.NameScopeSource, delegate()
		{
			PresentationTraceSources._NameScopeSource = null;
		});

		// Token: 0x04000895 RID: 2197
		private static AvTraceDetails _RegisterName;

		// Token: 0x04000896 RID: 2198
		private static AvTraceDetails _UnregisterName;
	}
}
