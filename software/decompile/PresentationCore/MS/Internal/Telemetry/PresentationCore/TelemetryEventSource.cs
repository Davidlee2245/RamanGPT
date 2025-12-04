using System;
using System.Diagnostics.Tracing;

namespace MS.Internal.Telemetry.PresentationCore
{
	// Token: 0x02000317 RID: 791
	internal class TelemetryEventSource : EventSource
	{
		// Token: 0x0600210C RID: 8460 RVA: 0x000EAC79 File Offset: 0x000E9279
		internal TelemetryEventSource(string eventSourceName) : base(eventSourceName, EventSourceSettings.EtwSelfDescribingEventFormat, TelemetryEventSource.telemetryTraits)
		{
		}

		// Token: 0x0600210D RID: 8461 RVA: 0x000EAC88 File Offset: 0x000E9288
		protected TelemetryEventSource() : base(EventSourceSettings.EtwSelfDescribingEventFormat, TelemetryEventSource.telemetryTraits)
		{
		}

		// Token: 0x0600210E RID: 8462 RVA: 0x000EAC98 File Offset: 0x000E9298
		internal static EventSourceOptions TelemetryOptions()
		{
			return new EventSourceOptions
			{
				Keywords = (EventKeywords)35184372088832L
			};
		}

		// Token: 0x0600210F RID: 8463 RVA: 0x000EACC0 File Offset: 0x000E92C0
		internal static EventSourceOptions MeasuresOptions()
		{
			return new EventSourceOptions
			{
				Keywords = (EventKeywords)70368744177664L
			};
		}

		// Token: 0x06002110 RID: 8464 RVA: 0x000EACE8 File Offset: 0x000E92E8
		internal static EventSourceOptions CriticalDataOptions()
		{
			return new EventSourceOptions
			{
				Keywords = (EventKeywords)140737488355328L
			};
		}

		// Token: 0x0400158B RID: 5515
		internal const EventKeywords Reserved44Keyword = (EventKeywords)17592186044416L;

		// Token: 0x0400158C RID: 5516
		internal const EventKeywords TelemetryKeyword = (EventKeywords)35184372088832L;

		// Token: 0x0400158D RID: 5517
		internal const EventKeywords MeasuresKeyword = (EventKeywords)70368744177664L;

		// Token: 0x0400158E RID: 5518
		internal const EventKeywords CriticalDataKeyword = (EventKeywords)140737488355328L;

		// Token: 0x0400158F RID: 5519
		internal const EventTags CoreData = (EventTags)524288;

		// Token: 0x04001590 RID: 5520
		internal const EventTags InjectXToken = (EventTags)1048576;

		// Token: 0x04001591 RID: 5521
		internal const EventTags RealtimeLatency = (EventTags)2097152;

		// Token: 0x04001592 RID: 5522
		internal const EventTags NormalLatency = (EventTags)4194304;

		// Token: 0x04001593 RID: 5523
		internal const EventTags CriticalPersistence = (EventTags)8388608;

		// Token: 0x04001594 RID: 5524
		internal const EventTags NormalPersistence = (EventTags)16777216;

		// Token: 0x04001595 RID: 5525
		internal const EventTags DropPii = (EventTags)33554432;

		// Token: 0x04001596 RID: 5526
		internal const EventTags HashPii = (EventTags)67108864;

		// Token: 0x04001597 RID: 5527
		internal const EventTags MarkPii = (EventTags)134217728;

		// Token: 0x04001598 RID: 5528
		internal const EventFieldTags DropPiiField = (EventFieldTags)67108864;

		// Token: 0x04001599 RID: 5529
		internal const EventFieldTags HashPiiField = (EventFieldTags)134217728;

		// Token: 0x0400159A RID: 5530
		private static readonly string[] telemetryTraits = new string[]
		{
			"ETW_GROUP",
			"{4f50731a-89cf-4782-b3e0-dce8c90476ba}"
		};
	}
}
