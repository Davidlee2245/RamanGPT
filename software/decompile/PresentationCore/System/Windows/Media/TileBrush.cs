using System;
using System.Windows.Media.Animation;
using System.Windows.Media.Composition;
using MS.Win32.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x0200061E RID: 1566
	public abstract class TileBrush : Brush
	{
		// Token: 0x06003DCB RID: 15819
		protected abstract void GetContentBounds(out Rect contentBounds);

		// Token: 0x06003DCC RID: 15820 RVA: 0x00159B9C File Offset: 0x0015819C
		internal unsafe void GetTileBrushMapping(Rect shapeFillBounds, out Matrix tileBrushMapping)
		{
			Rect empty = Rect.Empty;
			BrushMappingMode viewboxUnits = this.ViewboxUnits;
			bool flag = false;
			tileBrushMapping = Matrix.Identity;
			if (viewboxUnits == BrushMappingMode.RelativeToBoundingBox)
			{
				this.GetContentBounds(out empty);
				if (empty == Rect.Empty)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				Rect viewport = this.Viewport;
				Rect viewbox = this.Viewbox;
				Matrix matrix;
				Transform.GetTransformValue(base.Transform, out matrix);
				Matrix matrix2;
				Transform.GetTransformValue(base.RelativeTransform, out matrix2);
				D3DMATRIX d3DMATRIX;
				MILUtilities.ConvertToD3DMATRIX(&matrix, &d3DMATRIX);
				D3DMATRIX d3DMATRIX2;
				MILUtilities.ConvertToD3DMATRIX(&matrix2, &d3DMATRIX2);
				D3DMATRIX d3DMATRIX3;
				int num;
				UnsafeNativeMethods.MilCoreApi.MilUtility_GetTileBrushMapping(&d3DMATRIX, &d3DMATRIX2, this.Stretch, this.AlignmentX, this.AlignmentY, this.ViewportUnits, viewboxUnits, &shapeFillBounds, &empty, ref viewport, ref viewbox, out d3DMATRIX3, out num);
				if (num == 0)
				{
					Matrix matrix3;
					MILUtilities.ConvertFromD3DMATRIX(&d3DMATRIX3, &matrix3);
					tileBrushMapping = matrix3;
				}
			}
		}

		// Token: 0x06003DCD RID: 15821 RVA: 0x00159C71 File Offset: 0x00158271
		public new TileBrush Clone()
		{
			return (TileBrush)base.Clone();
		}

		// Token: 0x06003DCE RID: 15822 RVA: 0x00159C7E File Offset: 0x0015827E
		public new TileBrush CloneCurrentValue()
		{
			return (TileBrush)base.CloneCurrentValue();
		}

		// Token: 0x06003DCF RID: 15823 RVA: 0x00159C8B File Offset: 0x0015828B
		private static void ViewportUnitsPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((TileBrush)d).PropertyChanged(TileBrush.ViewportUnitsProperty);
		}

		// Token: 0x06003DD0 RID: 15824 RVA: 0x00159C9D File Offset: 0x0015829D
		private static void ViewboxUnitsPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((TileBrush)d).PropertyChanged(TileBrush.ViewboxUnitsProperty);
		}

		// Token: 0x06003DD1 RID: 15825 RVA: 0x00159CAF File Offset: 0x001582AF
		private static void ViewportPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((TileBrush)d).PropertyChanged(TileBrush.ViewportProperty);
		}

		// Token: 0x06003DD2 RID: 15826 RVA: 0x00159CC1 File Offset: 0x001582C1
		private static void ViewboxPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((TileBrush)d).PropertyChanged(TileBrush.ViewboxProperty);
		}

		// Token: 0x06003DD3 RID: 15827 RVA: 0x00159CD3 File Offset: 0x001582D3
		private static void StretchPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((TileBrush)d).PropertyChanged(TileBrush.StretchProperty);
		}

		// Token: 0x06003DD4 RID: 15828 RVA: 0x00159CE5 File Offset: 0x001582E5
		private static void TileModePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((TileBrush)d).PropertyChanged(TileBrush.TileModeProperty);
		}

		// Token: 0x06003DD5 RID: 15829 RVA: 0x00159CF7 File Offset: 0x001582F7
		private static void AlignmentXPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((TileBrush)d).PropertyChanged(TileBrush.AlignmentXProperty);
		}

		// Token: 0x06003DD6 RID: 15830 RVA: 0x00159D09 File Offset: 0x00158309
		private static void AlignmentYPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((TileBrush)d).PropertyChanged(TileBrush.AlignmentYProperty);
		}

		// Token: 0x06003DD7 RID: 15831 RVA: 0x00159D1B File Offset: 0x0015831B
		private static void CachingHintPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((TileBrush)d).PropertyChanged(RenderOptions.CachingHintProperty);
		}

		// Token: 0x06003DD8 RID: 15832 RVA: 0x00159D2D File Offset: 0x0015832D
		private static void CacheInvalidationThresholdMinimumPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((TileBrush)d).PropertyChanged(RenderOptions.CacheInvalidationThresholdMinimumProperty);
		}

		// Token: 0x06003DD9 RID: 15833 RVA: 0x00159D3F File Offset: 0x0015833F
		private static void CacheInvalidationThresholdMaximumPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			((TileBrush)d).PropertyChanged(RenderOptions.CacheInvalidationThresholdMaximumProperty);
		}

		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x06003DDA RID: 15834 RVA: 0x00159D51 File Offset: 0x00158351
		// (set) Token: 0x06003DDB RID: 15835 RVA: 0x00159D63 File Offset: 0x00158363
		public BrushMappingMode ViewportUnits
		{
			get
			{
				return (BrushMappingMode)base.GetValue(TileBrush.ViewportUnitsProperty);
			}
			set
			{
				base.SetValueInternal(TileBrush.ViewportUnitsProperty, value);
			}
		}

		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x06003DDC RID: 15836 RVA: 0x00159D76 File Offset: 0x00158376
		// (set) Token: 0x06003DDD RID: 15837 RVA: 0x00159D88 File Offset: 0x00158388
		public BrushMappingMode ViewboxUnits
		{
			get
			{
				return (BrushMappingMode)base.GetValue(TileBrush.ViewboxUnitsProperty);
			}
			set
			{
				base.SetValueInternal(TileBrush.ViewboxUnitsProperty, value);
			}
		}

		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x06003DDE RID: 15838 RVA: 0x00159D9B File Offset: 0x0015839B
		// (set) Token: 0x06003DDF RID: 15839 RVA: 0x00159DAD File Offset: 0x001583AD
		public Rect Viewport
		{
			get
			{
				return (Rect)base.GetValue(TileBrush.ViewportProperty);
			}
			set
			{
				base.SetValueInternal(TileBrush.ViewportProperty, value);
			}
		}

		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x06003DE0 RID: 15840 RVA: 0x00159DC0 File Offset: 0x001583C0
		// (set) Token: 0x06003DE1 RID: 15841 RVA: 0x00159DD2 File Offset: 0x001583D2
		public Rect Viewbox
		{
			get
			{
				return (Rect)base.GetValue(TileBrush.ViewboxProperty);
			}
			set
			{
				base.SetValueInternal(TileBrush.ViewboxProperty, value);
			}
		}

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x06003DE2 RID: 15842 RVA: 0x00159DE5 File Offset: 0x001583E5
		// (set) Token: 0x06003DE3 RID: 15843 RVA: 0x00159DF7 File Offset: 0x001583F7
		public Stretch Stretch
		{
			get
			{
				return (Stretch)base.GetValue(TileBrush.StretchProperty);
			}
			set
			{
				base.SetValueInternal(TileBrush.StretchProperty, value);
			}
		}

		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x06003DE4 RID: 15844 RVA: 0x00159E0A File Offset: 0x0015840A
		// (set) Token: 0x06003DE5 RID: 15845 RVA: 0x00159E1C File Offset: 0x0015841C
		public TileMode TileMode
		{
			get
			{
				return (TileMode)base.GetValue(TileBrush.TileModeProperty);
			}
			set
			{
				base.SetValueInternal(TileBrush.TileModeProperty, value);
			}
		}

		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x06003DE6 RID: 15846 RVA: 0x00159E2F File Offset: 0x0015842F
		// (set) Token: 0x06003DE7 RID: 15847 RVA: 0x00159E41 File Offset: 0x00158441
		public AlignmentX AlignmentX
		{
			get
			{
				return (AlignmentX)base.GetValue(TileBrush.AlignmentXProperty);
			}
			set
			{
				base.SetValueInternal(TileBrush.AlignmentXProperty, value);
			}
		}

		// Token: 0x17000D9D RID: 3485
		// (get) Token: 0x06003DE8 RID: 15848 RVA: 0x00159E54 File Offset: 0x00158454
		// (set) Token: 0x06003DE9 RID: 15849 RVA: 0x00159E66 File Offset: 0x00158466
		public AlignmentY AlignmentY
		{
			get
			{
				return (AlignmentY)base.GetValue(TileBrush.AlignmentYProperty);
			}
			set
			{
				base.SetValueInternal(TileBrush.AlignmentYProperty, value);
			}
		}

		// Token: 0x06003DEA RID: 15850 RVA: 0x00159E7C File Offset: 0x0015847C
		static TileBrush()
		{
			RenderOptions.CachingHintProperty.OverrideMetadata(typeof(TileBrush), new UIPropertyMetadata(CachingHint.Unspecified, new PropertyChangedCallback(TileBrush.CachingHintPropertyChanged)));
			RenderOptions.CacheInvalidationThresholdMinimumProperty.OverrideMetadata(typeof(TileBrush), new UIPropertyMetadata(0.707, new PropertyChangedCallback(TileBrush.CacheInvalidationThresholdMinimumPropertyChanged)));
			RenderOptions.CacheInvalidationThresholdMaximumProperty.OverrideMetadata(typeof(TileBrush), new UIPropertyMetadata(1.414, new PropertyChangedCallback(TileBrush.CacheInvalidationThresholdMaximumPropertyChanged)));
			Type typeFromHandle = typeof(TileBrush);
			TileBrush.ViewportUnitsProperty = Animatable.RegisterProperty("ViewportUnits", typeof(BrushMappingMode), typeFromHandle, BrushMappingMode.RelativeToBoundingBox, new PropertyChangedCallback(TileBrush.ViewportUnitsPropertyChanged), new ValidateValueCallback(ValidateEnums.IsBrushMappingModeValid), false, null);
			TileBrush.ViewboxUnitsProperty = Animatable.RegisterProperty("ViewboxUnits", typeof(BrushMappingMode), typeFromHandle, BrushMappingMode.RelativeToBoundingBox, new PropertyChangedCallback(TileBrush.ViewboxUnitsPropertyChanged), new ValidateValueCallback(ValidateEnums.IsBrushMappingModeValid), false, null);
			TileBrush.ViewportProperty = Animatable.RegisterProperty("Viewport", typeof(Rect), typeFromHandle, new Rect(0.0, 0.0, 1.0, 1.0), new PropertyChangedCallback(TileBrush.ViewportPropertyChanged), null, true, null);
			TileBrush.ViewboxProperty = Animatable.RegisterProperty("Viewbox", typeof(Rect), typeFromHandle, new Rect(0.0, 0.0, 1.0, 1.0), new PropertyChangedCallback(TileBrush.ViewboxPropertyChanged), null, true, null);
			TileBrush.StretchProperty = Animatable.RegisterProperty("Stretch", typeof(Stretch), typeFromHandle, Stretch.Fill, new PropertyChangedCallback(TileBrush.StretchPropertyChanged), new ValidateValueCallback(ValidateEnums.IsStretchValid), false, null);
			TileBrush.TileModeProperty = Animatable.RegisterProperty("TileMode", typeof(TileMode), typeFromHandle, TileMode.None, new PropertyChangedCallback(TileBrush.TileModePropertyChanged), new ValidateValueCallback(ValidateEnums.IsTileModeValid), false, null);
			TileBrush.AlignmentXProperty = Animatable.RegisterProperty("AlignmentX", typeof(AlignmentX), typeFromHandle, AlignmentX.Center, new PropertyChangedCallback(TileBrush.AlignmentXPropertyChanged), new ValidateValueCallback(ValidateEnums.IsAlignmentXValid), false, null);
			TileBrush.AlignmentYProperty = Animatable.RegisterProperty("AlignmentY", typeof(AlignmentY), typeFromHandle, AlignmentY.Center, new PropertyChangedCallback(TileBrush.AlignmentYPropertyChanged), new ValidateValueCallback(ValidateEnums.IsAlignmentYValid), false, null);
		}

		// Token: 0x0400281D RID: 10269
		public static readonly DependencyProperty ViewportUnitsProperty;

		// Token: 0x0400281E RID: 10270
		public static readonly DependencyProperty ViewboxUnitsProperty;

		// Token: 0x0400281F RID: 10271
		public static readonly DependencyProperty ViewportProperty;

		// Token: 0x04002820 RID: 10272
		public static readonly DependencyProperty ViewboxProperty;

		// Token: 0x04002821 RID: 10273
		public static readonly DependencyProperty StretchProperty;

		// Token: 0x04002822 RID: 10274
		public static readonly DependencyProperty TileModeProperty;

		// Token: 0x04002823 RID: 10275
		public static readonly DependencyProperty AlignmentXProperty;

		// Token: 0x04002824 RID: 10276
		public static readonly DependencyProperty AlignmentYProperty;

		// Token: 0x04002825 RID: 10277
		internal const BrushMappingMode c_ViewportUnits = BrushMappingMode.RelativeToBoundingBox;

		// Token: 0x04002826 RID: 10278
		internal const BrushMappingMode c_ViewboxUnits = BrushMappingMode.RelativeToBoundingBox;

		// Token: 0x04002827 RID: 10279
		internal static Rect s_Viewport = new Rect(0.0, 0.0, 1.0, 1.0);

		// Token: 0x04002828 RID: 10280
		internal static Rect s_Viewbox = new Rect(0.0, 0.0, 1.0, 1.0);

		// Token: 0x04002829 RID: 10281
		internal const Stretch c_Stretch = Stretch.Fill;

		// Token: 0x0400282A RID: 10282
		internal const TileMode c_TileMode = TileMode.None;

		// Token: 0x0400282B RID: 10283
		internal const AlignmentX c_AlignmentX = AlignmentX.Center;

		// Token: 0x0400282C RID: 10284
		internal const AlignmentY c_AlignmentY = AlignmentY.Center;

		// Token: 0x0400282D RID: 10285
		internal const CachingHint c_CachingHint = CachingHint.Unspecified;

		// Token: 0x0400282E RID: 10286
		internal const double c_CacheInvalidationThresholdMinimum = 0.707;

		// Token: 0x0400282F RID: 10287
		internal const double c_CacheInvalidationThresholdMaximum = 1.414;
	}
}
