using System;

namespace System.Windows
{
	// Token: 0x020003A8 RID: 936
	public struct RoutedEventHandlerInfo
	{
		// Token: 0x060026BB RID: 9915 RVA: 0x0010C0CA File Offset: 0x0010A6CA
		internal RoutedEventHandlerInfo(Delegate handler, bool handledEventsToo)
		{
			this._handler = handler;
			this._handledEventsToo = handledEventsToo;
		}

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x060026BC RID: 9916 RVA: 0x0010C0DA File Offset: 0x0010A6DA
		public Delegate Handler
		{
			get
			{
				return this._handler;
			}
		}

		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x060026BD RID: 9917 RVA: 0x0010C0E2 File Offset: 0x0010A6E2
		public bool InvokeHandledEventsToo
		{
			get
			{
				return this._handledEventsToo;
			}
		}

		// Token: 0x060026BE RID: 9918 RVA: 0x0010C0EA File Offset: 0x0010A6EA
		internal void InvokeHandler(object target, RoutedEventArgs routedEventArgs)
		{
			if (!routedEventArgs.Handled || this._handledEventsToo)
			{
				if (this._handler is RoutedEventHandler)
				{
					((RoutedEventHandler)this._handler)(target, routedEventArgs);
					return;
				}
				routedEventArgs.InvokeHandler(this._handler, target);
			}
		}

		// Token: 0x060026BF RID: 9919 RVA: 0x0010C129 File Offset: 0x0010A729
		public override bool Equals(object obj)
		{
			return obj != null && obj is RoutedEventHandlerInfo && this.Equals((RoutedEventHandlerInfo)obj);
		}

		// Token: 0x060026C0 RID: 9920 RVA: 0x0010C144 File Offset: 0x0010A744
		public bool Equals(RoutedEventHandlerInfo handlerInfo)
		{
			return this._handler == handlerInfo._handler && this._handledEventsToo == handlerInfo._handledEventsToo;
		}

		// Token: 0x060026C1 RID: 9921 RVA: 0x0010C169 File Offset: 0x0010A769
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060026C2 RID: 9922 RVA: 0x0010C17B File Offset: 0x0010A77B
		public static bool operator ==(RoutedEventHandlerInfo handlerInfo1, RoutedEventHandlerInfo handlerInfo2)
		{
			return handlerInfo1.Equals(handlerInfo2);
		}

		// Token: 0x060026C3 RID: 9923 RVA: 0x0010C185 File Offset: 0x0010A785
		public static bool operator !=(RoutedEventHandlerInfo handlerInfo1, RoutedEventHandlerInfo handlerInfo2)
		{
			return !handlerInfo1.Equals(handlerInfo2);
		}

		// Token: 0x04001C1B RID: 7195
		private Delegate _handler;

		// Token: 0x04001C1C RID: 7196
		private bool _handledEventsToo;
	}
}
