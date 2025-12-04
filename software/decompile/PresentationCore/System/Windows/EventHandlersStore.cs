using System;
using System.Collections;
using MS.Internal.PresentationCore;
using MS.Utility;

namespace System.Windows
{
	// Token: 0x0200039E RID: 926
	[FriendAccessAllowed]
	internal class EventHandlersStore
	{
		// Token: 0x06002646 RID: 9798 RVA: 0x0010A5C9 File Offset: 0x00108BC9
		public EventHandlersStore()
		{
			this._entries = default(FrugalMap);
		}

		// Token: 0x06002647 RID: 9799 RVA: 0x0010A5DD File Offset: 0x00108BDD
		public EventHandlersStore(EventHandlersStore source)
		{
			this._entries = source._entries;
		}

		// Token: 0x06002648 RID: 9800 RVA: 0x0010A5F4 File Offset: 0x00108BF4
		public void Add(EventPrivateKey key, Delegate handler)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			Delegate @delegate = this[key];
			if (@delegate == null)
			{
				this._entries[key.GlobalIndex] = handler;
				return;
			}
			this._entries[key.GlobalIndex] = Delegate.Combine(@delegate, handler);
		}

		// Token: 0x06002649 RID: 9801 RVA: 0x0010A654 File Offset: 0x00108C54
		public void Remove(EventPrivateKey key, Delegate handler)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			Delegate @delegate = this[key];
			if (@delegate != null)
			{
				@delegate = Delegate.Remove(@delegate, handler);
				if (@delegate == null)
				{
					this._entries[key.GlobalIndex] = DependencyProperty.UnsetValue;
					return;
				}
				this._entries[key.GlobalIndex] = @delegate;
			}
		}

		// Token: 0x0600264A RID: 9802 RVA: 0x0010A6BC File Offset: 0x00108CBC
		public Delegate Get(EventPrivateKey key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			return this[key];
		}

		// Token: 0x0600264B RID: 9803 RVA: 0x0010A6D4 File Offset: 0x00108CD4
		public void AddRoutedEventHandler(RoutedEvent routedEvent, Delegate handler, bool handledEventsToo)
		{
			if (routedEvent == null)
			{
				throw new ArgumentNullException("routedEvent");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			if (!routedEvent.IsLegalHandler(handler))
			{
				throw new ArgumentException(SR.Get("HandlerTypeIllegal"));
			}
			RoutedEventHandlerInfo value = new RoutedEventHandlerInfo(handler, handledEventsToo);
			FrugalObjectList<RoutedEventHandlerInfo> frugalObjectList = this[routedEvent];
			if (frugalObjectList == null)
			{
				frugalObjectList = (this._entries[routedEvent.GlobalIndex] = new FrugalObjectList<RoutedEventHandlerInfo>(1));
			}
			frugalObjectList.Add(value);
		}

		// Token: 0x0600264C RID: 9804 RVA: 0x0010A74C File Offset: 0x00108D4C
		public void RemoveRoutedEventHandler(RoutedEvent routedEvent, Delegate handler)
		{
			if (routedEvent == null)
			{
				throw new ArgumentNullException("routedEvent");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			if (!routedEvent.IsLegalHandler(handler))
			{
				throw new ArgumentException(SR.Get("HandlerTypeIllegal"));
			}
			FrugalObjectList<RoutedEventHandlerInfo> frugalObjectList = this[routedEvent];
			if (frugalObjectList != null && frugalObjectList.Count > 0)
			{
				if (frugalObjectList.Count == 1 && frugalObjectList[0].Handler == handler)
				{
					this._entries[routedEvent.GlobalIndex] = DependencyProperty.UnsetValue;
					return;
				}
				for (int i = 0; i < frugalObjectList.Count; i++)
				{
					if (frugalObjectList[i].Handler == handler)
					{
						frugalObjectList.RemoveAt(i);
						return;
					}
				}
			}
		}

		// Token: 0x0600264D RID: 9805 RVA: 0x0010A80C File Offset: 0x00108E0C
		public bool Contains(RoutedEvent routedEvent)
		{
			if (routedEvent == null)
			{
				throw new ArgumentNullException("routedEvent");
			}
			FrugalObjectList<RoutedEventHandlerInfo> frugalObjectList = this[routedEvent];
			return frugalObjectList != null && frugalObjectList.Count != 0;
		}

		// Token: 0x0600264E RID: 9806 RVA: 0x0010A840 File Offset: 0x00108E40
		private static void OnEventHandlersIterationCallback(ArrayList list, int key, object value)
		{
			RoutedEvent routedEvent = GlobalEventManager.EventFromGlobalIndex(key) as RoutedEvent;
			if (routedEvent != null && ((FrugalObjectList<RoutedEventHandlerInfo>)value).Count > 0)
			{
				list.Add(routedEvent);
			}
		}

		// Token: 0x0600264F RID: 9807 RVA: 0x0010A874 File Offset: 0x00108E74
		public RoutedEventHandlerInfo[] GetRoutedEventHandlers(RoutedEvent routedEvent)
		{
			if (routedEvent == null)
			{
				throw new ArgumentNullException("routedEvent");
			}
			FrugalObjectList<RoutedEventHandlerInfo> frugalObjectList = this[routedEvent];
			if (frugalObjectList != null)
			{
				return frugalObjectList.ToArray();
			}
			return null;
		}

		// Token: 0x17000760 RID: 1888
		internal FrugalObjectList<RoutedEventHandlerInfo> this[RoutedEvent key]
		{
			get
			{
				object obj = this._entries[key.GlobalIndex];
				if (obj == DependencyProperty.UnsetValue)
				{
					return null;
				}
				return (FrugalObjectList<RoutedEventHandlerInfo>)obj;
			}
		}

		// Token: 0x17000761 RID: 1889
		internal Delegate this[EventPrivateKey key]
		{
			get
			{
				object obj = this._entries[key.GlobalIndex];
				if (obj == DependencyProperty.UnsetValue)
				{
					return null;
				}
				return (Delegate)obj;
			}
		}

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06002652 RID: 9810 RVA: 0x0010A903 File Offset: 0x00108F03
		internal int Count
		{
			get
			{
				return this._entries.Count;
			}
		}

		// Token: 0x04001C02 RID: 7170
		private FrugalMap _entries;

		// Token: 0x04001C03 RID: 7171
		private static FrugalMapIterationCallback _iterationCallback = new FrugalMapIterationCallback(EventHandlersStore.OnEventHandlersIterationCallback);
	}
}
