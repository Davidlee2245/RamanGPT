using System;
using System.Windows.Media;
using MS.Internal.FontCache;
using MS.Internal.FontFace;

namespace MS.Internal.Shaping
{
	// Token: 0x0200019F RID: 415
	internal class ScaledShapeTypeface
	{
		// Token: 0x060013D1 RID: 5073 RVA: 0x000BBB9F File Offset: 0x000BA19F
		internal ScaledShapeTypeface(GlyphTypeface glyphTypeface, IDeviceFont deviceFont, double scaleInEm, bool nullShape)
		{
			this._shapeTypeface = new ShapeTypeface(glyphTypeface, deviceFont);
			this._scaleInEm = scaleInEm;
			this._nullShape = nullShape;
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x060013D2 RID: 5074 RVA: 0x000BBBC3 File Offset: 0x000BA1C3
		internal ShapeTypeface ShapeTypeface
		{
			get
			{
				return this._shapeTypeface;
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x060013D3 RID: 5075 RVA: 0x000BBBCB File Offset: 0x000BA1CB
		internal double ScaleInEm
		{
			get
			{
				return this._scaleInEm;
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x060013D4 RID: 5076 RVA: 0x000BBBD3 File Offset: 0x000BA1D3
		internal bool NullShape
		{
			get
			{
				return this._nullShape;
			}
		}

		// Token: 0x060013D5 RID: 5077 RVA: 0x000BBBDB File Offset: 0x000BA1DB
		public override int GetHashCode()
		{
			return HashFn.HashScramble(HashFn.HashMultiply(HashFn.HashMultiply(this._shapeTypeface.GetHashCode()) + (this._nullShape ? 1 : 0)) + this._scaleInEm.GetHashCode());
		}

		// Token: 0x060013D6 RID: 5078 RVA: 0x000BBC10 File Offset: 0x000BA210
		public override bool Equals(object o)
		{
			ScaledShapeTypeface scaledShapeTypeface = o as ScaledShapeTypeface;
			return scaledShapeTypeface != null && (this._shapeTypeface.Equals(scaledShapeTypeface._shapeTypeface) && this._scaleInEm == scaledShapeTypeface._scaleInEm) && this._nullShape == scaledShapeTypeface._nullShape;
		}

		// Token: 0x04000D88 RID: 3464
		private ShapeTypeface _shapeTypeface;

		// Token: 0x04000D89 RID: 3465
		private double _scaleInEm;

		// Token: 0x04000D8A RID: 3466
		private bool _nullShape;
	}
}
