using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.WindowsBase;
using MS.Utility;

namespace System.Windows
{
	// Token: 0x0200016F RID: 367
	public abstract class WeakEventManager : DispatcherObject
	{
		// Token: 0x06000E12 RID: 3602 RVA: 0x000537D9 File Offset: 0x00051DD9
		protected WeakEventManager()
		{
			this._table = WeakEventTable.CurrentWeakEventTable;
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000E14 RID: 3604 RVA: 0x00053818 File Offset: 0x00051E18
		protected IDisposable ReadLock
		{
			get
			{
				return this.Table.ReadLock;
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06000E15 RID: 3605 RVA: 0x00053825 File Offset: 0x00051E25
		protected IDisposable WriteLock
		{
			get
			{
				return this.Table.WriteLock;
			}
		}

		// Token: 0x1700029E RID: 670
		protected object this[object source]
		{
			get
			{
				return this.Table[this, source];
			}
			set
			{
				this.Table[this, source] = value;
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06000E18 RID: 3608 RVA: 0x00053851 File Offset: 0x00051E51
		internal static MethodInfo DeliverEventMethodInfo
		{
			get
			{
				return WeakEventManager.s_DeliverEventMethodInfo;
			}
		}

		// Token: 0x06000E19 RID: 3609 RVA: 0x00053858 File Offset: 0x00051E58
		protected virtual WeakEventManager.ListenerList NewListenerList()
		{
			return new WeakEventManager.ListenerList();
		}

		// Token: 0x06000E1A RID: 3610
		protected abstract void StartListening(object source);

		// Token: 0x06000E1B RID: 3611
		protected abstract void StopListening(object source);

		// Token: 0x06000E1C RID: 3612 RVA: 0x0005385F File Offset: 0x00051E5F
		protected static WeakEventManager GetCurrentManager(Type managerType)
		{
			return WeakEventTable.CurrentWeakEventTable[managerType];
		}

		// Token: 0x06000E1D RID: 3613 RVA: 0x0005386C File Offset: 0x00051E6C
		protected static void SetCurrentManager(Type managerType, WeakEventManager manager)
		{
			WeakEventTable.CurrentWeakEventTable[managerType] = manager;
		}

		// Token: 0x06000E1E RID: 3614 RVA: 0x0005387A File Offset: 0x00051E7A
		internal static WeakEventManager GetCurrentManager(Type eventSourceType, string eventName)
		{
			return WeakEventTable.CurrentWeakEventTable[eventSourceType, eventName];
		}

		// Token: 0x06000E1F RID: 3615 RVA: 0x00053888 File Offset: 0x00051E88
		internal static void SetCurrentManager(Type eventSourceType, string eventName, WeakEventManager manager)
		{
			WeakEventTable.CurrentWeakEventTable[eventSourceType, eventName] = manager;
		}

		// Token: 0x06000E20 RID: 3616 RVA: 0x00053897 File Offset: 0x00051E97
		protected void Remove(object source)
		{
			this.Table.Remove(this, source);
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x000538A6 File Offset: 0x00051EA6
		protected void ProtectedAddListener(object source, IWeakEventListener listener)
		{
			if (listener == null)
			{
				throw new ArgumentNullException("listener");
			}
			this.AddListener(source, listener, null);
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x000538BF File Offset: 0x00051EBF
		protected void ProtectedRemoveListener(object source, IWeakEventListener listener)
		{
			if (listener == null)
			{
				throw new ArgumentNullException("listener");
			}
			this.RemoveListener(source, listener, null);
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x000538D8 File Offset: 0x00051ED8
		protected void ProtectedAddHandler(object source, Delegate handler)
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			this.AddListener(source, null, handler);
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x000538F1 File Offset: 0x00051EF1
		protected void ProtectedRemoveHandler(object source, Delegate handler)
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			this.RemoveListener(source, null, handler);
		}

		// Token: 0x06000E25 RID: 3621 RVA: 0x0005390C File Offset: 0x00051F0C
		private void AddListener(object source, IWeakEventListener listener, Delegate handler)
		{
			object source2 = (source != null) ? source : WeakEventManager.StaticSource;
			using (this.Table.WriteLock)
			{
				WeakEventManager.ListenerList listenerList = (WeakEventManager.ListenerList)this.Table[this, source2];
				if (listenerList == null)
				{
					listenerList = this.NewListenerList();
					this.Table[this, source2] = listenerList;
					this.StartListening(source);
				}
				if (WeakEventManager.ListenerList.PrepareForWriting(ref listenerList))
				{
					this.Table[this, source] = listenerList;
				}
				if (handler != null)
				{
					listenerList.AddHandler(handler);
				}
				else
				{
					listenerList.Add(listener);
				}
				this.ScheduleCleanup();
			}
		}

		// Token: 0x06000E26 RID: 3622 RVA: 0x000539B0 File Offset: 0x00051FB0
		private void RemoveListener(object source, object target, Delegate handler)
		{
			object source2 = (source != null) ? source : WeakEventManager.StaticSource;
			using (this.Table.WriteLock)
			{
				WeakEventManager.ListenerList listenerList = (WeakEventManager.ListenerList)this.Table[this, source2];
				if (listenerList != null)
				{
					if (WeakEventManager.ListenerList.PrepareForWriting(ref listenerList))
					{
						this.Table[this, source2] = listenerList;
					}
					if (handler != null)
					{
						listenerList.RemoveHandler(handler);
					}
					else
					{
						listenerList.Remove((IWeakEventListener)target);
					}
					if (listenerList.IsEmpty)
					{
						this.Table.Remove(this, source2);
						this.StopListening(source);
					}
				}
			}
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x00053A54 File Offset: 0x00052054
		protected void DeliverEvent(object sender, EventArgs args)
		{
			object source = (sender != null) ? sender : WeakEventManager.StaticSource;
			WeakEventManager.ListenerList listenerList;
			using (this.Table.ReadLock)
			{
				listenerList = (WeakEventManager.ListenerList)this.Table[this, source];
				if (listenerList == null)
				{
					listenerList = WeakEventManager.ListenerList.Empty;
				}
				listenerList.BeginUse();
			}
			try
			{
				this.DeliverEventToList(sender, args, listenerList);
			}
			finally
			{
				listenerList.EndUse();
			}
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x00053AD8 File Offset: 0x000520D8
		protected void DeliverEventToList(object sender, EventArgs args, WeakEventManager.ListenerList list)
		{
			if (list.DeliverEvent(sender, args, base.GetType()))
			{
				this.ScheduleCleanup();
			}
		}

		// Token: 0x06000E29 RID: 3625 RVA: 0x00053AF0 File Offset: 0x000520F0
		protected void ScheduleCleanup()
		{
			this.Table.ScheduleCleanup();
		}

		// Token: 0x06000E2A RID: 3626 RVA: 0x00053B00 File Offset: 0x00052100
		protected virtual bool Purge(object source, object data, bool purgeAll)
		{
			bool result = false;
			bool flag = purgeAll || source == null;
			if (!flag)
			{
				WeakEventManager.ListenerList listenerList = (WeakEventManager.ListenerList)data;
				if (WeakEventManager.ListenerList.PrepareForWriting(ref listenerList) && source != null)
				{
					this.Table[this, source] = listenerList;
				}
				if (listenerList.Purge())
				{
					result = true;
				}
				flag = listenerList.IsEmpty;
			}
			if (flag && source != null)
			{
				this.StopListening(source);
				if (!purgeAll)
				{
					this.Table.Remove(this, source);
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06000E2B RID: 3627 RVA: 0x00053B6F File Offset: 0x0005216F
		internal bool PurgeInternal(object source, object data, bool purgeAll)
		{
			return this.Purge(source, data, purgeAll);
		}

		// Token: 0x06000E2C RID: 3628 RVA: 0x00053B7A File Offset: 0x0005217A
		[FriendAccessAllowed]
		internal static bool Cleanup()
		{
			return WeakEventTable.Cleanup();
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x00053B81 File Offset: 0x00052181
		[FriendAccessAllowed]
		internal static void SetCleanupEnabled(bool value)
		{
			WeakEventTable.CurrentWeakEventTable.IsCleanupEnabled = value;
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000E2E RID: 3630 RVA: 0x00053B8E File Offset: 0x0005218E
		private WeakEventTable Table
		{
			get
			{
				return this._table;
			}
		}

		// Token: 0x04001214 RID: 4628
		private WeakEventTable _table;

		// Token: 0x04001215 RID: 4629
		private static readonly object StaticSource = new NamedObject("StaticSource");

		// Token: 0x04001216 RID: 4630
		private static MethodInfo s_DeliverEventMethodInfo = typeof(WeakEventManager).GetMethod("DeliverEvent", BindingFlags.Instance | BindingFlags.NonPublic);

		// Token: 0x0200031D RID: 797
		internal struct Listener
		{
			// Token: 0x060016CB RID: 5835 RVA: 0x00061ADF File Offset: 0x000600DF
			public Listener(object target)
			{
				if (target == null)
				{
					target = WeakEventManager.StaticSource;
				}
				this._target = new WeakReference(target);
				this._handler = null;
			}

			// Token: 0x060016CC RID: 5836 RVA: 0x00061AFE File Offset: 0x000600FE
			public Listener(object target, Delegate handler)
			{
				this._target = new WeakReference(target);
				this._handler = new WeakReference(handler);
			}

			// Token: 0x060016CD RID: 5837 RVA: 0x00061B18 File Offset: 0x00060118
			public bool Matches(object target, Delegate handler)
			{
				return target == this.Target && object.Equals(handler, this.Handler);
			}

			// Token: 0x170003A4 RID: 932
			// (get) Token: 0x060016CE RID: 5838 RVA: 0x00061B31 File Offset: 0x00060131
			public object Target
			{
				get
				{
					return this._target.Target;
				}
			}

			// Token: 0x170003A5 RID: 933
			// (get) Token: 0x060016CF RID: 5839 RVA: 0x00061B3E File Offset: 0x0006013E
			public Delegate Handler
			{
				get
				{
					if (this._handler == null)
					{
						return null;
					}
					return (Delegate)this._handler.Target;
				}
			}

			// Token: 0x170003A6 RID: 934
			// (get) Token: 0x060016D0 RID: 5840 RVA: 0x00061B5A File Offset: 0x0006015A
			public bool HasHandler
			{
				get
				{
					return this._handler != null;
				}
			}

			// Token: 0x04001A40 RID: 6720
			private WeakReference _target;

			// Token: 0x04001A41 RID: 6721
			private WeakReference _handler;
		}

		// Token: 0x0200031E RID: 798
		protected class ListenerList
		{
			// Token: 0x060016D1 RID: 5841 RVA: 0x00061B65 File Offset: 0x00060165
			public ListenerList()
			{
				this._list = new FrugalObjectList<WeakEventManager.Listener>();
			}

			// Token: 0x060016D2 RID: 5842 RVA: 0x00061B83 File Offset: 0x00060183
			public ListenerList(int capacity)
			{
				this._list = new FrugalObjectList<WeakEventManager.Listener>(capacity);
			}

			// Token: 0x170003A7 RID: 935
			public IWeakEventListener this[int index]
			{
				get
				{
					return (IWeakEventListener)this._list[index].Target;
				}
			}

			// Token: 0x060016D4 RID: 5844 RVA: 0x00061BCA File Offset: 0x000601CA
			internal WeakEventManager.Listener GetListener(int index)
			{
				return this._list[index];
			}

			// Token: 0x170003A8 RID: 936
			// (get) Token: 0x060016D5 RID: 5845 RVA: 0x00061BD8 File Offset: 0x000601D8
			public int Count
			{
				get
				{
					return this._list.Count;
				}
			}

			// Token: 0x170003A9 RID: 937
			// (get) Token: 0x060016D6 RID: 5846 RVA: 0x00061BE5 File Offset: 0x000601E5
			public bool IsEmpty
			{
				get
				{
					return this._list.Count == 0;
				}
			}

			// Token: 0x170003AA RID: 938
			// (get) Token: 0x060016D7 RID: 5847 RVA: 0x00061BF5 File Offset: 0x000601F5
			public static WeakEventManager.ListenerList Empty
			{
				get
				{
					return WeakEventManager.ListenerList.s_empty;
				}
			}

			// Token: 0x060016D8 RID: 5848 RVA: 0x00061BFC File Offset: 0x000601FC
			public void Add(IWeakEventListener listener)
			{
				Invariant.Assert(this._users == 0, "Cannot modify a ListenerList that is in use");
				this._list.Add(new WeakEventManager.Listener(listener));
			}

			// Token: 0x060016D9 RID: 5849 RVA: 0x00061C24 File Offset: 0x00060224
			public void Remove(IWeakEventListener listener)
			{
				Invariant.Assert(this._users == 0, "Cannot modify a ListenerList that is in use");
				for (int i = this._list.Count - 1; i >= 0; i--)
				{
					if (this._list[i].Target == listener)
					{
						this._list.RemoveAt(i);
						return;
					}
				}
			}

			// Token: 0x060016DA RID: 5850 RVA: 0x00061C80 File Offset: 0x00060280
			public void AddHandler(Delegate handler)
			{
				Invariant.Assert(this._users == 0, "Cannot modify a ListenerList that is in use");
				object obj = handler.Target;
				if (obj == null)
				{
					obj = WeakEventManager.StaticSource;
				}
				this._list.Add(new WeakEventManager.Listener(obj, handler));
				this.AddHandlerToCWT(obj, handler);
			}

			// Token: 0x060016DB RID: 5851 RVA: 0x00061CCC File Offset: 0x000602CC
			private void AddHandlerToCWT(object target, Delegate handler)
			{
				object obj;
				if (!this._cwt.TryGetValue(target, out obj))
				{
					this._cwt.Add(target, handler);
					return;
				}
				List<Delegate> list = obj as List<Delegate>;
				if (list == null)
				{
					Delegate item = obj as Delegate;
					list = new List<Delegate>();
					list.Add(item);
					this._cwt.Remove(target);
					this._cwt.Add(target, list);
				}
				list.Add(handler);
			}

			// Token: 0x060016DC RID: 5852 RVA: 0x00061D38 File Offset: 0x00060338
			public void RemoveHandler(Delegate handler)
			{
				Invariant.Assert(this._users == 0, "Cannot modify a ListenerList that is in use");
				object obj = handler.Target;
				if (obj == null)
				{
					obj = WeakEventManager.StaticSource;
				}
				for (int i = this._list.Count - 1; i >= 0; i--)
				{
					if (this._list[i].Matches(obj, handler))
					{
						this._list.RemoveAt(i);
						break;
					}
				}
				object obj2;
				if (this._cwt.TryGetValue(obj, out obj2))
				{
					List<Delegate> list = obj2 as List<Delegate>;
					if (list == null)
					{
						this._cwt.Remove(obj);
						return;
					}
					list.Remove(handler);
					if (list.Count == 0)
					{
						this._cwt.Remove(obj);
					}
				}
			}

			// Token: 0x060016DD RID: 5853 RVA: 0x00061DF0 File Offset: 0x000603F0
			internal void Add(WeakEventManager.Listener listener)
			{
				Invariant.Assert(this._users == 0, "Cannot modify a ListenerList that is in use");
				object target = listener.Target;
				if (target == null)
				{
					return;
				}
				this._list.Add(listener);
				if (listener.HasHandler)
				{
					this.AddHandlerToCWT(target, listener.Handler);
				}
			}

			// Token: 0x060016DE RID: 5854 RVA: 0x00061E40 File Offset: 0x00060440
			public static bool PrepareForWriting(ref WeakEventManager.ListenerList list)
			{
				bool flag = list.BeginUse();
				list.EndUse();
				if (flag)
				{
					list = list.Clone();
				}
				return flag;
			}

			// Token: 0x060016DF RID: 5855 RVA: 0x00061E5C File Offset: 0x0006045C
			public virtual bool DeliverEvent(object sender, EventArgs args, Type managerType)
			{
				bool flag = false;
				int i = 0;
				int count = this.Count;
				while (i < count)
				{
					WeakEventManager.Listener listener = this.GetListener(i);
					flag |= this.DeliverEvent(ref listener, sender, args, managerType);
					i++;
				}
				return flag;
			}

			// Token: 0x060016E0 RID: 5856 RVA: 0x00061E98 File Offset: 0x00060498
			internal bool DeliverEvent(ref WeakEventManager.Listener listener, object sender, EventArgs args, Type managerType)
			{
				object target = listener.Target;
				bool flag = target == null;
				if (!flag)
				{
					if (listener.HasHandler)
					{
						EventHandler eventHandler = (EventHandler)listener.Handler;
						if (eventHandler != null)
						{
							eventHandler(sender, args);
						}
					}
					else
					{
						IWeakEventListener weakEventListener = target as IWeakEventListener;
						if (weakEventListener != null)
						{
							bool flag2 = weakEventListener.ReceiveWeakEvent(managerType, sender, args);
							if (!flag2)
							{
								Invariant.Assert(flag2, SR.Get("ListenerDidNotHandleEvent"), SR.Get("ListenerDidNotHandleEventDetail", new object[]
								{
									weakEventListener.GetType(),
									managerType
								}));
							}
						}
					}
				}
				return flag;
			}

			// Token: 0x060016E1 RID: 5857 RVA: 0x00061F20 File Offset: 0x00060520
			public bool Purge()
			{
				Invariant.Assert(this._users == 0, "Cannot modify a ListenerList that is in use");
				bool result = false;
				for (int i = this._list.Count - 1; i >= 0; i--)
				{
					if (this._list[i].Target == null)
					{
						this._list.RemoveAt(i);
						result = true;
					}
				}
				return result;
			}

			// Token: 0x060016E2 RID: 5858 RVA: 0x00061F80 File Offset: 0x00060580
			public virtual WeakEventManager.ListenerList Clone()
			{
				WeakEventManager.ListenerList listenerList = new WeakEventManager.ListenerList();
				this.CopyTo(listenerList);
				return listenerList;
			}

			// Token: 0x060016E3 RID: 5859 RVA: 0x00061F9C File Offset: 0x0006059C
			protected void CopyTo(WeakEventManager.ListenerList newList)
			{
				int i = 0;
				int count = this.Count;
				while (i < count)
				{
					WeakEventManager.Listener listener = this.GetListener(i);
					if (listener.Target != null)
					{
						IWeakEventListener listener2;
						if (listener.HasHandler)
						{
							Delegate handler = listener.Handler;
							if (handler != null)
							{
								newList.AddHandler(handler);
							}
						}
						else if ((listener2 = (listener.Target as IWeakEventListener)) != null)
						{
							newList.Add(listener2);
						}
					}
					i++;
				}
			}

			// Token: 0x060016E4 RID: 5860 RVA: 0x00062004 File Offset: 0x00060604
			public bool BeginUse()
			{
				return Interlocked.Increment(ref this._users) != 1;
			}

			// Token: 0x060016E5 RID: 5861 RVA: 0x00062017 File Offset: 0x00060617
			public void EndUse()
			{
				Interlocked.Decrement(ref this._users);
			}

			// Token: 0x04001A42 RID: 6722
			private FrugalObjectList<WeakEventManager.Listener> _list;

			// Token: 0x04001A43 RID: 6723
			private int _users;

			// Token: 0x04001A44 RID: 6724
			private ConditionalWeakTable<object, object> _cwt = new ConditionalWeakTable<object, object>();

			// Token: 0x04001A45 RID: 6725
			private static WeakEventManager.ListenerList s_empty = new WeakEventManager.ListenerList();
		}

		// Token: 0x0200031F RID: 799
		protected class ListenerList<TEventArgs> : WeakEventManager.ListenerList where TEventArgs : EventArgs
		{
			// Token: 0x060016E7 RID: 5863 RVA: 0x00062031 File Offset: 0x00060631
			public ListenerList()
			{
			}

			// Token: 0x060016E8 RID: 5864 RVA: 0x00062039 File Offset: 0x00060639
			public ListenerList(int capacity) : base(capacity)
			{
			}

			// Token: 0x060016E9 RID: 5865 RVA: 0x00062044 File Offset: 0x00060644
			public override bool DeliverEvent(object sender, EventArgs e, Type managerType)
			{
				TEventArgs e2 = (TEventArgs)((object)e);
				bool flag = false;
				int i = 0;
				int count = base.Count;
				while (i < count)
				{
					WeakEventManager.Listener listener = base.GetListener(i);
					if (listener.Target != null)
					{
						EventHandler<TEventArgs> eventHandler = (EventHandler<TEventArgs>)listener.Handler;
						if (eventHandler != null)
						{
							eventHandler(sender, e2);
						}
						else
						{
							flag |= base.DeliverEvent(ref listener, sender, e, managerType);
						}
					}
					else
					{
						flag = true;
					}
					i++;
				}
				return flag;
			}

			// Token: 0x060016EA RID: 5866 RVA: 0x000620B0 File Offset: 0x000606B0
			public override WeakEventManager.ListenerList Clone()
			{
				WeakEventManager.ListenerList<TEventArgs> listenerList = new WeakEventManager.ListenerList<TEventArgs>();
				base.CopyTo(listenerList);
				return listenerList;
			}
		}
	}
}
