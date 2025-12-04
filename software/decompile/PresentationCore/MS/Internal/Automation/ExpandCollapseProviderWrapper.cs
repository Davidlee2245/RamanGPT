using System;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Threading;

namespace MS.Internal.Automation
{
	// Token: 0x020002F9 RID: 761
	internal class ExpandCollapseProviderWrapper : MarshalByRefObject, IExpandCollapseProvider
	{
		// Token: 0x06001FE5 RID: 8165 RVA: 0x000E8AA4 File Offset: 0x000E70A4
		private ExpandCollapseProviderWrapper(AutomationPeer peer, IExpandCollapseProvider iface)
		{
			this._peer = peer;
			this._iface = iface;
		}

		// Token: 0x06001FE6 RID: 8166 RVA: 0x000E8ABA File Offset: 0x000E70BA
		public void Expand()
		{
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.Expand), null);
		}

		// Token: 0x06001FE7 RID: 8167 RVA: 0x000E8AD5 File Offset: 0x000E70D5
		public void Collapse()
		{
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.Collapse), null);
		}

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06001FE8 RID: 8168 RVA: 0x000E8AF0 File Offset: 0x000E70F0
		public ExpandCollapseState ExpandCollapseState
		{
			get
			{
				return (ExpandCollapseState)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetExpandCollapseState), null);
			}
		}

		// Token: 0x06001FE9 RID: 8169 RVA: 0x000E8B0F File Offset: 0x000E710F
		internal static object Wrap(AutomationPeer peer, object iface)
		{
			return new ExpandCollapseProviderWrapper(peer, (IExpandCollapseProvider)iface);
		}

		// Token: 0x06001FEA RID: 8170 RVA: 0x000E8B1D File Offset: 0x000E711D
		private object Expand(object unused)
		{
			this._iface.Expand();
			return null;
		}

		// Token: 0x06001FEB RID: 8171 RVA: 0x000E8B2B File Offset: 0x000E712B
		private object Collapse(object unused)
		{
			this._iface.Collapse();
			return null;
		}

		// Token: 0x06001FEC RID: 8172 RVA: 0x000E8B39 File Offset: 0x000E7139
		private object GetExpandCollapseState(object unused)
		{
			return this._iface.ExpandCollapseState;
		}

		// Token: 0x04001549 RID: 5449
		private AutomationPeer _peer;

		// Token: 0x0400154A RID: 5450
		private IExpandCollapseProvider _iface;
	}
}
