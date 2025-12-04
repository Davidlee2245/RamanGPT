using System;
using System.ComponentModel;
using System.Windows.Media.Effects;

namespace System.Windows.Media
{
	// Token: 0x0200054D RID: 1357
	public class ContainerVisual : Visual
	{
		// Token: 0x06003730 RID: 14128 RVA: 0x001477E7 File Offset: 0x00145DE7
		public ContainerVisual()
		{
			this._children = new VisualCollection(this);
		}

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x06003731 RID: 14129 RVA: 0x001477FB File Offset: 0x00145DFB
		public VisualCollection Children
		{
			get
			{
				base.VerifyAPIReadOnly();
				return this._children;
			}
		}

		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x06003732 RID: 14130 RVA: 0x000C4BE8 File Offset: 0x000C31E8
		public DependencyObject Parent
		{
			get
			{
				return base.VisualParent;
			}
		}

		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x06003733 RID: 14131 RVA: 0x000C4BF0 File Offset: 0x000C31F0
		// (set) Token: 0x06003734 RID: 14132 RVA: 0x000C4BF8 File Offset: 0x000C31F8
		public Geometry Clip
		{
			get
			{
				return base.VisualClip;
			}
			set
			{
				base.VisualClip = value;
			}
		}

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x06003735 RID: 14133 RVA: 0x000C4C01 File Offset: 0x000C3201
		// (set) Token: 0x06003736 RID: 14134 RVA: 0x000C4C09 File Offset: 0x000C3209
		public double Opacity
		{
			get
			{
				return base.VisualOpacity;
			}
			set
			{
				base.VisualOpacity = value;
			}
		}

		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x06003737 RID: 14135 RVA: 0x000C4C12 File Offset: 0x000C3212
		// (set) Token: 0x06003738 RID: 14136 RVA: 0x000C4C1A File Offset: 0x000C321A
		public Brush OpacityMask
		{
			get
			{
				return base.VisualOpacityMask;
			}
			set
			{
				base.VisualOpacityMask = value;
			}
		}

		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x06003739 RID: 14137 RVA: 0x00147809 File Offset: 0x00145E09
		// (set) Token: 0x0600373A RID: 14138 RVA: 0x00147811 File Offset: 0x00145E11
		public CacheMode CacheMode
		{
			get
			{
				return base.VisualCacheMode;
			}
			set
			{
				base.VisualCacheMode = value;
			}
		}

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x0600373B RID: 14139 RVA: 0x000C4C23 File Offset: 0x000C3223
		// (set) Token: 0x0600373C RID: 14140 RVA: 0x000C4C2B File Offset: 0x000C322B
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		public BitmapEffect BitmapEffect
		{
			get
			{
				return base.VisualBitmapEffect;
			}
			set
			{
				base.VisualBitmapEffect = value;
			}
		}

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x0600373D RID: 14141 RVA: 0x000C4C34 File Offset: 0x000C3234
		// (set) Token: 0x0600373E RID: 14142 RVA: 0x0009A160 File Offset: 0x00098760
		[Obsolete("BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.")]
		public BitmapEffectInput BitmapEffectInput
		{
			get
			{
				return base.VisualBitmapEffectInput;
			}
			set
			{
				base.VisualBitmapEffectInput = value;
			}
		}

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x0600373F RID: 14143 RVA: 0x0014781A File Offset: 0x00145E1A
		// (set) Token: 0x06003740 RID: 14144 RVA: 0x00147822 File Offset: 0x00145E22
		public Effect Effect
		{
			get
			{
				return base.VisualEffect;
			}
			set
			{
				base.VisualEffect = value;
			}
		}

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x06003741 RID: 14145 RVA: 0x0014782B File Offset: 0x00145E2B
		// (set) Token: 0x06003742 RID: 14146 RVA: 0x00147833 File Offset: 0x00145E33
		[DefaultValue(null)]
		public DoubleCollection XSnappingGuidelines
		{
			get
			{
				return base.VisualXSnappingGuidelines;
			}
			set
			{
				base.VisualXSnappingGuidelines = value;
			}
		}

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x06003743 RID: 14147 RVA: 0x0014783C File Offset: 0x00145E3C
		// (set) Token: 0x06003744 RID: 14148 RVA: 0x00147844 File Offset: 0x00145E44
		[DefaultValue(null)]
		public DoubleCollection YSnappingGuidelines
		{
			get
			{
				return base.VisualYSnappingGuidelines;
			}
			set
			{
				base.VisualYSnappingGuidelines = value;
			}
		}

		// Token: 0x06003745 RID: 14149 RVA: 0x000C4C3C File Offset: 0x000C323C
		public new HitTestResult HitTest(Point point)
		{
			return base.HitTest(point);
		}

		// Token: 0x06003746 RID: 14150 RVA: 0x000C4C45 File Offset: 0x000C3245
		public new void HitTest(HitTestFilterCallback filterCallback, HitTestResultCallback resultCallback, HitTestParameters hitTestParameters)
		{
			base.HitTest(filterCallback, resultCallback, hitTestParameters);
		}

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x06003747 RID: 14151 RVA: 0x000C4C50 File Offset: 0x000C3250
		public Rect ContentBounds
		{
			get
			{
				return base.VisualContentBounds;
			}
		}

		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x06003748 RID: 14152 RVA: 0x000C4C58 File Offset: 0x000C3258
		// (set) Token: 0x06003749 RID: 14153 RVA: 0x0008A826 File Offset: 0x00088E26
		public Transform Transform
		{
			get
			{
				return base.VisualTransform;
			}
			set
			{
				base.VisualTransform = value;
			}
		}

		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x0600374A RID: 14154 RVA: 0x000C4C60 File Offset: 0x000C3260
		// (set) Token: 0x0600374B RID: 14155 RVA: 0x0008A81D File Offset: 0x00088E1D
		public Vector Offset
		{
			get
			{
				return base.VisualOffset;
			}
			set
			{
				base.VisualOffset = value;
			}
		}

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x0600374C RID: 14156 RVA: 0x000C4C68 File Offset: 0x000C3268
		public Rect DescendantBounds
		{
			get
			{
				return base.VisualDescendantBounds;
			}
		}

		// Token: 0x0600374D RID: 14157 RVA: 0x0014784D File Offset: 0x00145E4D
		protected sealed override Visual GetVisualChild(int index)
		{
			return this._children[index];
		}

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x0600374E RID: 14158 RVA: 0x0014785B File Offset: 0x00145E5B
		protected sealed override int VisualChildrenCount
		{
			get
			{
				return this._children.Count;
			}
		}

		// Token: 0x040023FF RID: 9215
		private readonly VisualCollection _children;
	}
}
