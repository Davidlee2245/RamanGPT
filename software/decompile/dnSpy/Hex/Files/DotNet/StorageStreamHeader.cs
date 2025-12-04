using System;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex.Files.DotNet
{
	// Token: 0x020003E2 RID: 994
	internal readonly struct StorageStreamHeader
	{
		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x060021DE RID: 8670 RVA: 0x000891F7 File Offset: 0x000873F7
		public string Name { get; }

		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x060021DF RID: 8671 RVA: 0x000891FF File Offset: 0x000873FF
		public HexSpan Span { get; }

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x060021E0 RID: 8672 RVA: 0x00089207 File Offset: 0x00087407
		public HexSpan DataSpan { get; }

		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x060021E1 RID: 8673 RVA: 0x0008920F File Offset: 0x0008740F
		public int StringLength { get; }

		// Token: 0x060021E2 RID: 8674 RVA: 0x00089217 File Offset: 0x00087417
		public StorageStreamHeader(string name, HexSpan span, HexSpan dataSpan, int stringLength)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.Name = name;
			this.Span = span;
			this.DataSpan = dataSpan;
			this.StringLength = stringLength;
		}
	}
}
