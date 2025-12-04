using System;
using System.Diagnostics.Tracing;
using System.Runtime.CompilerServices;
using MS.Internal.Telemetry.PresentationCore;

namespace System.Windows.Input.Tracing
{
	// Token: 0x020004DC RID: 1244
	internal static class StylusTraceLogger
	{
		// Token: 0x060032E1 RID: 13025 RVA: 0x00134623 File Offset: 0x00132C23
		internal static void LogStartup()
		{
			StylusTraceLogger.Log(StylusTraceLogger.StartupEventTag);
		}

		// Token: 0x060032E2 RID: 13026 RVA: 0x0013462F File Offset: 0x00132C2F
		internal static void LogStatistics(StylusTraceLogger.StylusStatistics stylusData)
		{
			StylusTraceLogger.Requires<ArgumentNullException>(stylusData != null);
			StylusTraceLogger.Log<StylusTraceLogger.StylusStatistics>(StylusTraceLogger.StatisticsTag, stylusData);
		}

		// Token: 0x060032E3 RID: 13027 RVA: 0x00134645 File Offset: 0x00132C45
		internal static void LogReentrancyRetryLimitReached()
		{
			StylusTraceLogger.Log(StylusTraceLogger.ReentrancyRetryLimitTag);
		}

		// Token: 0x060032E4 RID: 13028 RVA: 0x00134651 File Offset: 0x00132C51
		internal static void LogError(string error)
		{
			StylusTraceLogger.Requires<ArgumentNullException>(error != null);
			StylusTraceLogger.Log<StylusTraceLogger.StylusErrorEventData>(StylusTraceLogger.ErrorTag, new StylusTraceLogger.StylusErrorEventData
			{
				Error = error
			});
		}

		// Token: 0x060032E5 RID: 13029 RVA: 0x00134672 File Offset: 0x00132C72
		internal static void LogDeviceConnect(StylusTraceLogger.StylusDeviceInfo deviceInfo)
		{
			StylusTraceLogger.Requires<ArgumentNullException>(deviceInfo != null);
			StylusTraceLogger.Log<StylusTraceLogger.StylusDeviceInfo>(StylusTraceLogger.DeviceConnectTag, deviceInfo);
		}

		// Token: 0x060032E6 RID: 13030 RVA: 0x00134688 File Offset: 0x00132C88
		internal static void LogDeviceDisconnect(int deviceId)
		{
			StylusTraceLogger.Log<StylusTraceLogger.StylusDisconnectInfo>(StylusTraceLogger.DeviceDisconnectTag, new StylusTraceLogger.StylusDisconnectInfo
			{
				Id = deviceId
			});
		}

		// Token: 0x060032E7 RID: 13031 RVA: 0x001346A0 File Offset: 0x00132CA0
		internal static void LogReentrancy([CallerMemberName] string functionName = "")
		{
			StylusTraceLogger.Log<StylusTraceLogger.ReentrancyEvent>(StylusTraceLogger.ReentrancyTag, new StylusTraceLogger.ReentrancyEvent
			{
				FunctionName = functionName
			});
		}

		// Token: 0x060032E8 RID: 13032 RVA: 0x001346B8 File Offset: 0x00132CB8
		internal static void LogShutdown()
		{
			StylusTraceLogger.Log(StylusTraceLogger.ShutdownEventTag);
		}

		// Token: 0x060032E9 RID: 13033 RVA: 0x001346C4 File Offset: 0x00132CC4
		private static void Requires<T>(bool condition) where T : Exception, new()
		{
			if (!condition)
			{
				throw Activator.CreateInstance<T>();
			}
		}

		// Token: 0x060032EA RID: 13034 RVA: 0x001346D4 File Offset: 0x00132CD4
		private static void Log(string tag)
		{
			EventSource provider = TraceLoggingProvider.GetProvider();
			if (provider == null)
			{
				return;
			}
			provider.Write(tag, TelemetryEventSource.MeasuresOptions());
		}

		// Token: 0x060032EB RID: 13035 RVA: 0x001346EB File Offset: 0x00132CEB
		private static void Log<T>(string tag, T data = default(T)) where T : class
		{
			EventSource provider = TraceLoggingProvider.GetProvider();
			if (provider == null)
			{
				return;
			}
			provider.Write<T>(tag, TelemetryEventSource.MeasuresOptions(), data);
		}

		// Token: 0x04002116 RID: 8470
		private static readonly string StartupEventTag = "StylusStartup";

		// Token: 0x04002117 RID: 8471
		private static readonly string ShutdownEventTag = "StylusShutdown";

		// Token: 0x04002118 RID: 8472
		private static readonly string StatisticsTag = "StylusStatistics";

		// Token: 0x04002119 RID: 8473
		private static readonly string ErrorTag = "StylusError";

		// Token: 0x0400211A RID: 8474
		private static readonly string DeviceConnectTag = "StylusConnect";

		// Token: 0x0400211B RID: 8475
		private static readonly string DeviceDisconnectTag = "StylusDisconnect";

		// Token: 0x0400211C RID: 8476
		private static readonly string ReentrancyTag = "StylusReentrancy";

		// Token: 0x0400211D RID: 8477
		private static readonly string ReentrancyRetryLimitTag = "StylusReentrancyRetryLimitReached";

		// Token: 0x020004DD RID: 1245
		[EventData]
		internal class StylusStatistics
		{
			// Token: 0x17000A0D RID: 2573
			// (get) Token: 0x060032ED RID: 13037 RVA: 0x00134761 File Offset: 0x00132D61
			// (set) Token: 0x060032EE RID: 13038 RVA: 0x00134769 File Offset: 0x00132D69
			public StylusTraceLogger.FeatureFlags FeaturesUsed { get; set; }
		}

		// Token: 0x020004DE RID: 1246
		[Flags]
		internal enum FeatureFlags
		{
			// Token: 0x04002120 RID: 8480
			None = 0,
			// Token: 0x04002121 RID: 8481
			CustomTouchDeviceUsed = 1,
			// Token: 0x04002122 RID: 8482
			StylusPluginsUsed = 2,
			// Token: 0x04002123 RID: 8483
			FlickScrollingUsed = 4,
			// Token: 0x04002124 RID: 8484
			PointerStackEnabled = 268435456,
			// Token: 0x04002125 RID: 8485
			WispStackEnabled = 536870912
		}

		// Token: 0x02000532 RID: 1330
		[EventData]
		internal class StylusDeviceInfo
		{
			// Token: 0x0600362C RID: 13868 RVA: 0x00143198 File Offset: 0x00141798
			public StylusDeviceInfo(int id, string name, string pnpId, TabletHardwareCapabilities capabilities, Size tabletSize, Size screenSize, TabletDeviceType deviceType, int maxContacts)
			{
				this.Id = id;
				this.Name = name;
				this.PlugAndPlayId = pnpId;
				this.Capabilities = capabilities.ToString("F");
				this.TabletSize = new StylusTraceLogger.StylusSize(tabletSize);
				this.ScreenSize = new StylusTraceLogger.StylusSize(screenSize);
				this.DeviceType = deviceType.ToString("F");
				this.MaxContacts = maxContacts;
			}

			// Token: 0x17000B1C RID: 2844
			// (get) Token: 0x0600362D RID: 13869 RVA: 0x00143210 File Offset: 0x00141810
			// (set) Token: 0x0600362E RID: 13870 RVA: 0x00143218 File Offset: 0x00141818
			public int Id { get; set; }

			// Token: 0x17000B1D RID: 2845
			// (get) Token: 0x0600362F RID: 13871 RVA: 0x00143221 File Offset: 0x00141821
			// (set) Token: 0x06003630 RID: 13872 RVA: 0x00143229 File Offset: 0x00141829
			public string Name { get; set; }

			// Token: 0x17000B1E RID: 2846
			// (get) Token: 0x06003631 RID: 13873 RVA: 0x00143232 File Offset: 0x00141832
			// (set) Token: 0x06003632 RID: 13874 RVA: 0x0014323A File Offset: 0x0014183A
			public string PlugAndPlayId { get; set; }

			// Token: 0x17000B1F RID: 2847
			// (get) Token: 0x06003633 RID: 13875 RVA: 0x00143243 File Offset: 0x00141843
			// (set) Token: 0x06003634 RID: 13876 RVA: 0x0014324B File Offset: 0x0014184B
			public string Capabilities { get; set; }

			// Token: 0x17000B20 RID: 2848
			// (get) Token: 0x06003635 RID: 13877 RVA: 0x00143254 File Offset: 0x00141854
			// (set) Token: 0x06003636 RID: 13878 RVA: 0x0014325C File Offset: 0x0014185C
			public StylusTraceLogger.StylusSize TabletSize { get; set; }

			// Token: 0x17000B21 RID: 2849
			// (get) Token: 0x06003637 RID: 13879 RVA: 0x00143265 File Offset: 0x00141865
			// (set) Token: 0x06003638 RID: 13880 RVA: 0x0014326D File Offset: 0x0014186D
			public StylusTraceLogger.StylusSize ScreenSize { get; set; }

			// Token: 0x17000B22 RID: 2850
			// (get) Token: 0x06003639 RID: 13881 RVA: 0x00143276 File Offset: 0x00141876
			// (set) Token: 0x0600363A RID: 13882 RVA: 0x0014327E File Offset: 0x0014187E
			public string DeviceType { get; set; }

			// Token: 0x17000B23 RID: 2851
			// (get) Token: 0x0600363B RID: 13883 RVA: 0x00143287 File Offset: 0x00141887
			// (set) Token: 0x0600363C RID: 13884 RVA: 0x0014328F File Offset: 0x0014188F
			public int MaxContacts { get; set; }
		}

		// Token: 0x02000547 RID: 1351
		[EventData]
		internal class ReentrancyEvent
		{
			// Token: 0x17000B54 RID: 2900
			// (get) Token: 0x060036E7 RID: 14055 RVA: 0x00146765 File Offset: 0x00144D65
			// (set) Token: 0x060036E8 RID: 14056 RVA: 0x0014676D File Offset: 0x00144D6D
			public string FunctionName { get; set; } = string.Empty;
		}

		// Token: 0x02000548 RID: 1352
		[EventData]
		internal class StylusSize
		{
			// Token: 0x060036EA RID: 14058 RVA: 0x00146789 File Offset: 0x00144D89
			public StylusSize(Size size)
			{
				this.Width = size.Width;
				this.Height = size.Height;
			}

			// Token: 0x17000B55 RID: 2901
			// (get) Token: 0x060036EB RID: 14059 RVA: 0x001467C9 File Offset: 0x00144DC9
			// (set) Token: 0x060036EC RID: 14060 RVA: 0x001467D1 File Offset: 0x00144DD1
			public double Width { get; set; } = double.NaN;

			// Token: 0x17000B56 RID: 2902
			// (get) Token: 0x060036ED RID: 14061 RVA: 0x001467DA File Offset: 0x00144DDA
			// (set) Token: 0x060036EE RID: 14062 RVA: 0x001467E2 File Offset: 0x00144DE2
			public double Height { get; set; } = double.NaN;
		}

		// Token: 0x02000549 RID: 1353
		[EventData]
		internal class StylusDisconnectInfo
		{
			// Token: 0x17000B57 RID: 2903
			// (get) Token: 0x060036EF RID: 14063 RVA: 0x001467EB File Offset: 0x00144DEB
			// (set) Token: 0x060036F0 RID: 14064 RVA: 0x001467F3 File Offset: 0x00144DF3
			public int Id { get; set; } = -1;
		}

		// Token: 0x0200054A RID: 1354
		[EventData]
		internal class StylusErrorEventData
		{
			// Token: 0x17000B58 RID: 2904
			// (get) Token: 0x060036F2 RID: 14066 RVA: 0x0014680B File Offset: 0x00144E0B
			// (set) Token: 0x060036F3 RID: 14067 RVA: 0x00146813 File Offset: 0x00144E13
			public string Error { get; set; }
		}
	}
}
