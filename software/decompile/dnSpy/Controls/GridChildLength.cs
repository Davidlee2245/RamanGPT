using System;
using System.Windows;

namespace dnSpy.Controls
{
	// Token: 0x020006C0 RID: 1728
	internal struct GridChildLength
	{
		// Token: 0x0600344E RID: 13390 RVA: 0x000D15FF File Offset: 0x000CF7FF
		public GridChildLength(GridLength length, double? min = null, double? max = null)
		{
			this.GridLength = new GridLength?(length);
			this.MinLength = min;
			this.MaxLength = max;
		}

		// Token: 0x04001451 RID: 5201
		public GridLength? GridLength;

		// Token: 0x04001452 RID: 5202
		public double? MinLength;

		// Token: 0x04001453 RID: 5203
		public double? MaxLength;
	}
}
