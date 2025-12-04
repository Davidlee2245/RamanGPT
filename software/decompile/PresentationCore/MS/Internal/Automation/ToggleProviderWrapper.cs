using System;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Threading;

namespace MS.Internal.Automation
{
	// Token: 0x0200030A RID: 778
	internal class ToggleProviderWrapper : MarshalByRefObject, IToggleProvider
	{
		// Token: 0x060020AA RID: 8362 RVA: 0x000EA1CE File Offset: 0x000E87CE
		private ToggleProviderWrapper(AutomationPeer peer, IToggleProvider iface)
		{
			this._peer = peer;
			this._iface = iface;
		}

		// Token: 0x060020AB RID: 8363 RVA: 0x000EA1E4 File Offset: 0x000E87E4
		public void Toggle()
		{
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.ToggleInternal), null);
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x060020AC RID: 8364 RVA: 0x000EA1FF File Offset: 0x000E87FF
		public ToggleState ToggleState
		{
			get
			{
				return (ToggleState)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetToggleState), null);
			}
		}

		// Token: 0x060020AD RID: 8365 RVA: 0x000EA21E File Offset: 0x000E881E
		internal static object Wrap(AutomationPeer peer, object iface)
		{
			return new ToggleProviderWrapper(peer, (IToggleProvider)iface);
		}

		// Token: 0x060020AE RID: 8366 RVA: 0x000EA22C File Offset: 0x000E882C
		private object ToggleInternal(object unused)
		{
			this._iface.Toggle();
			return null;
		}

		// Token: 0x060020AF RID: 8367 RVA: 0x000EA23A File Offset: 0x000E883A
		private object GetToggleState(object unused)
		{
			return this._iface.ToggleState;
		}

		// Token: 0x0400156A RID: 5482
		private AutomationPeer _peer;

		// Token: 0x0400156B RID: 5483
		private IToggleProvider _iface;
	}
}
