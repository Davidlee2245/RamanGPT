using System;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Threading;

namespace MS.Internal.Automation
{
	// Token: 0x0200030D RID: 781
	internal class VirtualizedItemProviderWrapper : MarshalByRefObject, IVirtualizedItemProvider
	{
		// Token: 0x060020C6 RID: 8390 RVA: 0x000EA488 File Offset: 0x000E8A88
		private VirtualizedItemProviderWrapper(AutomationPeer peer, IVirtualizedItemProvider iface)
		{
			this._peer = peer;
			this._iface = iface;
		}

		// Token: 0x060020C7 RID: 8391 RVA: 0x000EA49E File Offset: 0x000E8A9E
		public void Realize()
		{
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.Realize), null);
		}

		// Token: 0x060020C8 RID: 8392 RVA: 0x000EA4B9 File Offset: 0x000E8AB9
		internal static object Wrap(AutomationPeer peer, object iface)
		{
			return new VirtualizedItemProviderWrapper(peer, (IVirtualizedItemProvider)iface);
		}

		// Token: 0x060020C9 RID: 8393 RVA: 0x000EA4C7 File Offset: 0x000E8AC7
		private object Realize(object unused)
		{
			this._iface.Realize();
			return null;
		}

		// Token: 0x04001570 RID: 5488
		private AutomationPeer _peer;

		// Token: 0x04001571 RID: 5489
		private IVirtualizedItemProvider _iface;
	}
}
