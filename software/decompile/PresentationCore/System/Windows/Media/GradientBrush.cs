using System;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using MS.Internal;

namespace System.Windows.Media
{
	// Token: 0x0200065F RID: 1631
	[ContentProperty("GradientStops")]
	public abstract class GradientBrush : Brush
	{
		// Token: 0x0600408B RID: 16523 RVA: 0x000A9AC3 File Offset: 0x000A80C3
		protected GradientBrush()
		{
		}

		// Token: 0x0600408C RID: 16524 RVA: 0x00162606 File Offset: 0x00160C06
		protected GradientBrush(GradientStopCollection gradientStopCollection)
		{
			this.GradientStops = gradientStopCollection;
		}

		// Token: 0x0600408D RID: 16525 RVA: 0x00162615 File Offset: 0x00160C15
		public new GradientBrush Clone()
		{
			return (GradientBrush)base.Clone();
		}

		// Token: 0x0600408E RID: 16526 RVA: 0x00162622 File Offset: 0x00160C22
		public new GradientBrush CloneCurrentValue()
		{
			return (GradientBrush)base.CloneCurrentValue();
		}

		// Token: 0x0600408F RID: 16527 RVA: 0x0016262F File Offset: 0x00160C2F
		private static void ColorInterpolationModePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((GradientBrush)d).PropertyChanged(GradientBrush.ColorInterpolationModeProperty);
		}

		// Token: 0x06004090 RID: 16528 RVA: 0x00162641 File Offset: 0x00160C41
		private static void MappingModePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((GradientBrush)d).PropertyChanged(GradientBrush.MappingModeProperty);
		}

		// Token: 0x06004091 RID: 16529 RVA: 0x00162653 File Offset: 0x00160C53
		private static void SpreadMethodPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((GradientBrush)d).PropertyChanged(GradientBrush.SpreadMethodProperty);
		}

		// Token: 0x06004092 RID: 16530 RVA: 0x00162665 File Offset: 0x00160C65
		private static void GradientStopsPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((GradientBrush)d).PropertyChanged(GradientBrush.GradientStopsProperty);
		}

		// Token: 0x17000E11 RID: 3601
		// (get) Token: 0x06004093 RID: 16531 RVA: 0x00162677 File Offset: 0x00160C77
		// (set) Token: 0x06004094 RID: 16532 RVA: 0x00162689 File Offset: 0x00160C89
		public ColorInterpolationMode ColorInterpolationMode
		{
			get
			{
				return (ColorInterpolationMode)base.GetValue(GradientBrush.ColorInterpolationModeProperty);
			}
			set
			{
				base.SetValueInternal(GradientBrush.ColorInterpolationModeProperty, value);
			}
		}

		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x06004095 RID: 16533 RVA: 0x0016269C File Offset: 0x00160C9C
		// (set) Token: 0x06004096 RID: 16534 RVA: 0x001626AE File Offset: 0x00160CAE
		public BrushMappingMode MappingMode
		{
			get
			{
				return (BrushMappingMode)base.GetValue(GradientBrush.MappingModeProperty);
			}
			set
			{
				base.SetValueInternal(GradientBrush.MappingModeProperty, value);
			}
		}

		// Token: 0x17000E13 RID: 3603
		// (get) Token: 0x06004097 RID: 16535 RVA: 0x001626C1 File Offset: 0x00160CC1
		// (set) Token: 0x06004098 RID: 16536 RVA: 0x001626D3 File Offset: 0x00160CD3
		public GradientSpreadMethod SpreadMethod
		{
			get
			{
				return (GradientSpreadMethod)base.GetValue(GradientBrush.SpreadMethodProperty);
			}
			set
			{
				base.SetValueInternal(GradientBrush.SpreadMethodProperty, value);
			}
		}

		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x06004099 RID: 16537 RVA: 0x001626E6 File Offset: 0x00160CE6
		// (set) Token: 0x0600409A RID: 16538 RVA: 0x001626F8 File Offset: 0x00160CF8
		public GradientStopCollection GradientStops
		{
			get
			{
				return (GradientStopCollection)base.GetValue(GradientBrush.GradientStopsProperty);
			}
			set
			{
				base.SetValueInternal(GradientBrush.GradientStopsProperty, value);
			}
		}

		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x0600409B RID: 16539 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x0600409C RID: 16540 RVA: 0x00162708 File Offset: 0x00160D08
		static GradientBrush()
		{
			Type typeFromHandle = typeof(GradientBrush);
			GradientBrush.ColorInterpolationModeProperty = Animatable.RegisterProperty("ColorInterpolationMode", typeof(ColorInterpolationMode), typeFromHandle, ColorInterpolationMode.SRgbLinearInterpolation, new PropertyChangedCallback(GradientBrush.ColorInterpolationModePropertyChanged), new ValidateValueCallback(ValidateEnums.IsColorInterpolationModeValid), false, null);
			GradientBrush.MappingModeProperty = Animatable.RegisterProperty("MappingMode", typeof(BrushMappingMode), typeFromHandle, BrushMappingMode.RelativeToBoundingBox, new PropertyChangedCallback(GradientBrush.MappingModePropertyChanged), new ValidateValueCallback(ValidateEnums.IsBrushMappingModeValid), false, null);
			GradientBrush.SpreadMethodProperty = Animatable.RegisterProperty("SpreadMethod", typeof(GradientSpreadMethod), typeFromHandle, GradientSpreadMethod.Pad, new PropertyChangedCallback(GradientBrush.SpreadMethodPropertyChanged), new ValidateValueCallback(ValidateEnums.IsGradientSpreadMethodValid), false, null);
			GradientBrush.GradientStopsProperty = Animatable.RegisterProperty("GradientStops", typeof(GradientStopCollection), typeFromHandle, new FreezableDefaultValueFactory(GradientStopCollection.Empty), new PropertyChangedCallback(GradientBrush.GradientStopsPropertyChanged), null, false, null);
		}

		// Token: 0x0400292F RID: 10543
		public static readonly DependencyProperty ColorInterpolationModeProperty;

		// Token: 0x04002930 RID: 10544
		public static readonly DependencyProperty MappingModeProperty;

		// Token: 0x04002931 RID: 10545
		public static readonly DependencyProperty SpreadMethodProperty;

		// Token: 0x04002932 RID: 10546
		public static readonly DependencyProperty GradientStopsProperty;

		// Token: 0x04002933 RID: 10547
		internal const ColorInterpolationMode c_ColorInterpolationMode = ColorInterpolationMode.SRgbLinearInterpolation;

		// Token: 0x04002934 RID: 10548
		internal const BrushMappingMode c_MappingMode = BrushMappingMode.RelativeToBoundingBox;

		// Token: 0x04002935 RID: 10549
		internal const GradientSpreadMethod c_SpreadMethod = GradientSpreadMethod.Pad;

		// Token: 0x04002936 RID: 10550
		internal static GradientStopCollection s_GradientStops = GradientStopCollection.Empty;
	}
}
