using System;
using System.Diagnostics.Contracts;
using System.Diagnostics.Tracing;

namespace MS.Internal.Telemetry.PresentationCore
{
	// Token: 0x02000314 RID: 788
	internal sealed class EventSourceActivity : IDisposable
	{
		// Token: 0x060020F7 RID: 8439 RVA: 0x000EA98C File Offset: 0x000E8F8C
		internal EventSourceActivity(EventSource eventSource) : this(eventSource, default(EventSourceOptions))
		{
		}

		// Token: 0x060020F8 RID: 8440 RVA: 0x000EA9A9 File Offset: 0x000E8FA9
		internal EventSourceActivity(EventSource eventSource, EventSourceOptions startStopOptions) : this(eventSource, startStopOptions, Guid.Empty)
		{
		}

		// Token: 0x060020F9 RID: 8441 RVA: 0x000EA9B8 File Offset: 0x000E8FB8
		internal EventSourceActivity(EventSource eventSource, EventSourceOptions startStopOptions, Guid parentActivityId)
		{
			this._id = Guid.NewGuid();
			base..ctor();
			Contract.Requires<ArgumentNullException>(eventSource != null, "eventSource");
			this._eventSource = eventSource;
			this._startStopOptions = startStopOptions;
			this._parentId = parentActivityId;
		}

		// Token: 0x060020FA RID: 8442 RVA: 0x000EA9F0 File Offset: 0x000E8FF0
		internal EventSourceActivity(EventSourceActivity parentActivity) : this(parentActivity, default(EventSourceOptions))
		{
		}

		// Token: 0x060020FB RID: 8443 RVA: 0x000EAA0D File Offset: 0x000E900D
		internal EventSourceActivity(EventSourceActivity parentActivity, EventSourceOptions startStopOptions)
		{
			this._id = Guid.NewGuid();
			base..ctor();
			Contract.Requires<ArgumentNullException>(parentActivity != null, "parentActivity");
			this._eventSource = parentActivity.EventSource;
			this._startStopOptions = startStopOptions;
			this._parentId = parentActivity.Id;
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x060020FC RID: 8444 RVA: 0x000EAA4D File Offset: 0x000E904D
		internal EventSource EventSource
		{
			get
			{
				return this._eventSource;
			}
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x060020FD RID: 8445 RVA: 0x000EAA55 File Offset: 0x000E9055
		internal Guid Id
		{
			get
			{
				return this._id;
			}
		}

		// Token: 0x060020FE RID: 8446 RVA: 0x000EAA60 File Offset: 0x000E9060
		internal void Start(string eventName)
		{
			Contract.Requires<ArgumentNullException>(eventName != null, "eventName");
			EventSourceActivity.EmptyStruct instance = EventSourceActivity.EmptyStruct.Instance;
			this.Start<EventSourceActivity.EmptyStruct>(eventName, ref instance);
		}

		// Token: 0x060020FF RID: 8447 RVA: 0x000EAA8A File Offset: 0x000E908A
		internal void Start<T>(string eventName, T data)
		{
			this.Start<T>(eventName, ref data);
		}

		// Token: 0x06002100 RID: 8448 RVA: 0x000EAA98 File Offset: 0x000E9098
		internal void Stop(string eventName)
		{
			Contract.Requires<ArgumentNullException>(eventName != null, "eventName");
			EventSourceActivity.EmptyStruct instance = EventSourceActivity.EmptyStruct.Instance;
			this.Stop<EventSourceActivity.EmptyStruct>(eventName, ref instance);
		}

		// Token: 0x06002101 RID: 8449 RVA: 0x000EAAC2 File Offset: 0x000E90C2
		internal void Stop<T>(string eventName, T data)
		{
			this.Stop<T>(eventName, ref data);
		}

		// Token: 0x06002102 RID: 8450 RVA: 0x000EAAD0 File Offset: 0x000E90D0
		internal void Write(string eventName)
		{
			Contract.Requires<ArgumentNullException>(eventName != null, "eventName");
			EventSourceOptions eventSourceOptions = default(EventSourceOptions);
			EventSourceActivity.EmptyStruct instance = EventSourceActivity.EmptyStruct.Instance;
			this.Write<EventSourceActivity.EmptyStruct>(eventName, ref eventSourceOptions, ref instance);
		}

		// Token: 0x06002103 RID: 8451 RVA: 0x000EAB04 File Offset: 0x000E9104
		internal void Write(string eventName, EventSourceOptions options)
		{
			Contract.Requires<ArgumentNullException>(eventName != null, "eventName");
			EventSourceActivity.EmptyStruct instance = EventSourceActivity.EmptyStruct.Instance;
			this.Write<EventSourceActivity.EmptyStruct>(eventName, ref options, ref instance);
		}

		// Token: 0x06002104 RID: 8452 RVA: 0x000EAB30 File Offset: 0x000E9130
		internal void Write<T>(string eventName, T data)
		{
			EventSourceOptions eventSourceOptions = default(EventSourceOptions);
			this.Write<T>(eventName, ref eventSourceOptions, ref data);
		}

		// Token: 0x06002105 RID: 8453 RVA: 0x000EAB50 File Offset: 0x000E9150
		internal void Write<T>(string eventName, EventSourceOptions options, T data)
		{
			this.Write<T>(eventName, ref options, ref data);
		}

		// Token: 0x06002106 RID: 8454 RVA: 0x000EAB60 File Offset: 0x000E9160
		public void Dispose()
		{
			if (this._state == EventSourceActivity.State.Started)
			{
				this._state = EventSourceActivity.State.Stopped;
				EventSourceActivity.EmptyStruct instance = EventSourceActivity.EmptyStruct.Instance;
				this._eventSource.Write<EventSourceActivity.EmptyStruct>("Dispose", ref this._startStopOptions, ref this._id, ref EventSourceActivity._emptyGuid, ref instance);
			}
		}

		// Token: 0x06002107 RID: 8455 RVA: 0x000EABA8 File Offset: 0x000E91A8
		private void Start<T>(string eventName, ref T data)
		{
			if (this._state != EventSourceActivity.State.Initialized)
			{
				throw new InvalidOperationException();
			}
			this._state = EventSourceActivity.State.Started;
			this._startStopOptions.Opcode = EventOpcode.Start;
			this._eventSource.Write<T>(eventName, ref this._startStopOptions, ref this._id, ref this._parentId, ref data);
			this._startStopOptions.Opcode = EventOpcode.Stop;
		}

		// Token: 0x06002108 RID: 8456 RVA: 0x000EAC01 File Offset: 0x000E9201
		private void Write<T>(string eventName, ref EventSourceOptions options, ref T data)
		{
			if (this._state != EventSourceActivity.State.Started)
			{
				throw new InvalidOperationException();
			}
			this._eventSource.Write<T>(eventName, ref options, ref this._id, ref EventSourceActivity._emptyGuid, ref data);
		}

		// Token: 0x06002109 RID: 8457 RVA: 0x000EAC2B File Offset: 0x000E922B
		private void Stop<T>(string eventName, ref T data)
		{
			if (this._state != EventSourceActivity.State.Started)
			{
				throw new InvalidOperationException();
			}
			this._state = EventSourceActivity.State.Stopped;
			this._eventSource.Write<T>(eventName, ref this._startStopOptions, ref this._id, ref EventSourceActivity._emptyGuid, ref data);
		}

		// Token: 0x04001580 RID: 5504
		private static Guid _emptyGuid;

		// Token: 0x04001581 RID: 5505
		private readonly EventSource _eventSource;

		// Token: 0x04001582 RID: 5506
		private EventSourceOptions _startStopOptions;

		// Token: 0x04001583 RID: 5507
		private Guid _parentId;

		// Token: 0x04001584 RID: 5508
		private Guid _id;

		// Token: 0x04001585 RID: 5509
		private EventSourceActivity.State _state;

		// Token: 0x02000315 RID: 789
		private enum State
		{
			// Token: 0x04001587 RID: 5511
			Initialized,
			// Token: 0x04001588 RID: 5512
			Started,
			// Token: 0x04001589 RID: 5513
			Stopped
		}

		// Token: 0x02000316 RID: 790
		[EventData]
		private class EmptyStruct
		{
			// Token: 0x0600210A RID: 8458 RVA: 0x00084533 File Offset: 0x00082B33
			private EmptyStruct()
			{
			}

			// Token: 0x1700067A RID: 1658
			// (get) Token: 0x0600210B RID: 8459 RVA: 0x000EAC61 File Offset: 0x000E9261
			internal static EventSourceActivity.EmptyStruct Instance
			{
				get
				{
					if (EventSourceActivity.EmptyStruct._instance == null)
					{
						EventSourceActivity.EmptyStruct._instance = new EventSourceActivity.EmptyStruct();
					}
					return EventSourceActivity.EmptyStruct._instance;
				}
			}

			// Token: 0x0400158A RID: 5514
			private static EventSourceActivity.EmptyStruct _instance;
		}
	}
}
