using System;
using System.Threading;
using System.Windows.Threading;
using MS.Internal.WindowsBase;

namespace MS.Internal
{
	// Token: 0x02000051 RID: 81
	[FriendAccessAllowed]
	internal abstract class ShutDownListener : WeakReference
	{
		// Token: 0x060003D8 RID: 984 RVA: 0x0003152D File Offset: 0x0002FB2D
		internal ShutDownListener(object target) : this(target, ShutDownEvents.All)
		{
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x00031538 File Offset: 0x0002FB38
		internal ShutDownListener(object target, ShutDownEvents events) : base(target)
		{
			this._flags = (ShutDownListener.PrivateFlags)(events | (ShutDownEvents)32768);
			if (target == null)
			{
				this._flags |= ShutDownListener.PrivateFlags.Static;
			}
			if ((this._flags & ShutDownListener.PrivateFlags.DomainUnload) != (ShutDownListener.PrivateFlags)0)
			{
				AppDomain.CurrentDomain.DomainUnload += this.HandleShutDown;
			}
			if ((this._flags & ShutDownListener.PrivateFlags.ProcessExit) != (ShutDownListener.PrivateFlags)0)
			{
				AppDomain.CurrentDomain.ProcessExit += this.HandleShutDown;
			}
			if ((this._flags & ShutDownListener.PrivateFlags.DispatcherShutdown) != (ShutDownListener.PrivateFlags)0)
			{
				Dispatcher currentDispatcher = Dispatcher.CurrentDispatcher;
				currentDispatcher.ShutdownFinished += this.HandleShutDown;
				this._dispatcherWR = new WeakReference(currentDispatcher);
			}
		}

		// Token: 0x060003DA RID: 986
		internal abstract void OnShutDown(object target, object sender, EventArgs e);

		// Token: 0x060003DB RID: 987 RVA: 0x000315DC File Offset: 0x0002FBDC
		internal void StopListening()
		{
			if ((this._flags & ShutDownListener.PrivateFlags.Listening) == (ShutDownListener.PrivateFlags)0)
			{
				return;
			}
			this._flags &= ~ShutDownListener.PrivateFlags.Listening;
			if ((this._flags & ShutDownListener.PrivateFlags.DomainUnload) != (ShutDownListener.PrivateFlags)0)
			{
				AppDomain.CurrentDomain.DomainUnload -= this.HandleShutDown;
			}
			if ((this._flags & ShutDownListener.PrivateFlags.ProcessExit) != (ShutDownListener.PrivateFlags)0)
			{
				AppDomain.CurrentDomain.ProcessExit -= this.HandleShutDown;
			}
			if ((this._flags & ShutDownListener.PrivateFlags.DispatcherShutdown) != (ShutDownListener.PrivateFlags)0)
			{
				Dispatcher dispatcher = (Dispatcher)this._dispatcherWR.Target;
				if (dispatcher != null)
				{
					dispatcher.ShutdownFinished -= this.HandleShutDown;
				}
				this._dispatcherWR = null;
			}
		}

		// Token: 0x060003DC RID: 988 RVA: 0x00031684 File Offset: 0x0002FC84
		private void HandleShutDown(object sender, EventArgs e)
		{
			if (Interlocked.Exchange(ref this._inShutDown, 1) == 0)
			{
				this.StopListening();
				object target = this.Target;
				if (target != null || (this._flags & ShutDownListener.PrivateFlags.Static) != (ShutDownListener.PrivateFlags)0)
				{
					this.OnShutDown(target, sender, e);
				}
			}
		}

		// Token: 0x040008A2 RID: 2210
		private ShutDownListener.PrivateFlags _flags;

		// Token: 0x040008A3 RID: 2211
		private WeakReference _dispatcherWR;

		// Token: 0x040008A4 RID: 2212
		private int _inShutDown;

		// Token: 0x020002D6 RID: 726
		[Flags]
		private enum PrivateFlags : ushort
		{
			// Token: 0x04001963 RID: 6499
			DomainUnload = 1,
			// Token: 0x04001964 RID: 6500
			ProcessExit = 2,
			// Token: 0x04001965 RID: 6501
			DispatcherShutdown = 4,
			// Token: 0x04001966 RID: 6502
			Static = 16384,
			// Token: 0x04001967 RID: 6503
			Listening = 32768
		}
	}
}
