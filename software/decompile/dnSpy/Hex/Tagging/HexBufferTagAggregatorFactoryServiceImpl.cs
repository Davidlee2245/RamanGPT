using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Tagging;

namespace dnSpy.Hex.Tagging
{
	// Token: 0x02000343 RID: 835
	[Export(typeof(HexBufferTagAggregatorFactoryService))]
	internal sealed class HexBufferTagAggregatorFactoryServiceImpl : HexBufferTagAggregatorFactoryService
	{
		// Token: 0x06001CA7 RID: 7335 RVA: 0x00070445 File Offset: 0x0006E645
		[ImportingConstructor]
		private HexBufferTagAggregatorFactoryServiceImpl(HexTaggerFactory hexTaggerFactory)
		{
			this.hexTaggerFactory = hexTaggerFactory;
		}

		// Token: 0x06001CA8 RID: 7336 RVA: 0x00070454 File Offset: 0x0006E654
		public override HexTagAggregator<T> CreateTagAggregator<T>(HexBuffer buffer)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			return new HexBufferTagAggregator<T>(this.hexTaggerFactory, buffer).HexTagAggregator;
		}

		// Token: 0x04000AA6 RID: 2726
		private readonly HexTaggerFactory hexTaggerFactory;
	}
}
