using System;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Threading;

namespace MS.Internal.Automation
{
	// Token: 0x020002FC RID: 764
	internal class InvokeProviderWrapper : MarshalByRefObject, IInvokeProvider
	{
		// Token: 0x06002001 RID: 8193 RVA: 0x000E8D39 File Offset: 0x000E7339
		private InvokeProviderWrapper(AutomationPeer peer, IInvokeProvider iface)
		{
			this._peer = peer;
			this._iface = iface;
		}

		// Token: 0x06002002 RID: 8194 RVA: 0x000E8D4F File Offset: 0x000E734F
		public void Invoke()
		{
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.Invoke), null);
		}

		// Token: 0x06002003 RID: 8195 RVA: 0x000E8D6A File Offset: 0x000E736A
		internal static object Wrap(AutomationPeer peer, object iface)
		{
			return new InvokeProviderWrapper(peer, (IInvokeProvider)iface);
		}

		// Token: 0x06002004 RID: 8196 RVA: 0x000E8D78 File Offset: 0x000E7378
		private object Invoke(object unused)
		{
			this._iface.Invoke();
			return null;
		}

		// Token: 0x0400154F RID: 5455
		private AutomationPeer _peer;

		// Token: 0x04001550 RID: 5456
		private IInvokeProvider _iface;
	}
}
