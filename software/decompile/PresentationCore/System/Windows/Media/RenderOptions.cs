using System;
using System.ComponentModel;
using System.Windows.Interop;
using MS.Win32.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x020003EF RID: 1007
	public static class RenderOptions
	{
		// Token: 0x060029FD RID: 10749 RVA: 0x0011751D File Offset: 0x00115B1D
		[AttachedPropertyBrowsableForType(typeof(DependencyObject))]
		public static EdgeMode GetEdgeMode(DependencyObject target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			return (EdgeMode)target.GetValue(RenderOptions.EdgeModeProperty);
		}

		// Token: 0x060029FE RID: 10750 RVA: 0x0011753D File Offset: 0x00115B3D
		public static void SetEdgeMode(DependencyObject target, EdgeMode edgeMode)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			target.SetValue(RenderOptions.EdgeModeProperty, edgeMode);
		}

		// Token: 0x060029FF RID: 10751 RVA: 0x0011755E File Offset: 0x00115B5E
		[AttachedPropertyBrowsableForType(typeof(DependencyObject))]
		public static BitmapScalingMode GetBitmapScalingMode(DependencyObject target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			return (BitmapScalingMode)target.GetValue(RenderOptions.BitmapScalingModeProperty);
		}

		// Token: 0x06002A00 RID: 10752 RVA: 0x0011757E File Offset: 0x00115B7E
		public static void SetBitmapScalingMode(DependencyObject target, BitmapScalingMode bitmapScalingMode)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			target.SetValue(RenderOptions.BitmapScalingModeProperty, bitmapScalingMode);
		}

		// Token: 0x06002A01 RID: 10753 RVA: 0x0011759F File Offset: 0x00115B9F
		[AttachedPropertyBrowsableForType(typeof(DependencyObject))]
		public static ClearTypeHint GetClearTypeHint(DependencyObject target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			return (ClearTypeHint)target.GetValue(RenderOptions.ClearTypeHintProperty);
		}

		// Token: 0x06002A02 RID: 10754 RVA: 0x001175BF File Offset: 0x00115BBF
		public static void SetClearTypeHint(DependencyObject target, ClearTypeHint clearTypeHint)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			target.SetValue(RenderOptions.ClearTypeHintProperty, clearTypeHint);
		}

		// Token: 0x06002A03 RID: 10755 RVA: 0x001175E0 File Offset: 0x00115BE0
		[AttachedPropertyBrowsableForType(typeof(TileBrush))]
		public static CachingHint GetCachingHint(DependencyObject target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			return (CachingHint)target.GetValue(RenderOptions.CachingHintProperty);
		}

		// Token: 0x06002A04 RID: 10756 RVA: 0x00117600 File Offset: 0x00115C00
		public static void SetCachingHint(DependencyObject target, CachingHint cachingHint)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			target.SetValue(RenderOptions.CachingHintProperty, cachingHint);
		}

		// Token: 0x06002A05 RID: 10757 RVA: 0x00117621 File Offset: 0x00115C21
		[AttachedPropertyBrowsableForType(typeof(TileBrush))]
		public static double GetCacheInvalidationThresholdMinimum(DependencyObject target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			return (double)target.GetValue(RenderOptions.CacheInvalidationThresholdMinimumProperty);
		}

		// Token: 0x06002A06 RID: 10758 RVA: 0x00117641 File Offset: 0x00115C41
		public static void SetCacheInvalidationThresholdMinimum(DependencyObject target, double cacheInvalidationThresholdMinimum)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			target.SetValue(RenderOptions.CacheInvalidationThresholdMinimumProperty, cacheInvalidationThresholdMinimum);
		}

		// Token: 0x06002A07 RID: 10759 RVA: 0x00117662 File Offset: 0x00115C62
		[AttachedPropertyBrowsableForType(typeof(TileBrush))]
		public static double GetCacheInvalidationThresholdMaximum(DependencyObject target)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			return (double)target.GetValue(RenderOptions.CacheInvalidationThresholdMaximumProperty);
		}

		// Token: 0x06002A08 RID: 10760 RVA: 0x00117682 File Offset: 0x00115C82
		public static void SetCacheInvalidationThresholdMaximum(DependencyObject target, double cacheInvalidationThresholdMaximum)
		{
			if (target == null)
			{
				throw new ArgumentNullException("target");
			}
			target.SetValue(RenderOptions.CacheInvalidationThresholdMaximumProperty, cacheInvalidationThresholdMaximum);
		}

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x06002A09 RID: 10761 RVA: 0x001176A3 File Offset: 0x00115CA3
		// (set) Token: 0x06002A0A RID: 10762 RVA: 0x001176AF File Offset: 0x00115CAF
		public static RenderMode ProcessRenderMode
		{
			get
			{
				if (!UnsafeNativeMethods.MilCoreApi.RenderOptions_IsSoftwareRenderingForcedForProcess())
				{
					return RenderMode.Default;
				}
				return RenderMode.SoftwareOnly;
			}
			set
			{
				if (value != RenderMode.Default && value != RenderMode.SoftwareOnly)
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(RenderMode));
				}
				UnsafeNativeMethods.MilCoreApi.RenderOptions_ForceSoftwareRenderingModeForProcess(value == RenderMode.SoftwareOnly);
			}
		}

		// Token: 0x04001D47 RID: 7495
		public static readonly DependencyProperty EdgeModeProperty = DependencyProperty.RegisterAttached("EdgeMode", typeof(EdgeMode), typeof(RenderOptions), new UIPropertyMetadata(EdgeMode.Unspecified), new ValidateValueCallback(ValidateEnums.IsEdgeModeValid));

		// Token: 0x04001D48 RID: 7496
		public static readonly DependencyProperty BitmapScalingModeProperty = DependencyProperty.RegisterAttached("BitmapScalingMode", typeof(BitmapScalingMode), typeof(RenderOptions), new UIPropertyMetadata(BitmapScalingMode.Unspecified), new ValidateValueCallback(ValidateEnums.IsBitmapScalingModeValid));

		// Token: 0x04001D49 RID: 7497
		public static readonly DependencyProperty ClearTypeHintProperty = DependencyProperty.RegisterAttached("ClearTypeHint", typeof(ClearTypeHint), typeof(RenderOptions), new UIPropertyMetadata(ClearTypeHint.Auto), new ValidateValueCallback(ValidateEnums.IsClearTypeHintValid));

		// Token: 0x04001D4A RID: 7498
		public static readonly DependencyProperty CachingHintProperty = DependencyProperty.RegisterAttached("CachingHint", typeof(CachingHint), typeof(RenderOptions), new UIPropertyMetadata(CachingHint.Unspecified), new ValidateValueCallback(ValidateEnums.IsCachingHintValid));

		// Token: 0x04001D4B RID: 7499
		public static readonly DependencyProperty CacheInvalidationThresholdMinimumProperty = DependencyProperty.RegisterAttached("CacheInvalidationThresholdMinimum", typeof(double), typeof(RenderOptions), new UIPropertyMetadata(0.707), null);

		// Token: 0x04001D4C RID: 7500
		public static readonly DependencyProperty CacheInvalidationThresholdMaximumProperty = DependencyProperty.RegisterAttached("CacheInvalidationThresholdMaximum", typeof(double), typeof(RenderOptions), new UIPropertyMetadata(1.414), null);
	}
}
