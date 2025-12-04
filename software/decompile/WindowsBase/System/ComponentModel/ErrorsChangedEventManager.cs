using System;
using System.Windows;

namespace System.ComponentModel
{
	// Token: 0x02000129 RID: 297
	public class ErrorsChangedEventManager : WeakEventManager
	{
		// Token: 0x06000A4A RID: 2634 RVA: 0x00031309 File Offset: 0x0002F909
		private ErrorsChangedEventManager()
		{
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x00049162 File Offset: 0x00047762
		public static void AddHandler(INotifyDataErrorInfo source, EventHandler<DataErrorsChangedEventArgs> handler)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			ErrorsChangedEventManager.CurrentManager.ProtectedAddHandler(source, handler);
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x0004918C File Offset: 0x0004778C
		public static void RemoveHandler(INotifyDataErrorInfo source, EventHandler<DataErrorsChangedEventArgs> handler)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			ErrorsChangedEventManager.CurrentManager.ProtectedRemoveHandler(source, handler);
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x000491B6 File Offset: 0x000477B6
		protected override WeakEventManager.ListenerList NewListenerList()
		{
			return new WeakEventManager.ListenerList<DataErrorsChangedEventArgs>();
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x000491BD File Offset: 0x000477BD
		protected override void StartListening(object source)
		{
			((INotifyDataErrorInfo)source).ErrorsChanged += this.OnErrorsChanged;
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x000491D6 File Offset: 0x000477D6
		protected override void StopListening(object source)
		{
			((INotifyDataErrorInfo)source).ErrorsChanged -= this.OnErrorsChanged;
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000A50 RID: 2640 RVA: 0x000491F0 File Offset: 0x000477F0
		private static ErrorsChangedEventManager CurrentManager
		{
			get
			{
				Type typeFromHandle = typeof(ErrorsChangedEventManager);
				ErrorsChangedEventManager errorsChangedEventManager = (ErrorsChangedEventManager)WeakEventManager.GetCurrentManager(typeFromHandle);
				if (errorsChangedEventManager == null)
				{
					errorsChangedEventManager = new ErrorsChangedEventManager();
					WeakEventManager.SetCurrentManager(typeFromHandle, errorsChangedEventManager);
				}
				return errorsChangedEventManager;
			}
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x0003140D File Offset: 0x0002FA0D
		private void OnErrorsChanged(object sender, DataErrorsChangedEventArgs args)
		{
			base.DeliverEvent(sender, args);
		}
	}
}
