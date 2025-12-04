using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using MS.Internal.PresentationCore;

namespace MS.Internal.Media
{
	// Token: 0x020001E4 RID: 484
	internal static class VisualTreeUtils
	{
		// Token: 0x060017BA RID: 6074 RVA: 0x000CA3E0 File Offset: 0x000C89E0
		internal static void PropagateFlags(DependencyObject element, VisualFlags flags, VisualProxyFlags proxyFlags)
		{
			Visual visual;
			Visual3D e;
			VisualTreeUtils.AsVisualInternal(element, out visual, out e);
			if (visual != null)
			{
				Visual.PropagateFlags(visual, flags, proxyFlags);
				return;
			}
			Visual3D.PropagateFlags(e, flags, proxyFlags);
		}

		// Token: 0x060017BB RID: 6075 RVA: 0x000CA40C File Offset: 0x000C8A0C
		internal static void SetFlagsToRoot(DependencyObject element, bool value, VisualFlags flags)
		{
			Visual visual;
			Visual3D visual3D;
			VisualTreeUtils.AsVisualInternal(element, out visual, out visual3D);
			if (visual != null)
			{
				visual.SetFlagsToRoot(value, flags);
				return;
			}
			if (visual3D != null)
			{
				visual3D.SetFlagsToRoot(value, flags);
			}
		}

		// Token: 0x060017BC RID: 6076 RVA: 0x000CA43C File Offset: 0x000C8A3C
		internal static DependencyObject FindFirstAncestorWithFlagsAnd(DependencyObject element, VisualFlags flags)
		{
			Visual visual;
			Visual3D visual3D;
			VisualTreeUtils.AsVisualInternal(element, out visual, out visual3D);
			if (visual != null)
			{
				return visual.FindFirstAncestorWithFlagsAnd(flags);
			}
			if (visual3D != null)
			{
				return visual3D.FindFirstAncestorWithFlagsAnd(flags);
			}
			return null;
		}

		// Token: 0x060017BD RID: 6077 RVA: 0x000CA46C File Offset: 0x000C8A6C
		internal static PointHitTestResult AsNearestPointHitTestResult(HitTestResult result)
		{
			if (result == null)
			{
				return null;
			}
			PointHitTestResult pointHitTestResult = result as PointHitTestResult;
			if (pointHitTestResult != null)
			{
				return pointHitTestResult;
			}
			RayHitTestResult rayHitTestResult = result as RayHitTestResult;
			if (rayHitTestResult == null)
			{
				return null;
			}
			Visual3D visual3D = rayHitTestResult.VisualHit;
			Matrix3D identity = Matrix3D.Identity;
			for (;;)
			{
				if (visual3D.Transform != null)
				{
					identity.Append(visual3D.Transform.Value);
				}
				Visual3D visual3D2 = visual3D.InternalVisualParent as Visual3D;
				if (visual3D2 == null)
				{
					break;
				}
				visual3D = visual3D2;
			}
			Viewport3DVisual viewport3DVisual = visual3D.InternalVisualParent as Viewport3DVisual;
			if (viewport3DVisual != null)
			{
				Point4D point = (Point4D)rayHitTestResult.PointHit * identity;
				Point pointHit = viewport3DVisual.WorldToViewport(point);
				return new PointHitTestResult(viewport3DVisual, pointHit);
			}
			return null;
		}

		// Token: 0x060017BE RID: 6078 RVA: 0x000CA50D File Offset: 0x000C8B0D
		internal static void EnsureNonNullVisual(DependencyObject element)
		{
			VisualTreeUtils.EnsureVisual(element, false);
		}

		// Token: 0x060017BF RID: 6079 RVA: 0x000CA516 File Offset: 0x000C8B16
		internal static void EnsureVisual(DependencyObject element)
		{
			VisualTreeUtils.EnsureVisual(element, true);
		}

		// Token: 0x060017C0 RID: 6080 RVA: 0x000CA51F File Offset: 0x000C8B1F
		private static void EnsureVisual(DependencyObject element, bool allowNull)
		{
			if (element == null)
			{
				if (!allowNull)
				{
					throw new ArgumentNullException("element");
				}
				return;
			}
			else
			{
				if (!(element is Visual) && !(element is Visual3D))
				{
					throw new ArgumentException(SR.Get("Visual_NotAVisual"));
				}
				element.VerifyAccess();
				return;
			}
		}

		// Token: 0x060017C1 RID: 6081 RVA: 0x000CA559 File Offset: 0x000C8B59
		internal static void AsNonNullVisual(DependencyObject element, out Visual visual, out Visual3D visual3D)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			VisualTreeUtils.AsVisual(element, out visual, out visual3D);
		}

		// Token: 0x060017C2 RID: 6082 RVA: 0x000CA574 File Offset: 0x000C8B74
		internal static void AsVisual(DependencyObject element, out Visual visual, out Visual3D visual3D)
		{
			bool flag = VisualTreeUtils.AsVisualHelper(element, out visual, out visual3D);
			if (element != null)
			{
				if (!flag)
				{
					throw new InvalidOperationException(SR.Get("Visual_NotAVisual", new object[]
					{
						element.GetType()
					}));
				}
				element.VerifyAccess();
			}
		}

		// Token: 0x060017C3 RID: 6083 RVA: 0x000CA5B5 File Offset: 0x000C8BB5
		internal static bool AsVisualInternal(DependencyObject element, out Visual visual, out Visual3D visual3D)
		{
			bool flag = VisualTreeUtils.AsVisualHelper(element, out visual, out visual3D);
			if (!flag)
			{
			}
			return flag;
		}

		// Token: 0x060017C4 RID: 6084 RVA: 0x000CA5C4 File Offset: 0x000C8BC4
		private static bool AsVisualHelper(DependencyObject element, out Visual visual, out Visual3D visual3D)
		{
			Visual visual2 = element as Visual;
			if (visual2 != null)
			{
				visual = visual2;
				visual3D = null;
				return true;
			}
			Visual3D visual3D2 = element as Visual3D;
			if (visual3D2 != null)
			{
				visual = null;
				visual3D = visual3D2;
				return true;
			}
			visual = null;
			visual3D = null;
			return false;
		}

		// Token: 0x04000E7A RID: 3706
		public const string BitmapEffectObsoleteMessage = "BitmapEffects are deprecated and no longer function.  Consider using Effects where appropriate instead.";
	}
}
