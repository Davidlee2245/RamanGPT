using System;

namespace System.Windows.Input
{
	// Token: 0x020003B0 RID: 944
	public class QueryCursorEventArgs : MouseEventArgs
	{
		// Token: 0x060026EE RID: 9966 RVA: 0x0010C8F8 File Offset: 0x0010AEF8
		public QueryCursorEventArgs(MouseDevice mouse, int timestamp) : base(mouse, timestamp)
		{
		}

		// Token: 0x060026EF RID: 9967 RVA: 0x0010C902 File Offset: 0x0010AF02
		public QueryCursorEventArgs(MouseDevice mouse, int timestamp, StylusDevice stylusDevice) : base(mouse, timestamp, stylusDevice)
		{
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x060026F0 RID: 9968 RVA: 0x0010C90D File Offset: 0x0010AF0D
		// (set) Token: 0x060026F1 RID: 9969 RVA: 0x0010C915 File Offset: 0x0010AF15
		public Cursor Cursor
		{
			get
			{
				return this._cursor;
			}
			set
			{
				this._cursor = ((value == null) ? Cursors.None : value);
			}
		}

		// Token: 0x060026F2 RID: 9970 RVA: 0x0010C928 File Offset: 0x0010AF28
		protected override void InvokeEventHandler(Delegate genericHandler, object genericTarget)
		{
			((QueryCursorEventHandler)genericHandler)(genericTarget, this);
		}

		// Token: 0x04001C26 RID: 7206
		private Cursor _cursor;
	}
}
