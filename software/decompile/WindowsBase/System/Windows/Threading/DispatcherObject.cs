using System;
using System.ComponentModel;
using System.Threading;
using MS.Internal.WindowsBase;

namespace System.Windows.Threading
{
	// Token: 0x02000185 RID: 389
	public abstract class DispatcherObject
	{
		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000F63 RID: 3939 RVA: 0x000573AC File Offset: 0x000559AC
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public Dispatcher Dispatcher
		{
			get
			{
				return this._dispatcher;
			}
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x000573B4 File Offset: 0x000559B4
		[FriendAccessAllowed]
		internal void DetachFromDispatcher()
		{
			this._dispatcher = null;
		}

		// Token: 0x06000F65 RID: 3941 RVA: 0x000573BD File Offset: 0x000559BD
		[FriendAccessAllowed]
		internal void MakeSentinel()
		{
			this._dispatcher = DispatcherObject.EnsureSentinelDispatcher();
		}

		// Token: 0x06000F66 RID: 3942 RVA: 0x000573CC File Offset: 0x000559CC
		private static Dispatcher EnsureSentinelDispatcher()
		{
			if (DispatcherObject._sentinelDispatcher == null)
			{
				Dispatcher value = new Dispatcher(true);
				Interlocked.CompareExchange<Dispatcher>(ref DispatcherObject._sentinelDispatcher, value, null);
			}
			return DispatcherObject._sentinelDispatcher;
		}

		// Token: 0x06000F67 RID: 3943 RVA: 0x000573FC File Offset: 0x000559FC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool CheckAccess()
		{
			bool result = true;
			Dispatcher dispatcher = this._dispatcher;
			if (dispatcher != null)
			{
				result = dispatcher.CheckAccess();
			}
			return result;
		}

		// Token: 0x06000F68 RID: 3944 RVA: 0x00057420 File Offset: 0x00055A20
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void VerifyAccess()
		{
			Dispatcher dispatcher = this._dispatcher;
			if (dispatcher != null)
			{
				dispatcher.VerifyAccess();
			}
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x0005743D File Offset: 0x00055A3D
		protected DispatcherObject()
		{
			this._dispatcher = Dispatcher.CurrentDispatcher;
		}

		// Token: 0x04001290 RID: 4752
		private Dispatcher _dispatcher;

		// Token: 0x04001291 RID: 4753
		private static Dispatcher _sentinelDispatcher;
	}
}
