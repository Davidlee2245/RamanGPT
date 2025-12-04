using System;
using System.Diagnostics;

namespace dnlib.DotNet.MD
{
	// Token: 0x020002AB RID: 683
	[DebuggerDisplay("{rowSize} {name}")]
	public sealed class TableInfo
	{
		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x06001F3D RID: 7997 RVA: 0x0005FDF1 File Offset: 0x0005DFF1
		public Table Table
		{
			get
			{
				return this.table;
			}
		}

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x06001F3E RID: 7998 RVA: 0x0005FDF9 File Offset: 0x0005DFF9
		// (set) Token: 0x06001F3F RID: 7999 RVA: 0x0005FE01 File Offset: 0x0005E001
		public int RowSize
		{
			get
			{
				return this.rowSize;
			}
			internal set
			{
				this.rowSize = value;
			}
		}

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x06001F40 RID: 8000 RVA: 0x0005FE0A File Offset: 0x0005E00A
		public ColumnInfo[] Columns
		{
			get
			{
				return this.columns;
			}
		}

		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x06001F41 RID: 8001 RVA: 0x0005FE12 File Offset: 0x0005E012
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x06001F42 RID: 8002 RVA: 0x0005FE1A File Offset: 0x0005E01A
		public TableInfo(Table table, string name, ColumnInfo[] columns)
		{
			this.table = table;
			this.name = name;
			this.columns = columns;
		}

		// Token: 0x06001F43 RID: 8003 RVA: 0x0005FE37 File Offset: 0x0005E037
		public TableInfo(Table table, string name, ColumnInfo[] columns, int rowSize)
		{
			this.table = table;
			this.name = name;
			this.columns = columns;
			this.rowSize = rowSize;
		}

		// Token: 0x04000CCB RID: 3275
		private readonly Table table;

		// Token: 0x04000CCC RID: 3276
		private int rowSize;

		// Token: 0x04000CCD RID: 3277
		private readonly ColumnInfo[] columns;

		// Token: 0x04000CCE RID: 3278
		private readonly string name;
	}
}
