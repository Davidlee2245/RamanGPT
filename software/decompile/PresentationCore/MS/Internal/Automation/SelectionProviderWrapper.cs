using System;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Threading;

namespace MS.Internal.Automation
{
	// Token: 0x02000303 RID: 771
	internal class SelectionProviderWrapper : MarshalByRefObject, ISelectionProvider
	{
		// Token: 0x06002045 RID: 8261 RVA: 0x000E93BE File Offset: 0x000E79BE
		private SelectionProviderWrapper(AutomationPeer peer, ISelectionProvider iface)
		{
			this._peer = peer;
			this._iface = iface;
		}

		// Token: 0x06002046 RID: 8262 RVA: 0x000E93D4 File Offset: 0x000E79D4
		public IRawElementProviderSimple[] GetSelection()
		{
			return (IRawElementProviderSimple[])ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetSelection), null);
		}

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x06002047 RID: 8263 RVA: 0x000E93F3 File Offset: 0x000E79F3
		public bool CanSelectMultiple
		{
			get
			{
				return (bool)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetCanSelectMultiple), null);
			}
		}

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x06002048 RID: 8264 RVA: 0x000E9412 File Offset: 0x000E7A12
		public bool IsSelectionRequired
		{
			get
			{
				return (bool)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetIsSelectionRequired), null);
			}
		}

		// Token: 0x06002049 RID: 8265 RVA: 0x000E9431 File Offset: 0x000E7A31
		internal static object Wrap(AutomationPeer peer, object iface)
		{
			return new SelectionProviderWrapper(peer, (ISelectionProvider)iface);
		}

		// Token: 0x0600204A RID: 8266 RVA: 0x000E943F File Offset: 0x000E7A3F
		private object GetSelection(object unused)
		{
			return this._iface.GetSelection();
		}

		// Token: 0x0600204B RID: 8267 RVA: 0x000E944C File Offset: 0x000E7A4C
		private object GetCanSelectMultiple(object unused)
		{
			return this._iface.CanSelectMultiple;
		}

		// Token: 0x0600204C RID: 8268 RVA: 0x000E945E File Offset: 0x000E7A5E
		private object GetIsSelectionRequired(object unused)
		{
			return this._iface.IsSelectionRequired;
		}

		// Token: 0x0400155D RID: 5469
		private AutomationPeer _peer;

		// Token: 0x0400155E RID: 5470
		private ISelectionProvider _iface;
	}
}
