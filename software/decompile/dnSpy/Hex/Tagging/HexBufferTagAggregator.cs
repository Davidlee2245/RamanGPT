using System;
using System.Collections.Generic;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Tagging;

namespace dnSpy.Hex.Tagging
{
	// Token: 0x02000342 RID: 834
	internal sealed class HexBufferTagAggregator<T> : TagAggregator<T> where T : HexTag
	{
		// Token: 0x06001CA5 RID: 7333 RVA: 0x0007041C File Offset: 0x0006E61C
		public HexBufferTagAggregator(HexTaggerFactory hexTaggerFactory, HexBuffer buffer) : base(buffer)
		{
			this.hexTaggerFactory = hexTaggerFactory;
			base.Initialize();
		}

		// Token: 0x06001CA6 RID: 7334 RVA: 0x00070432 File Offset: 0x0006E632
		protected override IEnumerable<IHexTagger<T>> CreateTaggers()
		{
			return this.hexTaggerFactory.Create<T>(base.Buffer);
		}

		// Token: 0x04000AA5 RID: 2725
		private readonly HexTaggerFactory hexTaggerFactory;
	}
}
