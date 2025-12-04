using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Tagging;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000432 RID: 1074
	[Export(typeof(HexGlyphFactoryProvider))]
	[Name("hex-HexImageReference")]
	[HexTagType(typeof(HexImageReferenceTag))]
	internal sealed class HexImageReferenceGlyphFactoryProvider : HexGlyphFactoryProvider
	{
		// Token: 0x06002422 RID: 9250 RVA: 0x00096CCF File Offset: 0x00094ECF
		public override HexGlyphFactory GetGlyphFactory(WpfHexView view, WpfHexViewMargin margin)
		{
			return new HexImageReferenceGlyphFactory();
		}
	}
}
