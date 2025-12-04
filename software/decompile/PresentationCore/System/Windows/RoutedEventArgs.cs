using System;
using System.Collections.Specialized;
using MS.Internal;
using MS.Internal.PresentationCore;

namespace System.Windows
{
	// Token: 0x020000F4 RID: 244
	public class RoutedEventArgs : EventArgs
	{
		// Token: 0x06000B59 RID: 2905 RVA: 0x0009EB34 File Offset: 0x0009D134
		public RoutedEventArgs()
		{
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x0009EB3C File Offset: 0x0009D13C
		public RoutedEventArgs(RoutedEvent routedEvent) : this(routedEvent, null)
		{
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x0009EB48 File Offset: 0x0009D148
		public RoutedEventArgs(RoutedEvent routedEvent, object source)
		{
			this._routedEvent = routedEvent;
			this._originalSource = source;
			this._source = source;
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000B5C RID: 2908 RVA: 0x0009EB72 File Offset: 0x0009D172
		// (set) Token: 0x06000B5D RID: 2909 RVA: 0x0009EB7A File Offset: 0x0009D17A
		public RoutedEvent RoutedEvent
		{
			get
			{
				return this._routedEvent;
			}
			set
			{
				if (this.UserInitiated && this.InvokingHandler)
				{
					throw new InvalidOperationException(SR.Get("RoutedEventCannotChangeWhileRouting"));
				}
				this._routedEvent = value;
			}
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x0009EBA3 File Offset: 0x0009D1A3
		internal void OverrideRoutedEvent(RoutedEvent newRoutedEvent)
		{
			this._routedEvent = newRoutedEvent;
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000B5F RID: 2911 RVA: 0x0009EBAC File Offset: 0x0009D1AC
		// (set) Token: 0x06000B60 RID: 2912 RVA: 0x0009EBBC File Offset: 0x0009D1BC
		public bool Handled
		{
			get
			{
				return this._flags[1];
			}
			set
			{
				if (this._routedEvent == null)
				{
					throw new InvalidOperationException(SR.Get("RoutedEventArgsMustHaveRoutedEvent"));
				}
				if (TraceRoutedEvent.IsEnabled)
				{
					TraceRoutedEvent.TraceActivityItem(TraceRoutedEvent.HandleEvent, new object[]
					{
						value,
						this.RoutedEvent.OwnerType.Name,
						this.RoutedEvent.Name,
						this
					});
				}
				this._flags[1] = value;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000B61 RID: 2913 RVA: 0x0009EC33 File Offset: 0x0009D233
		// (set) Token: 0x06000B62 RID: 2914 RVA: 0x0009EC3C File Offset: 0x0009D23C
		public object Source
		{
			get
			{
				return this._source;
			}
			set
			{
				if (this.InvokingHandler && this.UserInitiated)
				{
					throw new InvalidOperationException(SR.Get("RoutedEventCannotChangeWhileRouting"));
				}
				if (this._routedEvent == null)
				{
					throw new InvalidOperationException(SR.Get("RoutedEventArgsMustHaveRoutedEvent"));
				}
				if (this._source == null && this._originalSource == null)
				{
					this._originalSource = value;
					this._source = value;
					this.OnSetSource(value);
					return;
				}
				if (this._source != value)
				{
					this._source = value;
					this.OnSetSource(value);
				}
			}
		}

		// Token: 0x06000B63 RID: 2915 RVA: 0x0009ECC2 File Offset: 0x0009D2C2
		internal void OverrideSource(object source)
		{
			this._source = source;
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000B64 RID: 2916 RVA: 0x0009ECCB File Offset: 0x0009D2CB
		public object OriginalSource
		{
			get
			{
				return this._originalSource;
			}
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x00087B63 File Offset: 0x00086163
		protected virtual void OnSetSource(object source)
		{
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x0009ECD4 File Offset: 0x0009D2D4
		protected virtual void InvokeEventHandler(Delegate genericHandler, object genericTarget)
		{
			if (genericHandler == null)
			{
				throw new ArgumentNullException("genericHandler");
			}
			if (genericTarget == null)
			{
				throw new ArgumentNullException("genericTarget");
			}
			if (this._routedEvent == null)
			{
				throw new InvalidOperationException(SR.Get("RoutedEventArgsMustHaveRoutedEvent"));
			}
			this.InvokingHandler = true;
			try
			{
				if (genericHandler is RoutedEventHandler)
				{
					((RoutedEventHandler)genericHandler)(genericTarget, this);
				}
				else
				{
					genericHandler.DynamicInvoke(new object[]
					{
						genericTarget,
						this
					});
				}
			}
			finally
			{
				this.InvokingHandler = false;
			}
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x0009ED64 File Offset: 0x0009D364
		internal void InvokeHandler(Delegate handler, object target)
		{
			this.InvokingHandler = true;
			try
			{
				this.InvokeEventHandler(handler, target);
			}
			finally
			{
				this.InvokingHandler = false;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000B68 RID: 2920 RVA: 0x0009ED9C File Offset: 0x0009D39C
		internal bool UserInitiated
		{
			[FriendAccessAllowed]
			get
			{
				return this._flags[2];
			}
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x0009EDAF File Offset: 0x0009D3AF
		internal void MarkAsUserInitiated()
		{
			this._flags[2] = true;
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x0009EDBE File Offset: 0x0009D3BE
		internal void ClearUserInitiated()
		{
			this._flags[2] = false;
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000B6B RID: 2923 RVA: 0x0009EDCD File Offset: 0x0009D3CD
		// (set) Token: 0x06000B6C RID: 2924 RVA: 0x0009EDDB File Offset: 0x0009D3DB
		private bool InvokingHandler
		{
			get
			{
				return this._flags[4];
			}
			set
			{
				this._flags[4] = value;
			}
		}

		// Token: 0x04000715 RID: 1813
		private RoutedEvent _routedEvent;

		// Token: 0x04000716 RID: 1814
		private object _source;

		// Token: 0x04000717 RID: 1815
		private object _originalSource;

		// Token: 0x04000718 RID: 1816
		private BitVector32 _flags;

		// Token: 0x04000719 RID: 1817
		private const int HandledIndex = 1;

		// Token: 0x0400071A RID: 1818
		private const int UserInitiatedIndex = 2;

		// Token: 0x0400071B RID: 1819
		private const int InvokingHandlerIndex = 4;
	}
}
