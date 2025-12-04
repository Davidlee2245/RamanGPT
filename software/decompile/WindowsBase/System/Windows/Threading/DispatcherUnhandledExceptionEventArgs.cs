using System;

namespace System.Windows.Threading
{
	// Token: 0x0200018F RID: 399
	public sealed class DispatcherUnhandledExceptionEventArgs : DispatcherEventArgs
	{
		// Token: 0x06000FA4 RID: 4004 RVA: 0x00057C24 File Offset: 0x00056224
		internal DispatcherUnhandledExceptionEventArgs(Dispatcher dispatcher) : base(dispatcher)
		{
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000FA5 RID: 4005 RVA: 0x00057C2D File Offset: 0x0005622D
		public Exception Exception
		{
			get
			{
				return this._exception;
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000FA6 RID: 4006 RVA: 0x00057C35 File Offset: 0x00056235
		// (set) Token: 0x06000FA7 RID: 4007 RVA: 0x00057C3D File Offset: 0x0005623D
		public bool Handled
		{
			get
			{
				return this._handled;
			}
			set
			{
				if (value)
				{
					this._handled = value;
				}
			}
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x00057C49 File Offset: 0x00056249
		internal void Initialize(Exception exception, bool handled)
		{
			this._exception = exception;
			this._handled = handled;
		}

		// Token: 0x040012AB RID: 4779
		private Exception _exception;

		// Token: 0x040012AC RID: 4780
		private bool _handled;
	}
}
