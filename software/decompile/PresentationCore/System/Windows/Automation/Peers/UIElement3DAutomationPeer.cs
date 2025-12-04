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
	// Token: 0x020002F1 RID: 753
	public class UIElement3DAutomationPeer : AutomationPeer
	{
		// Token: 0x06001F9D RID: 8093 RVA: 0x000E7D96 File Offset: 0x000E6396
		public UIElement3DAutomationPeer(UIElement3D owner)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this._owner = owner;
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06001F9E RID: 8094 RVA: 0x000E7DB3 File Offset: 0x000E63B3
		public UIElement3D Owner
		{
			get
			{
				return this._owner;
			}
		}

		// Token: 0x06001F9F RID: 8095 RVA: 0x000E7DBB File Offset: 0x000E63BB
		public static AutomationPeer CreatePeerForElement(UIElement3D element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return element.CreateAutomationPeer();
		}

		// Token: 0x06001FA0 RID: 8096 RVA: 0x000E7DD1 File Offset: 0x000E63D1
		public static AutomationPeer FromElement(UIElement3D element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return element.GetAutomationPeer();
		}

		// Token: 0x06001FA1 RID: 8097 RVA: 0x000E7DE8 File Offset: 0x000E63E8
		protected override List<AutomationPeer> GetChildrenCore()
		{
			List<AutomationPeer> children = null;
			UIElement3DAutomationPeer.iterate(this._owner, delegate(AutomationPeer peer)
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

		// Token: 0x06001FA2 RID: 8098 RVA: 0x000E7E20 File Offset: 0x000E6420
		private static bool iterate(DependencyObject parent, UIElement3DAutomationPeer.IteratorCallback callback)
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
						flag = UIElement3DAutomationPeer.iterate(child, callback);
					}
					num++;
				}
			}
			return flag;
		}

		// Token: 0x06001FA3 RID: 8099 RVA: 0x000E7EAB File Offset: 0x000E64AB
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

		// Token: 0x06001FA4 RID: 8100 RVA: 0x000E778B File Offset: 0x000E5D8B
		protected override AutomationControlType GetAutomationControlTypeCore()
		{
			return AutomationControlType.Custom;
		}

		// Token: 0x06001FA5 RID: 8101 RVA: 0x000E7ED3 File Offset: 0x000E64D3
		protected override string GetAutomationIdCore()
		{
			return AutomationProperties.GetAutomationId(this._owner);
		}

		// Token: 0x06001FA6 RID: 8102 RVA: 0x000E7EE0 File Offset: 0x000E64E0
		protected override string GetNameCore()
		{
			return AutomationProperties.GetName(this._owner);
		}

		// Token: 0x06001FA7 RID: 8103 RVA: 0x000E7EED File Offset: 0x000E64ED
		protected override string GetHelpTextCore()
		{
			return AutomationProperties.GetHelpText(this._owner);
		}

		// Token: 0x06001FA8 RID: 8104 RVA: 0x000E7EFC File Offset: 0x000E64FC
		protected override Rect GetBoundingRectangleCore()
		{
			Rect empty;
			if (!this.ComputeBoundingRectangle(out empty))
			{
				empty = Rect.Empty;
			}
			return empty;
		}

		// Token: 0x06001FA9 RID: 8105 RVA: 0x000E7F1C File Offset: 0x000E651C
		private bool ComputeBoundingRectangle(out Rect rect)
		{
			rect = Rect.Empty;
			PresentationSource presentationSource = PresentationSource.CriticalFromVisual(this._owner);
			if (presentationSource == null)
			{
				return false;
			}
			HwndSource hwndSource = presentationSource as HwndSource;
			if (hwndSource == null)
			{
				return false;
			}
			Rect rectClient = PointUtil.RootToClient(PointUtil.ElementToRoot(this._owner.Visual2DContentBounds, VisualTreeHelper.GetContainingVisual2D(this._owner), presentationSource), presentationSource);
			rect = PointUtil.ClientToScreen(rectClient, hwndSource);
			return true;
		}

		// Token: 0x06001FAA RID: 8106 RVA: 0x000E7F84 File Offset: 0x000E6584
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
					UIElement containingUIElement = UIElement3DAutomationPeer.GetContainingUIElement(this._owner);
					if (containingUIElement != null)
					{
						Rect rect = UIElementAutomationPeer.CalculateVisibleBoundingRect(containingUIElement);
						flag = (DoubleUtil.AreClose(rect, Rect.Empty) || DoubleUtil.AreClose(rect.Height, 0.0) || DoubleUtil.AreClose(rect.Width, 0.0));
					}
				}
				return flag;
			}
			default:
				return !this._owner.IsVisible;
			}
		}

		// Token: 0x06001FAB RID: 8107 RVA: 0x000A1A58 File Offset: 0x000A0058
		private static UIElement GetContainingUIElement(DependencyObject reference)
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

		// Token: 0x06001FAC RID: 8108 RVA: 0x000864F4 File Offset: 0x00084AF4
		protected override AutomationOrientation GetOrientationCore()
		{
			return AutomationOrientation.None;
		}

		// Token: 0x06001FAD RID: 8109 RVA: 0x000E802C File Offset: 0x000E662C
		protected override string GetItemTypeCore()
		{
			return AutomationProperties.GetItemType(this._owner);
		}

		// Token: 0x06001FAE RID: 8110 RVA: 0x000E79E7 File Offset: 0x000E5FE7
		protected override string GetClassNameCore()
		{
			return string.Empty;
		}

		// Token: 0x06001FAF RID: 8111 RVA: 0x000E8039 File Offset: 0x000E6639
		protected override string GetItemStatusCore()
		{
			return AutomationProperties.GetItemStatus(this._owner);
		}

		// Token: 0x06001FB0 RID: 8112 RVA: 0x000E8046 File Offset: 0x000E6646
		protected override bool IsRequiredForFormCore()
		{
			return AutomationProperties.GetIsRequiredForForm(this._owner);
		}

		// Token: 0x06001FB1 RID: 8113 RVA: 0x000E8053 File Offset: 0x000E6653
		protected override bool IsKeyboardFocusableCore()
		{
			return Keyboard.IsFocusable(this._owner);
		}

		// Token: 0x06001FB2 RID: 8114 RVA: 0x000E8060 File Offset: 0x000E6660
		protected override bool HasKeyboardFocusCore()
		{
			return this._owner.IsKeyboardFocused;
		}

		// Token: 0x06001FB3 RID: 8115 RVA: 0x000E806D File Offset: 0x000E666D
		protected override bool IsEnabledCore()
		{
			return this._owner.IsEnabled;
		}

		// Token: 0x06001FB4 RID: 8116 RVA: 0x000864F4 File Offset: 0x00084AF4
		protected override bool IsPasswordCore()
		{
			return false;
		}

		// Token: 0x06001FB5 RID: 8117 RVA: 0x00087B3A File Offset: 0x0008613A
		protected override bool IsContentElementCore()
		{
			return true;
		}

		// Token: 0x06001FB6 RID: 8118 RVA: 0x000E807A File Offset: 0x000E667A
		protected override bool IsControlElementCore()
		{
			return base.IncludeInvisibleElementsInControlView || this._owner.IsVisible;
		}

		// Token: 0x06001FB7 RID: 8119 RVA: 0x000E8094 File Offset: 0x000E6694
		protected override AutomationPeer GetLabeledByCore()
		{
			UIElement labeledBy = AutomationProperties.GetLabeledBy(this._owner);
			if (labeledBy != null)
			{
				return labeledBy.GetAutomationPeer();
			}
			return null;
		}

		// Token: 0x06001FB8 RID: 8120 RVA: 0x000E80B8 File Offset: 0x000E66B8
		protected override string GetAcceleratorKeyCore()
		{
			return AutomationProperties.GetAcceleratorKey(this._owner);
		}

		// Token: 0x06001FB9 RID: 8121 RVA: 0x000E80C5 File Offset: 0x000E66C5
		protected override string GetAccessKeyCore()
		{
			if (string.IsNullOrEmpty(AutomationProperties.GetAccessKey(this._owner)))
			{
				return AccessKeyManager.InternalGetAccessKeyCharacter(this._owner);
			}
			return string.Empty;
		}

		// Token: 0x06001FBA RID: 8122 RVA: 0x000E80EA File Offset: 0x000E66EA
		protected override AutomationLiveSetting GetLiveSettingCore()
		{
			return AutomationProperties.GetLiveSetting(this._owner);
		}

		// Token: 0x06001FBB RID: 8123 RVA: 0x000E80F7 File Offset: 0x000E66F7
		protected override int GetPositionInSetCore()
		{
			return AutomationProperties.GetPositionInSet(this._owner);
		}

		// Token: 0x06001FBC RID: 8124 RVA: 0x000E8104 File Offset: 0x000E6704
		protected override int GetSizeOfSetCore()
		{
			return AutomationProperties.GetSizeOfSet(this._owner);
		}

		// Token: 0x06001FBD RID: 8125 RVA: 0x000E8114 File Offset: 0x000E6714
		protected override Point GetClickablePointCore()
		{
			Point result = new Point(double.NaN, double.NaN);
			Rect rect;
			if (this.ComputeBoundingRectangle(out rect))
			{
				result = new Point(rect.Left + rect.Width * 0.5, rect.Top + rect.Height * 0.5);
			}
			return result;
		}

		// Token: 0x06001FBE RID: 8126 RVA: 0x000E817E File Offset: 0x000E677E
		protected override void SetFocusCore()
		{
			if (!this._owner.Focus())
			{
				throw new InvalidOperationException(SR.Get("SetFocusFailed"));
			}
		}

		// Token: 0x06001FBF RID: 8127 RVA: 0x000A2094 File Offset: 0x000A0694
		internal override Rect GetVisibleBoundingRectCore()
		{
			return base.GetBoundingRectangle();
		}

		// Token: 0x04001537 RID: 5431
		private UIElement3D _owner;

		// Token: 0x04001538 RID: 5432
		private SynchronizedInputAdaptor _synchronizedInputPattern;

		// Token: 0x0200057F RID: 1407
		// (Invoke) Token: 0x06003885 RID: 14469
		private delegate bool IteratorCallback(AutomationPeer peer);
	}
}
