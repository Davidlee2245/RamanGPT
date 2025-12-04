using System;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Threading;

namespace MS.Internal.Automation
{
	// Token: 0x020002FB RID: 763
	internal class GridProviderWrapper : MarshalByRefObject, IGridProvider
	{
		// Token: 0x06001FF9 RID: 8185 RVA: 0x000E8C5F File Offset: 0x000E725F
		private GridProviderWrapper(AutomationPeer peer, IGridProvider iface)
		{
			this._peer = peer;
			this._iface = iface;
		}

		// Token: 0x06001FFA RID: 8186 RVA: 0x000E8C75 File Offset: 0x000E7275
		public IRawElementProviderSimple GetItem(int row, int column)
		{
			return (IRawElementProviderSimple)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetItem), new int[]
			{
				row,
				column
			});
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06001FFB RID: 8187 RVA: 0x000E8CA1 File Offset: 0x000E72A1
		public int RowCount
		{
			get
			{
				return (int)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetRowCount), null);
			}
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06001FFC RID: 8188 RVA: 0x000E8CC0 File Offset: 0x000E72C0
		public int ColumnCount
		{
			get
			{
				return (int)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetColumnCount), null);
			}
		}

		// Token: 0x06001FFD RID: 8189 RVA: 0x000E8CDF File Offset: 0x000E72DF
		internal static object Wrap(AutomationPeer peer, object iface)
		{
			return new GridProviderWrapper(peer, (IGridProvider)iface);
		}

		// Token: 0x06001FFE RID: 8190 RVA: 0x000E8CF0 File Offset: 0x000E72F0
		private object GetItem(object arg)
		{
			int[] array = (int[])arg;
			return this._iface.GetItem(array[0], array[1]);
		}

		// Token: 0x06001FFF RID: 8191 RVA: 0x000E8D15 File Offset: 0x000E7315
		private object GetRowCount(object unused)
		{
			return this._iface.RowCount;
		}

		// Token: 0x06002000 RID: 8192 RVA: 0x000E8D27 File Offset: 0x000E7327
		private object GetColumnCount(object unused)
		{
			return this._iface.ColumnCount;
		}

		// Token: 0x0400154D RID: 5453
		private AutomationPeer _peer;

		// Token: 0x0400154E RID: 5454
		private IGridProvider _iface;
	}
}
