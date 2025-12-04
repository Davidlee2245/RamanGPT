using System;
using System.Windows;

namespace System.Collections.Specialized
{
	// Token: 0x02000138 RID: 312
	public class CollectionChangedEventManager : WeakEventManager
	{
		// Token: 0x06000AD5 RID: 2773 RVA: 0x00031309 File Offset: 0x0002F909
		private CollectionChangedEventManager()
		{
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x00049FCA File Offset: 0x000485CA
		public static void AddListener(INotifyCollectionChanged source, IWeakEventListener listener)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (listener == null)
			{
				throw new ArgumentNullException("listener");
			}
			CollectionChangedEventManager.CurrentManager.ProtectedAddListener(source, listener);
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x00049FF4 File Offset: 0x000485F4
		public static void RemoveListener(INotifyCollectionChanged source, IWeakEventListener listener)
		{
			if (listener == null)
			{
				throw new ArgumentNullException("listener");
			}
			CollectionChangedEventManager.CurrentManager.ProtectedRemoveListener(source, listener);
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x0004A010 File Offset: 0x00048610
		public static void AddHandler(INotifyCollectionChanged source, EventHandler<NotifyCollectionChangedEventArgs> handler)
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			CollectionChangedEventManager.CurrentManager.ProtectedAddHandler(source, handler);
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x0004A02C File Offset: 0x0004862C
		public static void RemoveHandler(INotifyCollectionChanged source, EventHandler<NotifyCollectionChangedEventArgs> handler)
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			CollectionChangedEventManager.CurrentManager.ProtectedRemoveHandler(source, handler);
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x0004A048 File Offset: 0x00048648
		protected override WeakEventManager.ListenerList NewListenerList()
		{
			return new WeakEventManager.ListenerList<NotifyCollectionChangedEventArgs>();
		}

		// Token: 0x06000ADB RID: 2779 RVA: 0x0004A04F File Offset: 0x0004864F
		protected override void StartListening(object source)
		{
			((INotifyCollectionChanged)source).CollectionChanged += this.OnCollectionChanged;
		}

		// Token: 0x06000ADC RID: 2780 RVA: 0x0004A068 File Offset: 0x00048668
		protected override void StopListening(object source)
		{
			((INotifyCollectionChanged)source).CollectionChanged -= this.OnCollectionChanged;
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000ADD RID: 2781 RVA: 0x0004A084 File Offset: 0x00048684
		private static CollectionChangedEventManager CurrentManager
		{
			get
			{
				Type typeFromHandle = typeof(CollectionChangedEventManager);
				CollectionChangedEventManager collectionChangedEventManager = (CollectionChangedEventManager)WeakEventManager.GetCurrentManager(typeFromHandle);
				if (collectionChangedEventManager == null)
				{
					collectionChangedEventManager = new CollectionChangedEventManager();
					WeakEventManager.SetCurrentManager(typeFromHandle, collectionChangedEventManager);
				}
				return collectionChangedEventManager;
			}
		}

		// Token: 0x06000ADE RID: 2782 RVA: 0x0003140D File Offset: 0x0002FA0D
		private void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs args)
		{
			base.DeliverEvent(sender, args);
		}
	}
}
