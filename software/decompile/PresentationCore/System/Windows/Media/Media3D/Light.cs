using System;
using System.Windows.Media.Animation;

namespace System.Windows.Media.Media3D
{
	// Token: 0x020006FB RID: 1787
	public abstract class Light : Model3D
	{
		// Token: 0x060044FB RID: 17659 RVA: 0x0016EF1C File Offset: 0x0016D51C
		internal Light()
		{
		}

		// Token: 0x060044FC RID: 17660 RVA: 0x00087B63 File Offset: 0x00086163
		internal override void RayHitTestCore(RayHitTestParameters rayParams)
		{
		}

		// Token: 0x060044FD RID: 17661 RVA: 0x0016EF24 File Offset: 0x0016D524
		internal override Rect3D CalculateSubgraphBoundsInnerSpace()
		{
			return Rect3D.Empty;
		}

		// Token: 0x060044FE RID: 17662 RVA: 0x0016EF2B File Offset: 0x0016D52B
		public new Light Clone()
		{
			return (Light)base.Clone();
		}

		// Token: 0x060044FF RID: 17663 RVA: 0x0016EF38 File Offset: 0x0016D538
		public new Light CloneCurrentValue()
		{
			return (Light)base.CloneCurrentValue();
		}

		// Token: 0x06004500 RID: 17664 RVA: 0x0016EF45 File Offset: 0x0016D545
		private static void ColorPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((Light)d).PropertyChanged(Light.ColorProperty);
		}

		// Token: 0x17000EDF RID: 3807
		// (get) Token: 0x06004501 RID: 17665 RVA: 0x0016EF57 File Offset: 0x0016D557
		// (set) Token: 0x06004502 RID: 17666 RVA: 0x0016EF69 File Offset: 0x0016D569
		public Color Color
		{
			get
			{
				return (Color)base.GetValue(Light.ColorProperty);
			}
			set
			{
				base.SetValueInternal(Light.ColorProperty, value);
			}
		}

		// Token: 0x17000EE0 RID: 3808
		// (get) Token: 0x06004503 RID: 17667 RVA: 0x00087B3A File Offset: 0x0008613A
		internal override int EffectiveValuesInitialSize
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06004504 RID: 17668 RVA: 0x0016EF7C File Offset: 0x0016D57C
		static Light()
		{
			Type typeFromHandle = typeof(Light);
			Light.ColorProperty = Animatable.RegisterProperty("Color", typeof(Color), typeFromHandle, Colors.White, new PropertyChangedCallback(Light.ColorPropertyChanged), null, true, null);
		}

		// Token: 0x04002BBD RID: 11197
		public static readonly DependencyProperty ColorProperty;

		// Token: 0x04002BBE RID: 11198
		internal static Color s_Color = Colors.White;
	}
}
