using System;
using System.Diagnostics;

namespace MS.Internal
{
	// Token: 0x02000048 RID: 72
	internal static class TraceFreezable
	{
		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x00030DBA File Offset: 0x0002F3BA
		public static AvTraceDetails UnableToFreezeExpression
		{
			get
			{
				if (TraceFreezable._UnableToFreezeExpression == null)
				{
					TraceFreezable._UnableToFreezeExpression = new AvTraceDetails(1, new string[]
					{
						"CanFreeze is returning false because a DependencyProperty on the Freezable has a value that is an expression"
					});
				}
				return TraceFreezable._UnableToFreezeExpression;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060003A1 RID: 929 RVA: 0x00030DE1 File Offset: 0x0002F3E1
		public static AvTraceDetails UnableToFreezeDispatcherObjectWithThreadAffinity
		{
			get
			{
				if (TraceFreezable._UnableToFreezeDispatcherObjectWithThreadAffinity == null)
				{
					TraceFreezable._UnableToFreezeDispatcherObjectWithThreadAffinity = new AvTraceDetails(2, new string[]
					{
						"CanFreeze is returning false because a DependencyProperty on the Freezable has a value that is a DispatcherObject with thread affinity"
					});
				}
				return TraceFreezable._UnableToFreezeDispatcherObjectWithThreadAffinity;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x00030E08 File Offset: 0x0002F408
		public static AvTraceDetails UnableToFreezeFreezableSubProperty
		{
			get
			{
				if (TraceFreezable._UnableToFreezeFreezableSubProperty == null)
				{
					TraceFreezable._UnableToFreezeFreezableSubProperty = new AvTraceDetails(3, new string[]
					{
						"CanFreeze is returning false because a DependencyProperty on the Freezable has a value that is a Freezable that has also returned false from CanFreeze"
					});
				}
				return TraceFreezable._UnableToFreezeFreezableSubProperty;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x00030E2F File Offset: 0x0002F42F
		public static AvTraceDetails UnableToFreezeAnimatedProperties
		{
			get
			{
				if (TraceFreezable._UnableToFreezeAnimatedProperties == null)
				{
					TraceFreezable._UnableToFreezeAnimatedProperties = new AvTraceDetails(4, new string[]
					{
						"CanFreeze is returning false because at least one DependencyProperty on the Freezable is animated."
					});
				}
				return TraceFreezable._UnableToFreezeAnimatedProperties;
			}
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00030E56 File Offset: 0x0002F456
		public static void Trace(TraceEventType type, AvTraceDetails traceDetails, params object[] parameters)
		{
			TraceFreezable._avTrace.Trace(type, traceDetails.Id, traceDetails.Message, traceDetails.Labels, parameters);
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00030E77 File Offset: 0x0002F477
		public static void Trace(TraceEventType type, AvTraceDetails traceDetails)
		{
			TraceFreezable._avTrace.Trace(type, traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[0]);
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00030EA0 File Offset: 0x0002F4A0
		public static void Trace(TraceEventType type, AvTraceDetails traceDetails, object p1)
		{
			TraceFreezable._avTrace.Trace(type, traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1
			});
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00030ED8 File Offset: 0x0002F4D8
		public static void Trace(TraceEventType type, AvTraceDetails traceDetails, object p1, object p2)
		{
			TraceFreezable._avTrace.Trace(type, traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1,
				p2
			});
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00030F14 File Offset: 0x0002F514
		public static void Trace(TraceEventType type, AvTraceDetails traceDetails, object p1, object p2, object p3)
		{
			TraceFreezable._avTrace.Trace(type, traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1,
				p2,
				p3
			});
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00030F52 File Offset: 0x0002F552
		public static void TraceActivityItem(AvTraceDetails traceDetails, params object[] parameters)
		{
			TraceFreezable._avTrace.TraceStartStop(traceDetails.Id, traceDetails.Message, traceDetails.Labels, parameters);
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00030F71 File Offset: 0x0002F571
		public static void TraceActivityItem(AvTraceDetails traceDetails)
		{
			TraceFreezable._avTrace.TraceStartStop(traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[0]);
		}

		// Token: 0x060003AB RID: 939 RVA: 0x00030F95 File Offset: 0x0002F595
		public static void TraceActivityItem(AvTraceDetails traceDetails, object p1)
		{
			TraceFreezable._avTrace.TraceStartStop(traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1
			});
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00030FBD File Offset: 0x0002F5BD
		public static void TraceActivityItem(AvTraceDetails traceDetails, object p1, object p2)
		{
			TraceFreezable._avTrace.TraceStartStop(traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1,
				p2
			});
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00030FE9 File Offset: 0x0002F5E9
		public static void TraceActivityItem(AvTraceDetails traceDetails, object p1, object p2, object p3)
		{
			TraceFreezable._avTrace.TraceStartStop(traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1,
				p2,
				p3
			});
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060003AE RID: 942 RVA: 0x00031019 File Offset: 0x0002F619
		public static bool IsEnabled
		{
			get
			{
				return TraceFreezable._avTrace != null && TraceFreezable._avTrace.IsEnabled;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060003AF RID: 943 RVA: 0x0003102E File Offset: 0x0002F62E
		public static bool IsEnabledOverride
		{
			get
			{
				return TraceFreezable._avTrace.IsEnabledOverride;
			}
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0003103A File Offset: 0x0002F63A
		public static void Refresh()
		{
			TraceFreezable._avTrace.Refresh();
		}

		// Token: 0x0400088F RID: 2191
		private static AvTrace _avTrace = new AvTrace(() => PresentationTraceSources.FreezableSource, delegate()
		{
			PresentationTraceSources._FreezableSource = null;
		});

		// Token: 0x04000890 RID: 2192
		private static AvTraceDetails _UnableToFreezeExpression;

		// Token: 0x04000891 RID: 2193
		private static AvTraceDetails _UnableToFreezeDispatcherObjectWithThreadAffinity;

		// Token: 0x04000892 RID: 2194
		private static AvTraceDetails _UnableToFreezeFreezableSubProperty;

		// Token: 0x04000893 RID: 2195
		private static AvTraceDetails _UnableToFreezeAnimatedProperties;
	}
}
