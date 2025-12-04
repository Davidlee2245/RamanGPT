using System;

namespace System.Windows.Media
{
	// Token: 0x02000629 RID: 1577
	internal class DrawingGroupDrawingContext : DrawingDrawingContext
	{
		// Token: 0x06003EFB RID: 16123 RVA: 0x0015DD02 File Offset: 0x0015C302
		internal DrawingGroupDrawingContext(DrawingGroup drawingGroup)
		{
			this._drawingGroup = drawingGroup;
		}

		// Token: 0x06003EFC RID: 16124 RVA: 0x0015DD11 File Offset: 0x0015C311
		protected override void CloseCore(DrawingCollection rootDrawingGroupChildren)
		{
			this._drawingGroup.Close(rootDrawingGroupChildren);
		}

		// Token: 0x04002871 RID: 10353
		private DrawingGroup _drawingGroup;
	}
}
