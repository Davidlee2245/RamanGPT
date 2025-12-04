using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.TextFormatting;
using MS.Internal.Text.TextInterface;

namespace MS.Internal.TextFormatting
{
	// Token: 0x02000174 RID: 372
	internal abstract class TextShapeableSymbols : TextRun
	{
		// Token: 0x06001268 RID: 4712
		internal abstract GlyphRun ComputeShapedGlyphRun(Point origin, char[] characterString, ushort[] clusterMap, ushort[] glyphIndices, IList<double> glyphAdvances, IList<Point> glyphOffsets, bool rightToLeft, bool sideways);

		// Token: 0x06001269 RID: 4713
		internal abstract bool CanShapeTogether(TextShapeableSymbols shapeable);

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x0600126A RID: 4714
		internal abstract bool IsShapingRequired { get; }

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x0600126B RID: 4715
		internal abstract bool NeedsMaxClusterSize { get; }

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x0600126C RID: 4716
		internal abstract ushort MaxClusterSize { get; }

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x0600126D RID: 4717
		internal abstract bool NeedsCaretInfo { get; }

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x0600126E RID: 4718
		internal abstract bool HasExtendedCharacter { get; }

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x0600126F RID: 4719
		internal abstract GlyphTypeface GlyphTypeFace { get; }

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06001270 RID: 4720
		internal abstract double EmSize { get; }

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06001271 RID: 4721
		internal abstract ItemProps ItemProps { get; }

		// Token: 0x06001272 RID: 4722
		internal unsafe abstract void GetAdvanceWidthsUnshaped(char* characterString, int characterLength, double scalingFactor, int* advanceWidthsUnshaped);

		// Token: 0x06001273 RID: 4723
		internal abstract GlyphRun ComputeUnshapedGlyphRun(Point origin, char[] characterString, IList<double> characterAdvances);

		// Token: 0x06001274 RID: 4724
		internal abstract void Draw(DrawingContext drawingContext, Brush foregroundBrush, GlyphRun glyphRun);

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06001275 RID: 4725
		internal abstract double Height { get; }

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06001276 RID: 4726
		internal abstract double Baseline { get; }

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06001277 RID: 4727
		internal abstract double UnderlinePosition { get; }

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06001278 RID: 4728
		internal abstract double UnderlineThickness { get; }

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06001279 RID: 4729
		internal abstract double StrikethroughPosition { get; }

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x0600127A RID: 4730
		internal abstract double StrikethroughThickness { get; }
	}
}
