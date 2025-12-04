using System;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using MS.Internal;

namespace System.Windows.Input
{
	// Token: 0x020000DD RID: 221
	internal static class InputElement
	{
		// Token: 0x0600068A RID: 1674 RVA: 0x00093E10 File Offset: 0x00092410
		internal static bool IsValid(IInputElement e)
		{
			return InputElement.IsValid(e as DependencyObject);
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x00093E1D File Offset: 0x0009241D
		internal static bool IsValid(DependencyObject o)
		{
			return InputElement.IsUIElement(o) || InputElement.IsContentElement(o) || InputElement.IsUIElement3D(o);
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x00093E37 File Offset: 0x00092437
		internal static bool IsUIElement(DependencyObject o)
		{
			return InputElement.UIElementType.IsInstanceOfType(o);
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x00093E44 File Offset: 0x00092444
		internal static bool IsUIElement3D(DependencyObject o)
		{
			return InputElement.UIElement3DType.IsInstanceOfType(o);
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x00093E51 File Offset: 0x00092451
		internal static bool IsContentElement(DependencyObject o)
		{
			return InputElement.ContentElementType.IsInstanceOfType(o);
		}

		// Token: 0x0600068F RID: 1679 RVA: 0x00093E60 File Offset: 0x00092460
		internal static DependencyObject GetContainingUIElement(DependencyObject o, bool onlyTraverse2D)
		{
			DependencyObject result = null;
			if (o != null)
			{
				Visual reference;
				Visual3D reference2;
				if (InputElement.IsUIElement(o))
				{
					result = o;
				}
				else if (InputElement.IsUIElement3D(o) && !onlyTraverse2D)
				{
					result = o;
				}
				else if (InputElement.IsContentElement(o))
				{
					DependencyObject dependencyObject = ContentOperations.GetParent((ContentElement)o);
					if (dependencyObject != null)
					{
						result = InputElement.GetContainingUIElement(dependencyObject, onlyTraverse2D);
					}
					else
					{
						dependencyObject = ((ContentElement)o).GetUIParentCore();
						if (dependencyObject != null)
						{
							result = InputElement.GetContainingUIElement(dependencyObject, onlyTraverse2D);
						}
					}
				}
				else if ((reference = (o as Visual)) != null)
				{
					DependencyObject parent = VisualTreeHelper.GetParent(reference);
					if (parent != null)
					{
						result = InputElement.GetContainingUIElement(parent, onlyTraverse2D);
					}
				}
				else if (!onlyTraverse2D && (reference2 = (o as Visual3D)) != null)
				{
					DependencyObject parent2 = VisualTreeHelper.GetParent(reference2);
					if (parent2 != null)
					{
						result = InputElement.GetContainingUIElement(parent2, onlyTraverse2D);
					}
				}
			}
			return result;
		}

		// Token: 0x06000690 RID: 1680 RVA: 0x00093F11 File Offset: 0x00092511
		internal static DependencyObject GetContainingUIElement(DependencyObject o)
		{
			return InputElement.GetContainingUIElement(o, false);
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x00093F1C File Offset: 0x0009251C
		internal static IInputElement GetContainingInputElement(DependencyObject o, bool onlyTraverse2D)
		{
			IInputElement result = null;
			if (o != null)
			{
				Visual reference;
				Visual3D reference2;
				if (InputElement.IsUIElement(o))
				{
					result = (UIElement)o;
				}
				else if (InputElement.IsContentElement(o))
				{
					result = (ContentElement)o;
				}
				else if (InputElement.IsUIElement3D(o) && !onlyTraverse2D)
				{
					result = (UIElement3D)o;
				}
				else if ((reference = (o as Visual)) != null)
				{
					DependencyObject parent = VisualTreeHelper.GetParent(reference);
					if (parent != null)
					{
						result = InputElement.GetContainingInputElement(parent, onlyTraverse2D);
					}
				}
				else if (!onlyTraverse2D && (reference2 = (o as Visual3D)) != null)
				{
					DependencyObject parent2 = VisualTreeHelper.GetParent(reference2);
					if (parent2 != null)
					{
						result = InputElement.GetContainingInputElement(parent2, onlyTraverse2D);
					}
				}
			}
			return result;
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x00093FA5 File Offset: 0x000925A5
		internal static IInputElement GetContainingInputElement(DependencyObject o)
		{
			return InputElement.GetContainingInputElement(o, false);
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x00093FB0 File Offset: 0x000925B0
		internal static DependencyObject GetContainingVisual(DependencyObject o)
		{
			DependencyObject dependencyObject = null;
			if (o != null)
			{
				if (InputElement.IsUIElement(o))
				{
					dependencyObject = (Visual)o;
				}
				else if (InputElement.IsUIElement3D(o))
				{
					dependencyObject = (Visual3D)o;
				}
				else if (InputElement.IsContentElement(o))
				{
					DependencyObject dependencyObject2 = ContentOperations.GetParent((ContentElement)o);
					if (dependencyObject2 != null)
					{
						dependencyObject = InputElement.GetContainingVisual(dependencyObject2);
					}
					else
					{
						dependencyObject2 = ((ContentElement)o).GetUIParentCore();
						if (dependencyObject2 != null)
						{
							dependencyObject = InputElement.GetContainingVisual(dependencyObject2);
						}
					}
				}
				else
				{
					dependencyObject = (o as Visual);
					if (dependencyObject == null)
					{
						dependencyObject = (o as Visual3D);
					}
				}
			}
			return dependencyObject;
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0009402E File Offset: 0x0009262E
		internal static DependencyObject GetRootVisual(DependencyObject o)
		{
			return InputElement.GetRootVisual(o, true);
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x00094038 File Offset: 0x00092638
		internal static DependencyObject GetRootVisual(DependencyObject o, bool enable2DTo3DTransition)
		{
			DependencyObject dependencyObject = InputElement.GetContainingVisual(o);
			DependencyObject parent;
			while (dependencyObject != null && (parent = VisualTreeHelper.GetParent(dependencyObject)) != null && (enable2DTo3DTransition || !(dependencyObject is Visual) || !(parent is Visual3D)))
			{
				dependencyObject = parent;
			}
			return dependencyObject;
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x00094074 File Offset: 0x00092674
		internal static Point TranslatePoint(Point pt, DependencyObject from, DependencyObject to)
		{
			bool flag = false;
			return InputElement.TranslatePoint(pt, from, to, out flag);
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x00094090 File Offset: 0x00092690
		internal static Point TranslatePoint(Point pt, DependencyObject from, DependencyObject to, out bool translated)
		{
			translated = false;
			Point point = pt;
			DependencyObject containingVisual = InputElement.GetContainingVisual(from);
			Visual visual = InputElement.GetRootVisual(from) as Visual;
			Visual visual2 = containingVisual as Visual;
			if (containingVisual != null && visual2 == null)
			{
				visual2 = VisualTreeHelper.GetContainingVisual2D(containingVisual);
			}
			if (visual2 != null && visual != null)
			{
				GeneralTransform generalTransform;
				Matrix matrix;
				if (visual2.TrySimpleTransformToAncestor(visual, false, out generalTransform, out matrix))
				{
					point = matrix.Transform(point);
				}
				else if (!generalTransform.TryTransform(point, out point))
				{
					return default(Point);
				}
				if (to != null)
				{
					DependencyObject containingVisual2 = InputElement.GetContainingVisual(to);
					Visual visual3 = InputElement.GetRootVisual(to) as Visual;
					if (containingVisual2 == null || visual3 == null)
					{
						return default(Point);
					}
					if (visual != visual3)
					{
						HwndSource hwndSource = PresentationSource.CriticalFromVisual(visual) as HwndSource;
						HwndSource hwndSource2 = PresentationSource.CriticalFromVisual(visual3) as HwndSource;
						if (hwndSource == null || !(hwndSource.CriticalHandle != IntPtr.Zero) || hwndSource.CompositionTarget == null || hwndSource2 == null || !(hwndSource2.CriticalHandle != IntPtr.Zero) || hwndSource2.CompositionTarget == null)
						{
							return default(Point);
						}
						point = PointUtil.RootToClient(point, hwndSource);
						point = PointUtil.ScreenToClient(PointUtil.ClientToScreen(point, hwndSource), hwndSource2);
						point = PointUtil.ClientToRoot(point, hwndSource2);
					}
					Visual visual4 = containingVisual2 as Visual;
					if (visual4 == null)
					{
						visual4 = VisualTreeHelper.GetContainingVisual2D(containingVisual2);
					}
					GeneralTransform generalTransform2;
					Matrix matrix2;
					if (visual4.TrySimpleTransformToAncestor(visual3, true, out generalTransform2, out matrix2))
					{
						point = matrix2.Transform(point);
					}
					else
					{
						if (generalTransform2 == null)
						{
							return default(Point);
						}
						if (!generalTransform2.TryTransform(point, out point))
						{
							return default(Point);
						}
					}
				}
				translated = true;
				return point;
			}
			return default(Point);
		}

		// Token: 0x040005CD RID: 1485
		private static DependencyObjectType ContentElementType = DependencyObjectType.FromSystemTypeInternal(typeof(ContentElement));

		// Token: 0x040005CE RID: 1486
		private static DependencyObjectType UIElementType = DependencyObjectType.FromSystemTypeInternal(typeof(UIElement));

		// Token: 0x040005CF RID: 1487
		private static DependencyObjectType UIElement3DType = DependencyObjectType.FromSystemTypeInternal(typeof(UIElement3D));
	}
}
