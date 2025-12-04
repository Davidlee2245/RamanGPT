using System;
using System.Windows.Media.Animation;
using MS.Internal;

namespace System.Windows.Media
{
	// Token: 0x02000661 RID: 1633
	[Localizability(LocalizationCategory.None, Readability = Readability.Unreadable)]
	public sealed class GradientStop : Animatable, IFormattable
	{
		// Token: 0x060040CF RID: 16591 RVA: 0x0008EBD4 File Offset: 0x0008D1D4
		public GradientStop()
		{
		}

		// Token: 0x060040D0 RID: 16592 RVA: 0x00163160 File Offset: 0x00161760
		public GradientStop(Color color, double offset)
		{
			this.Color = color;
			this.Offset = offset;
		}

		// Token: 0x060040D1 RID: 16593 RVA: 0x00163176 File Offset: 0x00161776
		public new GradientStop Clone()
		{
			return (GradientStop)base.Clone();
		}

		// Token: 0x060040D2 RID: 16594 RVA: 0x00163183 File Offset: 0x00161783
		public new GradientStop CloneCurrentValue()
		{
			return (GradientStop)base.CloneCurrentValue();
		}

		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x060040D3 RID: 16595 RVA: 0x00163190 File Offset: 0x00161790
		// (set) Token: 0x060040D4 RID: 16596 RVA: 0x001631A2 File Offset: 0x001617A2
		public Color Color
		{
			get
			{
				return (Color)base.GetValue(GradientStop.ColorProperty);
			}
			set
			{
				base.SetValueInternal(GradientStop.ColorProperty, value);
			}
		}

		// Token: 0x17000E20 RID: 3616
		// (get) Token: 0x060040D5 RID: 16597 RVA: 0x001631B5 File Offset: 0x001617B5
		// (set) Token: 0x060040D6 RID: 16598 RVA: 0x001631C7 File Offset: 0x001617C7
		public double Offset
		{
			get
			{
				return (double)base.GetValue(GradientStop.OffsetProperty);
			}
			set
			{
				base.SetValueInternal(GradientStop.OffsetProperty, value);
			}
		}

		// Token: 0x060040D7 RID: 16599 RVA: 0x001631DA File Offset: 0x001617DA
		protected override Freezable CreateInstanceCore()
		{
			return new GradientStop();
		}

		// Token: 0x060040D8 RID: 16600 RVA: 0x001631E1 File Offset: 0x001617E1
		public override string ToString()
		{
			base.ReadPreamble();
			return this.ConvertToString(null, null);
		}

		// Token: 0x060040D9 RID: 16601 RVA: 0x001631F1 File Offset: 0x001617F1
		public string ToString(IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(null, provider);
		}

		// Token: 0x060040DA RID: 16602 RVA: 0x00163201 File Offset: 0x00161801
		string IFormattable.ToString(string format, IFormatProvider provider)
		{
			base.ReadPreamble();
			return this.ConvertToString(format, provider);
		}

		// Token: 0x060040DB RID: 16603 RVA: 0x00163214 File Offset: 0x00161814
		internal string ConvertToString(string format, IFormatProvider provider)
		{
			char numericListSeparator = TokenizerHelper.GetNumericListSeparator(provider);
			return string.Format(provider, string.Concat(new string[]
			{
				"{1:",
				format,
				"}{0}{2:",
				format,
				"}"
			}), numericListSeparator, this.Color, this.Offset);
		}

		// Token: 0x0400293A RID: 10554
		public static readonly DependencyProperty ColorProperty = Animatable.RegisterProperty("Color", typeof(Color), typeof(GradientStop), Colors.Transparent, null, null, false, null);

		// Token: 0x0400293B RID: 10555
		public static readonly DependencyProperty OffsetProperty = Animatable.RegisterProperty("Offset", typeof(double), typeof(GradientStop), 0.0, null, null, false, null);

		// Token: 0x0400293C RID: 10556
		internal static Color s_Color = Colors.Transparent;

		// Token: 0x0400293D RID: 10557
		internal const double c_Offset = 0.0;
	}
}
