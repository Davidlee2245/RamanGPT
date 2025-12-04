using System;
using dnlib.DotNet.MD;

namespace dnlib.DotNet.Writer
{
	// Token: 0x02000181 RID: 385
	public interface IMDTable
	{
		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06001449 RID: 5193
		Table Table { get; }

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x0600144A RID: 5194
		bool IsEmpty { get; }

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x0600144B RID: 5195
		int Rows { get; }

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x0600144C RID: 5196
		// (set) Token: 0x0600144D RID: 5197
		bool IsSorted { get; set; }

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x0600144E RID: 5198
		bool IsReadOnly { get; }

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x0600144F RID: 5199
		// (set) Token: 0x06001450 RID: 5200
		TableInfo TableInfo { get; set; }

		// Token: 0x06001451 RID: 5201
		void SetReadOnly();
	}
}
