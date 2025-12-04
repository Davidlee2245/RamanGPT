using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using MS.Internal.PresentationCore;

namespace MS.Internal
{
	// Token: 0x020000FB RID: 251
	internal static class UIElementHelper
	{
		// Token: 0x06000C42 RID: 3138 RVA: 0x000A19BC File Offset: 0x0009FFBC
		[FriendAccessAllowed]
		internal static bool IsHitTestVisible(DependencyObject o)
		{
			UIElement uielement = o as UIElement;
			if (uielement != null)
			{
				return uielement.IsHitTestVisible;
			}
			return ((UIElement3D)o).IsHitTestVisible;
		}

		// Token: 0x06000C43 RID: 3139 RVA: 0x000A19E8 File Offset: 0x0009FFE8
		[FriendAccessAllowed]
		internal static bool IsVisible(DependencyObject o)
		{
			UIElement uielement = o as UIElement;
			if (uielement != null)
			{
				return uielement.IsVisible;
			}
			return ((UIElement3D)o).IsVisible;
		}

		// Token: 0x06000C44 RID: 3140 RVA: 0x000A1A14 File Offset: 0x000A0014
		[FriendAccessAllowed]
		internal static DependencyObject PredictFocus(DependencyObject o, FocusNavigationDirection direction)
		{
			UIElement uielement;
			if ((uielement = (o as UIElement)) != null)
			{
				return uielement.PredictFocus(direction);
			}
			ContentElement contentElement;
			if ((contentElement = (o as ContentElement)) != null)
			{
				return contentElement.PredictFocus(direction);
			}
			UIElement3D uielement3D;
			if ((uielement3D = (o as UIElement3D)) != null)
			{
				return uielement3D.PredictFocus(direction);
			}
			return null;
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x000A1A58 File Offset: 0x000A0058
		[FriendAccessAllowed]
		internal static UIElement GetContainingUIElement2D(DependencyObject reference)
		{
			UIElement uielement = null;
			while (reference != null)
			{
				uielement = (reference as UIElement);
				if (uielement != null)
				{
					break;
				}
				reference = VisualTreeHelper.GetParent(reference);
			}
			return uielement;
		}

		// Token: 0x06000C46 RID: 3142 RVA: 0x0009973A File Offset: 0x00097D3A
		[FriendAccessAllowed]
		internal static DependencyObject GetUIParent(DependencyObject child)
		{
			return UIElementHelper.GetUIParent(child, false);
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x000A1A80 File Offset: 0x000A0080
		[FriendAccessAllowed]
		internal static DependencyObject GetUIParent(DependencyObject child, bool continuePastVisualTree)
		{
			DependencyObject internalVisualParent;
			if (child is Visual)
			{
				internalVisualParent = ((Visual)child).InternalVisualParent;
			}
			else
			{
				internalVisualParent = ((Visual3D)child).InternalVisualParent;
			}
			DependencyObject dependencyObject = InputElement.GetContainingUIElement(internalVisualParent);
			if (dependencyObject == null && continuePastVisualTree)
			{
				UIElement uielement = child as UIElement;
				if (uielement != null)
				{
					dependencyObject = (InputElement.GetContainingInputElement(uielement.GetUIParentCore()) as DependencyObject);
				}
				else
				{
					UIElement3D uielement3D = child as UIElement3D;
					if (uielement3D != null)
					{
						dependencyObject = (InputElement.GetContainingInputElement(uielement3D.GetUIParentCore()) as DependencyObject);
					}
				}
			}
			return dependencyObject;
		}

		// Token: 0x06000C48 RID: 3144 RVA: 0x000A1AFB File Offset: 0x000A00FB
		[FriendAccessAllowed]
		internal static bool IsUIElementOrUIElement3D(DependencyObject o)
		{
			return o is UIElement || o is UIElement3D;
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x000A1B10 File Offset: 0x000A0110
		[FriendAccessAllowed]
		internal static void InvalidateAutomationAncestors(DependencyObject o)
		{
			UIElement uielement = null;
			UIElement3D uielement3D = null;
			ContentElement contentElement = null;
			Stack<DependencyObject> branchNodeStack = new Stack<DependencyObject>();
			bool flag = true;
			while (o != null && flag)
			{
				flag &= UIElementHelper.InvalidateAutomationPeer(o, out uielement, out contentElement, out uielement3D);
				bool continuePastVisualTree = false;
				if (uielement != null)
				{
					flag &= uielement.InvalidateAutomationAncestorsCore(branchNodeStack, out continuePastVisualTree);
					o = uielement.GetUIParent(continuePastVisualTree);
				}
				else if (contentElement != null)
				{
					flag &= contentElement.InvalidateAutomationAncestorsCore(branchNodeStack, out continuePastVisualTree);
					o = contentElement.GetUIParent(continuePastVisualTree);
				}
				else if (uielement3D != null)
				{
					flag &= uielement3D.InvalidateAutomationAncestorsCore(branchNodeStack, out continuePastVisualTree);
					o = uielement3D.GetUIParent(continuePastVisualTree);
				}
			}
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x000A1BA0 File Offset: 0x000A01A0
		internal static bool InvalidateAutomationPeer(DependencyObject o, out UIElement e, out ContentElement ce, out UIElement3D e3d)
		{
			e = null;
			ce = null;
			e3d = null;
			AutomationPeer automationPeer = null;
			e = (o as UIElement);
			if (e != null)
			{
				if (e.HasAutomationPeer)
				{
					automationPeer = e.GetAutomationPeer();
				}
			}
			else
			{
				ce = (o as ContentElement);
				if (ce != null)
				{
					if (ce.HasAutomationPeer)
					{
						automationPeer = ce.GetAutomationPeer();
					}
				}
				else
				{
					e3d = (o as UIElement3D);
					if (e3d != null && e3d.HasAutomationPeer)
					{
						automationPeer = e3d.GetAutomationPeer();
					}
				}
			}
			if (automationPeer != null)
			{
				automationPeer.InvalidateAncestorsRecursive();
				if (automationPeer.GetParent() != null)
				{
					return false;
				}
			}
			return true;
		}
	}
}
