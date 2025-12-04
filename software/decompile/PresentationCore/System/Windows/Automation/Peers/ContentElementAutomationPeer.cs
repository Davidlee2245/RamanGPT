using System;
using System.Collections.Generic;
using System.Windows.Input;
using MS.Internal.Automation;
using MS.Internal.PresentationCore;

namespace System.Windows.Automation.Peers
{
	// Token: 0x020002F0 RID: 752
	public class ContentElementAutomationPeer : AutomationPeer
	{
		// Token: 0x06001F7D RID: 8061 RVA: 0x000E7C50 File Offset: 0x000E6250
		public ContentElementAutomationPeer(ContentElement owner)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this._owner = owner;
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06001F7E RID: 8062 RVA: 0x000E7C6D File Offset: 0x000E626D
		public ContentElement Owner
		{
			get
			{
				return this._owner;
			}
		}

		// Token: 0x06001F7F RID: 8063 RVA: 0x000E7C75 File Offset: 0x000E6275
		public static AutomationPeer CreatePeerForElement(ContentElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return element.CreateAutomationPeer();
		}

		// Token: 0x06001F80 RID: 8064 RVA: 0x000E7C8B File Offset: 0x000E628B
		public static AutomationPeer FromElement(ContentElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return element.GetAutomationPeer();
		}

		// Token: 0x06001F81 RID: 8065 RVA: 0x000884F9 File Offset: 0x00086AF9
		protected override List<AutomationPeer> GetChildrenCore()
		{
			return null;
		}

		// Token: 0x06001F82 RID: 8066 RVA: 0x000E7CA1 File Offset: 0x000E62A1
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

		// Token: 0x06001F83 RID: 8067 RVA: 0x000E778B File Offset: 0x000E5D8B
		protected override AutomationControlType GetAutomationControlTypeCore()
		{
			return AutomationControlType.Custom;
		}

		// Token: 0x06001F84 RID: 8068 RVA: 0x000E7CC9 File Offset: 0x000E62C9
		protected override string GetAutomationIdCore()
		{
			return AutomationProperties.GetAutomationId(this._owner);
		}

		// Token: 0x06001F85 RID: 8069 RVA: 0x000E7CD6 File Offset: 0x000E62D6
		protected override string GetNameCore()
		{
			return AutomationProperties.GetName(this._owner);
		}

		// Token: 0x06001F86 RID: 8070 RVA: 0x000E7CE3 File Offset: 0x000E62E3
		protected override string GetHelpTextCore()
		{
			return AutomationProperties.GetHelpText(this._owner);
		}

		// Token: 0x06001F87 RID: 8071 RVA: 0x000890B8 File Offset: 0x000876B8
		protected override Rect GetBoundingRectangleCore()
		{
			return Rect.Empty;
		}

		// Token: 0x06001F88 RID: 8072 RVA: 0x000E7CF0 File Offset: 0x000E62F0
		protected override bool IsOffscreenCore()
		{
			return AutomationProperties.GetIsOffscreenBehavior(this._owner) != IsOffscreenBehavior.Onscreen;
		}

		// Token: 0x06001F89 RID: 8073 RVA: 0x000864F4 File Offset: 0x00084AF4
		protected override AutomationOrientation GetOrientationCore()
		{
			return AutomationOrientation.None;
		}

		// Token: 0x06001F8A RID: 8074 RVA: 0x000E79E7 File Offset: 0x000E5FE7
		protected override string GetItemTypeCore()
		{
			return string.Empty;
		}

		// Token: 0x06001F8B RID: 8075 RVA: 0x000E79E7 File Offset: 0x000E5FE7
		protected override string GetClassNameCore()
		{
			return string.Empty;
		}

		// Token: 0x06001F8C RID: 8076 RVA: 0x000E79E7 File Offset: 0x000E5FE7
		protected override string GetItemStatusCore()
		{
			return string.Empty;
		}

		// Token: 0x06001F8D RID: 8077 RVA: 0x000864F4 File Offset: 0x00084AF4
		protected override bool IsRequiredForFormCore()
		{
			return false;
		}

		// Token: 0x06001F8E RID: 8078 RVA: 0x000E7D03 File Offset: 0x000E6303
		protected override bool IsKeyboardFocusableCore()
		{
			return Keyboard.IsFocusable(this._owner);
		}

		// Token: 0x06001F8F RID: 8079 RVA: 0x000E7D10 File Offset: 0x000E6310
		protected override bool HasKeyboardFocusCore()
		{
			return this._owner.IsKeyboardFocused;
		}

		// Token: 0x06001F90 RID: 8080 RVA: 0x000E7D1D File Offset: 0x000E631D
		protected override bool IsEnabledCore()
		{
			return this._owner.IsEnabled;
		}

		// Token: 0x06001F91 RID: 8081 RVA: 0x000864F4 File Offset: 0x00084AF4
		protected override bool IsPasswordCore()
		{
			return false;
		}

		// Token: 0x06001F92 RID: 8082 RVA: 0x00087B3A File Offset: 0x0008613A
		protected override bool IsContentElementCore()
		{
			return true;
		}

		// Token: 0x06001F93 RID: 8083 RVA: 0x000864F4 File Offset: 0x00084AF4
		protected override bool IsControlElementCore()
		{
			return false;
		}

		// Token: 0x06001F94 RID: 8084 RVA: 0x000884F9 File Offset: 0x00086AF9
		protected override AutomationPeer GetLabeledByCore()
		{
			return null;
		}

		// Token: 0x06001F95 RID: 8085 RVA: 0x000E79E7 File Offset: 0x000E5FE7
		protected override string GetAcceleratorKeyCore()
		{
			return string.Empty;
		}

		// Token: 0x06001F96 RID: 8086 RVA: 0x000E7D2A File Offset: 0x000E632A
		protected override string GetAccessKeyCore()
		{
			return AccessKeyManager.InternalGetAccessKeyCharacter(this._owner);
		}

		// Token: 0x06001F97 RID: 8087 RVA: 0x000E7D37 File Offset: 0x000E6337
		protected override AutomationLiveSetting GetLiveSettingCore()
		{
			return AutomationProperties.GetLiveSetting(this._owner);
		}

		// Token: 0x06001F98 RID: 8088 RVA: 0x000E7D44 File Offset: 0x000E6344
		protected override int GetPositionInSetCore()
		{
			return AutomationProperties.GetPositionInSet(this._owner);
		}

		// Token: 0x06001F99 RID: 8089 RVA: 0x000E7D51 File Offset: 0x000E6351
		protected override int GetSizeOfSetCore()
		{
			return AutomationProperties.GetSizeOfSet(this._owner);
		}

		// Token: 0x06001F9A RID: 8090 RVA: 0x000E7D5E File Offset: 0x000E635E
		protected override Point GetClickablePointCore()
		{
			return new Point(double.NaN, double.NaN);
		}

		// Token: 0x06001F9B RID: 8091 RVA: 0x000E7D77 File Offset: 0x000E6377
		protected override void SetFocusCore()
		{
			if (!this._owner.Focus())
			{
				throw new InvalidOperationException(SR.Get("SetFocusFailed"));
			}
		}

		// Token: 0x06001F9C RID: 8092 RVA: 0x000A2094 File Offset: 0x000A0694
		internal override Rect GetVisibleBoundingRectCore()
		{
			return base.GetBoundingRectangle();
		}

		// Token: 0x04001535 RID: 5429
		private ContentElement _owner;

		// Token: 0x04001536 RID: 5430
		private SynchronizedInputAdaptor _synchronizedInputPattern;
	}
}
