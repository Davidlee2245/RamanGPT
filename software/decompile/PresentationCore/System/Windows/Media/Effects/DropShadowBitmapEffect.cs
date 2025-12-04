using System;
using System.Runtime.InteropServices;
using System.Windows.Media.Animation;

namespace System.Windows.Media.Effects
{
	// Token: 0x020008AB RID: 2219
	public sealed class DropShadowBitmapEffect : BitmapEffect
	{
		// Token: 0x06005793 RID: 22419 RVA: 0x000884F9 File Offset: 0x00086AF9
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		protected override SafeHandle CreateUnmanagedEffect()
		{
			return null;
		}

		// Token: 0x06005794 RID: 22420 RVA: 0x00087B63 File Offset: 0x00086163
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		protected override void UpdateUnmanagedPropertyState(SafeHandle unmanagedEffect)
		{
		}

		// Token: 0x06005795 RID: 22421 RVA: 0x001A6967 File Offset: 0x001A4F67
		internal override bool CanBeEmulatedUsingEffectPipeline()
		{
			return this.Noise == 0.0;
		}

		// Token: 0x06005796 RID: 22422 RVA: 0x001A697C File Offset: 0x001A4F7C
		internal override Effect GetEmulatingEffect()
		{
			if (this._imageEffectEmulation != null && this._imageEffectEmulation.IsFrozen)
			{
				return this._imageEffectEmulation;
			}
			if (this._imageEffectEmulation == null)
			{
				this._imageEffectEmulation = new DropShadowEffect();
			}
			Color color = this.Color;
			if (this._imageEffectEmulation.Color != color)
			{
				this._imageEffectEmulation.Color = color;
			}
			double shadowDepth = this.ShadowDepth;
			if (this._imageEffectEmulation.ShadowDepth != shadowDepth)
			{
				if (shadowDepth >= 50.0)
				{
					this._imageEffectEmulation.ShadowDepth = 50.0;
				}
				else if (shadowDepth < 0.0)
				{
					this._imageEffectEmulation.ShadowDepth = 0.0;
				}
				else
				{
					this._imageEffectEmulation.ShadowDepth = shadowDepth;
				}
			}
			double direction = this.Direction;
			if (this._imageEffectEmulation.Direction != direction)
			{
				this._imageEffectEmulation.Direction = direction;
			}
			double opacity = this.Opacity;
			if (this._imageEffectEmulation.Opacity != opacity)
			{
				if (opacity >= 1.0)
				{
					this._imageEffectEmulation.Opacity = 1.0;
				}
				else if (opacity <= 0.0)
				{
					this._imageEffectEmulation.Opacity = 0.0;
				}
				else
				{
					this._imageEffectEmulation.Opacity = opacity;
				}
			}
			double softness = this.Softness;
			if (this._imageEffectEmulation.BlurRadius / 25.0 != softness)
			{
				if (softness >= 1.0)
				{
					this._imageEffectEmulation.BlurRadius = 25.0;
				}
				else if (softness <= 0.0)
				{
					this._imageEffectEmulation.BlurRadius = 0.0;
				}
				else
				{
					this._imageEffectEmulation.BlurRadius = 25.0 * softness;
				}
			}
			this._imageEffectEmulation.RenderingBias = RenderingBias.Performance;
			if (base.IsFrozen)
			{
				this._imageEffectEmulation.Freeze();
			}
			return this._imageEffectEmulation;
		}

		// Token: 0x06005797 RID: 22423 RVA: 0x001A6B6C File Offset: 0x001A516C
		public new DropShadowBitmapEffect Clone()
		{
			return (DropShadowBitmapEffect)base.Clone();
		}

		// Token: 0x06005798 RID: 22424 RVA: 0x001A6B79 File Offset: 0x001A5179
		public new DropShadowBitmapEffect CloneCurrentValue()
		{
			return (DropShadowBitmapEffect)base.CloneCurrentValue();
		}

		// Token: 0x06005799 RID: 22425 RVA: 0x001A6B86 File Offset: 0x001A5186
		private static void ShadowDepthPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((DropShadowBitmapEffect)d).PropertyChanged(DropShadowBitmapEffect.ShadowDepthProperty);
		}

		// Token: 0x0600579A RID: 22426 RVA: 0x001A6B98 File Offset: 0x001A5198
		private static void ColorPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((DropShadowBitmapEffect)d).PropertyChanged(DropShadowBitmapEffect.ColorProperty);
		}

		// Token: 0x0600579B RID: 22427 RVA: 0x001A6BAA File Offset: 0x001A51AA
		private static void DirectionPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((DropShadowBitmapEffect)d).PropertyChanged(DropShadowBitmapEffect.DirectionProperty);
		}

		// Token: 0x0600579C RID: 22428 RVA: 0x001A6BBC File Offset: 0x001A51BC
		private static void NoisePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((DropShadowBitmapEffect)d).PropertyChanged(DropShadowBitmapEffect.NoiseProperty);
		}

		// Token: 0x0600579D RID: 22429 RVA: 0x001A6BCE File Offset: 0x001A51CE
		private static void OpacityPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((DropShadowBitmapEffect)d).PropertyChanged(DropShadowBitmapEffect.OpacityProperty);
		}

		// Token: 0x0600579E RID: 22430 RVA: 0x001A6BE0 File Offset: 0x001A51E0
		private static void SoftnessPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((DropShadowBitmapEffect)d).PropertyChanged(DropShadowBitmapEffect.SoftnessProperty);
		}

		// Token: 0x1700126A RID: 4714
		// (get) Token: 0x0600579F RID: 22431 RVA: 0x001A6BF2 File Offset: 0x001A51F2
		// (set) Token: 0x060057A0 RID: 22432 RVA: 0x001A6C04 File Offset: 0x001A5204
		public double ShadowDepth
		{
			get
			{
				return (double)base.GetValue(DropShadowBitmapEffect.ShadowDepthProperty);
			}
			set
			{
				base.SetValueInternal(DropShadowBitmapEffect.ShadowDepthProperty, value);
			}
		}

		// Token: 0x1700126B RID: 4715
		// (get) Token: 0x060057A1 RID: 22433 RVA: 0x001A6C17 File Offset: 0x001A5217
		// (set) Token: 0x060057A2 RID: 22434 RVA: 0x001A6C29 File Offset: 0x001A5229
		public Color Color
		{
			get
			{
				return (Color)base.GetValue(DropShadowBitmapEffect.ColorProperty);
			}
			set
			{
				base.SetValueInternal(DropShadowBitmapEffect.ColorProperty, value);
			}
		}

		// Token: 0x1700126C RID: 4716
		// (get) Token: 0x060057A3 RID: 22435 RVA: 0x001A6C3C File Offset: 0x001A523C
		// (set) Token: 0x060057A4 RID: 22436 RVA: 0x001A6C4E File Offset: 0x001A524E
		public double Direction
		{
			get
			{
				return (double)base.GetValue(DropShadowBitmapEffect.DirectionProperty);
			}
			set
			{
				base.SetValueInternal(DropShadowBitmapEffect.DirectionProperty, value);
			}
		}

		// Token: 0x1700126D RID: 4717
		// (get) Token: 0x060057A5 RID: 22437 RVA: 0x001A6C61 File Offset: 0x001A5261
		// (set) Token: 0x060057A6 RID: 22438 RVA: 0x001A6C73 File Offset: 0x001A5273
		public double Noise
		{
			get
			{
				return (double)base.GetValue(DropShadowBitmapEffect.NoiseProperty);
			}
			set
			{
				base.SetValueInternal(DropShadowBitmapEffect.NoiseProperty, value);
			}
		}

		// Token: 0x1700126E RID: 4718
		// (get) Token: 0x060057A7 RID: 22439 RVA: 0x001A6C86 File Offset: 0x001A5286
		// (set) Token: 0x060057A8 RID: 22440 RVA: 0x001A6C98 File Offset: 0x001A5298
		public double Opacity
		{
			get
			{
				return (double)base.GetValue(DropShadowBitmapEffect.OpacityProperty);
			}
			set
			{
				base.SetValueInternal(DropShadowBitmapEffect.OpacityProperty, value);
			}
		}

		// Token: 0x1700126F RID: 4719
		// (get) Token: 0x060057A9 RID: 22441 RVA: 0x001A6CAB File Offset: 0x001A52AB
		// (set) Token: 0x060057AA RID: 22442 RVA: 0x001A6CBD File Offset: 0x001A52BD
		public double Softness
		{
			get
			{
				return (double)base.GetValue(DropShadowBitmapEffect.SoftnessProperty);
			}
			set
			{
				base.SetValueInternal(DropShadowBitmapEffect.SoftnessProperty, value);
			}
		}

		// Token: 0x060057AB RID: 22443 RVA: 0x001A6CD0 File Offset: 0x001A52D0
		protected override Freezable CreateInstanceCore()
		{
			return new DropShadowBitmapEffect();
		}

		// Token: 0x060057AC RID: 22444 RVA: 0x001A6CD8 File Offset: 0x001A52D8
		static DropShadowBitmapEffect()
		{
			Type typeFromHandle = typeof(DropShadowBitmapEffect);
			DropShadowBitmapEffect.ShadowDepthProperty = Animatable.RegisterProperty("ShadowDepth", typeof(double), typeFromHandle, 5.0, new PropertyChangedCallback(DropShadowBitmapEffect.ShadowDepthPropertyChanged), null, true, null);
			DropShadowBitmapEffect.ColorProperty = Animatable.RegisterProperty("Color", typeof(Color), typeFromHandle, Colors.Black, new PropertyChangedCallback(DropShadowBitmapEffect.ColorPropertyChanged), null, true, null);
			DropShadowBitmapEffect.DirectionProperty = Animatable.RegisterProperty("Direction", typeof(double), typeFromHandle, 315.0, new PropertyChangedCallback(DropShadowBitmapEffect.DirectionPropertyChanged), null, true, null);
			DropShadowBitmapEffect.NoiseProperty = Animatable.RegisterProperty("Noise", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(DropShadowBitmapEffect.NoisePropertyChanged), null, true, null);
			DropShadowBitmapEffect.OpacityProperty = Animatable.RegisterProperty("Opacity", typeof(double), typeFromHandle, 1.0, new PropertyChangedCallback(DropShadowBitmapEffect.OpacityPropertyChanged), null, true, null);
			DropShadowBitmapEffect.SoftnessProperty = Animatable.RegisterProperty("Softness", typeof(double), typeFromHandle, 0.5, new PropertyChangedCallback(DropShadowBitmapEffect.SoftnessPropertyChanged), null, true, null);
		}

		// Token: 0x04003081 RID: 12417
		private DropShadowEffect _imageEffectEmulation;

		// Token: 0x04003082 RID: 12418
		private const double _MAX_EMULATED_BLUR_RADIUS = 25.0;

		// Token: 0x04003083 RID: 12419
		public static readonly DependencyProperty ShadowDepthProperty;

		// Token: 0x04003084 RID: 12420
		public static readonly DependencyProperty ColorProperty;

		// Token: 0x04003085 RID: 12421
		public static readonly DependencyProperty DirectionProperty;

		// Token: 0x04003086 RID: 12422
		public static readonly DependencyProperty NoiseProperty;

		// Token: 0x04003087 RID: 12423
		public static readonly DependencyProperty OpacityProperty;

		// Token: 0x04003088 RID: 12424
		public static readonly DependencyProperty SoftnessProperty;

		// Token: 0x04003089 RID: 12425
		internal const double c_ShadowDepth = 5.0;

		// Token: 0x0400308A RID: 12426
		internal static Color s_Color = Colors.Black;

		// Token: 0x0400308B RID: 12427
		internal const double c_Direction = 315.0;

		// Token: 0x0400308C RID: 12428
		internal const double c_Noise = 0.0;

		// Token: 0x0400308D RID: 12429
		internal const double c_Opacity = 1.0;

		// Token: 0x0400308E RID: 12430
		internal const double c_Softness = 0.5;
	}
}
