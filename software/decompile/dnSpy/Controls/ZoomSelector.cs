using System;

namespace dnSpy.Controls
{
	// Token: 0x020006D1 RID: 1745
	internal static class ZoomSelector
	{
		// Token: 0x060034B2 RID: 13490 RVA: 0x000D2FDF File Offset: 0x000D11DF
		public static double ZoomIn(double zoomLevel)
		{
			return ZoomSelector.zoomLevels[ZoomSelector.GetNextZoomInIndex(zoomLevel)];
		}

		// Token: 0x060034B3 RID: 13491 RVA: 0x000D2FF0 File Offset: 0x000D11F0
		private static int GetNextZoomInIndex(double zoomLevel)
		{
			zoomLevel = Math.Round(zoomLevel);
			if (zoomLevel < 20.0)
			{
				return 0;
			}
			for (int i = 1; i < ZoomSelector.zoomLevels.Length; i++)
			{
				if (ZoomSelector.zoomLevels[i - 1] <= zoomLevel && zoomLevel < ZoomSelector.zoomLevels[i])
				{
					return i;
				}
			}
			return ZoomSelector.zoomLevels.Length - 1;
		}

		// Token: 0x060034B4 RID: 13492 RVA: 0x000D3046 File Offset: 0x000D1246
		public static double ZoomOut(double zoomLevel)
		{
			return ZoomSelector.zoomLevels[ZoomSelector.GetNextZoomOutIndex(zoomLevel)];
		}

		// Token: 0x060034B5 RID: 13493 RVA: 0x000D3054 File Offset: 0x000D1254
		private static int GetNextZoomOutIndex(double zoomLevel)
		{
			zoomLevel = Math.Round(zoomLevel);
			if (zoomLevel > 400.0)
			{
				return ZoomSelector.zoomLevels.Length - 1;
			}
			for (int i = ZoomSelector.zoomLevels.Length - 2; i >= 0; i--)
			{
				if (ZoomSelector.zoomLevels[i] < zoomLevel && zoomLevel <= ZoomSelector.zoomLevels[i + 1])
				{
					return i;
				}
			}
			return 0;
		}

		// Token: 0x0400147E RID: 5246
		public const double MinZoomLevel = 20.0;

		// Token: 0x0400147F RID: 5247
		public const double MaxZoomLevel = 400.0;

		// Token: 0x04001480 RID: 5248
		private static readonly double[] zoomLevels = new double[]
		{
			20.0,
			22.0,
			24.0,
			26.0,
			29.0,
			32.0,
			35.0,
			39.0,
			42.0,
			47.0,
			50.0,
			56.0,
			62.0,
			70.0,
			75.0,
			83.0,
			91.0,
			100.0,
			110.0,
			125.0,
			140.0,
			150.0,
			175.0,
			200.0,
			225.0,
			250.0,
			275.0,
			300.0,
			350.0,
			400.0
		};
	}
}
