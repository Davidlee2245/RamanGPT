using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using MS.Internal;

namespace System.Windows.Input
{
	// Token: 0x020004E5 RID: 1253
	public class CanExecuteChangedEventManager : WeakEventManager
	{
		// Token: 0x06003345 RID: 13125 RVA: 0x001355EE File Offset: 0x00133BEE
		private CanExecuteChangedEventManager()
		{
		}

		// Token: 0x06003346 RID: 13126 RVA: 0x00135601 File Offset: 0x00133C01
		public static void AddHandler(ICommand source, EventHandler<EventArgs> handler)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			CanExecuteChangedEventManager.CurrentManager.PrivateAddHandler(source, handler);
		}

		// Token: 0x06003347 RID: 13127 RVA: 0x0013562B File Offset: 0x00133C2B
		public static void RemoveHandler(ICommand source, EventHandler<EventArgs> handler)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			CanExecuteChangedEventManager.CurrentManager.PrivateRemoveHandler(source, handler);
		}

		// Token: 0x06003348 RID: 13128 RVA: 0x00087B63 File Offset: 0x00086163
		protected override void StartListening(object source)
		{
		}

		// Token: 0x06003349 RID: 13129 RVA: 0x00087B63 File Offset: 0x00086163
		protected override void StopListening(object source)
		{
		}

		// Token: 0x0600334A RID: 13130 RVA: 0x00135658 File Offset: 0x00133C58
		protected override bool Purge(object source, object data, bool purgeAll)
		{
			bool isOnOriginalThread = !purgeAll || base.CheckAccess();
			List<CanExecuteChangedEventManager.HandlerSink> list = data as List<CanExecuteChangedEventManager.HandlerSink>;
			List<CanExecuteChangedEventManager.HandlerSink> list2 = null;
			bool flag = false;
			bool flag2 = purgeAll || source == null;
			if (!flag2)
			{
				foreach (CanExecuteChangedEventManager.HandlerSink handlerSink in list)
				{
					if (handlerSink.IsInactive)
					{
						if (list2 == null)
						{
							list2 = new List<CanExecuteChangedEventManager.HandlerSink>();
						}
						list2.Add(handlerSink);
					}
				}
				flag2 = (list2 != null && list2.Count == list.Count);
			}
			if (flag2)
			{
				list2 = list;
			}
			flag = (list2 != null);
			if (flag2 && !purgeAll && source != null)
			{
				base.Remove(source);
			}
			if (flag)
			{
				foreach (CanExecuteChangedEventManager.HandlerSink handlerSink2 in list2)
				{
					EventHandler<EventArgs> handler = handlerSink2.Handler;
					handlerSink2.Detach(isOnOriginalThread);
					if (!flag2)
					{
						list.Remove(handlerSink2);
					}
					if (handler != null)
					{
						this.RemoveHandlerFromCWT(handler, this._cwt);
					}
				}
			}
			return flag;
		}

		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x0600334B RID: 13131 RVA: 0x00135784 File Offset: 0x00133D84
		private static CanExecuteChangedEventManager CurrentManager
		{
			get
			{
				Type typeFromHandle = typeof(CanExecuteChangedEventManager);
				CanExecuteChangedEventManager canExecuteChangedEventManager = (CanExecuteChangedEventManager)WeakEventManager.GetCurrentManager(typeFromHandle);
				if (canExecuteChangedEventManager == null)
				{
					canExecuteChangedEventManager = new CanExecuteChangedEventManager();
					WeakEventManager.SetCurrentManager(typeFromHandle, canExecuteChangedEventManager);
				}
				return canExecuteChangedEventManager;
			}
		}

		// Token: 0x0600334C RID: 13132 RVA: 0x001357BC File Offset: 0x00133DBC
		private void PrivateAddHandler(ICommand source, EventHandler<EventArgs> handler)
		{
			List<CanExecuteChangedEventManager.HandlerSink> list = (List<CanExecuteChangedEventManager.HandlerSink>)base[source];
			if (list == null)
			{
				list = new List<CanExecuteChangedEventManager.HandlerSink>();
				base[source] = list;
			}
			CanExecuteChangedEventManager.HandlerSink item = new CanExecuteChangedEventManager.HandlerSink(this, source, handler);
			list.Add(item);
			this.AddHandlerToCWT(handler, this._cwt);
		}

		// Token: 0x0600334D RID: 13133 RVA: 0x00135804 File Offset: 0x00133E04
		private void PrivateRemoveHandler(ICommand source, EventHandler<EventArgs> handler)
		{
			List<CanExecuteChangedEventManager.HandlerSink> list = (List<CanExecuteChangedEventManager.HandlerSink>)base[source];
			if (list != null)
			{
				CanExecuteChangedEventManager.HandlerSink handlerSink = null;
				bool flag = false;
				foreach (CanExecuteChangedEventManager.HandlerSink handlerSink2 in list)
				{
					if (handlerSink2.Matches(source, handler))
					{
						handlerSink = handlerSink2;
						break;
					}
					if (handlerSink2.IsInactive)
					{
						flag = true;
					}
				}
				if (handlerSink != null)
				{
					list.Remove(handlerSink);
					handlerSink.Detach(true);
					this.RemoveHandlerFromCWT(handler, this._cwt);
				}
				if (flag)
				{
					base.ScheduleCleanup();
				}
			}
		}

		// Token: 0x0600334E RID: 13134 RVA: 0x001358A4 File Offset: 0x00133EA4
		private void AddHandlerToCWT(Delegate handler, ConditionalWeakTable<object, object> cwt)
		{
			object obj = handler.Target;
			if (obj == null)
			{
				obj = CanExecuteChangedEventManager.StaticSource;
			}
			object obj2;
			if (!cwt.TryGetValue(obj, out obj2))
			{
				cwt.Add(obj, handler);
				return;
			}
			List<Delegate> list = obj2 as List<Delegate>;
			if (list == null)
			{
				Delegate item = obj2 as Delegate;
				list = new List<Delegate>();
				list.Add(item);
				cwt.Remove(obj);
				cwt.Add(obj, list);
			}
			list.Add(handler);
		}

		// Token: 0x0600334F RID: 13135 RVA: 0x0013590C File Offset: 0x00133F0C
		private void RemoveHandlerFromCWT(Delegate handler, ConditionalWeakTable<object, object> cwt)
		{
			object obj = handler.Target;
			if (obj == null)
			{
				obj = CanExecuteChangedEventManager.StaticSource;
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

		// Token: 0x0400215D RID: 8541
		private ConditionalWeakTable<object, object> _cwt = new ConditionalWeakTable<object, object>();

		// Token: 0x0400215E RID: 8542
		private static readonly object StaticSource = new NamedObject("StaticSource");

		// Token: 0x020004E6 RID: 1254
		private class HandlerSink
		{
			// Token: 0x06003351 RID: 13137 RVA: 0x00135980 File Offset: 0x00133F80
			public HandlerSink(CanExecuteChangedEventManager manager, ICommand source, EventHandler<EventArgs> originalHandler)
			{
				this._manager = manager;
				this._source = new WeakReference(source);
				this._originalHandler = new WeakReference(originalHandler);
				this._onCanExecuteChangedHandler = new EventHandler(this.OnCanExecuteChanged);
				source.CanExecuteChanged += this._onCanExecuteChangedHandler;
			}

			// Token: 0x17000A35 RID: 2613
			// (get) Token: 0x06003352 RID: 13138 RVA: 0x001359D0 File Offset: 0x00133FD0
			public bool IsInactive
			{
				get
				{
					return this._source == null || !this._source.IsAlive || this._originalHandler == null || !this._originalHandler.IsAlive;
				}
			}

			// Token: 0x17000A36 RID: 2614
			// (get) Token: 0x06003353 RID: 13139 RVA: 0x001359FF File Offset: 0x00133FFF
			public EventHandler<EventArgs> Handler
			{
				get
				{
					if (this._originalHandler == null)
					{
						return null;
					}
					return (EventHandler<EventArgs>)this._originalHandler.Target;
				}
			}

			// Token: 0x06003354 RID: 13140 RVA: 0x00135A1B File Offset: 0x0013401B
			public bool Matches(ICommand source, EventHandler<EventArgs> handler)
			{
				return this._source != null && (ICommand)this._source.Target == source && this._originalHandler != null && (EventHandler<EventArgs>)this._originalHandler.Target == handler;
			}

			// Token: 0x06003355 RID: 13141 RVA: 0x00135A5C File Offset: 0x0013405C
			public void Detach(bool isOnOriginalThread)
			{
				if (this._source != null)
				{
					ICommand command = (ICommand)this._source.Target;
					if (command != null && isOnOriginalThread)
					{
						command.CanExecuteChanged -= this._onCanExecuteChangedHandler;
					}
					this._source = null;
					this._originalHandler = null;
				}
			}

			// Token: 0x06003356 RID: 13142 RVA: 0x00135AA4 File Offset: 0x001340A4
			private void OnCanExecuteChanged(object sender, EventArgs e)
			{
				if (this._source == null)
				{
					return;
				}
				if (sender is CommandManager)
				{
					sender = this._source.Target;
				}
				EventHandler<EventArgs> eventHandler = (EventHandler<EventArgs>)this._originalHandler.Target;
				if (eventHandler != null)
				{
					eventHandler(sender, e);
					return;
				}
				this._manager.ScheduleCleanup();
			}

			// Token: 0x0400215F RID: 8543
			private CanExecuteChangedEventManager _manager;

			// Token: 0x04002160 RID: 8544
			private WeakReference _source;

			// Token: 0x04002161 RID: 8545
			private WeakReference _originalHandler;

			// Token: 0x04002162 RID: 8546
			private EventHandler _onCanExecuteChangedHandler;
		}
	}
}
