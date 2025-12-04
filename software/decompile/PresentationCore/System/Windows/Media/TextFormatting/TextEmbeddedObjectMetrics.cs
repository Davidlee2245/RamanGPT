using System;

namespace System.Windows.Media.TextFormatting
{
	// Token: 0x02000290 RID: 656
	public class TextEmbeddedObjectMetrics
	{
		// Token: 0x06001CC2 RID: 7362 RVA: 0x000DDF90 File Offset: 0x000DC590
		public TextEmbeddedObjectMetrics(double width, double height, double baseline)
		{
			this._width = width;
			this._height = height;
			this._baseline = baseline;
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06001CC3 RID: 7363 RVA: 0x000DDFAD File Offset: 0x000DC5AD
		public double Width
		{
			get
			{
				return this._width;
			}
		}

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06001CC4 RID: 7364 RVA: 0x000DDFB5 File Offset: 0x000DC5B5
		public double Height
		{
			get
			{
				return this._height;
			}
		}

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06001CC5 RID: 7365 RVA: 0x000DDFBD File Offset: 0x000DC5BD
		public double Baseline
		{
			get
			{
				return this._baseline;
			}
		}

		// Token: 0x04001309 RID: 4873
		private double _width;

		// Token: 0x0400130A RID: 4874
		private double _height;

		// Token: 0x0400130B RID: 4875
		private double _baseline;
	}
}
