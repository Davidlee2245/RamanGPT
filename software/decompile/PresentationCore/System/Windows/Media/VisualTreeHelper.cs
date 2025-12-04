using System;
using System.Windows.Media.Effects;
using System.Windows.Media.Media3D;
using MS.Internal;
using MS.Internal.Media;
using MS.Internal.PresentationCore;

namespace System.Windows.Media
{
	// Token: 0x020000B8 RID: 184
	public static class VisualTreeHelper
	{
		// Token: 0x0600033A RID: 826 RVA: 0x0008C2BA File Offset: 0x0008A8BA
		private static void CheckVisualReferenceArgument(DependencyObject reference)
		{
			if (reference == null)
			{
				throw new ArgumentNullException("reference");
			}
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0008C2CA File Offset: 0x0008A8CA
		[FriendAccessAllowed]
		internal static bool IsVisualType(DependencyObject reference)
		{
			return reference is Visual || reference is Visual3D;
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0008C2E0 File Offset: 0x0008A8E0
		public static int GetChildrenCount(DependencyObject reference)
		{
			Visual visual;
			Visual3D visual3D;
			VisualTreeUtils.AsNonNullVisual(reference, out visual, out visual3D);
			if (visual3D != null)
			{
				return visual3D.InternalVisual2DOr3DChildrenCount;
			}
			return visual.InternalVisual2DOr3DChildrenCount;
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0008C308 File Offset: 0x0008A908
		public static DependencyObject GetChild(DependencyObject reference, int childIndex)
		{
			Visual visual;
			Visual3D visual3D;
			VisualTreeUtils.AsNonNullVisual(reference, out visual, out visual3D);
			if (visual3D != null)
			{
				return visual3D.InternalGet2DOr3DVisualChild(childIndex);
			}
			return visual.InternalGet2DOr3DVisualChild(childIndex);
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0008C331 File Offset: 0x0008A931
		public static DpiScale GetDpi(Visual visual)
		{
			return visual.GetDpi();
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0008C33C File Offset: 0x0008A93C
		public static void SetRootDpi(Visual visual, DpiScale dpiInfo)
		{
			if (dpiInfo == null)
			{
				throw new NullReferenceException("dpiInfo cannot be null");
			}
			if (visual.InternalVisualParent != null)
			{
				throw new InvalidOperationException("UpdateDPI should only be called on the root of a Visual tree");
			}
			DpiFlags dpiFlags = DpiUtil.UpdateDpiScalesAndGetIndex(dpiInfo.PixelsPerInchX, dpiInfo.PixelsPerInchY);
			visual.RecursiveSetDpiScaleVisualFlags(new DpiRecursiveChangeArgs(dpiFlags, visual.GetDpi(), dpiInfo));
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0008C398 File Offset: 0x0008A998
		public static DependencyObject GetParent(DependencyObject reference)
		{
			Visual visual;
			Visual3D visual3D;
			VisualTreeUtils.AsNonNullVisual(reference, out visual, out visual3D);
			if (visual3D != null)
			{
				return visual3D.InternalVisualParent;
			}
			return visual.InternalVisualParent;
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0008C3C0 File Offset: 0x0008A9C0
		[FriendAccessAllowed]
		internal static DependencyObject GetParentInternal(DependencyObject reference)
		{
			Visual visual;
			Visual3D visual3D;
			VisualTreeUtils.AsVisualInternal(reference, out visual, out visual3D);
			if (visual != null)
			{
				return visual.InternalVisualParent;
			}
			if (visual3D != null)
			{
				return visual3D.InternalVisualParent;
			}
			return null;
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0008C3F0 File Offset: 0x0008A9F0
		internal static Visual GetContainingVisual2D(DependencyObject reference)
		{
			Visual visual = null;
			while (reference != null)
			{
				visual = (reference as Visual);
				if (visual != null)
				{
					break;
				}
				reference = VisualTreeHelper.GetParent(reference);
			}
			return visual;
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0008C418 File Offset: 0x0008AA18
		internal static Visual3D GetContainingVisual3D(DependencyObject reference)
		{
			Visual3D visual3D = null;
			while (reference != null)
			{
				visual3D = (reference as Visual3D);
				if (visual3D != null)
				{
					break;
				}
				reference = VisualTreeHelper.GetParent(reference);
			}
			return visual3D;
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0008C440 File Offset: 0x0008AA40
		internal static bool IsAncestorOf(DependencyObject reference, DependencyObject descendant)
		{
			Visual visual;
			Visual3D visual3D;
			VisualTreeUtils.AsNonNullVisual(reference, out visual, out visual3D);
			if (visual3D != null)
			{
				return visual3D.IsAncestorOf(descendant);
			}
			return visual.IsAncestorOf(descendant);
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0008C46C File Offset: 0x0008AA6C
		internal static bool IsAncestorOf(DependencyObject ancestor, DependencyObject descendant, Type stopType)
		{
			if (ancestor == null)
			{
				throw new ArgumentNullException("ancestor");
			}
			if (descendant == null)
			{
				throw new ArgumentNullException("descendant");
			}
			VisualTreeUtils.EnsureVisual(ancestor);
			VisualTreeUtils.EnsureVisual(descendant);
			DependencyObject dependencyObject = descendant;
			while (dependencyObject != null && dependencyObject != ancestor && !stopType.IsInstanceOfType(dependencyObject))
			{
				Visual visual;
				Visual3D visual3D;
				if ((visual = (dependencyObject as Visual)) != null)
				{
					dependencyObject = visual.InternalVisualParent;
				}
				else if ((visual3D = (dependencyObject as Visual3D)) != null)
				{
					dependencyObject = visual3D.InternalVisualParent;
				}
				else
				{
					dependencyObject = null;
				}
			}
			return dependencyObject == ancestor;
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0008C4E4 File Offset: 0x0008AAE4
		internal static DependencyObject FindCommonAncestor(DependencyObject reference, DependencyObject otherVisual)
		{
			Visual visual;
			Visual3D visual3D;
			VisualTreeUtils.AsNonNullVisual(reference, out visual, out visual3D);
			if (visual3D != null)
			{
				return visual3D.FindCommonVisualAncestor(otherVisual);
			}
			return visual.FindCommonVisualAncestor(otherVisual);
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0008C50D File Offset: 0x0008AB0D
		public static Geometry GetClip(Visual reference)
		{
			VisualTreeHelper.CheckVisualReferenceArgument(reference);
			return reference.VisualClip;
		}

		// Token: 0x06000348 RID: 840 RVA: 0x0008C51B File Offset: 0x0008AB1B
		public static double GetOpacity(Visual reference)
		{
			VisualTreeHelper.CheckVisualReferenceArgument(reference);
			return reference.VisualOpacity;
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0008C529 File Offset: 0x0008AB29
		public static Brush GetOpacityMask(Visual reference)
		{
			VisualTreeHelper.CheckVisualReferenceArgument(reference);
			return reference.VisualOpacityMask;
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0008C537 File Offset: 0x0008AB37
		public static Vector GetOffset(Visual reference)
		{
			VisualTreeHelper.CheckVisualReferenceArgument(reference);
			return reference.VisualOffset;
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0008C545 File Offset: 0x0008AB45
		public static Transform GetTransform(Visual reference)
		{
			VisualTreeHelper.CheckVisualReferenceArgument(reference);
			return reference.VisualTransform;
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0008C553 File Offset: 0x0008AB53
		public static DoubleCollection GetXSnappingGuidelines(Visual reference)
		{
			VisualTreeHelper.CheckVisualReferenceArgument(reference);
			return reference.VisualXSnappingGuidelines;
		}

		// Token: 0x0600034D RID: 845 RVA: 0x0008C561 File Offset: 0x0008AB61
		public static DoubleCollection GetYSnappingGuidelines(Visual reference)
		{
			VisualTreeHelper.CheckVisualReferenceArgument(reference);
			return reference.VisualYSnappingGuidelines;
		}

		// Token: 0x0600034E RID: 846 RVA: 0x0008C56F File Offset: 0x0008AB6F
		public static DrawingGroup GetDrawing(Visual reference)
		{
			VisualTreeHelper.CheckVisualReferenceArgument(reference);
			return reference.GetDrawing();
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0008C57D File Offset: 0x0008AB7D
		public static Rect GetContentBounds(Visual reference)
		{
			VisualTreeHelper.CheckVisualReferenceArgument(reference);
			return reference.VisualContentBounds;
		}

		// Token: 0x06000350 RID: 848 RVA: 0x0008C58B File Offset: 0x0008AB8B
		public static Rect3D GetContentBounds(Visual3D reference)
		{
			VisualTreeHelper.CheckVisualReferenceArgument(reference);
			return reference.VisualContentBounds;
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0008C599 File Offset: 0x0008AB99
		public static Rect GetDescendantBounds(Visual reference)
		{
			VisualTreeHelper.CheckVisualReferenceArgument(reference);
			return reference.VisualDescendantBounds;
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0008C5A7 File Offset: 0x0008ABA7
		public static Rect3D GetDescendantBounds(Visual3D reference)
		{
			VisualTreeHelper.CheckVisualReferenceArgument(reference);
			return reference.VisualDescendantBounds;
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0008C5B5 File Offset: 0x0008ABB5
		public static BitmapEffect GetBitmapEffect(Visual reference)
		{
			VisualTreeHelper.CheckVisualReferenceArgument(reference);
			return reference.VisualBitmapEffect;
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0008C5C3 File Offset: 0x0008ABC3
		public static BitmapEffectInput GetBitmapEffectInput(Visual reference)
		{
			VisualTreeHelper.CheckVisualReferenceArgument(reference);
			return reference.VisualBitmapEffectInput;
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0008C5D1 File Offset: 0x0008ABD1
		public static Effect GetEffect(Visual reference)
		{
			VisualTreeHelper.CheckVisualReferenceArgument(reference);
			return reference.VisualEffect;
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0008C5DF File Offset: 0x0008ABDF
		public static CacheMode GetCacheMode(Visual reference)
		{
			VisualTreeHelper.CheckVisualReferenceArgument(reference);
			return reference.VisualCacheMode;
		}

		// Token: 0x06000357 RID: 855 RVA: 0x0008C5ED File Offset: 0x0008ABED
		public static EdgeMode GetEdgeMode(Visual reference)
		{
			VisualTreeHelper.CheckVisualReferenceArgument(reference);
			return reference.VisualEdgeMode;
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0008C5FB File Offset: 0x0008ABFB
		public static HitTestResult HitTest(Visual reference, Point point)
		{
			return VisualTreeHelper.HitTest(reference, point, true);
		}

		// Token: 0x06000359 RID: 857 RVA: 0x0008C605 File Offset: 0x0008AC05
		[FriendAccessAllowed]
		internal static HitTestResult HitTest(Visual reference, Point point, bool include2DOn3D)
		{
			VisualTreeHelper.CheckVisualReferenceArgument(reference);
			return reference.HitTest(point, include2DOn3D);
		}

		// Token: 0x0600035A RID: 858 RVA: 0x0008C615 File Offset: 0x0008AC15
		public static void HitTest(Visual reference, HitTestFilterCallback filterCallback, HitTestResultCallback resultCallback, HitTestParameters hitTestParameters)
		{
			VisualTreeHelper.CheckVisualReferenceArgument(reference);
			reference.HitTest(filterCallback, resultCallback, hitTestParameters);
		}

		// Token: 0x0600035B RID: 859 RVA: 0x0008C626 File Offset: 0x0008AC26
		public static void HitTest(Visual3D reference, HitTestFilterCallback filterCallback, HitTestResultCallback resultCallback, HitTestParameters3D hitTestParameters)
		{
			VisualTreeHelper.CheckVisualReferenceArgument(reference);
			reference.HitTest(filterCallback, resultCallback, hitTestParameters);
		}
	}
}
