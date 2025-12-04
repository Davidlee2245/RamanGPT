using System;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Threading;

namespace MS.Internal.Automation
{
	// Token: 0x02000300 RID: 768
	internal class ScrollItemProviderWrapper : MarshalByRefObject, IScrollItemProvider
	{
		// Token: 0x06002023 RID: 8227 RVA: 0x000E908C File Offset: 0x000E768C
		private ScrollItemProviderWrapper(AutomationPeer peer, IScrollItemProvider iface)
		{
			this._peer = peer;
			this._iface = iface;
		}

		// Token: 0x06002024 RID: 8228 RVA: 0x000E90A2 File Offset: 0x000E76A2
		public void ScrollIntoView()
		{
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.ScrollIntoView), null);
		}

		// Token: 0x06002025 RID: 8229 RVA: 0x000E90BD File Offset: 0x000E76BD
		internal static object Wrap(AutomationPeer peer, object iface)
		{
			return new ScrollItemProviderWrapper(peer, (IScrollItemProvider)iface);
		}

		// Token: 0x06002026 RID: 8230 RVA: 0x000E90CB File Offset: 0x000E76CB
		private object ScrollIntoView(object unused)
		{
			this._iface.ScrollIntoView();
			return null;
		}

		// Token: 0x04001557 RID: 5463
		private AutomationPeer _peer;

		// Token: 0x04001558 RID: 5464
		private IScrollItemProvider _iface;
	}
}
