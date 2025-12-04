using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000266 RID: 614
	public interface IColumnReader
	{
		// Token: 0x06001DAB RID: 7595
		bool ReadColumn(MDTable table, uint rid, ColumnInfo column, out uint value);
	}
}
