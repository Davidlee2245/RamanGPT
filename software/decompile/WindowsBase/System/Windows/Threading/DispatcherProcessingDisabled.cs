using System;

namespace System.Windows.Threading
{
	// Token: 0x02000184 RID: 388
	public struct DispatcherProcessingDisabled : IDisposable
	{
		// Token: 0x06000F5E RID: 3934 RVA: 0x0005731C File Offset: 0x0005591C
		public void Dispose()
		{
			if (this._dispatcher != null)
			{
				this._dispatcher.VerifyAccess();
				this._dispatcher._disableProcessingCount--;
				this._dispatcher = null;
			}
		}

		// Token: 0x06000F5F RID: 3935 RVA: 0x0005734B File Offset: 0x0005594B
		public override bool Equals(object obj)
		{
			return obj != null && obj is DispatcherProcessingDisabled && this._dispatcher == ((DispatcherProcessingDisabled)obj)._dispatcher;
		}

		// Token: 0x06000F60 RID: 3936 RVA: 0x0005736D File Offset: 0x0005596D
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x0005737F File Offset: 0x0005597F
		public static bool operator ==(DispatcherProcessingDisabled left, DispatcherProcessingDisabled right)
		{
			return left.Equals(right);
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x00057394 File Offset: 0x00055994
		public static bool operator !=(DispatcherProcessingDisabled left, DispatcherProcessingDisabled right)
		{
			return !left.Equals(right);
		}

		// Token: 0x0400128F RID: 4751
		internal Dispatcher _dispatcher;
	}
}
