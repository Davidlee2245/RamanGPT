using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Media;
using MS.Internal.FontFace;

namespace MS.Internal.Shaping
{
	// Token: 0x02000148 RID: 328
	internal class CompositeTypefaceMetrics : ITypefaceMetrics
	{
		// Token: 0x06001142 RID: 4418 RVA: 0x000B2538 File Offset: 0x000B0B38
		internal CompositeTypefaceMetrics(double underlinePosition, double underlineThickness, double strikethroughPosition, double strikethroughThickness, double capsHeight, double xHeight, FontStyle style, FontWeight weight, FontStretch stretch)
		{
			this._underlinePosition = ((underlinePosition != 0.0) ? underlinePosition : -0.15625);
			this._underlineThickness = ((underlineThickness > 0.0) ? underlineThickness : 0.078125);
			this._strikethroughPosition = ((strikethroughPosition != 0.0) ? strikethroughPosition : 0.3125);
			this._strikethroughThickenss = ((strikethroughThickness > 0.0) ? strikethroughThickness : 0.078125);
			this._capsHeight = ((capsHeight > 0.0) ? capsHeight : 1.0);
			this._xHeight = ((xHeight > 0.0) ? xHeight : 0.671875);
			this._style = style;
			this._weight = weight;
			this._stretch = stretch;
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x000B2620 File Offset: 0x000B0C20
		internal CompositeTypefaceMetrics() : this(-0.15625, 0.078125, 0.3125, 0.078125, 1.0, 0.671875, FontStyles.Normal, FontWeights.Regular, FontStretches.Normal)
		{
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06001144 RID: 4420 RVA: 0x000B2678 File Offset: 0x000B0C78
		public double XHeight
		{
			get
			{
				return this._xHeight;
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06001145 RID: 4421 RVA: 0x000B2680 File Offset: 0x000B0C80
		public double CapsHeight
		{
			get
			{
				return this._capsHeight;
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06001146 RID: 4422 RVA: 0x000B2688 File Offset: 0x000B0C88
		public double UnderlinePosition
		{
			get
			{
				return this._underlinePosition;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06001147 RID: 4423 RVA: 0x000B2690 File Offset: 0x000B0C90
		public double UnderlineThickness
		{
			get
			{
				return this._underlineThickness;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06001148 RID: 4424 RVA: 0x000B2698 File Offset: 0x000B0C98
		public double StrikethroughPosition
		{
			get
			{
				return this._strikethroughPosition;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06001149 RID: 4425 RVA: 0x000B26A0 File Offset: 0x000B0CA0
		public double StrikethroughThickness
		{
			get
			{
				return this._strikethroughThickenss;
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x0600114A RID: 4426 RVA: 0x000864F4 File Offset: 0x00084AF4
		public bool Symbol
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x0600114B RID: 4427 RVA: 0x000864F4 File Offset: 0x00084AF4
		public StyleSimulations StyleSimulations
		{
			get
			{
				return StyleSimulations.None;
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x0600114C RID: 4428 RVA: 0x000B26A8 File Offset: 0x000B0CA8
		public IDictionary<XmlLanguage, string> AdjustedFaceNames
		{
			get
			{
				return FontDifferentiator.ConstructFaceNamesByStyleWeightStretch(this._style, this._weight, this._stretch);
			}
		}

		// Token: 0x04000BB3 RID: 2995
		private double _underlinePosition;

		// Token: 0x04000BB4 RID: 2996
		private double _underlineThickness;

		// Token: 0x04000BB5 RID: 2997
		private double _strikethroughPosition;

		// Token: 0x04000BB6 RID: 2998
		private double _strikethroughThickenss;

		// Token: 0x04000BB7 RID: 2999
		private double _capsHeight;

		// Token: 0x04000BB8 RID: 3000
		private double _xHeight;

		// Token: 0x04000BB9 RID: 3001
		private FontStyle _style;

		// Token: 0x04000BBA RID: 3002
		private FontWeight _weight;

		// Token: 0x04000BBB RID: 3003
		private FontStretch _stretch;

		// Token: 0x04000BBC RID: 3004
		private const double UnderlineOffsetDefaultInEm = -0.15625;

		// Token: 0x04000BBD RID: 3005
		private const double UnderlineSizeDefaultInEm = 0.078125;

		// Token: 0x04000BBE RID: 3006
		private const double StrikethroughOffsetDefaultInEm = 0.3125;

		// Token: 0x04000BBF RID: 3007
		private const double StrikethroughSizeDefaultInEm = 0.078125;

		// Token: 0x04000BC0 RID: 3008
		private const double CapsHeightDefaultInEm = 1.0;

		// Token: 0x04000BC1 RID: 3009
		private const double XHeightDefaultInEm = 0.671875;
	}
}
