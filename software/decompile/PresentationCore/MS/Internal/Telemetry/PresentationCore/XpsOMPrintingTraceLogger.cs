using System;
using System.Diagnostics.Tracing;

namespace MS.Internal.Telemetry.PresentationCore
{
	// Token: 0x02000319 RID: 793
	internal static class XpsOMPrintingTraceLogger
	{
		// Token: 0x06002114 RID: 8468 RVA: 0x000EADAE File Offset: 0x000E93AE
		internal static void LogXpsOMStatus(bool enabled)
		{
			EventSource provider = TraceLoggingProvider.GetProvider();
			if (provider == null)
			{
				return;
			}
			provider.Write<XpsOMPrintingTraceLogger.XpsOMStatus>(XpsOMPrintingTraceLogger.XpsOMEnabled, TelemetryEventSource.MeasuresOptions(), new XpsOMPrintingTraceLogger.XpsOMStatus
			{
				Enabled = enabled
			});
		}

		// Token: 0x0400159E RID: 5534
		private static readonly string XpsOMEnabled = "XpsOMEnabled";

		// Token: 0x0200031A RID: 794
		[EventData]
		internal class XpsOMStatus
		{
			// Token: 0x1700067B RID: 1659
			// (get) Token: 0x06002116 RID: 8470 RVA: 0x000EADE1 File Offset: 0x000E93E1
			// (set) Token: 0x06002117 RID: 8471 RVA: 0x000EADE9 File Offset: 0x000E93E9
			public bool Enabled { get; set; } = true;
		}
	}
}
