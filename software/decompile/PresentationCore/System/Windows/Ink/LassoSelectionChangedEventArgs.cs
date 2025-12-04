using System;

namespace System.Windows.Ink
{
	// Token: 0x020005C0 RID: 1472
	public class LassoSelectionChangedEventArgs : EventArgs
	{
		// Token: 0x06003AB3 RID: 15027 RVA: 0x0015238F File Offset: 0x0015098F
		internal LassoSelectionChangedEventArgs(StrokeCollection selectedStrokes, StrokeCollection deselectedStrokes)
		{
			this._selectedStrokes = selectedStrokes;
			this._deselectedStrokes = deselectedStrokes;
		}

		// Token: 0x17000C7E RID: 3198
		// (get) Token: 0x06003AB4 RID: 15028 RVA: 0x001523A5 File Offset: 0x001509A5
		public StrokeCollection SelectedStrokes
		{
			get
			{
				if (this._selectedStrokes != null)
				{
					return new StrokeCollection
					{
						this._selectedStrokes
					};
				}
				return new StrokeCollection();
			}
		}

		// Token: 0x17000C7F RID: 3199
		// (get) Token: 0x06003AB5 RID: 15029 RVA: 0x001523C6 File Offset: 0x001509C6
		public StrokeCollection DeselectedStrokes
		{
			get
			{
				if (this._deselectedStrokes != null)
				{
					return new StrokeCollection
					{
						this._deselectedStrokes
					};
				}
				return new StrokeCollection();
			}
		}

		// Token: 0x0400267D RID: 9853
		private StrokeCollection _selectedStrokes;

		// Token: 0x0400267E RID: 9854
		private StrokeCollection _deselectedStrokes;
	}
}
