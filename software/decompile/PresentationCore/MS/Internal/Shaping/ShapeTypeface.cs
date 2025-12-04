using System;
using System.Windows.Media;
using MS.Internal.FontCache;
using MS.Internal.FontFace;

namespace MS.Internal.Shaping
{
	// Token: 0x02000176 RID: 374
	internal class ShapeTypeface
	{
		// Token: 0x0600127D RID: 4733 RVA: 0x000B6CD1 File Offset: 0x000B52D1
		internal ShapeTypeface(GlyphTypeface glyphTypeface, IDeviceFont deviceFont)
		{
			Invariant.Assert(glyphTypeface != null);
			this._glyphTypeface = glyphTypeface;
			this._deviceFont = deviceFont;
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x000B6CF0 File Offset: 0x000B52F0
		public override int GetHashCode()
		{
			return HashFn.HashMultiply(this._glyphTypeface.GetHashCode()) + ((this._deviceFont == null) ? 0 : this._deviceFont.Name.GetHashCode());
		}

		// Token: 0x0600127F RID: 4735 RVA: 0x000B6D20 File Offset: 0x000B5320
		public override bool Equals(object o)
		{
			ShapeTypeface shapeTypeface = o as ShapeTypeface;
			if (shapeTypeface == null)
			{
				return false;
			}
			if (this._deviceFont == null)
			{
				if (shapeTypeface._deviceFont != null)
				{
					return false;
				}
			}
			else if (shapeTypeface._deviceFont == null || shapeTypeface._deviceFont.Name != this._deviceFont.Name)
			{
				return false;
			}
			return this._glyphTypeface.Equals(shapeTypeface._glyphTypeface);
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06001280 RID: 4736 RVA: 0x000B6D83 File Offset: 0x000B5383
		internal IDeviceFont DeviceFont
		{
			get
			{
				return this._deviceFont;
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06001281 RID: 4737 RVA: 0x000B6D8B File Offset: 0x000B538B
		internal GlyphTypeface GlyphTypeface
		{
			get
			{
				return this._glyphTypeface;
			}
		}

		// Token: 0x04000CB3 RID: 3251
		private GlyphTypeface _glyphTypeface;

		// Token: 0x04000CB4 RID: 3252
		private IDeviceFont _deviceFont;
	}
}
