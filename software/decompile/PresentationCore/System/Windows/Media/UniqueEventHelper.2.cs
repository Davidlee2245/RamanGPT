using System;
using System.Collections;

namespace System.Windows.Media
{
	// Token: 0x0200067F RID: 1663
	internal class UniqueEventHelper
	{
		// Token: 0x06004276 RID: 17014 RVA: 0x00168A80 File Offset: 0x00167080
		internal void AddEvent(EventHandler handler)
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

		// Token: 0x06004277 RID: 17015 RVA: 0x00168AE8 File Offset: 0x001670E8
		internal void RemoveEvent(EventHandler handler)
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

		// Token: 0x06004278 RID: 17016 RVA: 0x00168B50 File Offset: 0x00167150
		internal void InvokeEvents(object sender, EventArgs args)
		{
			if (this._htDelegates != null)
			{
				foreach (object obj in ((Hashtable)this._htDelegates.Clone()).Keys)
				{
					((EventHandler)obj)(sender, args);
				}
			}
		}

		// Token: 0x06004279 RID: 17017 RVA: 0x00168BC0 File Offset: 0x001671C0
		internal UniqueEventHelper Clone()
		{
			UniqueEventHelper uniqueEventHelper = new UniqueEventHelper();
			if (this._htDelegates != null)
			{
				uniqueEventHelper._htDelegates = (Hashtable)this._htDelegates.Clone();
			}
			return uniqueEventHelper;
		}

		// Token: 0x0600427A RID: 17018 RVA: 0x00168BF2 File Offset: 0x001671F2
		private void EnsureEventTable()
		{
			if (this._htDelegates == null)
			{
				this._htDelegates = new Hashtable();
			}
		}

		// Token: 0x040029EF RID: 10735
		private Hashtable _htDelegates;
	}
}
