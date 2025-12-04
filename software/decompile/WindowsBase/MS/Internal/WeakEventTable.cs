using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows;
using System.Windows.Threading;

namespace MS.Internal
{
	// Token: 0x0200005A RID: 90
	internal class WeakEventTable : DispatcherObject
	{
		// Token: 0x06000414 RID: 1044 RVA: 0x000319A4 File Offset: 0x0002FFA4
		private WeakEventTable()
		{
			new WeakEventTable.WeakEventTableShutDownListener(this);
			this._cleanupHelper = new CleanupHelper(new Func<bool, bool>(this.DoCleanup), 400, 10000, 5000);
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x00031A22 File Offset: 0x00030022
		internal static WeakEventTable CurrentWeakEventTable
		{
			get
			{
				if (WeakEventTable._currentTable == null)
				{
					WeakEventTable._currentTable = new WeakEventTable();
				}
				return WeakEventTable._currentTable;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000416 RID: 1046 RVA: 0x00031A3A File Offset: 0x0003003A
		internal IDisposable ReadLock
		{
			get
			{
				return this._lock.ReadLock;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x00031A47 File Offset: 0x00030047
		internal IDisposable WriteLock
		{
			get
			{
				return this._lock.WriteLock;
			}
		}

		// Token: 0x17000057 RID: 87
		internal WeakEventManager this[Type managerType]
		{
			get
			{
				return (WeakEventManager)this._managerTable[managerType];
			}
			set
			{
				this._managerTable[managerType] = value;
			}
		}

		// Token: 0x17000058 RID: 88
		internal WeakEventManager this[Type eventSourceType, string eventName]
		{
			get
			{
				WeakEventTable.EventNameKey eventNameKey = new WeakEventTable.EventNameKey(eventSourceType, eventName);
				return (WeakEventManager)this._eventNameTable[eventNameKey];
			}
			set
			{
				WeakEventTable.EventNameKey eventNameKey = new WeakEventTable.EventNameKey(eventSourceType, eventName);
				this._eventNameTable[eventNameKey] = value;
			}
		}

		// Token: 0x17000059 RID: 89
		internal object this[WeakEventManager manager, object source]
		{
			get
			{
				WeakEventTable.EventKey eventKey = new WeakEventTable.EventKey(manager, source);
				return this._dataTable[eventKey];
			}
			set
			{
				WeakEventTable.EventKey eventKey = new WeakEventTable.EventKey(manager, source, true);
				this._dataTable[eventKey] = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x00031B1D File Offset: 0x0003011D
		// (set) Token: 0x0600041F RID: 1055 RVA: 0x00031B25 File Offset: 0x00030125
		internal bool IsCleanupEnabled
		{
			get
			{
				return this._cleanupEnabled;
			}
			set
			{
				this._cleanupEnabled = value;
			}
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x00031B30 File Offset: 0x00030130
		internal void Remove(WeakEventManager manager, object source)
		{
			WeakEventTable.EventKey eventKey = new WeakEventTable.EventKey(manager, source);
			if (!this._inPurge)
			{
				this._dataTable.Remove(eventKey);
				return;
			}
			this._toRemove.Add(eventKey);
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x00031B6C File Offset: 0x0003016C
		internal void ScheduleCleanup()
		{
			if (!BaseAppContextSwitches.EnableCleanupSchedulingImprovements)
			{
				if (Interlocked.Increment(ref this._cleanupRequests) == 1)
				{
					base.Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle, new DispatcherOperationCallback(this.CleanupOperation), null);
					return;
				}
			}
			else
			{
				this._cleanupHelper.ScheduleCleanup();
			}
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x00031BA9 File Offset: 0x000301A9
		internal static bool Cleanup()
		{
			if (!BaseAppContextSwitches.EnableCleanupSchedulingImprovements)
			{
				return WeakEventTable.CurrentWeakEventTable.Purge(false);
			}
			return WeakEventTable.CurrentWeakEventTable._cleanupHelper.DoCleanup(true);
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x00031BCE File Offset: 0x000301CE
		private bool DoCleanup(bool forceCleanup)
		{
			return (this.IsCleanupEnabled || forceCleanup) && this.Purge(false);
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x00031BE3 File Offset: 0x000301E3
		private object CleanupOperation(object arg)
		{
			Interlocked.Exchange(ref this._cleanupRequests, 0);
			if (this.IsCleanupEnabled)
			{
				this.Purge(false);
			}
			return null;
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00031C04 File Offset: 0x00030204
		private bool Purge(bool purgeAll)
		{
			bool flag = false;
			using (this.WriteLock)
			{
				if (!BaseAppContextSwitches.EnableWeakEventMemoryImprovements)
				{
					ICollection keys = this._dataTable.Keys;
					WeakEventTable.EventKey[] array = new WeakEventTable.EventKey[keys.Count];
					keys.CopyTo(array, 0);
					for (int i = array.Length - 1; i >= 0; i--)
					{
						object obj = this._dataTable[array[i]];
						if (obj != null)
						{
							object source = array[i].Source;
							flag |= array[i].Manager.PurgeInternal(source, obj, purgeAll);
							if (!purgeAll && source == null)
							{
								this._dataTable.Remove(array[i]);
							}
						}
					}
				}
				else
				{
					this._inPurge = true;
					IDictionaryEnumerator enumerator = this._dataTable.GetEnumerator();
					while (enumerator.MoveNext())
					{
						WeakEventTable.EventKey item = (WeakEventTable.EventKey)enumerator.Key;
						object source2 = item.Source;
						flag |= item.Manager.PurgeInternal(source2, enumerator.Value, purgeAll);
						if (!purgeAll && source2 == null)
						{
							this._toRemove.Add(item);
						}
					}
					this._inPurge = false;
				}
				if (purgeAll)
				{
					this._managerTable.Clear();
					this._dataTable.Clear();
				}
				else if (this._toRemove.Count > 0)
				{
					foreach (WeakEventTable.EventKey eventKey in this._toRemove)
					{
						this._dataTable.Remove(eventKey);
					}
					this._toRemove.Clear();
					this._toRemove.TrimExcess();
				}
			}
			return flag;
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00031DE4 File Offset: 0x000303E4
		private void OnShutDown()
		{
			if (base.CheckAccess())
			{
				this.Purge(true);
				WeakEventTable._currentTable = null;
				return;
			}
			bool flag = false;
			if (!BaseAppContextSwitches.DoNotInvokeInWeakEventTableShutdownListener && !base.Dispatcher.HasShutdownFinished)
			{
				try
				{
					base.Dispatcher.Invoke(new Action(this.OnShutDown), DispatcherPriority.Send, CancellationToken.None, TimeSpan.FromMilliseconds(300.0));
					flag = true;
				}
				catch (Exception ex) when (!CriticalExceptions.IsCriticalException(ex))
				{
				}
			}
			if (!flag)
			{
				this.Purge(true);
			}
		}

		// Token: 0x040008A7 RID: 2215
		private Hashtable _managerTable = new Hashtable();

		// Token: 0x040008A8 RID: 2216
		private Hashtable _dataTable = new Hashtable();

		// Token: 0x040008A9 RID: 2217
		private Hashtable _eventNameTable = new Hashtable();

		// Token: 0x040008AA RID: 2218
		private ReaderWriterLockWrapper _lock = new ReaderWriterLockWrapper();

		// Token: 0x040008AB RID: 2219
		private int _cleanupRequests;

		// Token: 0x040008AC RID: 2220
		private bool _cleanupEnabled = true;

		// Token: 0x040008AD RID: 2221
		private CleanupHelper _cleanupHelper;

		// Token: 0x040008AE RID: 2222
		private bool _inPurge;

		// Token: 0x040008AF RID: 2223
		private List<WeakEventTable.EventKey> _toRemove = new List<WeakEventTable.EventKey>();

		// Token: 0x040008B0 RID: 2224
		[ThreadStatic]
		private static WeakEventTable _currentTable;

		// Token: 0x020002D8 RID: 728
		private sealed class WeakEventTableShutDownListener : ShutDownListener
		{
			// Token: 0x0600154E RID: 5454 RVA: 0x00060008 File Offset: 0x0005E608
			public WeakEventTableShutDownListener(WeakEventTable target) : base(target)
			{
			}

			// Token: 0x0600154F RID: 5455 RVA: 0x00060011 File Offset: 0x0005E611
			internal override void OnShutDown(object target, object sender, EventArgs e)
			{
				((WeakEventTable)target).OnShutDown();
			}
		}

		// Token: 0x020002D9 RID: 729
		private struct EventKey
		{
			// Token: 0x06001550 RID: 5456 RVA: 0x0006001E File Offset: 0x0005E61E
			internal EventKey(WeakEventManager manager, object source, bool useWeakRef)
			{
				this._manager = manager;
				this._source = new WeakReference(source);
				this._hashcode = manager.GetHashCode() + RuntimeHelpers.GetHashCode(source);
			}

			// Token: 0x06001551 RID: 5457 RVA: 0x00060046 File Offset: 0x0005E646
			internal EventKey(WeakEventManager manager, object source)
			{
				this._manager = manager;
				this._source = source;
				this._hashcode = manager.GetHashCode() + RuntimeHelpers.GetHashCode(source);
			}

			// Token: 0x17000378 RID: 888
			// (get) Token: 0x06001552 RID: 5458 RVA: 0x00060069 File Offset: 0x0005E669
			internal object Source
			{
				get
				{
					return ((WeakReference)this._source).Target;
				}
			}

			// Token: 0x17000379 RID: 889
			// (get) Token: 0x06001553 RID: 5459 RVA: 0x0006007B File Offset: 0x0005E67B
			internal WeakEventManager Manager
			{
				get
				{
					return this._manager;
				}
			}

			// Token: 0x06001554 RID: 5460 RVA: 0x00060083 File Offset: 0x0005E683
			public override int GetHashCode()
			{
				return this._hashcode;
			}

			// Token: 0x06001555 RID: 5461 RVA: 0x0006008C File Offset: 0x0005E68C
			public override bool Equals(object o)
			{
				if (!(o is WeakEventTable.EventKey))
				{
					return false;
				}
				WeakEventTable.EventKey eventKey = (WeakEventTable.EventKey)o;
				if (this._manager != eventKey._manager || this._hashcode != eventKey._hashcode)
				{
					return false;
				}
				WeakReference weakReference = this._source as WeakReference;
				object obj = (weakReference != null) ? weakReference.Target : this._source;
				weakReference = (eventKey._source as WeakReference);
				object obj2 = (weakReference != null) ? weakReference.Target : eventKey._source;
				if (obj != null && obj2 != null)
				{
					return obj == obj2;
				}
				return this._source == eventKey._source;
			}

			// Token: 0x06001556 RID: 5462 RVA: 0x0006011D File Offset: 0x0005E71D
			public static bool operator ==(WeakEventTable.EventKey key1, WeakEventTable.EventKey key2)
			{
				return key1.Equals(key2);
			}

			// Token: 0x06001557 RID: 5463 RVA: 0x00060132 File Offset: 0x0005E732
			public static bool operator !=(WeakEventTable.EventKey key1, WeakEventTable.EventKey key2)
			{
				return !key1.Equals(key2);
			}

			// Token: 0x0400196A RID: 6506
			private WeakEventManager _manager;

			// Token: 0x0400196B RID: 6507
			private object _source;

			// Token: 0x0400196C RID: 6508
			private int _hashcode;
		}

		// Token: 0x020002DA RID: 730
		private struct EventNameKey
		{
			// Token: 0x06001558 RID: 5464 RVA: 0x0006014A File Offset: 0x0005E74A
			public EventNameKey(Type eventSourceType, string eventName)
			{
				this._eventSourceType = eventSourceType;
				this._eventName = eventName;
			}

			// Token: 0x06001559 RID: 5465 RVA: 0x0006015A File Offset: 0x0005E75A
			public override int GetHashCode()
			{
				return this._eventSourceType.GetHashCode() + this._eventName.GetHashCode();
			}

			// Token: 0x0600155A RID: 5466 RVA: 0x00060174 File Offset: 0x0005E774
			public override bool Equals(object o)
			{
				if (o is WeakEventTable.EventNameKey)
				{
					WeakEventTable.EventNameKey eventNameKey = (WeakEventTable.EventNameKey)o;
					return this._eventSourceType == eventNameKey._eventSourceType && this._eventName == eventNameKey._eventName;
				}
				return false;
			}

			// Token: 0x0600155B RID: 5467 RVA: 0x000601B8 File Offset: 0x0005E7B8
			public static bool operator ==(WeakEventTable.EventNameKey key1, WeakEventTable.EventNameKey key2)
			{
				return key1.Equals(key2);
			}

			// Token: 0x0600155C RID: 5468 RVA: 0x000601CD File Offset: 0x0005E7CD
			public static bool operator !=(WeakEventTable.EventNameKey key1, WeakEventTable.EventNameKey key2)
			{
				return !key1.Equals(key2);
			}

			// Token: 0x0400196D RID: 6509
			private Type _eventSourceType;

			// Token: 0x0400196E RID: 6510
			private string _eventName;
		}
	}
}
