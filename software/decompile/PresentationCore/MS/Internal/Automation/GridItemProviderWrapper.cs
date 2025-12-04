using System;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Threading;

namespace MS.Internal.Automation
{
	// Token: 0x020002FA RID: 762
	internal class GridItemProviderWrapper : MarshalByRefObject, IGridItemProvider
	{
		// Token: 0x06001FED RID: 8173 RVA: 0x000E8B4B File Offset: 0x000E714B
		private GridItemProviderWrapper(AutomationPeer peer, IGridItemProvider iface)
		{
			this._peer = peer;
			this._iface = iface;
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06001FEE RID: 8174 RVA: 0x000E8B61 File Offset: 0x000E7161
		public int Row
		{
			get
			{
				return (int)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetRow), null);
			}
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06001FEF RID: 8175 RVA: 0x000E8B80 File Offset: 0x000E7180
		public int Column
		{
			get
			{
				return (int)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetColumn), null);
			}
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x06001FF0 RID: 8176 RVA: 0x000E8B9F File Offset: 0x000E719F
		public int RowSpan
		{
			get
			{
				return (int)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetRowSpan), null);
			}
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x06001FF1 RID: 8177 RVA: 0x000E8BBE File Offset: 0x000E71BE
		public int ColumnSpan
		{
			get
			{
				return (int)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetColumnSpan), null);
			}
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06001FF2 RID: 8178 RVA: 0x000E8BDD File Offset: 0x000E71DD
		public IRawElementProviderSimple ContainingGrid
		{
			get
			{
				return (IRawElementProviderSimple)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetContainingGrid), null);
			}
		}

		// Token: 0x06001FF3 RID: 8179 RVA: 0x000E8BFC File Offset: 0x000E71FC
		internal static object Wrap(AutomationPeer peer, object iface)
		{
			return new GridItemProviderWrapper(peer, (IGridItemProvider)iface);
		}

		// Token: 0x06001FF4 RID: 8180 RVA: 0x000E8C0A File Offset: 0x000E720A
		private object GetRow(object unused)
		{
			return this._iface.Row;
		}

		// Token: 0x06001FF5 RID: 8181 RVA: 0x000E8C1C File Offset: 0x000E721C
		private object GetColumn(object unused)
		{
			return this._iface.Column;
		}

		// Token: 0x06001FF6 RID: 8182 RVA: 0x000E8C2E File Offset: 0x000E722E
		private object GetRowSpan(object unused)
		{
			return this._iface.RowSpan;
		}

		// Token: 0x06001FF7 RID: 8183 RVA: 0x000E8C40 File Offset: 0x000E7240
		private object GetColumnSpan(object unused)
		{
			return this._iface.ColumnSpan;
		}

		// Token: 0x06001FF8 RID: 8184 RVA: 0x000E8C52 File Offset: 0x000E7252
		private object GetContainingGrid(object unused)
		{
			return this._iface.ContainingGrid;
		}

		// Token: 0x0400154B RID: 5451
		private AutomationPeer _peer;

		// Token: 0x0400154C RID: 5452
		private IGridItemProvider _iface;
	}
}
