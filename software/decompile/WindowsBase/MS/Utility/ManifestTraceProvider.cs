using System;
using MS.Win32;

namespace MS.Utility
{
	// Token: 0x0200002B RID: 43
	internal class ManifestTraceProvider : TraceProvider
	{
		// Token: 0x060002D2 RID: 722 RVA: 0x0002DB10 File Offset: 0x0002C110
		internal ManifestTraceProvider()
		{
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0002DD74 File Offset: 0x0002C374
		internal override void Register(Guid providerGuid)
		{
			ManifestTraceProvider._etwEnabledCallback = new ManifestEtw.EtwEnableCallback(this.EtwEnableCallback);
			ulong value = 0UL;
			ManifestEtw.EventRegister(ref providerGuid, ManifestTraceProvider._etwEnabledCallback, null, ref value);
			this._registrationHandle.Value = value;
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0002DDB2 File Offset: 0x0002C3B2
		private unsafe void EtwEnableCallback(ref Guid sourceId, int isEnabled, byte level, long matchAnyKeywords, long matchAllKeywords, ManifestEtw.EVENT_FILTER_DESCRIPTOR* filterData, void* callbackContext)
		{
			this._enabled = (isEnabled > 0);
			this._level = (EventTrace.Level)level;
			this._keywords = (EventTrace.Keyword)matchAnyKeywords;
			this._matchAllKeyword = (EventTrace.Keyword)matchAllKeywords;
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0002DDD8 File Offset: 0x0002C3D8
		~ManifestTraceProvider()
		{
			if (this._registrationHandle.Value != 0UL)
			{
				try
				{
					ManifestEtw.EventUnregister(this._registrationHandle.Value);
				}
				finally
				{
					this._registrationHandle.Value = 0UL;
				}
			}
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0002DE38 File Offset: 0x0002C438
		internal unsafe override uint EventWrite(EventTrace.Event eventID, EventTrace.Keyword keywords, EventTrace.Level level, int argc, EventData* argv)
		{
			ManifestEtw.EventDescriptor eventDescriptor;
			eventDescriptor.Id = (ushort)eventID;
			eventDescriptor.Version = EventTrace.GetVersionForEvent(eventID);
			eventDescriptor.Channel = 16;
			eventDescriptor.Level = (byte)level;
			eventDescriptor.Opcode = EventTrace.GetOpcodeForEvent(eventID);
			eventDescriptor.Task = EventTrace.GetTaskForEvent(eventID);
			eventDescriptor.Keywords = (long)keywords;
			if (argc == 0)
			{
				argv = null;
			}
			return ManifestEtw.EventWrite(this._registrationHandle.Value, ref eventDescriptor, (uint)argc, argv);
		}

		// Token: 0x04000817 RID: 2071
		private static ManifestEtw.EtwEnableCallback _etwEnabledCallback;
	}
}
