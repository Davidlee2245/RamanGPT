using System;
using System.Diagnostics.Tracing;

namespace MS.Internal.Telemetry.PresentationCore
{
	// Token: 0x02000318 RID: 792
	internal static class TraceLoggingProvider
	{
		// Token: 0x06002112 RID: 8466 RVA: 0x000EAD2C File Offset: 0x000E932C
		internal static EventSource GetProvider()
		{
			if (TraceLoggingProvider._logger == null)
			{
				object lockObject = TraceLoggingProvider._lockObject;
				lock (lockObject)
				{
					if (TraceLoggingProvider._logger == null)
					{
						try
						{
							TraceLoggingProvider._logger = new TelemetryEventSource(TraceLoggingProvider.ProviderName);
						}
						catch (ArgumentException)
						{
						}
					}
				}
			}
			return TraceLoggingProvider._logger;
		}

		// Token: 0x0400159B RID: 5531
		private static EventSource _logger;

		// Token: 0x0400159C RID: 5532
		private static object _lockObject = new object();

		// Token: 0x0400159D RID: 5533
		private static readonly string ProviderName = "Microsoft.DOTNET.WPF.PresentationCore";
	}
}
