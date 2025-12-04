using System;
using MS.Internal;
using MS.Win32;

namespace MS.Utility
{
	// Token: 0x0200002A RID: 42
	internal sealed class ClassicTraceProvider : TraceProvider
	{
		// Token: 0x060002CD RID: 717 RVA: 0x0002DB10 File Offset: 0x0002C110
		internal ClassicTraceProvider()
		{
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0002DB18 File Offset: 0x0002C118
		internal unsafe override void Register(Guid providerGuid)
		{
			Guid guid = new Guid(3029687280U, 15089, 18240, 180, 117, 153, 5, 93, 63, 233, 170);
			ClassicTraceProvider._etwProc = new ClassicEtw.ControlCallback(this.EtwEnableCallback);
			ClassicEtw.TRACE_GUID_REGISTRATION trace_GUID_REGISTRATION;
			trace_GUID_REGISTRATION.Guid = &guid;
			trace_GUID_REGISTRATION.RegHandle = null;
			ulong value;
			ClassicEtw.RegisterTraceGuidsW(ClassicTraceProvider._etwProc, IntPtr.Zero, ref providerGuid, 1, ref trace_GUID_REGISTRATION, null, null, out value);
			this._registrationHandle.Value = value;
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0002DBA0 File Offset: 0x0002C1A0
		private unsafe uint EtwEnableCallback(ClassicEtw.WMIDPREQUESTCODE requestCode, IntPtr context, IntPtr bufferSize, ClassicEtw.WNODE_HEADER* buffer)
		{
			uint result;
			try
			{
				if (requestCode != ClassicEtw.WMIDPREQUESTCODE.EnableEvents)
				{
					if (requestCode != ClassicEtw.WMIDPREQUESTCODE.DisableEvents)
					{
						this._enabled = false;
						this._traceHandle = 0UL;
					}
					else
					{
						this._enabled = false;
						this._traceHandle = 0UL;
						this._level = EventTrace.Level.LogAlways;
						this._keywords = (EventTrace.Keyword)0;
					}
				}
				else
				{
					this._traceHandle = buffer->HistoricalContext;
					this._keywords = (EventTrace.Keyword)ClassicEtw.GetTraceEnableFlags(buffer->HistoricalContext);
					this._level = (EventTrace.Level)ClassicEtw.GetTraceEnableLevel(buffer->HistoricalContext);
					this._enabled = true;
				}
				result = 0U;
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex))
				{
					throw;
				}
				result = 0U;
			}
			return result;
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0002DC44 File Offset: 0x0002C244
		~ClassicTraceProvider()
		{
			ClassicEtw.UnregisterTraceGuids(this._registrationHandle.Value);
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0002DC7C File Offset: 0x0002C27C
		internal unsafe override uint EventWrite(EventTrace.Event eventID, EventTrace.Keyword keywords, EventTrace.Level level, int argc, EventData* argv)
		{
			ClassicEtw.EVENT_HEADER event_HEADER;
			event_HEADER.Header.ClientContext = 0U;
			event_HEADER.Header.Flags = 1179648U;
			event_HEADER.Header.Guid = EventTrace.GetGuidForEvent(eventID);
			event_HEADER.Header.Level = (byte)level;
			event_HEADER.Header.Type = EventTrace.GetOpcodeForEvent(eventID);
			event_HEADER.Header.Version = (ushort)EventTrace.GetVersionForEvent(eventID);
			EventData* ptr = &event_HEADER.Data;
			if (argc > 16)
			{
				argc = 16;
			}
			event_HEADER.Header.Size = (ushort)(argc * sizeof(EventData) + 48);
			for (int i = 0; i < argc; i++)
			{
				ptr[i].Ptr = argv[i].Ptr;
				ptr[i].Size = argv[i].Size;
			}
			return ClassicEtw.TraceEvent(this._traceHandle, &event_HEADER);
		}

		// Token: 0x04000815 RID: 2069
		private ulong _traceHandle;

		// Token: 0x04000816 RID: 2070
		private static ClassicEtw.ControlCallback _etwProc;
	}
}
