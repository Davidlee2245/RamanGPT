using System;
using System.Diagnostics;

namespace System.Collections.Generic
{
	// Token: 0x0200000C RID: 12
	[DebuggerDisplay("{DebuggerDisplay,nq}")]
	internal readonly struct CopyPosition
	{
		// Token: 0x0600002B RID: 43 RVA: 0x00009BE3 File Offset: 0x00008BE3
		internal CopyPosition(int row, int column)
		{
			this.Row = row;
			this.Column = column;
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00009BF4 File Offset: 0x00008BF4
		public static CopyPosition Start
		{
			get
			{
				return default(CopyPosition);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00009C0A File Offset: 0x00008C0A
		internal int Row { get; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00009C12 File Offset: 0x00008C12
		internal int Column { get; }

		// Token: 0x0600002F RID: 47 RVA: 0x00009C1A File Offset: 0x00008C1A
		public CopyPosition Normalize(int endColumn)
		{
			if (this.Column != endColumn)
			{
				return this;
			}
			return new CopyPosition(this.Row + 1, 0);
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00009C3A File Offset: 0x00008C3A
		private string DebuggerDisplay
		{
			get
			{
				return string.Format("[{0}, {1}]", this.Row, this.Column);
			}
		}
	}
}
