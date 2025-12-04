using System;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Threading;

namespace MS.Internal.Automation
{
	// Token: 0x020002EB RID: 747
	internal class DockProviderWrapper : MarshalByRefObject, IDockProvider
	{
		// Token: 0x06001F27 RID: 7975 RVA: 0x000E6D1B File Offset: 0x000E531B
		private DockProviderWrapper(AutomationPeer peer, IDockProvider iface)
		{
			this._peer = peer;
			this._iface = iface;
		}

		// Token: 0x06001F28 RID: 7976 RVA: 0x000E6D31 File Offset: 0x000E5331
		public void SetDockPosition(DockPosition dockPosition)
		{
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.SetDockPosition), dockPosition);
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06001F29 RID: 7977 RVA: 0x000E6D51 File Offset: 0x000E5351
		public DockPosition DockPosition
		{
			get
			{
				return (DockPosition)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetDockPosition), null);
			}
		}

		// Token: 0x06001F2A RID: 7978 RVA: 0x000E6D70 File Offset: 0x000E5370
		internal static object Wrap(AutomationPeer peer, object iface)
		{
			return new DockProviderWrapper(peer, (IDockProvider)iface);
		}

		// Token: 0x06001F2B RID: 7979 RVA: 0x000E6D7E File Offset: 0x000E537E
		private object SetDockPosition(object arg)
		{
			this._iface.SetDockPosition((DockPosition)arg);
			return null;
		}

		// Token: 0x06001F2C RID: 7980 RVA: 0x000E6D92 File Offset: 0x000E5392
		private object GetDockPosition(object unused)
		{
			return this._iface.DockPosition;
		}

		// Token: 0x0400152B RID: 5419
		private AutomationPeer _peer;

		// Token: 0x0400152C RID: 5420
		private IDockProvider _iface;
	}
}
