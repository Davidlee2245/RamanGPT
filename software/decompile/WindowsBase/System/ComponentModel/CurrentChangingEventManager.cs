using System;
using System.Windows;

namespace System.ComponentModel
{
	// Token: 0x02000127 RID: 295
	public class CurrentChangingEventManager : WeakEventManager
	{
		// Token: 0x06000A1A RID: 2586 RVA: 0x00031309 File Offset: 0x0002F909
		private CurrentChangingEventManager()
		{
		}

		// Token: 0x06000A1B RID: 2587 RVA: 0x000489CD File Offset: 0x00046FCD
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
			CurrentChangingEventManager.CurrentManager.ProtectedAddListener(source, listener);
		}

		// Token: 0x06000A1C RID: 2588 RVA: 0x000489F7 File Offset: 0x00046FF7
		public static void RemoveListener(ICollectionView source, IWeakEventListener listener)
		{
			if (listener == null)
			{
				throw new ArgumentNullException("listener");
			}
			CurrentChangingEventManager.CurrentManager.ProtectedRemoveListener(source, listener);
		}

		// Token: 0x06000A1D RID: 2589 RVA: 0x00048A13 File Offset: 0x00047013
		public static void AddHandler(ICollectionView source, EventHandler<CurrentChangingEventArgs> handler)
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			CurrentChangingEventManager.CurrentManager.ProtectedAddHandler(source, handler);
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x00048A2F File Offset: 0x0004702F
		public static void RemoveHandler(ICollectionView source, EventHandler<CurrentChangingEventArgs> handler)
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			CurrentChangingEventManager.CurrentManager.ProtectedRemoveHandler(source, handler);
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x00048A4B File Offset: 0x0004704B
		protected override WeakEventManager.ListenerList NewListenerList()
		{
			return new WeakEventManager.ListenerList<CurrentChangingEventArgs>();
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x00048A52 File Offset: 0x00047052
		protected override void StartListening(object source)
		{
			((ICollectionView)source).CurrentChanging += this.OnCurrentChanging;
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x00048A6B File Offset: 0x0004706B
		protected override void StopListening(object source)
		{
			((ICollectionView)source).CurrentChanging -= this.OnCurrentChanging;
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000A22 RID: 2594 RVA: 0x00048A84 File Offset: 0x00047084
		private static CurrentChangingEventManager CurrentManager
		{
			get
			{
				Type typeFromHandle = typeof(CurrentChangingEventManager);
				CurrentChangingEventManager currentChangingEventManager = (CurrentChangingEventManager)WeakEventManager.GetCurrentManager(typeFromHandle);
				if (currentChangingEventManager == null)
				{
					currentChangingEventManager = new CurrentChangingEventManager();
					WeakEventManager.SetCurrentManager(typeFromHandle, currentChangingEventManager);
				}
				return currentChangingEventManager;
			}
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x0003140D File Offset: 0x0002FA0D
		private void OnCurrentChanging(object sender, CurrentChangingEventArgs args)
		{
			base.DeliverEvent(sender, args);
		}
	}
}
