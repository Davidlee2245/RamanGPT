using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x020001E3 RID: 483
	[FriendAccessAllowed]
	internal static class ValidateEnums
	{
		// Token: 0x060017A8 RID: 6056 RVA: 0x000CA150 File Offset: 0x000C8750
		public static bool IsAlignmentXValid(object valueObject)
		{
			AlignmentX alignmentX = (AlignmentX)valueObject;
			return alignmentX == AlignmentX.Left || alignmentX == AlignmentX.Center || alignmentX == AlignmentX.Right;
		}

		// Token: 0x060017A9 RID: 6057 RVA: 0x000CA174 File Offset: 0x000C8774
		public static bool IsAlignmentYValid(object valueObject)
		{
			AlignmentY alignmentY = (AlignmentY)valueObject;
			return alignmentY == AlignmentY.Top || alignmentY == AlignmentY.Center || alignmentY == AlignmentY.Bottom;
		}

		// Token: 0x060017AA RID: 6058 RVA: 0x000CA198 File Offset: 0x000C8798
		public static bool IsBrushMappingModeValid(object valueObject)
		{
			BrushMappingMode brushMappingMode = (BrushMappingMode)valueObject;
			return brushMappingMode == BrushMappingMode.Absolute || brushMappingMode == BrushMappingMode.RelativeToBoundingBox;
		}

		// Token: 0x060017AB RID: 6059 RVA: 0x000CA1B8 File Offset: 0x000C87B8
		public static bool IsCachingHintValid(object valueObject)
		{
			CachingHint cachingHint = (CachingHint)valueObject;
			return cachingHint == CachingHint.Unspecified || cachingHint == CachingHint.Cache;
		}

		// Token: 0x060017AC RID: 6060 RVA: 0x000CA1D8 File Offset: 0x000C87D8
		public static bool IsColorInterpolationModeValid(object valueObject)
		{
			ColorInterpolationMode colorInterpolationMode = (ColorInterpolationMode)valueObject;
			return colorInterpolationMode == ColorInterpolationMode.ScRgbLinearInterpolation || colorInterpolationMode == ColorInterpolationMode.SRgbLinearInterpolation;
		}

		// Token: 0x060017AD RID: 6061 RVA: 0x000CA1F8 File Offset: 0x000C87F8
		public static bool IsGeometryCombineModeValid(object valueObject)
		{
			GeometryCombineMode geometryCombineMode = (GeometryCombineMode)valueObject;
			return geometryCombineMode == GeometryCombineMode.Union || geometryCombineMode == GeometryCombineMode.Intersect || geometryCombineMode == GeometryCombineMode.Xor || geometryCombineMode == GeometryCombineMode.Exclude;
		}

		// Token: 0x060017AE RID: 6062 RVA: 0x000CA220 File Offset: 0x000C8820
		public static bool IsEdgeModeValid(object valueObject)
		{
			EdgeMode edgeMode = (EdgeMode)valueObject;
			return edgeMode == EdgeMode.Unspecified || edgeMode == EdgeMode.Aliased;
		}

		// Token: 0x060017AF RID: 6063 RVA: 0x000CA240 File Offset: 0x000C8840
		public static bool IsBitmapScalingModeValid(object valueObject)
		{
			BitmapScalingMode bitmapScalingMode = (BitmapScalingMode)valueObject;
			return bitmapScalingMode == BitmapScalingMode.Unspecified || bitmapScalingMode == BitmapScalingMode.LowQuality || bitmapScalingMode == BitmapScalingMode.HighQuality || bitmapScalingMode == BitmapScalingMode.LowQuality || bitmapScalingMode == BitmapScalingMode.HighQuality || bitmapScalingMode == BitmapScalingMode.NearestNeighbor;
		}

		// Token: 0x060017B0 RID: 6064 RVA: 0x000CA270 File Offset: 0x000C8870
		public static bool IsClearTypeHintValid(object valueObject)
		{
			ClearTypeHint clearTypeHint = (ClearTypeHint)valueObject;
			return clearTypeHint == ClearTypeHint.Auto || clearTypeHint == ClearTypeHint.Enabled;
		}

		// Token: 0x060017B1 RID: 6065 RVA: 0x000CA290 File Offset: 0x000C8890
		public static bool IsTextRenderingModeValid(object valueObject)
		{
			TextRenderingMode textRenderingMode = (TextRenderingMode)valueObject;
			return textRenderingMode == TextRenderingMode.Auto || textRenderingMode == TextRenderingMode.Aliased || textRenderingMode == TextRenderingMode.Grayscale || textRenderingMode == TextRenderingMode.ClearType;
		}

		// Token: 0x060017B2 RID: 6066 RVA: 0x000CA2B8 File Offset: 0x000C88B8
		public static bool IsTextHintingModeValid(object valueObject)
		{
			TextHintingMode textHintingMode = (TextHintingMode)valueObject;
			return textHintingMode == TextHintingMode.Auto || textHintingMode == TextHintingMode.Fixed || textHintingMode == TextHintingMode.Animated;
		}

		// Token: 0x060017B3 RID: 6067 RVA: 0x000CA2DC File Offset: 0x000C88DC
		public static bool IsFillRuleValid(object valueObject)
		{
			FillRule fillRule = (FillRule)valueObject;
			return fillRule == FillRule.EvenOdd || fillRule == FillRule.Nonzero;
		}

		// Token: 0x060017B4 RID: 6068 RVA: 0x000CA2FC File Offset: 0x000C88FC
		public static bool IsGradientSpreadMethodValid(object valueObject)
		{
			GradientSpreadMethod gradientSpreadMethod = (GradientSpreadMethod)valueObject;
			return gradientSpreadMethod == GradientSpreadMethod.Pad || gradientSpreadMethod == GradientSpreadMethod.Reflect || gradientSpreadMethod == GradientSpreadMethod.Repeat;
		}

		// Token: 0x060017B5 RID: 6069 RVA: 0x000CA320 File Offset: 0x000C8920
		public static bool IsPenLineCapValid(object valueObject)
		{
			PenLineCap penLineCap = (PenLineCap)valueObject;
			return penLineCap == PenLineCap.Flat || penLineCap == PenLineCap.Square || penLineCap == PenLineCap.Round || penLineCap == PenLineCap.Triangle;
		}

		// Token: 0x060017B6 RID: 6070 RVA: 0x000CA348 File Offset: 0x000C8948
		public static bool IsPenLineJoinValid(object valueObject)
		{
			PenLineJoin penLineJoin = (PenLineJoin)valueObject;
			return penLineJoin == PenLineJoin.Miter || penLineJoin == PenLineJoin.Bevel || penLineJoin == PenLineJoin.Round;
		}

		// Token: 0x060017B7 RID: 6071 RVA: 0x000CA36C File Offset: 0x000C896C
		public static bool IsStretchValid(object valueObject)
		{
			Stretch stretch = (Stretch)valueObject;
			return stretch == Stretch.None || stretch == Stretch.Fill || stretch == Stretch.Uniform || stretch == Stretch.UniformToFill;
		}

		// Token: 0x060017B8 RID: 6072 RVA: 0x000CA394 File Offset: 0x000C8994
		public static bool IsTileModeValid(object valueObject)
		{
			TileMode tileMode = (TileMode)valueObject;
			return tileMode == TileMode.None || tileMode == TileMode.Tile || tileMode == TileMode.FlipX || tileMode == TileMode.FlipY || tileMode == TileMode.FlipXY;
		}

		// Token: 0x060017B9 RID: 6073 RVA: 0x000CA3C0 File Offset: 0x000C89C0
		public static bool IsSweepDirectionValid(object valueObject)
		{
			SweepDirection sweepDirection = (SweepDirection)valueObject;
			return sweepDirection == SweepDirection.Counterclockwise || sweepDirection == SweepDirection.Clockwise;
		}
	}
}
