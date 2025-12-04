using System;
using System.Runtime.InteropServices;
using System.Windows.Media.Animation;

namespace System.Windows.Media.Effects
{
	// Token: 0x020008A8 RID: 2216
	public sealed class BlurBitmapEffect : BitmapEffect
	{
		// Token: 0x06005770 RID: 22384 RVA: 0x000884F9 File Offset: 0x00086AF9
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		protected override SafeHandle CreateUnmanagedEffect()
		{
			return null;
		}

		// Token: 0x06005771 RID: 22385 RVA: 0x00087B63 File Offset: 0x00086163
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		protected override void UpdateUnmanagedPropertyState(SafeHandle unmanagedEffect)
		{
		}

		// Token: 0x06005772 RID: 22386 RVA: 0x001A648C File Offset: 0x001A4A8C
		internal override bool CanBeEmulatedUsingEffectPipeline()
		{
			return this.Radius <= 100.0;
		}

		// Token: 0x06005773 RID: 22387 RVA: 0x001A64A4 File Offset: 0x001A4AA4
		internal override Effect GetEmulatingEffect()
		{
			if (this._imageEffectEmulation != null && this._imageEffectEmulation.IsFrozen)
			{
				return this._imageEffectEmulation;
			}
			if (this._imageEffectEmulation == null)
			{
				this._imageEffectEmulation = new BlurEffect();
			}
			double radius = this.Radius;
			if (this._imageEffectEmulation.Radius != radius)
			{
				this._imageEffectEmulation.Radius = radius;
			}
			KernelType kernelType = this.KernelType;
			if (this._imageEffectEmulation.KernelType != kernelType)
			{
				this._imageEffectEmulation.KernelType = kernelType;
			}
			this._imageEffectEmulation.RenderingBias = RenderingBias.Performance;
			if (base.IsFrozen)
			{
				this._imageEffectEmulation.Freeze();
			}
			return this._imageEffectEmulation;
		}

		// Token: 0x06005774 RID: 22388 RVA: 0x001A6547 File Offset: 0x001A4B47
		public new BlurBitmapEffect Clone()
		{
			return (BlurBitmapEffect)base.Clone();
		}

		// Token: 0x06005775 RID: 22389 RVA: 0x001A6554 File Offset: 0x001A4B54
		public new BlurBitmapEffect CloneCurrentValue()
		{
			return (BlurBitmapEffect)base.CloneCurrentValue();
		}

		// Token: 0x06005776 RID: 22390 RVA: 0x001A6561 File Offset: 0x001A4B61
		private static void RadiusPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((BlurBitmapEffect)d).PropertyChanged(BlurBitmapEffect.RadiusProperty);
		}

		// Token: 0x17001265 RID: 4709
		// (get) Token: 0x06005777 RID: 22391 RVA: 0x001A6573 File Offset: 0x001A4B73
		// (set) Token: 0x06005778 RID: 22392 RVA: 0x001A6585 File Offset: 0x001A4B85
		public double Radius
		{
			get
			{
				return (double)base.GetValue(BlurBitmapEffect.RadiusProperty);
			}
			set
			{
				base.SetValueInternal(BlurBitmapEffect.RadiusProperty, value);
			}
		}

		// Token: 0x17001266 RID: 4710
		// (get) Token: 0x06005779 RID: 22393 RVA: 0x001A6598 File Offset: 0x001A4B98
		// (set) Token: 0x0600577A RID: 22394 RVA: 0x001A65AA File Offset: 0x001A4BAA
		public KernelType KernelType
		{
			get
			{
				return (KernelType)base.GetValue(BlurBitmapEffect.KernelTypeProperty);
			}
			set
			{
				base.SetValueInternal(BlurBitmapEffect.KernelTypeProperty, value);
			}
		}

		// Token: 0x0600577B RID: 22395 RVA: 0x001A65BD File Offset: 0x001A4BBD
		protected override Freezable CreateInstanceCore()
		{
			return new BlurBitmapEffect();
		}

		// Token: 0x0600577C RID: 22396 RVA: 0x001A65C4 File Offset: 0x001A4BC4
		static BlurBitmapEffect()
		{
			Type typeFromHandle = typeof(BlurBitmapEffect);
			BlurBitmapEffect.RadiusProperty = Animatable.RegisterProperty("Radius", typeof(double), typeFromHandle, 5.0, new PropertyChangedCallback(BlurBitmapEffect.RadiusPropertyChanged), null, true, null);
			BlurBitmapEffect.KernelTypeProperty = Animatable.RegisterProperty("KernelType", typeof(KernelType), typeFromHandle, KernelType.Gaussian, null, new ValidateValueCallback(ValidateEnums.IsKernelTypeValid), false, null);
		}

		// Token: 0x0400306F RID: 12399
		private BlurEffect _imageEffectEmulation;

		// Token: 0x04003070 RID: 12400
		public static readonly DependencyProperty RadiusProperty;

		// Token: 0x04003071 RID: 12401
		public static readonly DependencyProperty KernelTypeProperty;

		// Token: 0x04003072 RID: 12402
		internal const double c_Radius = 5.0;

		// Token: 0x04003073 RID: 12403
		internal const KernelType c_KernelType = KernelType.Gaussian;
	}
}
