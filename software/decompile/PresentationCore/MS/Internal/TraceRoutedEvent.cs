using System;
using System.Diagnostics;

namespace MS.Internal
{
	// Token: 0x02000112 RID: 274
	internal static class TraceRoutedEvent
	{
		// Token: 0x170001CD RID: 461
		// (get) Token: 0x06000DAC RID: 3500 RVA: 0x000A513C File Offset: 0x000A373C
		public static AvTraceDetails RaiseEvent
		{
			get
			{
				if (TraceRoutedEvent._RaiseEvent == null)
				{
					TraceRoutedEvent._RaiseEvent = new AvTraceDetails(1, new string[]
					{
						"Raise RoutedEvent"
					});
				}
				return TraceRoutedEvent._RaiseEvent;
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000DAD RID: 3501 RVA: 0x000A5163 File Offset: 0x000A3763
		public static AvTraceDetails ReRaiseEventAs
		{
			get
			{
				if (TraceRoutedEvent._ReRaiseEventAs == null)
				{
					TraceRoutedEvent._ReRaiseEventAs = new AvTraceDetails(2, new string[]
					{
						"Raise RoutedEvent"
					});
				}
				return TraceRoutedEvent._ReRaiseEventAs;
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000DAE RID: 3502 RVA: 0x000A518A File Offset: 0x000A378A
		public static AvTraceDetails HandleEvent
		{
			get
			{
				if (TraceRoutedEvent._HandleEvent == null)
				{
					TraceRoutedEvent._HandleEvent = new AvTraceDetails(3, new string[]
					{
						"RoutedEvent has set Handled"
					});
				}
				return TraceRoutedEvent._HandleEvent;
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000DAF RID: 3503 RVA: 0x000A51B1 File Offset: 0x000A37B1
		public static AvTraceDetails InvokeHandlers
		{
			get
			{
				if (TraceRoutedEvent._InvokeHandlers == null)
				{
					TraceRoutedEvent._InvokeHandlers = new AvTraceDetails(4, new string[]
					{
						"InvokeHandlers"
					});
				}
				return TraceRoutedEvent._InvokeHandlers;
			}
		}

		// Token: 0x06000DB0 RID: 3504 RVA: 0x000A51D8 File Offset: 0x000A37D8
		public static void Trace(TraceEventType type, AvTraceDetails traceDetails, params object[] parameters)
		{
			TraceRoutedEvent._avTrace.Trace(type, traceDetails.Id, traceDetails.Message, traceDetails.Labels, parameters);
		}

		// Token: 0x06000DB1 RID: 3505 RVA: 0x000A51F9 File Offset: 0x000A37F9
		public static void Trace(TraceEventType type, AvTraceDetails traceDetails)
		{
			TraceRoutedEvent._avTrace.Trace(type, traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[0]);
		}

		// Token: 0x06000DB2 RID: 3506 RVA: 0x000A5220 File Offset: 0x000A3820
		public static void Trace(TraceEventType type, AvTraceDetails traceDetails, object p1)
		{
			TraceRoutedEvent._avTrace.Trace(type, traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1
			});
		}

		// Token: 0x06000DB3 RID: 3507 RVA: 0x000A5258 File Offset: 0x000A3858
		public static void Trace(TraceEventType type, AvTraceDetails traceDetails, object p1, object p2)
		{
			TraceRoutedEvent._avTrace.Trace(type, traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1,
				p2
			});
		}

		// Token: 0x06000DB4 RID: 3508 RVA: 0x000A5294 File Offset: 0x000A3894
		public static void Trace(TraceEventType type, AvTraceDetails traceDetails, object p1, object p2, object p3)
		{
			TraceRoutedEvent._avTrace.Trace(type, traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1,
				p2,
				p3
			});
		}

		// Token: 0x06000DB5 RID: 3509 RVA: 0x000A52D2 File Offset: 0x000A38D2
		public static void TraceActivityItem(AvTraceDetails traceDetails, params object[] parameters)
		{
			TraceRoutedEvent._avTrace.TraceStartStop(traceDetails.Id, traceDetails.Message, traceDetails.Labels, parameters);
		}

		// Token: 0x06000DB6 RID: 3510 RVA: 0x000A52F1 File Offset: 0x000A38F1
		public static void TraceActivityItem(AvTraceDetails traceDetails)
		{
			TraceRoutedEvent._avTrace.TraceStartStop(traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[0]);
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x000A5315 File Offset: 0x000A3915
		public static void TraceActivityItem(AvTraceDetails traceDetails, object p1)
		{
			TraceRoutedEvent._avTrace.TraceStartStop(traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1
			});
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x000A533D File Offset: 0x000A393D
		public static void TraceActivityItem(AvTraceDetails traceDetails, object p1, object p2)
		{
			TraceRoutedEvent._avTrace.TraceStartStop(traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1,
				p2
			});
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x000A5369 File Offset: 0x000A3969
		public static void TraceActivityItem(AvTraceDetails traceDetails, object p1, object p2, object p3)
		{
			TraceRoutedEvent._avTrace.TraceStartStop(traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1,
				p2,
				p3
			});
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000DBA RID: 3514 RVA: 0x000A5399 File Offset: 0x000A3999
		public static bool IsEnabled
		{
			get
			{
				return TraceRoutedEvent._avTrace != null && TraceRoutedEvent._avTrace.IsEnabled;
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000DBB RID: 3515 RVA: 0x000A53AE File Offset: 0x000A39AE
		public static bool IsEnabledOverride
		{
			get
			{
				return TraceRoutedEvent._avTrace.IsEnabledOverride;
			}
		}

		// Token: 0x06000DBC RID: 3516 RVA: 0x000A53BA File Offset: 0x000A39BA
		public static void Refresh()
		{
			TraceRoutedEvent._avTrace.Refresh();
		}

		// Token: 0x04000A3A RID: 2618
		private static AvTrace _avTrace = new AvTrace(() => PresentationTraceSources.RoutedEventSource, delegate()
		{
			PresentationTraceSources._RoutedEventSource = null;
		});

		// Token: 0x04000A3B RID: 2619
		private static AvTraceDetails _RaiseEvent;

		// Token: 0x04000A3C RID: 2620
		private static AvTraceDetails _ReRaiseEventAs;

		// Token: 0x04000A3D RID: 2621
		private static AvTraceDetails _HandleEvent;

		// Token: 0x04000A3E RID: 2622
		private static AvTraceDetails _InvokeHandlers;
	}
}
