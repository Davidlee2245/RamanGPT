using System;

namespace System.Windows.Ink
{
	// Token: 0x020005B9 RID: 1465
	public sealed class EllipseStylusShape : StylusShape
	{
		// Token: 0x06003A8D RID: 14989 RVA: 0x00151A3A File Offset: 0x0015003A
		public EllipseStylusShape(double width, double height) : this(width, height, 0.0)
		{
		}

		// Token: 0x06003A8E RID: 14990 RVA: 0x00151A4D File Offset: 0x0015004D
		public EllipseStylusShape(double width, double height, double rotation) : base(StylusTip.Ellipse, width, height, rotation)
		{
		}
	}
}
