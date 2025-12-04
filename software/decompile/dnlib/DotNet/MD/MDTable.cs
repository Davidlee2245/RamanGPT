using System;
using System.Collections.Generic;
using System.Diagnostics;
using dnlib.IO;

namespace dnlib.DotNet.MD
{
	// Token: 0x0200026A RID: 618
	[DebuggerDisplay("DL:{dataReader.Length} R:{numRows} RS:{tableInfo.RowSize} C:{Count} {tableInfo.Name}")]
	public sealed class MDTable : IDisposable, IFileSection
	{
		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x06001DAD RID: 7597 RVA: 0x0005BEE0 File Offset: 0x0005A0E0
		private int Count
		{
			get
			{
				return this.tableInfo.Columns.Length;
			}
		}

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x06001DAE RID: 7598 RVA: 0x0005BEEF File Offset: 0x0005A0EF
		public FileOffset StartOffset
		{
			get
			{
				return (FileOffset)this.dataReader.StartOffset;
			}
		}

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x06001DAF RID: 7599 RVA: 0x0005BEFC File Offset: 0x0005A0FC
		public FileOffset EndOffset
		{
			get
			{
				return (FileOffset)this.dataReader.EndOffset;
			}
		}

		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x06001DB0 RID: 7600 RVA: 0x0005BF09 File Offset: 0x0005A109
		public Table Table
		{
			get
			{
				return this.table;
			}
		}

		// Token: 0x170008CA RID: 2250
		// (get) Token: 0x06001DB1 RID: 7601 RVA: 0x0005BF11 File Offset: 0x0005A111
		public string Name
		{
			get
			{
				return this.tableInfo.Name;
			}
		}

		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x06001DB2 RID: 7602 RVA: 0x0005BF1E File Offset: 0x0005A11E
		public uint Rows
		{
			get
			{
				return this.numRows;
			}
		}

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06001DB3 RID: 7603 RVA: 0x0005BF26 File Offset: 0x0005A126
		public uint RowSize
		{
			get
			{
				return (uint)this.tableInfo.RowSize;
			}
		}

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06001DB4 RID: 7604 RVA: 0x0005BF33 File Offset: 0x0005A133
		public IList<ColumnInfo> Columns
		{
			get
			{
				return this.tableInfo.Columns;
			}
		}

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06001DB5 RID: 7605 RVA: 0x0005BF40 File Offset: 0x0005A140
		public bool IsEmpty
		{
			get
			{
				return this.numRows == 0U;
			}
		}

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x06001DB6 RID: 7606 RVA: 0x0005BF4B File Offset: 0x0005A14B
		public TableInfo TableInfo
		{
			get
			{
				return this.tableInfo;
			}
		}

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x06001DB7 RID: 7607 RVA: 0x0005BF53 File Offset: 0x0005A153
		// (set) Token: 0x06001DB8 RID: 7608 RVA: 0x0005BF5B File Offset: 0x0005A15B
		internal DataReader DataReader
		{
			get
			{
				return this.dataReader;
			}
			set
			{
				this.dataReader = value;
			}
		}

		// Token: 0x06001DB9 RID: 7609 RVA: 0x0005BF64 File Offset: 0x0005A164
		internal MDTable(Table table, uint numRows, TableInfo tableInfo)
		{
			this.table = table;
			this.numRows = numRows;
			this.tableInfo = tableInfo;
			ColumnInfo[] columns = tableInfo.Columns;
			int num = columns.Length;
			if (num > 0)
			{
				this.Column0 = columns[0];
			}
			if (num > 1)
			{
				this.Column1 = columns[1];
			}
			if (num > 2)
			{
				this.Column2 = columns[2];
			}
			if (num > 3)
			{
				this.Column3 = columns[3];
			}
			if (num > 4)
			{
				this.Column4 = columns[4];
			}
			if (num > 5)
			{
				this.Column5 = columns[5];
			}
			if (num > 6)
			{
				this.Column6 = columns[6];
			}
			if (num > 7)
			{
				this.Column7 = columns[7];
			}
			if (num > 8)
			{
				this.Column8 = columns[8];
			}
		}

		// Token: 0x06001DBA RID: 7610 RVA: 0x0005C00A File Offset: 0x0005A20A
		public bool IsValidRID(uint rid)
		{
			return rid != 0U && rid <= this.numRows;
		}

		// Token: 0x06001DBB RID: 7611 RVA: 0x0005C01D File Offset: 0x0005A21D
		public bool IsInvalidRID(uint rid)
		{
			return rid == 0U || rid > this.numRows;
		}

		// Token: 0x06001DBC RID: 7612 RVA: 0x0005C02D File Offset: 0x0005A22D
		public void Dispose()
		{
			this.numRows = 0U;
			this.tableInfo = null;
			this.dataReader = default(DataReader);
		}

		// Token: 0x04000BBB RID: 3003
		private readonly Table table;

		// Token: 0x04000BBC RID: 3004
		private uint numRows;

		// Token: 0x04000BBD RID: 3005
		private TableInfo tableInfo;

		// Token: 0x04000BBE RID: 3006
		private DataReader dataReader;

		// Token: 0x04000BBF RID: 3007
		internal readonly ColumnInfo Column0;

		// Token: 0x04000BC0 RID: 3008
		internal readonly ColumnInfo Column1;

		// Token: 0x04000BC1 RID: 3009
		internal readonly ColumnInfo Column2;

		// Token: 0x04000BC2 RID: 3010
		internal readonly ColumnInfo Column3;

		// Token: 0x04000BC3 RID: 3011
		internal readonly ColumnInfo Column4;

		// Token: 0x04000BC4 RID: 3012
		internal readonly ColumnInfo Column5;

		// Token: 0x04000BC5 RID: 3013
		internal readonly ColumnInfo Column6;

		// Token: 0x04000BC6 RID: 3014
		internal readonly ColumnInfo Column7;

		// Token: 0x04000BC7 RID: 3015
		internal readonly ColumnInfo Column8;
	}
}
