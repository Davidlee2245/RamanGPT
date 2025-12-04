using System;
using System.Windows;

namespace dnSpy.Controls
{
	// Token: 0x020006C1 RID: 1729
	internal sealed class StackedContentChildInfo
	{
		// Token: 0x0600344F RID: 13391 RVA: 0x000D161B File Offset: 0x000CF81B
		public StackedContentChildInfo Clone()
		{
			return new StackedContentChildInfo
			{
				Horizontal = this.Horizontal,
				Vertical = this.Vertical
			};
		}

		// Token: 0x06003450 RID: 13392 RVA: 0x000D163A File Offset: 0x000CF83A
		public static StackedContentChildInfo CreateVertical(GridLength length, double? min = null, double? max = null)
		{
			return new StackedContentChildInfo
			{
				Vertical = new GridChildLength(length, min, max)
			};
		}

		// Token: 0x06003451 RID: 13393 RVA: 0x000D164F File Offset: 0x000CF84F
		public static StackedContentChildInfo CreateHorizontal(GridLength length, double? min = null, double? max = null)
		{
			return new StackedContentChildInfo
			{
				Horizontal = new GridChildLength(length, min, max)
			};
		}

		// Token: 0x04001454 RID: 5204
		public GridChildLength Horizontal;

		// Token: 0x04001455 RID: 5205
		public GridChildLength Vertical;
	}
}
