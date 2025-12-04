using System;
using System.Windows;

namespace System.ComponentModel
{
	// Token: 0x02000124 RID: 292
	public class CurrentChangedEventManager : WeakEventManager
	{
		// Token: 0x06000A06 RID: 2566 RVA: 0x00031309 File Offset: 0x0002F909
		private CurrentChangedEventManager()
		{
		}

		// Token: 0x06000A07 RID: 2567 RVA: 0x0004888A File Offset: 0x00046E8A
		public static void AddListener(ICollectionView source, IWeakEventListener listener)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (listener == null)
			{
				throw new ArgumentNullException("listener");
			}
			CurrentChangedEventManager.CurrentManager.ProtectedAddListener(source, listener);
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x000488B4 File Offset: 0x00046EB4
		public static void RemoveListener(ICollectionView source, IWeakEventListener listener)
		{
			if (listener == null)
			{
				throw new ArgumentNullException("listener");
			}
			CurrentChangedEventManager.CurrentManager.ProtectedRemoveListener(source, listener);
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x000488D0 File Offset: 0x00046ED0
		public static void AddHandler(ICollectionView source, EventHandler<EventArgs> handler)
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			CurrentChangedEventManager.CurrentManager.ProtectedAddHandler(source, handler);
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x000488EC File Offset: 0x00046EEC
		public static void RemoveHandler(ICollectionView source, EventHandler<EventArgs> handler)
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			CurrentChangedEventManager.CurrentManager.ProtectedRemoveHandler(source, handler);
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x0003139D File Offset: 0x0002F99D
		protected override WeakEventManager.ListenerList NewListenerList()
		{
			return new WeakEventManager.ListenerList<EventArgs>();
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x00048908 File Offset: 0x00046F08
		protected override void StartListening(object source)
		{
			((ICollectionView)source).CurrentChanged += this.OnCurrentChanged;
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x00048921 File Offset: 0x00046F21
		protected override void StopListening(object source)
		{
			((ICollectionView)source).CurrentChanged -= this.OnCurrentChanged;
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000A0E RID: 2574 RVA: 0x0004893C File Offset: 0x00046F3C
		private static CurrentChangedEventManager CurrentManager
		{
			get
			{
				Type typeFromHandle = typeof(CurrentChangedEventManager);
				CurrentChangedEventManager currentChangedEventManager = (CurrentChangedEventManager)WeakEventManager.GetCurrentManager(typeFromHandle);
				if (currentChangedEventManager == null)
				{
					currentChangedEventManager = new CurrentChangedEventManager();
					WeakEventManager.SetCurrentManager(typeFromHandle, currentChangedEventManager);
				}
				return currentChangedEventManager;
			}
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x0003140D File Offset: 0x0002FA0D
		private void OnCurrentChanged(object sender, EventArgs args)
		{
			base.DeliverEvent(sender, args);
		}
	}
}
