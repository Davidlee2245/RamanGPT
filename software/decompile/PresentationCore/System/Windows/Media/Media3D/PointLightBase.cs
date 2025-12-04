using System;
using System.Windows.Media.Animation;

namespace System.Windows.Media.Media3D
{
	// Token: 0x02000723 RID: 1827
	public abstract class PointLightBase : Light
	{
		// Token: 0x060046DF RID: 18143 RVA: 0x0016FA91 File Offset: 0x0016E091
		internal PointLightBase()
		{
		}

		// Token: 0x060046E0 RID: 18144 RVA: 0x00174764 File Offset: 0x00172D64
		public new PointLightBase Clone()
		{
			return (PointLightBase)base.Clone();
		}

		// Token: 0x060046E1 RID: 18145 RVA: 0x00174771 File Offset: 0x00172D71
		public new PointLightBase CloneCurrentValue()
		{
			return (PointLightBase)base.CloneCurrentValue();
		}

		// Token: 0x060046E2 RID: 18146 RVA: 0x0017477E File Offset: 0x00172D7E
		private static void PositionPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((PointLightBase)d).PropertyChanged(PointLightBase.PositionProperty);
		}

		// Token: 0x060046E3 RID: 18147 RVA: 0x00174790 File Offset: 0x00172D90
		private static void RangePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((PointLightBase)d).PropertyChanged(PointLightBase.RangeProperty);
		}

		// Token: 0x060046E4 RID: 18148 RVA: 0x001747A2 File Offset: 0x00172DA2
		private static void ConstantAttenuationPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((PointLightBase)d).PropertyChanged(PointLightBase.ConstantAttenuationProperty);
		}

		// Token: 0x060046E5 RID: 18149 RVA: 0x001747B4 File Offset: 0x00172DB4
		private static void LinearAttenuationPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((PointLightBase)d).PropertyChanged(PointLightBase.LinearAttenuationProperty);
		}

		// Token: 0x060046E6 RID: 18150 RVA: 0x001747C6 File Offset: 0x00172DC6
		private static void QuadraticAttenuationPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((PointLightBase)d).PropertyChanged(PointLightBase.QuadraticAttenuationProperty);
		}

		// Token: 0x17000F29 RID: 3881
		// (get) Token: 0x060046E7 RID: 18151 RVA: 0x001747D8 File Offset: 0x00172DD8
		// (set) Token: 0x060046E8 RID: 18152 RVA: 0x001747EA File Offset: 0x00172DEA
		public Point3D Position
		{
			get
			{
				return (Point3D)base.GetValue(PointLightBase.PositionProperty);
			}
			set
			{
				base.SetValueInternal(PointLightBase.PositionProperty, value);
			}
		}

		// Token: 0x17000F2A RID: 3882
		// (get) Token: 0x060046E9 RID: 18153 RVA: 0x001747FD File Offset: 0x00172DFD
		// (set) Token: 0x060046EA RID: 18154 RVA: 0x0017480F File Offset: 0x00172E0F
		public double Range
		{
			get
			{
				return (double)base.GetValue(PointLightBase.RangeProperty);
			}
			set
			{
				base.SetValueInternal(PointLightBase.RangeProperty, value);
			}
		}

		// Token: 0x17000F2B RID: 3883
		// (get) Token: 0x060046EB RID: 18155 RVA: 0x00174822 File Offset: 0x00172E22
		// (set) Token: 0x060046EC RID: 18156 RVA: 0x00174834 File Offset: 0x00172E34
		public double ConstantAttenuation
		{
			get
			{
				return (double)base.GetValue(PointLightBase.ConstantAttenuationProperty);
			}
			set
			{
				base.SetValueInternal(PointLightBase.ConstantAttenuationProperty, value);
			}
		}

		// Token: 0x17000F2C RID: 3884
		// (get) Token: 0x060046ED RID: 18157 RVA: 0x00174847 File Offset: 0x00172E47
		// (set) Token: 0x060046EE RID: 18158 RVA: 0x00174859 File Offset: 0x00172E59
		public double LinearAttenuation
		{
			get
			{
				return (double)base.GetValue(PointLightBase.LinearAttenuationProperty);
			}
			set
			{
				base.SetValueInternal(PointLightBase.LinearAttenuationProperty, value);
			}
		}

		// Token: 0x17000F2D RID: 3885
		// (get) Token: 0x060046EF RID: 18159 RVA: 0x0017486C File Offset: 0x00172E6C
		// (set) Token: 0x060046F0 RID: 18160 RVA: 0x0017487E File Offset: 0x00172E7E
		public double QuadraticAttenuation
		{
			get
			{
				return (double)base.GetValue(PointLightBase.QuadraticAttenuationProperty);
			}
			set
			{
				base.SetValueInternal(PointLightBase.QuadraticAttenuationProperty, value);
			}
		}

		// Token: 0x060046F1 RID: 18161 RVA: 0x00174894 File Offset: 0x00172E94
		static PointLightBase()
		{
			Type typeFromHandle = typeof(PointLightBase);
			PointLightBase.PositionProperty = Animatable.RegisterProperty("Position", typeof(Point3D), typeFromHandle, default(Point3D), new PropertyChangedCallback(PointLightBase.PositionPropertyChanged), null, true, null);
			PointLightBase.RangeProperty = Animatable.RegisterProperty("Range", typeof(double), typeFromHandle, double.PositiveInfinity, new PropertyChangedCallback(PointLightBase.RangePropertyChanged), null, true, null);
			PointLightBase.ConstantAttenuationProperty = Animatable.RegisterProperty("ConstantAttenuation", typeof(double), typeFromHandle, 1.0, new PropertyChangedCallback(PointLightBase.ConstantAttenuationPropertyChanged), null, true, null);
			PointLightBase.LinearAttenuationProperty = Animatable.RegisterProperty("LinearAttenuation", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(PointLightBase.LinearAttenuationPropertyChanged), null, true, null);
			PointLightBase.QuadraticAttenuationProperty = Animatable.RegisterProperty("QuadraticAttenuation", typeof(double), typeFromHandle, 0.0, new PropertyChangedCallback(PointLightBase.QuadraticAttenuationPropertyChanged), null, true, null);
		}

		// Token: 0x04002C6A RID: 11370
		public static readonly DependencyProperty PositionProperty;

		// Token: 0x04002C6B RID: 11371
		public static readonly DependencyProperty RangeProperty;

		// Token: 0x04002C6C RID: 11372
		public static readonly DependencyProperty ConstantAttenuationProperty;

		// Token: 0x04002C6D RID: 11373
		public static readonly DependencyProperty LinearAttenuationProperty;

		// Token: 0x04002C6E RID: 11374
		public static readonly DependencyProperty QuadraticAttenuationProperty;

		// Token: 0x04002C6F RID: 11375
		internal static Point3D s_Position;

		// Token: 0x04002C70 RID: 11376
		internal const double c_Range = double.PositiveInfinity;

		// Token: 0x04002C71 RID: 11377
		internal const double c_ConstantAttenuation = 1.0;

		// Token: 0x04002C72 RID: 11378
		internal const double c_LinearAttenuation = 0.0;

		// Token: 0x04002C73 RID: 11379
		internal const double c_QuadraticAttenuation = 0.0;
	}
}
