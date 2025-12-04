using System;

namespace System.Windows.Media
{
	// Token: 0x0200040C RID: 1036
	internal class VisualDrawingContext : RenderDataDrawingContext
	{
		// Token: 0x06002BB8 RID: 11192 RVA: 0x0011C45A File Offset: 0x0011AA5A
		internal VisualDrawingContext(Visual ownerVisual)
		{
			this._ownerVisual = ownerVisual;
		}

		// Token: 0x06002BB9 RID: 11193 RVA: 0x0011C469 File Offset: 0x0011AA69
		protected override void CloseCore(RenderData renderData)
		{
			this._ownerVisual.RenderClose(renderData);
		}

		// Token: 0x04001DF8 RID: 7672
		private Visual _ownerVisual;
	}
}
