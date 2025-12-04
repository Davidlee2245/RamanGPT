using System;
using System.Collections.Generic;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using MS.Internal;
using MS.Internal.Automation;
using MS.Internal.PresentationCore;

namespace System.Windows.Automation.Peers
{
	// Token: 0x020002EF RID: 751
	public class UIElementAutomationPeer : AutomationPeer
	{
		// Token: 0x06001F5A RID: 8026 RVA: 0x000E7605 File Offset: 0x000E5C05
		public UIElementAutomationPeer(UIElement owner)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this._owner = owner;
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06001F5B RID: 8027 RVA: 0x000E7622 File Offset: 0x000E5C22
		public UIElement Owner
		{
			get
			{
				return this._owner;
			}
		}

		// Token: 0x06001F5C RID: 8028 RVA: 0x000E762A File Offset: 0x000E5C2A
		public static AutomationPeer CreatePeerForElement(UIElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return element.CreateAutomationPeer();
		}

		// Token: 0x06001F5D RID: 8029 RVA: 0x000E7640 File Offset: 0x000E5C40
		public static AutomationPeer FromElement(UIElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return element.GetAutomationPeer();
		}

		// Token: 0x06001F5E RID: 8030 RVA: 0x000E7658 File Offset: 0x000E5C58
		protected override List<AutomationPeer> GetChildrenCore()
		{
			List<AutomationPeer> children = null;
			UIElementAutomationPeer.iterate(this._owner, delegate(AutomationPeer peer)
			{
				if (children == null)
				{
					children = new List<AutomationPeer>();
				}
				children.Add(peer);
				return false;
			});
			return children;
		}

		// Token: 0x06001F5F RID: 8031 RVA: 0x000E7690 File Offset: 0x000E5C90
		internal static AutomationPeer GetRootAutomationPeer(Visual rootVisual, IntPtr hwnd)
		{
			AutomationPeer root = null;
			UIElementAutomationPeer.iterate(rootVisual, delegate(AutomationPeer peer)
			{
				root = peer;
				return true;
			});
			if (root != null)
			{
				root.Hwnd = hwnd;
			}
			return root;
		}

		// Token: 0x06001F60 RID: 8032 RVA: 0x000E76D8 File Offset: 0x000E5CD8
		private static bool iterate(DependencyObject parent, UIElementAutomationPeer.IteratorCallback callback)
		{
			bool flag = false;
			if (parent != null)
			{
				int childrenCount = VisualTreeHelper.GetChildrenCount(parent);
				int num = 0;
				while (num < childrenCount && !flag)
				{
					DependencyObject child = VisualTreeHelper.GetChild(parent, num);
					AutomationPeer peer;
					if (child != null && child is UIElement && (peer = UIElementAutomationPeer.CreatePeerForElement((UIElement)child)) != null)
					{
						flag = callback(peer);
					}
					else if (child != null && child is UIElement3D && (peer = UIElement3DAutomationPeer.CreatePeerForElement((UIElement3D)child)) != null)
					{
						flag = callback(peer);
					}
					else
					{
						flag = UIElementAutomationPeer.iterate(child, callback);
					}
					num++;
				}
			}
			return flag;
		}

		// Token: 0x06001F61 RID: 8033 RVA: 0x000E7763 File Offset: 0x000E5D63
		public override object GetPattern(PatternInterface patternInterface)
		{
			if (patternInterface == PatternInterface.SynchronizedInput)
			{
				if (this._synchronizedInputPattern == null)
				{
					this._synchronizedInputPattern = new SynchronizedInputAdaptor(this._owner);
				}
				return this._synchronizedInputPattern;
			}
			return null;
		}

		// Token: 0x06001F62 RID: 8034 RVA: 0x000E778B File Offset: 0x000E5D8B
		protected override AutomationControlType GetAutomationControlTypeCore()
		{
			return AutomationControlType.Custom;
		}

		// Token: 0x06001F63 RID: 8035 RVA: 0x000E778F File Offset: 0x000E5D8F
		protected override string GetAutomationIdCore()
		{
			return AutomationProperties.GetAutomationId(this._owner);
		}

		// Token: 0x06001F64 RID: 8036 RVA: 0x000E779C File Offset: 0x000E5D9C
		protected override string GetNameCore()
		{
			return AutomationProperties.GetName(this._owner);
		}

		// Token: 0x06001F65 RID: 8037 RVA: 0x000E77A9 File Offset: 0x000E5DA9
		protected override string GetHelpTextCore()
		{
			return AutomationProperties.GetHelpText(this._owner);
		}

		// Token: 0x06001F66 RID: 8038 RVA: 0x000E77B8 File Offset: 0x000E5DB8
		protected override Rect GetBoundingRectangleCore()
		{
			PresentationSource presentationSource = PresentationSource.CriticalFromVisual(this._owner);
			if (presentationSource == null)
			{
				return Rect.Empty;
			}
			HwndSource hwndSource = presentationSource as HwndSource;
			if (hwndSource == null)
			{
				return Rect.Empty;
			}
			return PointUtil.ClientToScreen(PointUtil.RootToClient(PointUtil.ElementToRoot(new Rect(new Point(0.0, 0.0), this._owner.RenderSize), this._owner, presentationSource), presentationSource), hwndSource);
		}

		// Token: 0x06001F67 RID: 8039 RVA: 0x000E782C File Offset: 0x000E5E2C
		internal override Rect GetVisibleBoundingRectCore()
		{
			PresentationSource presentationSource = PresentationSource.CriticalFromVisual(this._owner);
			if (presentationSource == null)
			{
				return Rect.Empty;
			}
			HwndSource hwndSource = presentationSource as HwndSource;
			if (hwndSource == null)
			{
				return Rect.Empty;
			}
			return PointUtil.ClientToScreen(PointUtil.RootToClient(PointUtil.ElementToRoot(UIElementAutomationPeer.CalculateVisibleBoundingRect(this._owner), this._owner, presentationSource), presentationSource), hwndSource);
		}

		// Token: 0x06001F68 RID: 8040 RVA: 0x000E7884 File Offset: 0x000E5E84
		protected override bool IsOffscreenCore()
		{
			switch (AutomationProperties.GetIsOffscreenBehavior(this._owner))
			{
			case IsOffscreenBehavior.Onscreen:
				return false;
			case IsOffscreenBehavior.Offscreen:
				return true;
			case IsOffscreenBehavior.FromClip:
			{
				bool flag = !this._owner.IsVisible;
				if (!flag)
				{
					Rect rect = UIElementAutomationPeer.CalculateVisibleBoundingRect(this._owner);
					flag = (DoubleUtil.AreClose(rect, Rect.Empty) || DoubleUtil.AreClose(rect.Height, 0.0) || DoubleUtil.AreClose(rect.Width, 0.0));
				}
				return flag;
			}
			default:
				return !this._owner.IsVisible;
			}
		}

		// Token: 0x06001F69 RID: 8041 RVA: 0x000E7924 File Offset: 0x000E5F24
		internal static Rect CalculateVisibleBoundingRect(UIElement owner)
		{
			Rect empty = new Rect(owner.RenderSize);
			DependencyObject parent = VisualTreeHelper.GetParent(owner);
			while (parent != null && !DoubleUtil.AreClose(empty, Rect.Empty) && !DoubleUtil.AreClose(empty.Height, 0.0) && !DoubleUtil.AreClose(empty.Width, 0.0))
			{
				Visual visual = parent as Visual;
				if (visual != null)
				{
					Geometry clip = VisualTreeHelper.GetClip(visual);
					if (clip != null)
					{
						GeneralTransform inverse = owner.TransformToAncestor(visual).Inverse;
						if (inverse != null)
						{
							Rect rect = clip.Bounds;
							rect = inverse.TransformBounds(rect);
							empty.Intersect(rect);
						}
						else
						{
							empty = Rect.Empty;
						}
					}
				}
				parent = VisualTreeHelper.GetParent(parent);
			}
			return empty;
		}

		// Token: 0x06001F6A RID: 8042 RVA: 0x000864F4 File Offset: 0x00084AF4
		protected override AutomationOrientation GetOrientationCore()
		{
			return AutomationOrientation.None;
		}

		// Token: 0x06001F6B RID: 8043 RVA: 0x000E79DA File Offset: 0x000E5FDA
		protected override string GetItemTypeCore()
		{
			return AutomationProperties.GetItemType(this._owner);
		}

		// Token: 0x06001F6C RID: 8044 RVA: 0x000E79E7 File Offset: 0x000E5FE7
		protected override string GetClassNameCore()
		{
			return string.Empty;
		}

		// Token: 0x06001F6D RID: 8045 RVA: 0x000E79EE File Offset: 0x000E5FEE
		protected override string GetItemStatusCore()
		{
			return AutomationProperties.GetItemStatus(this._owner);
		}

		// Token: 0x06001F6E RID: 8046 RVA: 0x000E79FB File Offset: 0x000E5FFB
		protected override bool IsRequiredForFormCore()
		{
			return AutomationProperties.GetIsRequiredForForm(this._owner);
		}

		// Token: 0x06001F6F RID: 8047 RVA: 0x000E7A08 File Offset: 0x000E6008
		protected override bool IsKeyboardFocusableCore()
		{
			return Keyboard.IsFocusable(this._owner);
		}

		// Token: 0x06001F70 RID: 8048 RVA: 0x000E7A15 File Offset: 0x000E6015
		protected override bool HasKeyboardFocusCore()
		{
			return this._owner.IsKeyboardFocused;
		}

		// Token: 0x06001F71 RID: 8049 RVA: 0x000E7A22 File Offset: 0x000E6022
		protected override bool IsEnabledCore()
		{
			return this._owner.IsEnabled;
		}

		// Token: 0x06001F72 RID: 8050 RVA: 0x000864F4 File Offset: 0x00084AF4
		protected override bool IsPasswordCore()
		{
			return false;
		}

		// Token: 0x06001F73 RID: 8051 RVA: 0x00087B3A File Offset: 0x0008613A
		protected override bool IsContentElementCore()
		{
			return true;
		}

		// Token: 0x06001F74 RID: 8052 RVA: 0x000E7A2F File Offset: 0x000E602F
		protected override bool IsControlElementCore()
		{
			return base.IncludeInvisibleElementsInControlView || this._owner.IsVisible;
		}

		// Token: 0x06001F75 RID: 8053 RVA: 0x000E7A48 File Offset: 0x000E6048
		protected override AutomationPeer GetLabeledByCore()
		{
			UIElement labeledBy = AutomationProperties.GetLabeledBy(this._owner);
			if (labeledBy != null)
			{
				return labeledBy.GetAutomationPeer();
			}
			return null;
		}

		// Token: 0x06001F76 RID: 8054 RVA: 0x000E7A6C File Offset: 0x000E606C
		protected override string GetAcceleratorKeyCore()
		{
			return AutomationProperties.GetAcceleratorKey(this._owner);
		}

		// Token: 0x06001F77 RID: 8055 RVA: 0x000E7A79 File Offset: 0x000E6079
		protected override string GetAccessKeyCore()
		{
			if (string.IsNullOrEmpty(AutomationProperties.GetAccessKey(this._owner)))
			{
				return AccessKeyManager.InternalGetAccessKeyCharacter(this._owner);
			}
			return string.Empty;
		}

		// Token: 0x06001F78 RID: 8056 RVA: 0x000E7A9E File Offset: 0x000E609E
		protected override AutomationLiveSetting GetLiveSettingCore()
		{
			return AutomationProperties.GetLiveSetting(this._owner);
		}

		// Token: 0x06001F79 RID: 8057 RVA: 0x000E7AAC File Offset: 0x000E60AC
		protected override int GetPositionInSetCore()
		{
			int num = AutomationProperties.GetPositionInSet(this._owner);
			if (num == -1)
			{
				UIElement positionAndSizeOfSetController = this._owner.PositionAndSizeOfSetController;
				if (positionAndSizeOfSetController != null)
				{
					AutomationPeer automationPeer = UIElementAutomationPeer.FromElement(positionAndSizeOfSetController);
					automationPeer = (automationPeer.EventsSource ?? automationPeer);
					if (automationPeer != null)
					{
						try
						{
							num = automationPeer.GetPositionInSet();
						}
						catch (ElementNotAvailableException)
						{
							num = -1;
						}
					}
				}
			}
			return num;
		}

		// Token: 0x06001F7A RID: 8058 RVA: 0x000E7B10 File Offset: 0x000E6110
		protected override int GetSizeOfSetCore()
		{
			int num = AutomationProperties.GetSizeOfSet(this._owner);
			if (num == -1)
			{
				UIElement positionAndSizeOfSetController = this._owner.PositionAndSizeOfSetController;
				if (positionAndSizeOfSetController != null)
				{
					AutomationPeer automationPeer = UIElementAutomationPeer.FromElement(positionAndSizeOfSetController);
					automationPeer = (automationPeer.EventsSource ?? automationPeer);
					if (automationPeer != null)
					{
						try
						{
							num = automationPeer.GetSizeOfSet();
						}
						catch (ElementNotAvailableException)
						{
							num = -1;
						}
					}
				}
			}
			return num;
		}

		// Token: 0x06001F7B RID: 8059 RVA: 0x000E7B74 File Offset: 0x000E6174
		protected override Point GetClickablePointCore()
		{
			Point result = new Point(double.NaN, double.NaN);
			PresentationSource presentationSource = PresentationSource.CriticalFromVisual(this._owner);
			if (presentationSource == null)
			{
				return result;
			}
			HwndSource hwndSource = presentationSource as HwndSource;
			if (hwndSource == null)
			{
				return result;
			}
			Rect rect = PointUtil.ClientToScreen(PointUtil.RootToClient(PointUtil.ElementToRoot(new Rect(new Point(0.0, 0.0), this._owner.RenderSize), this._owner, presentationSource), presentationSource), hwndSource);
			result = new Point(rect.Left + rect.Width * 0.5, rect.Top + rect.Height * 0.5);
			return result;
		}

		// Token: 0x06001F7C RID: 8060 RVA: 0x000E7C31 File Offset: 0x000E6231
		protected override void SetFocusCore()
		{
			if (!this._owner.Focus())
			{
				throw new InvalidOperationException(SR.Get("SetFocusFailed"));
			}
		}

		// Token: 0x04001533 RID: 5427
		private UIElement _owner;

		// Token: 0x04001534 RID: 5428
		private SynchronizedInputAdaptor _synchronizedInputPattern;

		// Token: 0x02000581 RID: 1409
		// (Invoke) Token: 0x0600388B RID: 14475
		private delegate bool IteratorCallback(AutomationPeer peer);
	}
}
