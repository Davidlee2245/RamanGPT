using System;

namespace System.Windows.Ink
{
	// Token: 0x020005BA RID: 1466
	public sealed class RectangleStylusShape : StylusShape
	{
		// Token: 0x06003A8F RID: 14991 RVA: 0x00151A59 File Offset: 0x00150059
		public RectangleStylusShape(double width, double height) : this(width, height, 0.0)
		{
		}

		// Token: 0x06003A90 RID: 14992 RVA: 0x00151A6C File Offset: 0x0015006C
		public RectangleStylusShape(double width, double height, double rotation) : base(StylusTip.Rectangle, width, height, rotation)
		{
		}
	}
}
