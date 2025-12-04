using System;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x0200028F RID: 655
	public abstract class TextEmbeddedObject : TextRun
	{
		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06001CBB RID: 7355
		public abstract LineBreakCondition BreakBefore { get; }

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06001CBC RID: 7356
		public abstract LineBreakCondition BreakAfter { get; }

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06001CBD RID: 7357
		public abstract bool HasFixedSize { get; }

		// Token: 0x06001CBE RID: 7358
		public abstract TextEmbeddedObjectMetrics Format(double remainingParagraphWidth);

		// Token: 0x06001CBF RID: 7359
		public abstract Rect ComputeBoundingBox(bool rightToLeft, bool sideways);

		// Token: 0x06001CC0 RID: 7360
		public abstract void Draw(DrawingContext drawingContext, Point origin, bool rightToLeft, bool sideways);
	}
}
