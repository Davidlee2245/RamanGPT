using System;
using System.Windows;
using MS.Internal.WindowsBase;

namespace MS.Internal
{
	// Token: 0x0200004B RID: 75
	[FriendAccessAllowed]
	internal class InheritanceContextChangedEventManager : WeakEventManager
	{
		// Token: 0x060003C4 RID: 964 RVA: 0x00031309 File Offset: 0x0002F909
		private InheritanceContextChangedEventManager()
		{
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00031311 File Offset: 0x0002F911
		public static void AddListener(DependencyObject source, IWeakEventListener listener)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (listener == null)
			{
				throw new ArgumentNullException("listener");
			}
			InheritanceContextChangedEventManager.CurrentManager.ProtectedAddListener(source, listener);
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x0003133B File Offset: 0x0002F93B
		public static void RemoveListener(DependencyObject source, IWeakEventListener listener)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (listener == null)
			{
				throw new ArgumentNullException("listener");
			}
			InheritanceContextChangedEventManager.CurrentManager.ProtectedRemoveListener(source, listener);
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00031365 File Offset: 0x0002F965
		public static void AddHandler(DependencyObject source, EventHandler<EventArgs> handler)
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			InheritanceContextChangedEventManager.CurrentManager.ProtectedAddHandler(source, handler);
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x00031381 File Offset: 0x0002F981
		public static void RemoveHandler(DependencyObject source, EventHandler<EventArgs> handler)
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			InheritanceContextChangedEventManager.CurrentManager.ProtectedRemoveHandler(source, handler);
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x0003139D File Offset: 0x0002F99D
		protected override WeakEventManager.ListenerList NewListenerList()
		{
			return new WeakEventManager.ListenerList<EventArgs>();
		}

		// Token: 0x060003CA RID: 970 RVA: 0x000313A4 File Offset: 0x0002F9A4
		protected override void StartListening(object source)
		{
			((DependencyObject)source).InheritanceContextChanged += this.OnInheritanceContextChanged;
		}

		// Token: 0x060003CB RID: 971 RVA: 0x000313BD File Offset: 0x0002F9BD
		protected override void StopListening(object source)
		{
			((DependencyObject)source).InheritanceContextChanged -= this.OnInheritanceContextChanged;
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060003CC RID: 972 RVA: 0x000313D8 File Offset: 0x0002F9D8
		private static InheritanceContextChangedEventManager CurrentManager
		{
			get
			{
				Type typeFromHandle = typeof(InheritanceContextChangedEventManager);
				InheritanceContextChangedEventManager inheritanceContextChangedEventManager = (InheritanceContextChangedEventManager)WeakEventManager.GetCurrentManager(typeFromHandle);
				if (inheritanceContextChangedEventManager == null)
				{
					inheritanceContextChangedEventManager = new InheritanceContextChangedEventManager();
					WeakEventManager.SetCurrentManager(typeFromHandle, inheritanceContextChangedEventManager);
				}
				return inheritanceContextChangedEventManager;
			}
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0003140D File Offset: 0x0002FA0D
		private void OnInheritanceContextChanged(object sender, EventArgs args)
		{
			base.DeliverEvent(sender, args);
		}
	}
}
