using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using MS.Internal.PresentationCore;
using MS.Win32.PresentationCore;

namespace MS.Utility
{
	// Token: 0x02000004 RID: 4
	[FriendAccessAllowed]
	internal static class PerfService
	{
		// Token: 0x06000003 RID: 3 RVA: 0x000844DC File Offset: 0x00082ADC
		internal static long GetPerfElementID2(object element, string extraData)
		{
			return (long)PerfService.perfElementIds.GetValue(element, delegate(object key)
			{
				long nextPerfElementId = SafeNativeMethods.GetNextPerfElementId();
				if (EventTrace.IsEnabled(EventTrace.Keyword.KeywordGeneral, EventTrace.Level.Verbose))
				{
					Type type = key.GetType();
					Assembly assembly = type.Assembly;
					if (key != assembly)
					{
						EventTrace.EventProvider.TraceEvent(EventTrace.Event.PerfElementIDAssignment, EventTrace.Keyword.KeywordGeneral, EventTrace.Level.Verbose, new object[]
						{
							nextPerfElementId,
							type.FullName,
							extraData,
							PerfService.GetPerfElementID2(assembly, assembly.FullName)
						});
					}
				}
				return nextPerfElementId;
			});
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00084512 File Offset: 0x00082B12
		internal static long GetPerfElementID(object element)
		{
			return PerfService.GetPerfElementID2(element, string.Empty);
		}

		// Token: 0x04000001 RID: 1
		private static ConditionalWeakTable<object, object> perfElementIds = new ConditionalWeakTable<object, object>();
	}
}
