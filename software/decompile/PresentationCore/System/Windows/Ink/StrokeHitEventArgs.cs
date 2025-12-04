using System;

namespace System.Windows.Ink
{
	// Token: 0x020005C3 RID: 1475
	public class StrokeHitEventArgs : EventArgs
	{
		// Token: 0x06003ABF RID: 15039 RVA: 0x00152570 File Offset: 0x00150B70
		internal StrokeHitEventArgs(Stroke stroke, StrokeIntersection[] hitFragments)
		{
			this._stroke = stroke;
			this._hitFragments = hitFragments;
		}

		// Token: 0x17000C80 RID: 3200
		// (get) Token: 0x06003AC0 RID: 15040 RVA: 0x00152586 File Offset: 0x00150B86
		public Stroke HitStroke
		{
			get
			{
				return this._stroke;
			}
		}

		// Token: 0x06003AC1 RID: 15041 RVA: 0x0015258E File Offset: 0x00150B8E
		public StrokeCollection GetPointEraseResults()
		{
			return this._stroke.Erase(this._hitFragments);
		}

		// Token: 0x04002681 RID: 9857
		private Stroke _stroke;

		// Token: 0x04002682 RID: 9858
		private StrokeIntersection[] _hitFragments;
	}
}
