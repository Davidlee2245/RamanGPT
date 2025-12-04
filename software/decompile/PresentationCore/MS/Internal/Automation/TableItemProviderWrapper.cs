using System;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Threading;

namespace MS.Internal.Automation
{
	// Token: 0x02000306 RID: 774
	internal class TableItemProviderWrapper : MarshalByRefObject, ITableItemProvider, IGridItemProvider
	{
		// Token: 0x06002056 RID: 8278 RVA: 0x000E960E File Offset: 0x000E7C0E
		private TableItemProviderWrapper(AutomationPeer peer, ITableItemProvider iface)
		{
			this._peer = peer;
			this._iface = iface;
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x06002057 RID: 8279 RVA: 0x000E9624 File Offset: 0x000E7C24
		public int Row
		{
			get
			{
				return (int)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetRow), null);
			}
		}

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x06002058 RID: 8280 RVA: 0x000E9643 File Offset: 0x000E7C43
		public int Column
		{
			get
			{
				return (int)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetColumn), null);
			}
		}

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x06002059 RID: 8281 RVA: 0x000E9662 File Offset: 0x000E7C62
		public int RowSpan
		{
			get
			{
				return (int)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetRowSpan), null);
			}
		}

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x0600205A RID: 8282 RVA: 0x000E9681 File Offset: 0x000E7C81
		public int ColumnSpan
		{
			get
			{
				return (int)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetColumnSpan), null);
			}
		}

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x0600205B RID: 8283 RVA: 0x000E96A0 File Offset: 0x000E7CA0
		public IRawElementProviderSimple ContainingGrid
		{
			get
			{
				return (IRawElementProviderSimple)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetContainingGrid), null);
			}
		}

		// Token: 0x0600205C RID: 8284 RVA: 0x000E96BF File Offset: 0x000E7CBF
		public IRawElementProviderSimple[] GetRowHeaderItems()
		{
			return (IRawElementProviderSimple[])ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetRowHeaderItems), null);
		}

		// Token: 0x0600205D RID: 8285 RVA: 0x000E96DE File Offset: 0x000E7CDE
		public IRawElementProviderSimple[] GetColumnHeaderItems()
		{
			return (IRawElementProviderSimple[])ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetColumnHeaderItems), null);
		}

		// Token: 0x0600205E RID: 8286 RVA: 0x000E96FD File Offset: 0x000E7CFD
		internal static object Wrap(AutomationPeer peer, object iface)
		{
			return new TableItemProviderWrapper(peer, (ITableItemProvider)iface);
		}

		// Token: 0x0600205F RID: 8287 RVA: 0x000E970B File Offset: 0x000E7D0B
		private object GetRow(object unused)
		{
			return this._iface.Row;
		}

		// Token: 0x06002060 RID: 8288 RVA: 0x000E971D File Offset: 0x000E7D1D
		private object GetColumn(object unused)
		{
			return this._iface.Column;
		}

		// Token: 0x06002061 RID: 8289 RVA: 0x000E972F File Offset: 0x000E7D2F
		private object GetRowSpan(object unused)
		{
			return this._iface.RowSpan;
		}

		// Token: 0x06002062 RID: 8290 RVA: 0x000E9741 File Offset: 0x000E7D41
		private object GetColumnSpan(object unused)
		{
			return this._iface.ColumnSpan;
		}

		// Token: 0x06002063 RID: 8291 RVA: 0x000E9753 File Offset: 0x000E7D53
		private object GetContainingGrid(object unused)
		{
			return this._iface.ContainingGrid;
		}

		// Token: 0x06002064 RID: 8292 RVA: 0x000E9760 File Offset: 0x000E7D60
		private object GetRowHeaderItems(object unused)
		{
			return this._iface.GetRowHeaderItems();
		}

		// Token: 0x06002065 RID: 8293 RVA: 0x000E976D File Offset: 0x000E7D6D
		private object GetColumnHeaderItems(object unused)
		{
			return this._iface.GetColumnHeaderItems();
		}

		// Token: 0x04001562 RID: 5474
		private AutomationPeer _peer;

		// Token: 0x04001563 RID: 5475
		private ITableItemProvider _iface;
	}
}
