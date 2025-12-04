using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Tagging;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000434 RID: 1076
	[Export(typeof(HexViewTaggerProvider))]
	[HexTagType(typeof(HexSpaceNegotiatingAdornmentTag))]
	internal sealed class IntraTextAdornmentServiceSpaceNegotiatingAdornmentTaggerProvider : HexViewTaggerProvider
	{
		// Token: 0x06002426 RID: 9254 RVA: 0x00096D4B File Offset: 0x00094F4B
		[ImportingConstructor]
		private IntraTextAdornmentServiceSpaceNegotiatingAdornmentTaggerProvider(HexIntraTextAdornmentServiceProvider intraTextAdornmentServiceProvider)
		{
			this.intraTextAdornmentServiceProvider = intraTextAdornmentServiceProvider;
		}

		// Token: 0x06002427 RID: 9255 RVA: 0x00096D5C File Offset: 0x00094F5C
		public override IHexTagger<T> CreateTagger<T>(HexView hexView, HexBuffer buffer)
		{
			if (hexView.Buffer != buffer)
			{
				return null;
			}
			WpfHexView wpfHexView = hexView as WpfHexView;
			if (wpfHexView == null)
			{
				return null;
			}
			return wpfHexView.Properties.GetOrCreateSingletonProperty<IntraTextAdornmentServiceSpaceNegotiatingAdornmentTagger>(typeof(IntraTextAdornmentServiceSpaceNegotiatingAdornmentTagger), () => new IntraTextAdornmentServiceSpaceNegotiatingAdornmentTagger(this.intraTextAdornmentServiceProvider.Get(wpfHexView))) as IHexTagger<T>;
		}

		// Token: 0x04000E11 RID: 3601
		private readonly HexIntraTextAdornmentServiceProvider intraTextAdornmentServiceProvider;
	}
}
