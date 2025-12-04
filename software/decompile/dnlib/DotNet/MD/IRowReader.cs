using System;

namespace dnlib.DotNet.MD
{
	// Token: 0x02000267 RID: 615
	public interface IRowReader<TRow> where TRow : struct
	{
		// Token: 0x06001DAC RID: 7596
		bool TryReadRow(uint rid, out TRow row);
	}
}
