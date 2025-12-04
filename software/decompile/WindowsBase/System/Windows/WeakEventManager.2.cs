using System;
using System.Reflection;
using MS.Internal.WindowsBase;

namespace System.Windows
{
	// Token: 0x02000170 RID: 368
	public class WeakEventManager<TEventSource, TEventArgs> : WeakEventManager where TEventArgs : EventArgs
	{
		// Token: 0x06000E2F RID: 3631 RVA: 0x00053B98 File Offset: 0x00052198
		private WeakEventManager(string eventName)
		{
			this._eventName = eventName;
			this._eventInfo = typeof(TEventSource).GetEvent(this._eventName);
			if (this._eventInfo == null)
			{
				throw new ArgumentException(SR.Get("EventNotFound", new object[]
				{
					typeof(TEventSource).FullName,
					eventName
				}));
			}
			this._handler = Delegate.CreateDelegate(this._eventInfo.EventHandlerType, this, WeakEventManager.DeliverEventMethodInfo);
		}

		// Token: 0x06000E30 RID: 3632 RVA: 0x00053C23 File Offset: 0x00052223
		public static void AddHandler(TEventSource source, string eventName, EventHandler<TEventArgs> handler)
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			WeakEventManager<TEventSource, TEventArgs>.CurrentManager(eventName).ProtectedAddHandler(source, handler);
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x00053C45 File Offset: 0x00052245
		public static void RemoveHandler(TEventSource source, string eventName, EventHandler<TEventArgs> handler)
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			WeakEventManager<TEventSource, TEventArgs>.CurrentManager(eventName).ProtectedRemoveHandler(source, handler);
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x00053C67 File Offset: 0x00052267
		protected override WeakEventManager.ListenerList NewListenerList()
		{
			return new WeakEventManager.ListenerList<TEventArgs>();
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x00053C6E File Offset: 0x0005226E
		protected override void StartListening(object source)
		{
			this._eventInfo.AddEventHandler(source, this._handler);
		}

		// Token: 0x06000E34 RID: 3636 RVA: 0x00053C82 File Offset: 0x00052282
		protected override void StopListening(object source)
		{
			this._eventInfo.RemoveEventHandler(source, this._handler);
		}

		// Token: 0x06000E35 RID: 3637 RVA: 0x00053C98 File Offset: 0x00052298
		private static WeakEventManager<TEventSource, TEventArgs> CurrentManager(string eventName)
		{
			WeakEventManager<TEventSource, TEventArgs> weakEventManager = (WeakEventManager<TEventSource, TEventArgs>)WeakEventManager.GetCurrentManager(typeof(TEventSource), eventName);
			if (weakEventManager == null)
			{
				weakEventManager = new WeakEventManager<TEventSource, TEventArgs>(eventName);
				WeakEventManager.SetCurrentManager(typeof(TEventSource), eventName, weakEventManager);
			}
			return weakEventManager;
		}

		// Token: 0x04001217 RID: 4631
		private Delegate _handler;

		// Token: 0x04001218 RID: 4632
		private string _eventName;

		// Token: 0x04001219 RID: 4633
		private EventInfo _eventInfo;
	}
}
