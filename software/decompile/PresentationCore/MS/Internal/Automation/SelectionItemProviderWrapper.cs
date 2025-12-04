using System;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Threading;

namespace MS.Internal.Automation
{
	// Token: 0x02000302 RID: 770
	internal class SelectionItemProviderWrapper : MarshalByRefObject, ISelectionItemProvider
	{
		// Token: 0x06002039 RID: 8249 RVA: 0x000E92C2 File Offset: 0x000E78C2
		private SelectionItemProviderWrapper(AutomationPeer peer, ISelectionItemProvider iface)
		{
			this._peer = peer;
			this._iface = iface;
		}

		// Token: 0x0600203A RID: 8250 RVA: 0x000E92D8 File Offset: 0x000E78D8
		public void Select()
		{
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.Select), null);
		}

		// Token: 0x0600203B RID: 8251 RVA: 0x000E92F3 File Offset: 0x000E78F3
		public void AddToSelection()
		{
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.AddToSelection), null);
		}

		// Token: 0x0600203C RID: 8252 RVA: 0x000E930E File Offset: 0x000E790E
		public void RemoveFromSelection()
		{
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.RemoveFromSelection), null);
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x0600203D RID: 8253 RVA: 0x000E9329 File Offset: 0x000E7929
		public bool IsSelected
		{
			get
			{
				return (bool)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetIsSelected), null);
			}
		}

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x0600203E RID: 8254 RVA: 0x000E9348 File Offset: 0x000E7948
		public IRawElementProviderSimple SelectionContainer
		{
			get
			{
				return (IRawElementProviderSimple)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetSelectionContainer), null);
			}
		}

		// Token: 0x0600203F RID: 8255 RVA: 0x000E9367 File Offset: 0x000E7967
		internal static object Wrap(AutomationPeer peer, object iface)
		{
			return new SelectionItemProviderWrapper(peer, (ISelectionItemProvider)iface);
		}

		// Token: 0x06002040 RID: 8256 RVA: 0x000E9375 File Offset: 0x000E7975
		private object Select(object unused)
		{
			this._iface.Select();
			return null;
		}

		// Token: 0x06002041 RID: 8257 RVA: 0x000E9383 File Offset: 0x000E7983
		private object AddToSelection(object unused)
		{
			this._iface.AddToSelection();
			return null;
		}

		// Token: 0x06002042 RID: 8258 RVA: 0x000E9391 File Offset: 0x000E7991
		private object RemoveFromSelection(object unused)
		{
			this._iface.RemoveFromSelection();
			return null;
		}

		// Token: 0x06002043 RID: 8259 RVA: 0x000E939F File Offset: 0x000E799F
		private object GetIsSelected(object unused)
		{
			return this._iface.IsSelected;
		}

		// Token: 0x06002044 RID: 8260 RVA: 0x000E93B1 File Offset: 0x000E79B1
		private object GetSelectionContainer(object unused)
		{
			return this._iface.SelectionContainer;
		}

		// Token: 0x0400155B RID: 5467
		private AutomationPeer _peer;

		// Token: 0x0400155C RID: 5468
		private ISelectionItemProvider _iface;
	}
}
