using System;
using System.Diagnostics;

namespace MS.Internal
{
	// Token: 0x02000047 RID: 71
	internal static class TraceDependencyProperty
	{
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600038E RID: 910 RVA: 0x00030B02 File Offset: 0x0002F102
		public static AvTraceDetails ApplyTemplateContent
		{
			get
			{
				if (TraceDependencyProperty._ApplyTemplateContent == null)
				{
					TraceDependencyProperty._ApplyTemplateContent = new AvTraceDetails(1, new string[]
					{
						"Apply template"
					});
				}
				return TraceDependencyProperty._ApplyTemplateContent;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600038F RID: 911 RVA: 0x00030B29 File Offset: 0x0002F129
		public static AvTraceDetails Register
		{
			get
			{
				if (TraceDependencyProperty._Register == null)
				{
					TraceDependencyProperty._Register = new AvTraceDetails(2, new string[]
					{
						"Registered DependencyProperty"
					});
				}
				return TraceDependencyProperty._Register;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000390 RID: 912 RVA: 0x00030B50 File Offset: 0x0002F150
		public static AvTraceDetails UpdateEffectiveValueStart
		{
			get
			{
				if (TraceDependencyProperty._UpdateEffectiveValueStart == null)
				{
					TraceDependencyProperty._UpdateEffectiveValueStart = new AvTraceDetails(3, new string[]
					{
						"Update effective DP value (Start)"
					});
				}
				return TraceDependencyProperty._UpdateEffectiveValueStart;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000391 RID: 913 RVA: 0x00030B77 File Offset: 0x0002F177
		public static AvTraceDetails UpdateEffectiveValueStop
		{
			get
			{
				if (TraceDependencyProperty._UpdateEffectiveValueStop == null)
				{
					TraceDependencyProperty._UpdateEffectiveValueStop = new AvTraceDetails(4, new string[]
					{
						"Update effective DP value (Stop)"
					});
				}
				return TraceDependencyProperty._UpdateEffectiveValueStop;
			}
		}

		// Token: 0x06000392 RID: 914 RVA: 0x00030B9E File Offset: 0x0002F19E
		public static void Trace(TraceEventType type, AvTraceDetails traceDetails, params object[] parameters)
		{
			TraceDependencyProperty._avTrace.Trace(type, traceDetails.Id, traceDetails.Message, traceDetails.Labels, parameters);
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00030BBF File Offset: 0x0002F1BF
		public static void Trace(TraceEventType type, AvTraceDetails traceDetails)
		{
			TraceDependencyProperty._avTrace.Trace(type, traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[0]);
		}

		// Token: 0x06000394 RID: 916 RVA: 0x00030BE8 File Offset: 0x0002F1E8
		public static void Trace(TraceEventType type, AvTraceDetails traceDetails, object p1)
		{
			TraceDependencyProperty._avTrace.Trace(type, traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1
			});
		}

		// Token: 0x06000395 RID: 917 RVA: 0x00030C20 File Offset: 0x0002F220
		public static void Trace(TraceEventType type, AvTraceDetails traceDetails, object p1, object p2)
		{
			TraceDependencyProperty._avTrace.Trace(type, traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1,
				p2
			});
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00030C5C File Offset: 0x0002F25C
		public static void Trace(TraceEventType type, AvTraceDetails traceDetails, object p1, object p2, object p3)
		{
			TraceDependencyProperty._avTrace.Trace(type, traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1,
				p2,
				p3
			});
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00030C9A File Offset: 0x0002F29A
		public static void TraceActivityItem(AvTraceDetails traceDetails, params object[] parameters)
		{
			TraceDependencyProperty._avTrace.TraceStartStop(traceDetails.Id, traceDetails.Message, traceDetails.Labels, parameters);
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00030CB9 File Offset: 0x0002F2B9
		public static void TraceActivityItem(AvTraceDetails traceDetails)
		{
			TraceDependencyProperty._avTrace.TraceStartStop(traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[0]);
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00030CDD File Offset: 0x0002F2DD
		public static void TraceActivityItem(AvTraceDetails traceDetails, object p1)
		{
			TraceDependencyProperty._avTrace.TraceStartStop(traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1
			});
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00030D05 File Offset: 0x0002F305
		public static void TraceActivityItem(AvTraceDetails traceDetails, object p1, object p2)
		{
			TraceDependencyProperty._avTrace.TraceStartStop(traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1,
				p2
			});
		}

		// Token: 0x0600039B RID: 923 RVA: 0x00030D31 File Offset: 0x0002F331
		public static void TraceActivityItem(AvTraceDetails traceDetails, object p1, object p2, object p3)
		{
			TraceDependencyProperty._avTrace.TraceStartStop(traceDetails.Id, traceDetails.Message, traceDetails.Labels, new object[]
			{
				p1,
				p2,
				p3
			});
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600039C RID: 924 RVA: 0x00030D61 File Offset: 0x0002F361
		public static bool IsEnabled
		{
			get
			{
				return TraceDependencyProperty._avTrace != null && TraceDependencyProperty._avTrace.IsEnabled;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600039D RID: 925 RVA: 0x00030D76 File Offset: 0x0002F376
		public static bool IsEnabledOverride
		{
			get
			{
				return TraceDependencyProperty._avTrace.IsEnabledOverride;
			}
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00030D82 File Offset: 0x0002F382
		public static void Refresh()
		{
			TraceDependencyProperty._avTrace.Refresh();
		}

		// Token: 0x0400088A RID: 2186
		private static AvTrace _avTrace = new AvTrace(() => PresentationTraceSources.DependencyPropertySource, delegate()
		{
			PresentationTraceSources._DependencyPropertySource = null;
		});

		// Token: 0x0400088B RID: 2187
		private static AvTraceDetails _ApplyTemplateContent;

		// Token: 0x0400088C RID: 2188
		private static AvTraceDetails _Register;

		// Token: 0x0400088D RID: 2189
		private static AvTraceDetails _UpdateEffectiveValueStart;

		// Token: 0x0400088E RID: 2190
		private static AvTraceDetails _UpdateEffectiveValueStop;
	}
}
