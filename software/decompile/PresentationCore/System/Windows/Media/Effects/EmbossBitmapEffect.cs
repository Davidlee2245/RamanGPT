using System;
using System.Runtime.InteropServices;
using System.Windows.Media.Animation;

namespace System.Windows.Media.Effects
{
	// Token: 0x020008B0 RID: 2224
	public sealed class EmbossBitmapEffect : BitmapEffect
	{
		// Token: 0x060057DC RID: 22492 RVA: 0x000884F9 File Offset: 0x00086AF9
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		protected override SafeHandle CreateUnmanagedEffect()
		{
			return null;
		}

		// Token: 0x060057DD RID: 22493 RVA: 0x00087B63 File Offset: 0x00086163
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		protected override void UpdateUnmanagedPropertyState(SafeHandle unmanagedEffect)
		{
		}

		// Token: 0x060057DE RID: 22494 RVA: 0x001A7711 File Offset: 0x001A5D11
		public new EmbossBitmapEffect Clone()
		{
			return (EmbossBitmapEffect)base.Clone();
		}

		// Token: 0x060057DF RID: 22495 RVA: 0x001A771E File Offset: 0x001A5D1E
		public new EmbossBitmapEffect CloneCurrentValue()
		{
			return (EmbossBitmapEffect)base.CloneCurrentValue();
		}

		// Token: 0x060057E0 RID: 22496 RVA: 0x001A772B File Offset: 0x001A5D2B
		private static void LightAnglePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((EmbossBitmapEffect)d).PropertyChanged(EmbossBitmapEffect.LightAngleProperty);
		}

		// Token: 0x060057E1 RID: 22497 RVA: 0x001A773D File Offset: 0x001A5D3D
		private static void ReliefPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((EmbossBitmapEffect)d).PropertyChanged(EmbossBitmapEffect.ReliefProperty);
		}

		// Token: 0x17001277 RID: 4727
		// (get) Token: 0x060057E2 RID: 22498 RVA: 0x001A774F File Offset: 0x001A5D4F
		// (set) Token: 0x060057E3 RID: 22499 RVA: 0x001A7761 File Offset: 0x001A5D61
		public double LightAngle
		{
			get
			{
				return (double)base.GetValue(EmbossBitmapEffect.LightAngleProperty);
			}
			set
			{
				base.SetValueInternal(EmbossBitmapEffect.LightAngleProperty, value);
			}
		}

		// Token: 0x17001278 RID: 4728
		// (get) Token: 0x060057E4 RID: 22500 RVA: 0x001A7774 File Offset: 0x001A5D74
		// (set) Token: 0x060057E5 RID: 22501 RVA: 0x001A7786 File Offset: 0x001A5D86
		public double Relief
		{
			get
			{
				return (double)base.GetValue(EmbossBitmapEffect.ReliefProperty);
			}
			set
			{
				base.SetValueInternal(EmbossBitmapEffect.ReliefProperty, value);
			}
		}

		// Token: 0x060057E6 RID: 22502 RVA: 0x001A7799 File Offset: 0x001A5D99
		protected override Freezable CreateInstanceCore()
		{
			return new EmbossBitmapEffect();
		}

		// Token: 0x060057E7 RID: 22503 RVA: 0x001A77A0 File Offset: 0x001A5DA0
		static EmbossBitmapEffect()
		{
			Type typeFromHandle = typeof(EmbossBitmapEffect);
			EmbossBitmapEffect.LightAngleProperty = Animatable.RegisterProperty("LightAngle", typeof(double), typeFromHandle, 45.0, new PropertyChangedCallback(EmbossBitmapEffect.LightAnglePropertyChanged), null, true, null);
			EmbossBitmapEffect.ReliefProperty = Animatable.RegisterProperty("Relief", typeof(double), typeFromHandle, 0.44, new PropertyChangedCallback(EmbossBitmapEffect.ReliefPropertyChanged), null, true, null);
		}

		// Token: 0x040030AF RID: 12463
		public static readonly DependencyProperty LightAngleProperty;

		// Token: 0x040030B0 RID: 12464
		public static readonly DependencyProperty ReliefProperty;

		// Token: 0x040030B1 RID: 12465
		internal const double c_LightAngle = 45.0;

		// Token: 0x040030B2 RID: 12466
		internal const double c_Relief = 0.44;
	}
}
