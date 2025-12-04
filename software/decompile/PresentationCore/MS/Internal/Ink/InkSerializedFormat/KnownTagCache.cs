using System;

namespace MS.Internal.Ink.InkSerializedFormat
{
	// Token: 0x0200035D RID: 861
	internal static class KnownTagCache
	{
		// Token: 0x04001723 RID: 5923
		internal static uint MaximumPossibleKnownTags = 50U;

		// Token: 0x04001724 RID: 5924
		internal static uint KnownTagCount = (uint)((byte)KnownTagCache.MaximumPossibleKnownTags);

		// Token: 0x0200035E RID: 862
		internal enum KnownTagIndex : uint
		{
			// Token: 0x04001726 RID: 5926
			Unknown,
			// Token: 0x04001727 RID: 5927
			InkSpaceRectangle = 0U,
			// Token: 0x04001728 RID: 5928
			GuidTable,
			// Token: 0x04001729 RID: 5929
			DrawingAttributesTable,
			// Token: 0x0400172A RID: 5930
			DrawingAttributesBlock,
			// Token: 0x0400172B RID: 5931
			StrokeDescriptorTable,
			// Token: 0x0400172C RID: 5932
			StrokeDescriptorBlock,
			// Token: 0x0400172D RID: 5933
			Buttons,
			// Token: 0x0400172E RID: 5934
			NoX,
			// Token: 0x0400172F RID: 5935
			NoY,
			// Token: 0x04001730 RID: 5936
			DrawingAttributesTableIndex,
			// Token: 0x04001731 RID: 5937
			Stroke,
			// Token: 0x04001732 RID: 5938
			StrokePropertyList,
			// Token: 0x04001733 RID: 5939
			PointProperty,
			// Token: 0x04001734 RID: 5940
			StrokeDescriptorTableIndex,
			// Token: 0x04001735 RID: 5941
			CompressionHeader,
			// Token: 0x04001736 RID: 5942
			TransformTable,
			// Token: 0x04001737 RID: 5943
			Transform,
			// Token: 0x04001738 RID: 5944
			TransformIsotropicScale,
			// Token: 0x04001739 RID: 5945
			TransformAnisotropicScale,
			// Token: 0x0400173A RID: 5946
			TransformRotate,
			// Token: 0x0400173B RID: 5947
			TransformTranslate,
			// Token: 0x0400173C RID: 5948
			TransformScaleAndTranslate,
			// Token: 0x0400173D RID: 5949
			TransformQuad,
			// Token: 0x0400173E RID: 5950
			TransformTableIndex,
			// Token: 0x0400173F RID: 5951
			MetricTable,
			// Token: 0x04001740 RID: 5952
			MetricBlock,
			// Token: 0x04001741 RID: 5953
			MetricTableIndex,
			// Token: 0x04001742 RID: 5954
			Mantissa,
			// Token: 0x04001743 RID: 5955
			PersistenceFormat,
			// Token: 0x04001744 RID: 5956
			HimetricSize,
			// Token: 0x04001745 RID: 5957
			StrokeIds,
			// Token: 0x04001746 RID: 5958
			ExtendedTransformTable
		}
	}
}
