using System;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Threading;

namespace MS.Internal.Automation
{
	// Token: 0x02000307 RID: 775
	internal class TableProviderWrapper : MarshalByRefObject, ITableProvider, IGridProvider
	{
		// Token: 0x06002066 RID: 8294 RVA: 0x000E977A File Offset: 0x000E7D7A
		private TableProviderWrapper(AutomationPeer peer, ITableProvider iface)
		{
			this._peer = peer;
			this._iface = iface;
		}

		// Token: 0x06002067 RID: 8295 RVA: 0x000E9790 File Offset: 0x000E7D90
		public IRawElementProviderSimple GetItem(int row, int column)
		{
			return (IRawElementProviderSimple)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetItem), new int[]
			{
				row,
				column
			});
		}

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x06002068 RID: 8296 RVA: 0x000E97BC File Offset: 0x000E7DBC
		public int RowCount
		{
			get
			{
				return (int)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetRowCount), null);
			}
		}

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06002069 RID: 8297 RVA: 0x000E97DB File Offset: 0x000E7DDB
		public int ColumnCount
		{
			get
			{
				return (int)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetColumnCount), null);
			}
		}

		// Token: 0x0600206A RID: 8298 RVA: 0x000E97FA File Offset: 0x000E7DFA
		public IRawElementProviderSimple[] GetRowHeaders()
		{
			return (IRawElementProviderSimple[])ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetRowHeaders), null);
		}

		// Token: 0x0600206B RID: 8299 RVA: 0x000E9819 File Offset: 0x000E7E19
		public IRawElementProviderSimple[] GetColumnHeaders()
		{
			return (IRawElementProviderSimple[])ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetColumnHeaders), null);
		}

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x0600206C RID: 8300 RVA: 0x000E9838 File Offset: 0x000E7E38
		public RowOrColumnMajor RowOrColumnMajor
		{
			get
			{
				return (RowOrColumnMajor)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetRowOrColumnMajor), null);
			}
		}

		// Token: 0x0600206D RID: 8301 RVA: 0x000E9857 File Offset: 0x000E7E57
		internal static object Wrap(AutomationPeer peer, object iface)
		{
			return new TableProviderWrapper(peer, (ITableProvider)iface);
		}

		// Token: 0x0600206E RID: 8302 RVA: 0x000E9868 File Offset: 0x000E7E68
		private object GetItem(object arg)
		{
			int[] array = (int[])arg;
			return this._iface.GetItem(array[0], array[1]);
		}

		// Token: 0x0600206F RID: 8303 RVA: 0x000E988D File Offset: 0x000E7E8D
		private object GetRowCount(object unused)
		{
			return this._iface.RowCount;
		}

		// Token: 0x06002070 RID: 8304 RVA: 0x000E989F File Offset: 0x000E7E9F
		private object GetColumnCount(object unused)
		{
			return this._iface.ColumnCount;
		}

		// Token: 0x06002071 RID: 8305 RVA: 0x000E98B1 File Offset: 0x000E7EB1
		private object GetRowHeaders(object unused)
		{
			return this._iface.GetRowHeaders();
		}

		// Token: 0x06002072 RID: 8306 RVA: 0x000E98BE File Offset: 0x000E7EBE
		private object GetColumnHeaders(object unused)
		{
			return this._iface.GetColumnHeaders();
		}

		// Token: 0x06002073 RID: 8307 RVA: 0x000E98CB File Offset: 0x000E7ECB
		private object GetRowOrColumnMajor(object unused)
		{
			return this._iface.RowOrColumnMajor;
		}

		// Token: 0x04001564 RID: 5476
		private AutomationPeer _peer;

		// Token: 0x04001565 RID: 5477
		private ITableProvider _iface;
	}
}
