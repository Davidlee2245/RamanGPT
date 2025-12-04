using System;
using System.Runtime.InteropServices;
using System.Windows.Media.Animation;

namespace System.Windows.Media.Effects
{
	// Token: 0x020008A4 RID: 2212
	public sealed class BevelBitmapEffect : BitmapEffect
	{
		// Token: 0x06005723 RID: 22307 RVA: 0x000884F9 File Offset: 0x00086AF9
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		protected override SafeHandle CreateUnmanagedEffect()
		{
			return null;
		}

		// Token: 0x06005724 RID: 22308 RVA: 0x00087B63 File Offset: 0x00086163
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		protected override void UpdateUnmanagedPropertyState(SafeHandle unmanagedEffect)
		{
		}

		// Token: 0x06005725 RID: 22309 RVA: 0x001A595D File Offset: 0x001A3F5D
		public new BevelBitmapEffect Clone()
		{
			return (BevelBitmapEffect)base.Clone();
		}

		// Token: 0x06005726 RID: 22310 RVA: 0x001A596A File Offset: 0x001A3F6A
		public new BevelBitmapEffect CloneCurrentValue()
		{
			return (BevelBitmapEffect)base.CloneCurrentValue();
		}

		// Token: 0x06005727 RID: 22311 RVA: 0x001A5977 File Offset: 0x001A3F77
		private static void BevelWidthPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((BevelBitmapEffect)d).PropertyChanged(BevelBitmapEffect.BevelWidthProperty);
		}

		// Token: 0x06005728 RID: 22312 RVA: 0x001A5989 File Offset: 0x001A3F89
		private static void ReliefPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((BevelBitmapEffect)d).PropertyChanged(BevelBitmapEffect.ReliefProperty);
		}

		// Token: 0x06005729 RID: 22313 RVA: 0x001A599B File Offset: 0x001A3F9B
		private static void LightAnglePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((BevelBitmapEffect)d).PropertyChanged(BevelBitmapEffect.LightAngleProperty);
		}

		// Token: 0x0600572A RID: 22314 RVA: 0x001A59AD File Offset: 0x001A3FAD
		private static void SmoothnessPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((BevelBitmapEffect)d).PropertyChanged(BevelBitmapEffect.SmoothnessProperty);
		}

		// Token: 0x17001255 RID: 4693
		// (get) Token: 0x0600572B RID: 22315 RVA: 0x001A59BF File Offset: 0x001A3FBF
		// (set) Token: 0x0600572C RID: 22316 RVA: 0x001A59D1 File Offset: 0x001A3FD1
		public double BevelWidth
		{
			get
			{
				return (double)base.GetValue(BevelBitmapEffect.BevelWidthProperty);
			}
			set
			{
				base.SetValueInternal(BevelBitmapEffect.BevelWidthProperty, value);
			}
		}

		// Token: 0x17001256 RID: 4694
		// (get) Token: 0x0600572D RID: 22317 RVA: 0x001A59E4 File Offset: 0x001A3FE4
		// (set) Token: 0x0600572E RID: 22318 RVA: 0x001A59F6 File Offset: 0x001A3FF6
		public double Relief
		{
			get
			{
				return (double)base.GetValue(BevelBitmapEffect.ReliefProperty);
			}
			set
			{
				base.SetValueInternal(BevelBitmapEffect.ReliefProperty, value);
			}
		}

		// Token: 0x17001257 RID: 4695
		// (get) Token: 0x0600572F RID: 22319 RVA: 0x001A5A09 File Offset: 0x001A4009
		// (set) Token: 0x06005730 RID: 22320 RVA: 0x001A5A1B File Offset: 0x001A401B
		public double LightAngle
		{
			get
			{
				return (double)base.GetValue(BevelBitmapEffect.LightAngleProperty);
			}
			set
			{
				base.SetValueInternal(BevelBitmapEffect.LightAngleProperty, value);
			}
		}

		// Token: 0x17001258 RID: 4696
		// (get) Token: 0x06005731 RID: 22321 RVA: 0x001A5A2E File Offset: 0x001A402E
		// (set) Token: 0x06005732 RID: 22322 RVA: 0x001A5A40 File Offset: 0x001A4040
		public double Smoothness
		{
			get
			{
				return (double)base.GetValue(BevelBitmapEffect.SmoothnessProperty);
			}
			set
			{
				base.SetValueInternal(BevelBitmapEffect.SmoothnessProperty, value);
			}
		}

		// Token: 0x17001259 RID: 4697
		// (get) Token: 0x06005733 RID: 22323 RVA: 0x001A5A53 File Offset: 0x001A4053
		// (set) Token: 0x06005734 RID: 22324 RVA: 0x001A5A65 File Offset: 0x001A4065
		public EdgeProfile EdgeProfile
		{
			get
			{
				return (EdgeProfile)base.GetValue(BevelBitmapEffect.EdgeProfileProperty);
			}
			set
			{
				base.SetValueInternal(BevelBitmapEffect.EdgeProfileProperty, value);
			}
		}

		// Token: 0x06005735 RID: 22325 RVA: 0x001A5A78 File Offset: 0x001A4078
		protected override Freezable CreateInstanceCore()
		{
			return new BevelBitmapEffect();
		}

		// Token: 0x06005736 RID: 22326 RVA: 0x001A5A80 File Offset: 0x001A4080
		static BevelBitmapEffect()
		{
			Type typeFromHandle = typeof(BevelBitmapEffect);
			BevelBitmapEffect.BevelWidthProperty = Animatable.RegisterProperty("BevelWidth", typeof(double), typeFromHandle, 5.0, new PropertyChangedCallback(BevelBitmapEffect.BevelWidthPropertyChanged), null, true, null);
			BevelBitmapEffect.ReliefProperty = Animatable.RegisterProperty("Relief", typeof(double), typeFromHandle, 0.3, new PropertyChangedCallback(BevelBitmapEffect.ReliefPropertyChanged), null, true, null);
			BevelBitmapEffect.LightAngleProperty = Animatable.RegisterProperty("LightAngle", typeof(double), typeFromHandle, 135.0, new PropertyChangedCallback(BevelBitmapEffect.LightAnglePropertyChanged), null, true, null);
			BevelBitmapEffect.SmoothnessProperty = Animatable.RegisterProperty("Smoothness", typeof(double), typeFromHandle, 0.2, new PropertyChangedCallback(BevelBitmapEffect.SmoothnessPropertyChanged), null, true, null);
			BevelBitmapEffect.EdgeProfileProperty = Animatable.RegisterProperty("EdgeProfile", typeof(EdgeProfile), typeFromHandle, EdgeProfile.Linear, null, new ValidateValueCallback(ValidateEnums.IsEdgeProfileValid), false, null);
		}

		// Token: 0x0400305E RID: 12382
		public static readonly DependencyProperty BevelWidthProperty;

		// Token: 0x0400305F RID: 12383
		public static readonly DependencyProperty ReliefProperty;

		// Token: 0x04003060 RID: 12384
		public static readonly DependencyProperty LightAngleProperty;

		// Token: 0x04003061 RID: 12385
		public static readonly DependencyProperty SmoothnessProperty;

		// Token: 0x04003062 RID: 12386
		public static readonly DependencyProperty EdgeProfileProperty;

		// Token: 0x04003063 RID: 12387
		internal const double c_BevelWidth = 5.0;

		// Token: 0x04003064 RID: 12388
		internal const double c_Relief = 0.3;

		// Token: 0x04003065 RID: 12389
		internal const double c_LightAngle = 135.0;

		// Token: 0x04003066 RID: 12390
		internal const double c_Smoothness = 0.2;

		// Token: 0x04003067 RID: 12391
		internal const EdgeProfile c_EdgeProfile = EdgeProfile.Linear;
	}
}
