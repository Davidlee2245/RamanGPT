using System;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex.Intellisense
{
	// Token: 0x02000374 RID: 884
	internal sealed class HexToolTipInfo
	{
		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06001E7C RID: 7804 RVA: 0x000770CE File Offset: 0x000752CE
		public HexBufferSpan BufferSpan { get; }

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06001E7D RID: 7805 RVA: 0x000770D6 File Offset: 0x000752D6
		// (set) Token: 0x06001E7E RID: 7806 RVA: 0x000770DE File Offset: 0x000752DE
		public string ClassificationType { get; set; }

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x06001E7F RID: 7807 RVA: 0x000770E7 File Offset: 0x000752E7
		public object ToolTip { get; }

		// Token: 0x06001E80 RID: 7808 RVA: 0x000770EF File Offset: 0x000752EF
		public HexToolTipInfo(HexBufferSpan bufferSpan, object toolTip)
		{
			if (bufferSpan.IsDefault)
			{
				throw new ArgumentException();
			}
			this.BufferSpan = bufferSpan;
			this.ToolTip = toolTip;
		}
	}
}
