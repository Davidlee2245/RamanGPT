using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Tagging;

namespace dnSpy.Hex.Tagging
{
	// Token: 0x02000340 RID: 832
	[Export(typeof(HexTaggerProvider))]
	[HexTagType(typeof(HexClassificationTag))]
	internal sealed class DefaultTaggerProvider : HexTaggerProvider
	{
		// Token: 0x06001C9D RID: 7325 RVA: 0x00070341 File Offset: 0x0006E541
		[ImportingConstructor]
		private DefaultTaggerProvider(HexClassificationTags hexClassificationTags)
		{
			this.hexClassificationTags = hexClassificationTags;
		}

		// Token: 0x06001C9E RID: 7326 RVA: 0x00070350 File Offset: 0x0006E550
		public override IHexTagger<T> CreateTagger<T>(HexBuffer buffer)
		{
			return new DefaultTagger(this.hexClassificationTags) as IHexTagger<T>;
		}

		// Token: 0x04000AA3 RID: 2723
		private readonly HexClassificationTags hexClassificationTags;
	}
}
