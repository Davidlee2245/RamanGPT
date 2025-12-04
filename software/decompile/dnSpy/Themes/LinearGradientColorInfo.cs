using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using dnSpy.Contracts.Themes;

namespace dnSpy.Themes
{
	// Token: 0x02000023 RID: 35
	internal sealed class LinearGradientColorInfo : ColorInfo
	{
		// Token: 0x0600011D RID: 285 RVA: 0x00004EFB File Offset: 0x000030FB
		public LinearGradientColorInfo(ColorType colorType, Point endPoint, string description, params double[] gradientOffsets) : this(colorType, new Point(0.0, 0.0), endPoint, description, gradientOffsets)
		{
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00004F1F File Offset: 0x0000311F
		public LinearGradientColorInfo(ColorType colorType, Point startPoint, Point endPoint, string description, params double[] gradientOffsets) : base(colorType, description)
		{
			this.StartPoint = startPoint;
			this.EndPoint = endPoint;
			this.GradientOffsets = gradientOffsets;
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00004F40 File Offset: 0x00003140
		public override IEnumerable<ValueTuple<object, object>> GetResourceKeyValues(ThemeColor hlColor)
		{
			LinearGradientBrush br = new LinearGradientBrush
			{
				StartPoint = this.StartPoint,
				EndPoint = this.EndPoint
			};
			for (int i = 0; i < this.GradientOffsets.Length; i++)
			{
				GradientStop gs = new GradientStop(((SolidColorBrush)hlColor.GetBrushByIndex(i)).Color, this.GradientOffsets[i]);
				gs.Freeze();
				br.GradientStops.Add(gs);
			}
			br.Freeze();
			yield return new ValueTuple<object, object>(this.ResourceKey, br);
			yield break;
		}

		// Token: 0x04000050 RID: 80
		public object ResourceKey;

		// Token: 0x04000051 RID: 81
		public Point StartPoint;

		// Token: 0x04000052 RID: 82
		public Point EndPoint;

		// Token: 0x04000053 RID: 83
		public double[] GradientOffsets;
	}
}
