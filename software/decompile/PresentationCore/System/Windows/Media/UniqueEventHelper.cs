using System;
using System.Collections;

namespace System.Windows.Media
{
	// Token: 0x0200067E RID: 1662
	internal class UniqueEventHelper<TEventArgs> where TEventArgs : EventArgs
	{
		// Token: 0x06004270 RID: 17008 RVA: 0x001688F8 File Offset: 0x00166EF8
		internal void AddEvent(EventHandler<TEventArgs> handler)
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			this.EnsureEventTable();
			if (this._htDelegates[handler] == null)
			{
				this._htDelegates.Add(handler, 1);
				return;
			}
			int num = (int)this._htDelegates[handler] + 1;
			this._htDelegates[handler] = num;
		}

		// Token: 0x06004271 RID: 17009 RVA: 0x00168960 File Offset: 0x00166F60
		internal void RemoveEvent(EventHandler<TEventArgs> handler)
		{
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			this.EnsureEventTable();
			if (this._htDelegates[handler] != null)
			{
				int num = (int)this._htDelegates[handler];
				if (num == 1)
				{
					this._htDelegates.Remove(handler);
					return;
				}
				this._htDelegates[handler] = num - 1;
			}
		}

		// Token: 0x06004272 RID: 17010 RVA: 0x001689C8 File Offset: 0x00166FC8
		internal void InvokeEvents(object sender, TEventArgs args)
		{
			if (this._htDelegates != null)
			{
				foreach (object obj in ((Hashtable)this._htDelegates.Clone()).Keys)
				{
					((EventHandler<TEventArgs>)obj)(sender, args);
				}
			}
		}

		// Token: 0x06004273 RID: 17011 RVA: 0x00168A38 File Offset: 0x00167038
		internal UniqueEventHelper<TEventArgs> Clone()
		{
			UniqueEventHelper<TEventArgs> uniqueEventHelper = new UniqueEventHelper<TEventArgs>();
			if (this._htDelegates != null)
			{
				uniqueEventHelper._htDelegates = (Hashtable)this._htDelegates.Clone();
			}
			return uniqueEventHelper;
		}

		// Token: 0x06004274 RID: 17012 RVA: 0x00168A6A File Offset: 0x0016706A
		private void EnsureEventTable()
		{
			if (this._htDelegates == null)
			{
				this._htDelegates = new Hashtable();
			}
		}

		// Token: 0x040029EE RID: 10734
		private Hashtable _htDelegates;
	}
}
