using System;
using System.Runtime.InteropServices;
using System.Windows.Media.Animation;

namespace System.Windows.Media.Effects
{
	// Token: 0x020008B2 RID: 2226
	public sealed class OuterGlowBitmapEffect : BitmapEffect
	{
		// Token: 0x060057E9 RID: 22505 RVA: 0x000884F9 File Offset: 0x00086AF9
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		protected override SafeHandle CreateUnmanagedEffect()
		{
			return null;
		}

		// Token: 0x060057EA RID: 22506 RVA: 0x00087B63 File Offset: 0x00086163
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		protected override void UpdateUnmanagedPropertyState(SafeHandle unmanagedEffect)
		{
		}

		// Token: 0x060057EB RID: 22507 RVA: 0x001A7826 File Offset: 0x001A5E26
		public new OuterGlowBitmapEffect Clone()
		{
			return (OuterGlowBitmapEffect)base.Clone();
		}

		// Token: 0x060057EC RID: 22508 RVA: 0x001A7833 File Offset: 0x001A5E33
		public new OuterGlowBitmapEffect CloneCurrentValue()
		{
			return (OuterGlowBitmapEffect)base.CloneCurrentValue();
		}

		// Token: 0x060057ED RID: 22509 RVA: 0x001A7840 File Offset: 0x001A5E40
		private static void GlowColorPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((OuterGlowBitmapEffect)d).PropertyChanged(OuterGlowBitmapEffect.GlowColorProperty);
		}

		// Token: 0x060057EE RID: 22510 RVA: 0x001A7852 File Offset: 0x001A5E52
		private static void GlowSizePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((OuterGlowBitmapEffect)d).PropertyChanged(OuterGlowBitmapEffect.GlowSizeProperty);
		}

		// Token: 0x060057EF RID: 22511 RVA: 0x001A7864 File Offset: 0x001A5E64
		private static void NoisePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((OuterGlowBitmapEffect)d).PropertyChanged(OuterGlowBitmapEffect.NoiseProperty);
		}

		// Token: 0x060057F0 RID: 22512 RVA: 0x001A7876 File Offset: 0x001A5E76
		private static void OpacityPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((OuterGlowBitmapEffect)d).PropertyChanged(OuterGlowBitmapEffect.OpacityProperty);
		}

		// Token: 0x17001279 RID: 4729
		// (get) Token: 0x060057F1 RID: 22513 RVA: 0x001A7888 File Offset: 0x001A5E88
		// (set) Token: 0x060057F2 RID: 22514 RVA: 0x001A789A File Offset: 0x001A5E9A
		public Color GlowColor
		{
			get
			{
				return (Color)base.GetValue(OuterGlowBitmapEffect.GlowColorProperty);
			}
			set
			{
				base.SetValueInternal(OuterGlowBitmapEffect.GlowColorProperty, value);
			}
		}

		// Token: 0x1700127A RID: 4730
		// (get) Token: 0x060057F3 RID: 22515 RVA: 0x001A78AD File Offset: 0x001A5EAD
		// (set) Token: 0x060057F4 RID: 22516 RVA: 0x001A78BF File Offset: 0x001A5EBF
		public double GlowSize
		{
			get
			{
				return (double)base.GetValue(OuterGlowBitmapEffect.GlowSizeProperty);
			}
			set
			{
				base.SetValueInternal(OuterGlowBitmapEffect.GlowSizeProperty, value);
			}
		}

		// Token: 0x1700127B RID: 4731
		// (get) Token: 0x060057F5 RID: 22517 RVA: 0x001A78D2 File Offset: 0x001A5ED2
		// (set) Token: 0x060057F6 RID: 22518 RVA: 0x001A78E4 File Offset: 0x001A5EE4
		public double Noise
		{
			get
			{
				return (double)base.GetValue(OuterGlowBitmapEffect.NoiseProperty);
			}
			set
			{
				base.SetValueInternal(OuterGlowBitmapEffect.NoiseProperty, value);
			}
		}

		// Token: 0x1700127C RID: 4732
		// (get) Token: 0x060057F7 RID: 22519 RVA: 0x001A78F7 File Offset: 0x001A5EF7
		// (set) Token: 0x060057F8 RID: 22520 RVA: 0x001A7909 File Offset: 0x001A5F09
		public double Opacity
		{
			get
			{
				return (double)base.GetValue(OuterGlowBitmapEffect.OpacityProperty);
			}
			set
			{
				base.SetValueInternal(OuterGlowBitmapEffect.OpacityProperty, value);
			}
		}

		// Token: 0x060057F9 RID: 22521 RVA: 0x001A791C File Offset: 0x001A5F1C
		protected override Freezable CreateInstanceCore()
		{
			return new OuterGlowBitmapEffect();
		}

		// Token: 0x060057FA RID: 22522 RVA: 0x001A7924 File Offset: 0x001A5F24
		static OuterGlowBitmapEffect()
		{
			Type typeFromHandle = typeof(OuterGlowBitmapEffect);
			OuterGlowBitmapEffect.GlowColorProperty = Animatable.RegisterProperty("GlowColor", typeof(Color), typeFromHandle, Colors.Gold, new PropertyChangedCallback(OuterGlowBitmapEffect.GlowColorPropertyChanged), null, true, null);
			OuterGlowBitmapEffect.GlowSizeProperty = Animatable.RegisterProperty("GlowSize", typeof(double), typeFromHandle, 5.0, new PropertyChangedCallback(OuterGlowBitmapEffect.GlowSizePropertyChanged), null, true, null);
			OuterGlowBitmapEffect.NoiseProperty = Animatable.RegisterProperty("Noise", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(OuterGlowBitmapEffect.NoisePropertyChanged), null, true, null);
			OuterGlowBitmapEffect.OpacityProperty = Animatable.RegisterProperty("Opacity", typeof(double), typeFromHandle, 1.0, new PropertyChangedCallback(OuterGlowBitmapEffect.OpacityPropertyChanged), null, true, null);
		}

		// Token: 0x040030B9 RID: 12473
		public static readonly DependencyProperty GlowColorProperty;

		// Token: 0x040030BA RID: 12474
		public static readonly DependencyProperty GlowSizeProperty;

		// Token: 0x040030BB RID: 12475
		public static readonly DependencyProperty NoiseProperty;

		// Token: 0x040030BC RID: 12476
		public static readonly DependencyProperty OpacityProperty;

		// Token: 0x040030BD RID: 12477
		internal static Color s_GlowColor = Colors.Gold;

		// Token: 0x040030BE RID: 12478
		internal const double c_GlowSize = 5.0;

		// Token: 0x040030BF RID: 12479
		internal const double c_Noise = 0.0;

		// Token: 0x040030C0 RID: 12480
		internal const double c_Opacity = 1.0;
	}
}
