using System;
using System.Windows;
using System.Windows.Controls;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Formatting;
using dnSpy.Contracts.Images;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000433 RID: 1075
	internal sealed class HexImageReferenceGlyphFactory : HexGlyphFactory
	{
		// Token: 0x06002424 RID: 9252 RVA: 0x00096CE0 File Offset: 0x00094EE0
		public override UIElement GenerateGlyph(WpfHexViewLine line, HexGlyphTag tag)
		{
			HexImageReferenceTag glyphTag = tag as HexImageReferenceTag;
			if (glyphTag == null)
			{
				return null;
			}
			double imageLength = Math.Min(16.0, line.Height + 2.0);
			DsImage dsImage = new DsImage();
			dsImage.Width = imageLength;
			dsImage.Height = imageLength;
			dsImage.ImageReference = glyphTag.ImageReference;
			Panel.SetZIndex(dsImage, glyphTag.ZIndex);
			return dsImage;
		}
	}
}
