using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows.Automation.Provider;
using System.Windows.Threading;
using MS.Internal;
using MS.Internal.Automation;
using MS.Internal.PresentationCore;
using MS.Win32;

namespace System.Windows.Automation.Peers
{
	// Token: 0x02000102 RID: 258
	public abstract class AutomationPeer : DispatcherObject
	{
		// Token: 0x06000C5F RID: 3167 RVA: 0x000A1D90 File Offset: 0x000A0390
		static AutomationPeer()
		{
			using (Dispatcher.CurrentDispatcher.DisableProcessing())
			{
				AutomationPeer.Initialize();
			}
		}

		// Token: 0x06000C60 RID: 3168
		protected abstract List<AutomationPeer> GetChildrenCore();

		// Token: 0x06000C61 RID: 3169
		public abstract object GetPattern(PatternInterface patternInterface);

		// Token: 0x06000C62 RID: 3170 RVA: 0x000A1DE0 File Offset: 0x000A03E0
		public void InvalidatePeer()
		{
			if (this._invalidated)
			{
				return;
			}
			base.Dispatcher.BeginInvoke(DispatcherPriority.Background, AutomationPeer._updatePeer, this);
			this._invalidated = true;
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x000A1E05 File Offset: 0x000A0405
		public static bool ListenerExists(AutomationEvents eventId)
		{
			return EventMap.HasRegisteredEvent(eventId);
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x000A1E10 File Offset: 0x000A0410
		[MethodImpl(MethodImplOptions.NoInlining)]
		public void RaiseAutomationEvent(AutomationEvents eventId)
		{
			AutomationEvent registeredEvent = EventMap.GetRegisteredEvent(eventId);
			if (registeredEvent == null)
			{
				return;
			}
			IRawElementProviderSimple rawElementProviderSimple = this.ProviderFromPeer(this);
			if (rawElementProviderSimple != null)
			{
				AutomationInteropProvider.RaiseAutomationEvent(registeredEvent, rawElementProviderSimple, new AutomationEventArgs(registeredEvent));
			}
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x000A1E40 File Offset: 0x000A0440
		[MethodImpl(MethodImplOptions.NoInlining)]
		public void RaisePropertyChangedEvent(AutomationProperty property, object oldValue, object newValue)
		{
			if (AutomationInteropProvider.ClientsAreListening)
			{
				this.RaisePropertyChangedInternal(this.ProviderFromPeer(this), property, oldValue, newValue);
			}
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x000A1E5C File Offset: 0x000A045C
		[MethodImpl(MethodImplOptions.NoInlining)]
		public void RaiseAsyncContentLoadedEvent(AsyncContentLoadedEventArgs args)
		{
			if (args == null)
			{
				throw new ArgumentNullException("args");
			}
			if (EventMap.HasRegisteredEvent(AutomationEvents.AsyncContentLoaded))
			{
				IRawElementProviderSimple rawElementProviderSimple = this.ProviderFromPeer(this);
				if (rawElementProviderSimple != null)
				{
					AutomationInteropProvider.RaiseAutomationEvent(AutomationElementIdentifiers.AsyncContentLoadedEvent, rawElementProviderSimple, args);
				}
			}
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x000A1E98 File Offset: 0x000A0498
		internal static void RaiseFocusChangedEventHelper(IInputElement newFocus)
		{
			if (EventMap.HasRegisteredEvent(AutomationEvents.AutomationFocusChanged))
			{
				AutomationPeer automationPeer = AutomationPeer.AutomationPeerFromInputElement(newFocus);
				if (automationPeer != null)
				{
					automationPeer.RaiseAutomationEvent(AutomationEvents.AutomationFocusChanged);
				}
			}
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x000A1EC0 File Offset: 0x000A04C0
		internal static AutomationPeer AutomationPeerFromInputElement(IInputElement focusedElement)
		{
			AutomationPeer automationPeer = null;
			UIElement uielement = focusedElement as UIElement;
			if (uielement != null)
			{
				automationPeer = UIElementAutomationPeer.CreatePeerForElement(uielement);
			}
			else
			{
				ContentElement contentElement = focusedElement as ContentElement;
				if (contentElement != null)
				{
					automationPeer = ContentElementAutomationPeer.CreatePeerForElement(contentElement);
				}
				else
				{
					UIElement3D uielement3D = focusedElement as UIElement3D;
					if (uielement3D != null)
					{
						automationPeer = UIElement3DAutomationPeer.CreatePeerForElement(uielement3D);
					}
				}
			}
			if (automationPeer != null)
			{
				automationPeer.ValidateConnected(automationPeer);
				if (automationPeer.EventsSource != null)
				{
					automationPeer = automationPeer.EventsSource;
				}
			}
			return automationPeer;
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x000A1F24 File Offset: 0x000A0524
		internal AutomationPeer ValidateConnected(AutomationPeer connectedPeer)
		{
			if (connectedPeer == null)
			{
				throw new ArgumentNullException("connectedPeer");
			}
			if (this._parent != null && this._hwnd != IntPtr.Zero)
			{
				return this;
			}
			if (connectedPeer._hwnd != IntPtr.Zero)
			{
				while (connectedPeer._parent != null)
				{
					connectedPeer = connectedPeer._parent;
				}
				if (connectedPeer == this || this.isDescendantOf(connectedPeer))
				{
					return this;
				}
			}
			ContextLayoutManager contextLayoutManager = ContextLayoutManager.From(base.Dispatcher);
			if (contextLayoutManager != null && contextLayoutManager.AutomationSyncUpdateCounter == 0)
			{
				foreach (AutomationPeer automationPeer in contextLayoutManager.GetAutomationRoots())
				{
					if (automationPeer != null && (automationPeer == this || this.isDescendantOf(automationPeer)))
					{
						return this;
					}
				}
			}
			return null;
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x000A1FD1 File Offset: 0x000A05D1
		internal bool TrySetParentInfo(AutomationPeer peer)
		{
			Invariant.Assert(peer != null);
			if (peer._hwnd == IntPtr.Zero)
			{
				return false;
			}
			this._hwnd = peer._hwnd;
			this._parent = peer;
			return true;
		}

		// Token: 0x06000C6B RID: 3179 RVA: 0x000864F4 File Offset: 0x00084AF4
		internal virtual bool IsDataItemAutomationPeer()
		{
			return false;
		}

		// Token: 0x06000C6C RID: 3180 RVA: 0x000864F4 File Offset: 0x00084AF4
		internal virtual bool IgnoreUpdatePeer()
		{
			return false;
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x00087B63 File Offset: 0x00086163
		internal virtual void AddToParentProxyWeakRefCache()
		{
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x000A2004 File Offset: 0x000A0604
		private bool isDescendantOf(AutomationPeer parent)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			List<AutomationPeer> children = parent.GetChildren();
			if (children == null)
			{
				return false;
			}
			int count = children.Count;
			for (int i = 0; i < count; i++)
			{
				AutomationPeer automationPeer = children[i];
				if (automationPeer == this || this.isDescendantOf(automationPeer))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x000A2058 File Offset: 0x000A0658
		protected virtual HostedWindowWrapper GetHostRawElementProviderCore()
		{
			HostedWindowWrapper result = null;
			if (this.GetParent() == null)
			{
				result = HostedWindowWrapper.CreateInternal(this.Hwnd);
			}
			return result;
		}

		// Token: 0x06000C70 RID: 3184 RVA: 0x000A207C File Offset: 0x000A067C
		internal HostedWindowWrapper GetHostRawElementProvider()
		{
			return this.GetHostRawElementProviderCore();
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000C71 RID: 3185 RVA: 0x000864F4 File Offset: 0x00084AF4
		protected internal virtual bool IsHwndHost
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000C72 RID: 3186
		protected abstract Rect GetBoundingRectangleCore();

		// Token: 0x06000C73 RID: 3187
		protected abstract bool IsOffscreenCore();

		// Token: 0x06000C74 RID: 3188
		protected abstract AutomationOrientation GetOrientationCore();

		// Token: 0x06000C75 RID: 3189
		protected abstract string GetItemTypeCore();

		// Token: 0x06000C76 RID: 3190
		protected abstract string GetClassNameCore();

		// Token: 0x06000C77 RID: 3191
		protected abstract string GetItemStatusCore();

		// Token: 0x06000C78 RID: 3192
		protected abstract bool IsRequiredForFormCore();

		// Token: 0x06000C79 RID: 3193
		protected abstract bool IsKeyboardFocusableCore();

		// Token: 0x06000C7A RID: 3194
		protected abstract bool HasKeyboardFocusCore();

		// Token: 0x06000C7B RID: 3195
		protected abstract bool IsEnabledCore();

		// Token: 0x06000C7C RID: 3196
		protected abstract bool IsPasswordCore();

		// Token: 0x06000C7D RID: 3197
		protected abstract string GetAutomationIdCore();

		// Token: 0x06000C7E RID: 3198
		protected abstract string GetNameCore();

		// Token: 0x06000C7F RID: 3199
		protected abstract AutomationControlType GetAutomationControlTypeCore();

		// Token: 0x06000C80 RID: 3200 RVA: 0x000A2084 File Offset: 0x000A0684
		protected virtual string GetLocalizedControlTypeCore()
		{
			return this.GetControlType().LocalizedControlType;
		}

		// Token: 0x06000C81 RID: 3201
		protected abstract bool IsContentElementCore();

		// Token: 0x06000C82 RID: 3202
		protected abstract bool IsControlElementCore();

		// Token: 0x06000C83 RID: 3203
		protected abstract AutomationPeer GetLabeledByCore();

		// Token: 0x06000C84 RID: 3204
		protected abstract string GetHelpTextCore();

		// Token: 0x06000C85 RID: 3205
		protected abstract string GetAcceleratorKeyCore();

		// Token: 0x06000C86 RID: 3206
		protected abstract string GetAccessKeyCore();

		// Token: 0x06000C87 RID: 3207
		protected abstract Point GetClickablePointCore();

		// Token: 0x06000C88 RID: 3208
		protected abstract void SetFocusCore();

		// Token: 0x06000C89 RID: 3209 RVA: 0x000864F4 File Offset: 0x00084AF4
		protected virtual AutomationLiveSetting GetLiveSettingCore()
		{
			return AutomationLiveSetting.Off;
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x000884F9 File Offset: 0x00086AF9
		protected virtual List<AutomationPeer> GetControlledPeersCore()
		{
			return null;
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x000A2091 File Offset: 0x000A0691
		protected virtual int GetSizeOfSetCore()
		{
			return -1;
		}

		// Token: 0x06000C8C RID: 3212 RVA: 0x000A2091 File Offset: 0x000A0691
		protected virtual int GetPositionInSetCore()
		{
			return -1;
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x000A2094 File Offset: 0x000A0694
		internal virtual Rect GetVisibleBoundingRectCore()
		{
			return this.GetBoundingRectangle();
		}

		// Token: 0x06000C8E RID: 3214 RVA: 0x000A209C File Offset: 0x000A069C
		public Rect GetBoundingRectangle()
		{
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			try
			{
				this._publicCallInProgress = true;
				this._boundingRectangle = this.GetBoundingRectangleCore();
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return this._boundingRectangle;
		}

		// Token: 0x06000C8F RID: 3215 RVA: 0x000A20F8 File Offset: 0x000A06F8
		public bool IsOffscreen()
		{
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			try
			{
				this._publicCallInProgress = true;
				this._isOffscreen = this.IsOffscreenCore();
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return this._isOffscreen;
		}

		// Token: 0x06000C90 RID: 3216 RVA: 0x000A2154 File Offset: 0x000A0754
		public AutomationOrientation GetOrientation()
		{
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			AutomationOrientation orientationCore;
			try
			{
				this._publicCallInProgress = true;
				orientationCore = this.GetOrientationCore();
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return orientationCore;
		}

		// Token: 0x06000C91 RID: 3217 RVA: 0x000A21A4 File Offset: 0x000A07A4
		public string GetItemType()
		{
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			string itemTypeCore;
			try
			{
				this._publicCallInProgress = true;
				itemTypeCore = this.GetItemTypeCore();
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return itemTypeCore;
		}

		// Token: 0x06000C92 RID: 3218 RVA: 0x000A21F4 File Offset: 0x000A07F4
		public string GetClassName()
		{
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			string classNameCore;
			try
			{
				this._publicCallInProgress = true;
				classNameCore = this.GetClassNameCore();
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return classNameCore;
		}

		// Token: 0x06000C93 RID: 3219 RVA: 0x000A2244 File Offset: 0x000A0844
		public string GetItemStatus()
		{
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			try
			{
				this._publicCallInProgress = true;
				this._itemStatus = this.GetItemStatusCore();
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return this._itemStatus;
		}

		// Token: 0x06000C94 RID: 3220 RVA: 0x000A22A0 File Offset: 0x000A08A0
		public bool IsRequiredForForm()
		{
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			bool result;
			try
			{
				this._publicCallInProgress = true;
				result = this.IsRequiredForFormCore();
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return result;
		}

		// Token: 0x06000C95 RID: 3221 RVA: 0x000A22F0 File Offset: 0x000A08F0
		public bool IsKeyboardFocusable()
		{
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			bool result;
			try
			{
				this._publicCallInProgress = true;
				result = this.IsKeyboardFocusableCore();
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return result;
		}

		// Token: 0x06000C96 RID: 3222 RVA: 0x000A2340 File Offset: 0x000A0940
		public bool HasKeyboardFocus()
		{
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			bool result;
			try
			{
				this._publicCallInProgress = true;
				result = this.HasKeyboardFocusCore();
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return result;
		}

		// Token: 0x06000C97 RID: 3223 RVA: 0x000A2390 File Offset: 0x000A0990
		public bool IsEnabled()
		{
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			try
			{
				this._publicCallInProgress = true;
				this._isEnabled = this.IsEnabledCore();
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return this._isEnabled;
		}

		// Token: 0x06000C98 RID: 3224 RVA: 0x000A23EC File Offset: 0x000A09EC
		public bool IsPassword()
		{
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			bool result;
			try
			{
				this._publicCallInProgress = true;
				result = this.IsPasswordCore();
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return result;
		}

		// Token: 0x06000C99 RID: 3225 RVA: 0x000A243C File Offset: 0x000A0A3C
		public string GetAutomationId()
		{
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			string automationIdCore;
			try
			{
				this._publicCallInProgress = true;
				automationIdCore = this.GetAutomationIdCore();
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return automationIdCore;
		}

		// Token: 0x06000C9A RID: 3226 RVA: 0x000A248C File Offset: 0x000A0A8C
		public string GetName()
		{
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			try
			{
				this._publicCallInProgress = true;
				this._name = this.GetNameCore();
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return this._name;
		}

		// Token: 0x06000C9B RID: 3227 RVA: 0x000A24E8 File Offset: 0x000A0AE8
		public AutomationControlType GetAutomationControlType()
		{
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			AutomationControlType automationControlTypeCore;
			try
			{
				this._publicCallInProgress = true;
				automationControlTypeCore = this.GetAutomationControlTypeCore();
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return automationControlTypeCore;
		}

		// Token: 0x06000C9C RID: 3228 RVA: 0x000A2538 File Offset: 0x000A0B38
		public string GetLocalizedControlType()
		{
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			string localizedControlTypeCore;
			try
			{
				this._publicCallInProgress = true;
				localizedControlTypeCore = this.GetLocalizedControlTypeCore();
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return localizedControlTypeCore;
		}

		// Token: 0x06000C9D RID: 3229 RVA: 0x000A2588 File Offset: 0x000A0B88
		public bool IsContentElement()
		{
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			bool result;
			try
			{
				this._publicCallInProgress = true;
				result = (this.IsControlElementPrivate() && this.IsContentElementCore());
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return result;
		}

		// Token: 0x06000C9E RID: 3230 RVA: 0x000A25E4 File Offset: 0x000A0BE4
		public bool IsControlElement()
		{
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			bool result;
			try
			{
				this._publicCallInProgress = true;
				result = this.IsControlElementPrivate();
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return result;
		}

		// Token: 0x06000C9F RID: 3231 RVA: 0x000A2634 File Offset: 0x000A0C34
		private bool IsControlElementPrivate()
		{
			return this.IsControlElementCore();
		}

		// Token: 0x06000CA0 RID: 3232 RVA: 0x000A263C File Offset: 0x000A0C3C
		public AutomationPeer GetLabeledBy()
		{
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			AutomationPeer labeledByCore;
			try
			{
				this._publicCallInProgress = true;
				labeledByCore = this.GetLabeledByCore();
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return labeledByCore;
		}

		// Token: 0x06000CA1 RID: 3233 RVA: 0x000A268C File Offset: 0x000A0C8C
		public string GetHelpText()
		{
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			string helpTextCore;
			try
			{
				this._publicCallInProgress = true;
				helpTextCore = this.GetHelpTextCore();
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return helpTextCore;
		}

		// Token: 0x06000CA2 RID: 3234 RVA: 0x000A26DC File Offset: 0x000A0CDC
		public string GetAcceleratorKey()
		{
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			string acceleratorKeyCore;
			try
			{
				this._publicCallInProgress = true;
				acceleratorKeyCore = this.GetAcceleratorKeyCore();
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return acceleratorKeyCore;
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x000A272C File Offset: 0x000A0D2C
		public string GetAccessKey()
		{
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			string accessKeyCore;
			try
			{
				this._publicCallInProgress = true;
				accessKeyCore = this.GetAccessKeyCore();
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return accessKeyCore;
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x000A277C File Offset: 0x000A0D7C
		public Point GetClickablePoint()
		{
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			Point clickablePointCore;
			try
			{
				this._publicCallInProgress = true;
				clickablePointCore = this.GetClickablePointCore();
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return clickablePointCore;
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x000A27CC File Offset: 0x000A0DCC
		public void SetFocus()
		{
			if (this._publicSetFocusInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			try
			{
				this._publicSetFocusInProgress = true;
				this.SetFocusCore();
			}
			finally
			{
				this._publicSetFocusInProgress = false;
			}
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x000A281C File Offset: 0x000A0E1C
		public AutomationLiveSetting GetLiveSetting()
		{
			AutomationLiveSetting result = AutomationLiveSetting.Off;
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			try
			{
				this._publicCallInProgress = true;
				result = this.GetLiveSettingCore();
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return result;
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x000A2870 File Offset: 0x000A0E70
		public List<AutomationPeer> GetControlledPeers()
		{
			List<AutomationPeer> result = null;
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			try
			{
				this._publicCallInProgress = true;
				result = this.GetControlledPeersCore();
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return result;
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x000A28C4 File Offset: 0x000A0EC4
		private IRawElementProviderSimple[] GetControllerForProviderArray()
		{
			List<AutomationPeer> controlledPeers = this.GetControlledPeers();
			IRawElementProviderSimple[] array = null;
			if (controlledPeers != null)
			{
				array = new IRawElementProviderSimple[controlledPeers.Count];
				for (int i = 0; i < controlledPeers.Count; i++)
				{
					array[i] = this.ProviderFromPeer(controlledPeers[i]);
				}
			}
			return array;
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x000A290C File Offset: 0x000A0F0C
		public int GetSizeOfSet()
		{
			int result = -1;
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			try
			{
				this._publicCallInProgress = true;
				result = this.GetSizeOfSetCore();
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return result;
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x000A2960 File Offset: 0x000A0F60
		public int GetPositionInSet()
		{
			int result = -1;
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			try
			{
				this._publicCallInProgress = true;
				result = this.GetPositionInSetCore();
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return result;
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x000A29B4 File Offset: 0x000A0FB4
		public AutomationPeer GetParent()
		{
			return this._parent;
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x000A29BC File Offset: 0x000A0FBC
		public List<AutomationPeer> GetChildren()
		{
			if (this._publicCallInProgress)
			{
				throw new InvalidOperationException(SR.Get("Automation_RecursivePublicCall"));
			}
			try
			{
				this._publicCallInProgress = true;
				this.EnsureChildren();
			}
			finally
			{
				this._publicCallInProgress = false;
			}
			return this._children;
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x000A2A10 File Offset: 0x000A1010
		public void ResetChildrenCache()
		{
			using (this.UpdateChildren())
			{
			}
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x000A2A40 File Offset: 0x000A1040
		internal int[] GetRuntimeId()
		{
			return new int[]
			{
				7,
				SafeNativeMethods.GetCurrentProcessId(),
				this.GetHashCode()
			};
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x000A2A5D File Offset: 0x000A105D
		internal string GetFrameworkId()
		{
			return "WPF";
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x000A2A64 File Offset: 0x000A1064
		internal AutomationPeer GetFirstChild()
		{
			AutomationPeer automationPeer = null;
			this.EnsureChildren();
			if (this._children != null && this._children.Count > 0)
			{
				automationPeer = this._children[0];
				automationPeer.ChooseIterationParent(this);
			}
			return automationPeer;
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x000A2AA4 File Offset: 0x000A10A4
		private void EnsureChildren()
		{
			if (!this._childrenValid || this._ancestorsInvalid)
			{
				this._children = this.GetChildrenCore();
				if (this._children != null)
				{
					int count = this._children.Count;
					for (int i = 0; i < count; i++)
					{
						this._children[i]._parent = this;
						this._children[i]._index = i;
						this._children[i]._hwnd = this._hwnd;
					}
				}
				this._childrenValid = true;
			}
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x000A2B2F File Offset: 0x000A112F
		internal void ForceEnsureChildren()
		{
			this._childrenValid = false;
			this.EnsureChildren();
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x000A2B40 File Offset: 0x000A1140
		internal AutomationPeer GetLastChild()
		{
			AutomationPeer automationPeer = null;
			this.EnsureChildren();
			if (this._children != null && this._children.Count > 0)
			{
				automationPeer = this._children[this._children.Count - 1];
				automationPeer.ChooseIterationParent(this);
			}
			return automationPeer;
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x000884F9 File Offset: 0x00086AF9
		[FriendAccessAllowed]
		internal virtual InteropAutomationProvider GetInteropChild()
		{
			return null;
		}

		// Token: 0x06000CB5 RID: 3253 RVA: 0x000A2B8C File Offset: 0x000A118C
		internal AutomationPeer GetNextSibling()
		{
			AutomationPeer automationPeer = null;
			AutomationPeer iterationParent = this.IterationParent;
			if (iterationParent != null)
			{
				iterationParent.EnsureChildren();
				if (iterationParent._children != null && this._index >= 0 && this._index + 1 < iterationParent._children.Count && iterationParent._children[this._index] == this)
				{
					automationPeer = iterationParent._children[this._index + 1];
					automationPeer.IterationParent = iterationParent;
				}
			}
			return automationPeer;
		}

		// Token: 0x06000CB6 RID: 3254 RVA: 0x000A2C04 File Offset: 0x000A1204
		internal AutomationPeer GetPreviousSibling()
		{
			AutomationPeer automationPeer = null;
			AutomationPeer iterationParent = this.IterationParent;
			if (iterationParent != null)
			{
				iterationParent.EnsureChildren();
				if (iterationParent._children != null && this._index - 1 >= 0 && this._index < iterationParent._children.Count && iterationParent._children[this._index] == this)
				{
					automationPeer = iterationParent._children[this._index - 1];
					automationPeer.IterationParent = iterationParent;
				}
			}
			return automationPeer;
		}

		// Token: 0x06000CB7 RID: 3255 RVA: 0x000A2C7C File Offset: 0x000A127C
		private void ChooseIterationParent(AutomationPeer caller)
		{
			AutomationPeer iterationParent;
			if (this._parent == caller || this._parent == null)
			{
				iterationParent = this._parent;
			}
			else
			{
				this._parent.EnsureChildren();
				iterationParent = ((this._parent._children == null || this._parent._children.Count == caller._children.Count) ? this._parent : caller);
			}
			this.IterationParent = iterationParent;
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x06000CB8 RID: 3256 RVA: 0x000A2CE9 File Offset: 0x000A12E9
		// (set) Token: 0x06000CB9 RID: 3257 RVA: 0x000A2D0C File Offset: 0x000A130C
		private AutomationPeer IterationParent
		{
			get
			{
				if (this._hasIterationParent)
				{
					return ((AutomationPeer.PeerRecord)this._eventsSourceOrPeerRecord).IterationParent;
				}
				return this._parent;
			}
			set
			{
				if (value == this._parent)
				{
					if (this._hasIterationParent)
					{
						this._eventsSourceOrPeerRecord = this.EventsSource;
						this._hasIterationParent = false;
						return;
					}
				}
				else
				{
					if (!this._hasIterationParent)
					{
						AutomationPeer.PeerRecord eventsSourceOrPeerRecord = new AutomationPeer.PeerRecord
						{
							EventsSource = this.EventsSource,
							IterationParent = value
						};
						this._eventsSourceOrPeerRecord = eventsSourceOrPeerRecord;
						this._hasIterationParent = true;
						return;
					}
					((AutomationPeer.PeerRecord)this._eventsSourceOrPeerRecord).IterationParent = value;
				}
			}
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x000A2D80 File Offset: 0x000A1380
		internal ControlType GetControlType()
		{
			ControlType result = null;
			switch (this.GetAutomationControlTypeCore())
			{
			case AutomationControlType.Button:
				result = ControlType.Button;
				break;
			case AutomationControlType.Calendar:
				result = ControlType.Calendar;
				break;
			case AutomationControlType.CheckBox:
				result = ControlType.CheckBox;
				break;
			case AutomationControlType.ComboBox:
				result = ControlType.ComboBox;
				break;
			case AutomationControlType.Edit:
				result = ControlType.Edit;
				break;
			case AutomationControlType.Hyperlink:
				result = ControlType.Hyperlink;
				break;
			case AutomationControlType.Image:
				result = ControlType.Image;
				break;
			case AutomationControlType.ListItem:
				result = ControlType.ListItem;
				break;
			case AutomationControlType.List:
				result = ControlType.List;
				break;
			case AutomationControlType.Menu:
				result = ControlType.Menu;
				break;
			case AutomationControlType.MenuBar:
				result = ControlType.MenuBar;
				break;
			case AutomationControlType.MenuItem:
				result = ControlType.MenuItem;
				break;
			case AutomationControlType.ProgressBar:
				result = ControlType.ProgressBar;
				break;
			case AutomationControlType.RadioButton:
				result = ControlType.RadioButton;
				break;
			case AutomationControlType.ScrollBar:
				result = ControlType.ScrollBar;
				break;
			case AutomationControlType.Slider:
				result = ControlType.Slider;
				break;
			case AutomationControlType.Spinner:
				result = ControlType.Spinner;
				break;
			case AutomationControlType.StatusBar:
				result = ControlType.StatusBar;
				break;
			case AutomationControlType.Tab:
				result = ControlType.Tab;
				break;
			case AutomationControlType.TabItem:
				result = ControlType.TabItem;
				break;
			case AutomationControlType.Text:
				result = ControlType.Text;
				break;
			case AutomationControlType.ToolBar:
				result = ControlType.ToolBar;
				break;
			case AutomationControlType.ToolTip:
				result = ControlType.ToolTip;
				break;
			case AutomationControlType.Tree:
				result = ControlType.Tree;
				break;
			case AutomationControlType.TreeItem:
				result = ControlType.TreeItem;
				break;
			case AutomationControlType.Custom:
				result = ControlType.Custom;
				break;
			case AutomationControlType.Group:
				result = ControlType.Group;
				break;
			case AutomationControlType.Thumb:
				result = ControlType.Thumb;
				break;
			case AutomationControlType.DataGrid:
				result = ControlType.DataGrid;
				break;
			case AutomationControlType.DataItem:
				result = ControlType.DataItem;
				break;
			case AutomationControlType.Document:
				result = ControlType.Document;
				break;
			case AutomationControlType.SplitButton:
				result = ControlType.SplitButton;
				break;
			case AutomationControlType.Window:
				result = ControlType.Window;
				break;
			case AutomationControlType.Pane:
				result = ControlType.Pane;
				break;
			case AutomationControlType.Header:
				result = ControlType.Header;
				break;
			case AutomationControlType.HeaderItem:
				result = ControlType.HeaderItem;
				break;
			case AutomationControlType.Table:
				result = ControlType.Table;
				break;
			case AutomationControlType.TitleBar:
				result = ControlType.TitleBar;
				break;
			case AutomationControlType.Separator:
				result = ControlType.Separator;
				break;
			}
			return result;
		}

		// Token: 0x06000CBB RID: 3259 RVA: 0x000A2FB6 File Offset: 0x000A15B6
		public AutomationPeer GetPeerFromPoint(Point point)
		{
			return this.GetPeerFromPointCore(point);
		}

		// Token: 0x06000CBC RID: 3260 RVA: 0x000A2FC0 File Offset: 0x000A15C0
		protected virtual AutomationPeer GetPeerFromPointCore(Point point)
		{
			AutomationPeer automationPeer = null;
			if (!this.IsOffscreen())
			{
				List<AutomationPeer> children = this.GetChildren();
				if (children != null)
				{
					int num = children.Count - 1;
					while (num >= 0 && automationPeer == null)
					{
						automationPeer = children[num].GetPeerFromPoint(point);
						num--;
					}
				}
				if (automationPeer == null && this.GetVisibleBoundingRect().Contains(point))
				{
					automationPeer = this;
				}
			}
			return automationPeer;
		}

		// Token: 0x06000CBD RID: 3261 RVA: 0x000A301C File Offset: 0x000A161C
		internal Rect GetVisibleBoundingRect()
		{
			return this.GetVisibleBoundingRectCore();
		}

		// Token: 0x06000CBE RID: 3262 RVA: 0x000A3024 File Offset: 0x000A1624
		protected internal IRawElementProviderSimple ProviderFromPeer(AutomationPeer peer)
		{
			AutomationPeer referencePeer = this;
			AutomationPeer eventsSource;
			if (peer == this && (eventsSource = this.EventsSource) != null)
			{
				peer = (referencePeer = eventsSource);
			}
			return ElementProxy.StaticWrap(peer, referencePeer);
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x000A3050 File Offset: 0x000A1650
		private IRawElementProviderSimple ProviderFromPeerNoDelegation(AutomationPeer peer)
		{
			return ElementProxy.StaticWrap(peer, this);
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000CC0 RID: 3264 RVA: 0x000A3066 File Offset: 0x000A1666
		// (set) Token: 0x06000CC1 RID: 3265 RVA: 0x000A308C File Offset: 0x000A168C
		public AutomationPeer EventsSource
		{
			get
			{
				if (this._hasIterationParent)
				{
					return ((AutomationPeer.PeerRecord)this._eventsSourceOrPeerRecord).EventsSource;
				}
				return (AutomationPeer)this._eventsSourceOrPeerRecord;
			}
			set
			{
				if (!this._hasIterationParent)
				{
					this._eventsSourceOrPeerRecord = value;
					return;
				}
				((AutomationPeer.PeerRecord)this._eventsSourceOrPeerRecord).EventsSource = value;
			}
		}

		// Token: 0x06000CC2 RID: 3266 RVA: 0x000A30B0 File Offset: 0x000A16B0
		protected AutomationPeer PeerFromProvider(IRawElementProviderSimple provider)
		{
			ElementProxy elementProxy = provider as ElementProxy;
			if (elementProxy != null)
			{
				return elementProxy.Peer;
			}
			return null;
		}

		// Token: 0x06000CC3 RID: 3267 RVA: 0x000A30CF File Offset: 0x000A16CF
		internal void FireAutomationEvents()
		{
			this.UpdateSubtree();
		}

		// Token: 0x06000CC4 RID: 3268 RVA: 0x000A30D8 File Offset: 0x000A16D8
		private void RaisePropertyChangedInternal(IRawElementProviderSimple provider, AutomationProperty propertyId, object oldValue, object newValue)
		{
			if (provider != null && EventMap.HasRegisteredEvent(AutomationEvents.PropertyChanged))
			{
				AutomationPropertyChangedEventArgs e = new AutomationPropertyChangedEventArgs(propertyId, oldValue, newValue);
				AutomationInteropProvider.RaiseAutomationPropertyChangedEvent(provider, e);
			}
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x000A3104 File Offset: 0x000A1704
		internal void UpdateChildrenInternal(int invalidateLimit)
		{
			List<AutomationPeer> children = this._children;
			List<AutomationPeer> list = null;
			Hashtable hashtable = null;
			this._childrenValid = false;
			this.EnsureChildren();
			if (!EventMap.HasRegisteredEvent(AutomationEvents.StructureChanged))
			{
				return;
			}
			if (children != null)
			{
				hashtable = new Hashtable();
				int count = children.Count;
				for (int i = 0; i < count; i++)
				{
					if (!hashtable.Contains(children[i]))
					{
						hashtable.Add(children[i], null);
					}
				}
			}
			int num = 0;
			if (this._children != null)
			{
				int count2 = this._children.Count;
				for (int j = 0; j < count2; j++)
				{
					AutomationPeer automationPeer = this._children[j];
					if (hashtable != null && hashtable.ContainsKey(automationPeer))
					{
						hashtable.Remove(automationPeer);
					}
					else
					{
						if (list == null)
						{
							list = new List<AutomationPeer>();
						}
						num++;
						if (num <= invalidateLimit)
						{
							list.Add(automationPeer);
						}
					}
				}
			}
			int num2 = (hashtable == null) ? 0 : hashtable.Count;
			if (num2 + num > invalidateLimit)
			{
				StructureChangeType structureChangeType;
				if (num == 0)
				{
					structureChangeType = StructureChangeType.ChildrenBulkRemoved;
				}
				else if (num2 == 0)
				{
					structureChangeType = StructureChangeType.ChildrenBulkAdded;
				}
				else
				{
					structureChangeType = StructureChangeType.ChildrenInvalidated;
				}
				IRawElementProviderSimple rawElementProviderSimple = this.ProviderFromPeerNoDelegation(this);
				if (rawElementProviderSimple != null)
				{
					int[] runtimeId = this.GetRuntimeId();
					AutomationInteropProvider.RaiseStructureChangedEvent(rawElementProviderSimple, new StructureChangedEventArgs(structureChangeType, runtimeId));
					return;
				}
			}
			else
			{
				if (num2 > 0)
				{
					IRawElementProviderSimple rawElementProviderSimple2 = this.ProviderFromPeerNoDelegation(this);
					if (rawElementProviderSimple2 != null)
					{
						foreach (object obj in hashtable.Keys)
						{
							int[] runtimeId2 = ((AutomationPeer)obj).GetRuntimeId();
							AutomationInteropProvider.RaiseStructureChangedEvent(rawElementProviderSimple2, new StructureChangedEventArgs(StructureChangeType.ChildRemoved, runtimeId2));
						}
					}
				}
				if (num > 0)
				{
					foreach (AutomationPeer automationPeer2 in list)
					{
						IRawElementProviderSimple rawElementProviderSimple3 = this.ProviderFromPeerNoDelegation(automationPeer2);
						if (rawElementProviderSimple3 != null)
						{
							int[] runtimeId3 = automationPeer2.GetRuntimeId();
							AutomationInteropProvider.RaiseStructureChangedEvent(rawElementProviderSimple3, new StructureChangedEventArgs(StructureChangeType.ChildAdded, runtimeId3));
						}
					}
				}
			}
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x000A3304 File Offset: 0x000A1904
		internal virtual IDisposable UpdateChildren()
		{
			this.UpdateChildrenInternal(20);
			return null;
		}

		// Token: 0x06000CC7 RID: 3271 RVA: 0x000A3310 File Offset: 0x000A1910
		[FriendAccessAllowed]
		internal void UpdateSubtree()
		{
			ContextLayoutManager contextLayoutManager = ContextLayoutManager.From(base.Dispatcher);
			if (contextLayoutManager != null)
			{
				contextLayoutManager.AutomationSyncUpdateCounter++;
				try
				{
					IRawElementProviderSimple rawElementProviderSimple = null;
					bool flag = EventMap.HasRegisteredEvent(AutomationEvents.PropertyChanged);
					bool flag2 = EventMap.HasRegisteredEvent(AutomationEvents.StructureChanged);
					if (flag)
					{
						string itemStatusCore = this.GetItemStatusCore();
						if (itemStatusCore != this._itemStatus)
						{
							if (rawElementProviderSimple == null)
							{
								rawElementProviderSimple = this.ProviderFromPeerNoDelegation(this);
							}
							this.RaisePropertyChangedInternal(rawElementProviderSimple, AutomationElementIdentifiers.ItemStatusProperty, this._itemStatus, itemStatusCore);
							this._itemStatus = itemStatusCore;
						}
						string nameCore = this.GetNameCore();
						if (nameCore != this._name)
						{
							if (rawElementProviderSimple == null)
							{
								rawElementProviderSimple = this.ProviderFromPeerNoDelegation(this);
							}
							this.RaisePropertyChangedInternal(rawElementProviderSimple, AutomationElementIdentifiers.NameProperty, this._name, nameCore);
							this._name = nameCore;
						}
						bool flag3 = this.IsOffscreenCore();
						if (flag3 != this._isOffscreen)
						{
							if (rawElementProviderSimple == null)
							{
								rawElementProviderSimple = this.ProviderFromPeerNoDelegation(this);
							}
							this.RaisePropertyChangedInternal(rawElementProviderSimple, AutomationElementIdentifiers.IsOffscreenProperty, this._isOffscreen, flag3);
							this._isOffscreen = flag3;
						}
						bool flag4 = this.IsEnabledCore();
						if (flag4 != this._isEnabled)
						{
							if (rawElementProviderSimple == null)
							{
								rawElementProviderSimple = this.ProviderFromPeerNoDelegation(this);
							}
							this.RaisePropertyChangedInternal(rawElementProviderSimple, AutomationElementIdentifiers.IsEnabledProperty, this._isEnabled, flag4);
							this._isEnabled = flag4;
						}
					}
					if (this._childrenValid ? (this.AncestorsInvalid || ControlType.Custom == this.GetControlType()) : (flag2 || flag))
					{
						using (this.UpdateChildren())
						{
							this.AncestorsInvalid = false;
							for (AutomationPeer automationPeer = this.GetFirstChild(); automationPeer != null; automationPeer = automationPeer.GetNextSibling())
							{
								automationPeer.UpdateSubtree();
							}
						}
					}
					this.AncestorsInvalid = false;
					this._invalidated = false;
				}
				finally
				{
					contextLayoutManager.AutomationSyncUpdateCounter--;
				}
			}
		}

		// Token: 0x06000CC8 RID: 3272 RVA: 0x000A350C File Offset: 0x000A1B0C
		internal void InvalidateAncestorsRecursive()
		{
			if (!this.AncestorsInvalid)
			{
				this.AncestorsInvalid = true;
				if (this.EventsSource != null)
				{
					this.EventsSource.InvalidateAncestorsRecursive();
				}
				if (this._parent != null)
				{
					this._parent.InvalidateAncestorsRecursive();
				}
			}
		}

		// Token: 0x06000CC9 RID: 3273 RVA: 0x000A3544 File Offset: 0x000A1B44
		private static object UpdatePeer(object arg)
		{
			AutomationPeer automationPeer = (AutomationPeer)arg;
			if (!automationPeer.IgnoreUpdatePeer())
			{
				automationPeer.UpdateSubtree();
			}
			return null;
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x000A3567 File Offset: 0x000A1B67
		internal void AddToAutomationEventList()
		{
			if (!this._addedToEventList)
			{
				ContextLayoutManager.From(base.Dispatcher).AutomationEvents.Add(this);
				this._addedToEventList = true;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000CCB RID: 3275 RVA: 0x000A358F File Offset: 0x000A1B8F
		// (set) Token: 0x06000CCC RID: 3276 RVA: 0x000A3597 File Offset: 0x000A1B97
		internal IntPtr Hwnd
		{
			get
			{
				return this._hwnd;
			}
			set
			{
				this._hwnd = value;
			}
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x000A35A0 File Offset: 0x000A1BA0
		internal object GetWrappedPattern(int patternId)
		{
			object result = null;
			AutomationPeer.PatternInfo patternInfo = (AutomationPeer.PatternInfo)AutomationPeer.s_patternInfo[patternId];
			if (patternInfo != null)
			{
				object pattern = this.GetPattern(patternInfo.PatternInterface);
				if (pattern != null)
				{
					result = patternInfo.WrapObject(this, pattern);
				}
			}
			return result;
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x000A35E8 File Offset: 0x000A1BE8
		internal object GetPropertyValue(int propertyId)
		{
			object result = null;
			AutomationPeer.GetProperty getProperty = (AutomationPeer.GetProperty)AutomationPeer.s_propertyInfo[propertyId];
			if (getProperty != null)
			{
				result = getProperty(this);
			}
			return result;
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000CCF RID: 3279 RVA: 0x000A3619 File Offset: 0x000A1C19
		// (set) Token: 0x06000CD0 RID: 3280 RVA: 0x000A3621 File Offset: 0x000A1C21
		internal virtual bool AncestorsInvalid
		{
			get
			{
				return this._ancestorsInvalid;
			}
			set
			{
				this._ancestorsInvalid = value;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000CD1 RID: 3281 RVA: 0x000A362A File Offset: 0x000A1C2A
		// (set) Token: 0x06000CD2 RID: 3282 RVA: 0x000A3632 File Offset: 0x000A1C32
		internal bool ChildrenValid
		{
			get
			{
				return this._childrenValid;
			}
			set
			{
				this._childrenValid = value;
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000CD3 RID: 3283 RVA: 0x000A363B File Offset: 0x000A1C3B
		// (set) Token: 0x06000CD4 RID: 3284 RVA: 0x000A3643 File Offset: 0x000A1C43
		internal bool IsInteropPeer
		{
			get
			{
				return this._isInteropPeer;
			}
			set
			{
				this._isInteropPeer = value;
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000CD5 RID: 3285 RVA: 0x000A364C File Offset: 0x000A1C4C
		internal int Index
		{
			get
			{
				return this._index;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000CD6 RID: 3286 RVA: 0x000A3654 File Offset: 0x000A1C54
		internal List<AutomationPeer> Children
		{
			get
			{
				return this._children;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000CD7 RID: 3287 RVA: 0x000A365C File Offset: 0x000A1C5C
		// (set) Token: 0x06000CD8 RID: 3288 RVA: 0x000A3664 File Offset: 0x000A1C64
		internal WeakReference ElementProxyWeakReference
		{
			get
			{
				return this._elementProxyWeakReference;
			}
			set
			{
				if (value.Target is ElementProxy)
				{
					this._elementProxyWeakReference = value;
				}
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000CD9 RID: 3289 RVA: 0x0009076A File Offset: 0x0008ED6A
		internal bool IncludeInvisibleElementsInControlView
		{
			get
			{
				return AccessibilitySwitches.UseNetFx472CompatibleAccessibilityFeatures;
			}
		}

		// Token: 0x06000CDA RID: 3290 RVA: 0x000A367C File Offset: 0x000A1C7C
		private static void Initialize()
		{
			AutomationPeer.s_patternInfo = new Hashtable();
			AutomationPeer.s_patternInfo[InvokePatternIdentifiers.Pattern.Id] = new AutomationPeer.PatternInfo(InvokePatternIdentifiers.Pattern.Id, new AutomationPeer.WrapObject(InvokeProviderWrapper.Wrap), PatternInterface.Invoke);
			AutomationPeer.s_patternInfo[SelectionPatternIdentifiers.Pattern.Id] = new AutomationPeer.PatternInfo(SelectionPatternIdentifiers.Pattern.Id, new AutomationPeer.WrapObject(SelectionProviderWrapper.Wrap), PatternInterface.Selection);
			AutomationPeer.s_patternInfo[ValuePatternIdentifiers.Pattern.Id] = new AutomationPeer.PatternInfo(ValuePatternIdentifiers.Pattern.Id, new AutomationPeer.WrapObject(ValueProviderWrapper.Wrap), PatternInterface.Value);
			AutomationPeer.s_patternInfo[RangeValuePatternIdentifiers.Pattern.Id] = new AutomationPeer.PatternInfo(RangeValuePatternIdentifiers.Pattern.Id, new AutomationPeer.WrapObject(RangeValueProviderWrapper.Wrap), PatternInterface.RangeValue);
			AutomationPeer.s_patternInfo[ScrollPatternIdentifiers.Pattern.Id] = new AutomationPeer.PatternInfo(ScrollPatternIdentifiers.Pattern.Id, new AutomationPeer.WrapObject(ScrollProviderWrapper.Wrap), PatternInterface.Scroll);
			AutomationPeer.s_patternInfo[ScrollItemPatternIdentifiers.Pattern.Id] = new AutomationPeer.PatternInfo(ScrollItemPatternIdentifiers.Pattern.Id, new AutomationPeer.WrapObject(ScrollItemProviderWrapper.Wrap), PatternInterface.ScrollItem);
			AutomationPeer.s_patternInfo[ExpandCollapsePatternIdentifiers.Pattern.Id] = new AutomationPeer.PatternInfo(ExpandCollapsePatternIdentifiers.Pattern.Id, new AutomationPeer.WrapObject(ExpandCollapseProviderWrapper.Wrap), PatternInterface.ExpandCollapse);
			AutomationPeer.s_patternInfo[GridPatternIdentifiers.Pattern.Id] = new AutomationPeer.PatternInfo(GridPatternIdentifiers.Pattern.Id, new AutomationPeer.WrapObject(GridProviderWrapper.Wrap), PatternInterface.Grid);
			AutomationPeer.s_patternInfo[GridItemPatternIdentifiers.Pattern.Id] = new AutomationPeer.PatternInfo(GridItemPatternIdentifiers.Pattern.Id, new AutomationPeer.WrapObject(GridItemProviderWrapper.Wrap), PatternInterface.GridItem);
			AutomationPeer.s_patternInfo[MultipleViewPatternIdentifiers.Pattern.Id] = new AutomationPeer.PatternInfo(MultipleViewPatternIdentifiers.Pattern.Id, new AutomationPeer.WrapObject(MultipleViewProviderWrapper.Wrap), PatternInterface.MultipleView);
			AutomationPeer.s_patternInfo[WindowPatternIdentifiers.Pattern.Id] = new AutomationPeer.PatternInfo(WindowPatternIdentifiers.Pattern.Id, new AutomationPeer.WrapObject(WindowProviderWrapper.Wrap), PatternInterface.Window);
			AutomationPeer.s_patternInfo[SelectionItemPatternIdentifiers.Pattern.Id] = new AutomationPeer.PatternInfo(SelectionItemPatternIdentifiers.Pattern.Id, new AutomationPeer.WrapObject(SelectionItemProviderWrapper.Wrap), PatternInterface.SelectionItem);
			AutomationPeer.s_patternInfo[DockPatternIdentifiers.Pattern.Id] = new AutomationPeer.PatternInfo(DockPatternIdentifiers.Pattern.Id, new AutomationPeer.WrapObject(DockProviderWrapper.Wrap), PatternInterface.Dock);
			AutomationPeer.s_patternInfo[TablePatternIdentifiers.Pattern.Id] = new AutomationPeer.PatternInfo(TablePatternIdentifiers.Pattern.Id, new AutomationPeer.WrapObject(TableProviderWrapper.Wrap), PatternInterface.Table);
			AutomationPeer.s_patternInfo[TableItemPatternIdentifiers.Pattern.Id] = new AutomationPeer.PatternInfo(TableItemPatternIdentifiers.Pattern.Id, new AutomationPeer.WrapObject(TableItemProviderWrapper.Wrap), PatternInterface.TableItem);
			AutomationPeer.s_patternInfo[TogglePatternIdentifiers.Pattern.Id] = new AutomationPeer.PatternInfo(TogglePatternIdentifiers.Pattern.Id, new AutomationPeer.WrapObject(ToggleProviderWrapper.Wrap), PatternInterface.Toggle);
			AutomationPeer.s_patternInfo[TransformPatternIdentifiers.Pattern.Id] = new AutomationPeer.PatternInfo(TransformPatternIdentifiers.Pattern.Id, new AutomationPeer.WrapObject(TransformProviderWrapper.Wrap), PatternInterface.Transform);
			AutomationPeer.s_patternInfo[TextPatternIdentifiers.Pattern.Id] = new AutomationPeer.PatternInfo(TextPatternIdentifiers.Pattern.Id, new AutomationPeer.WrapObject(TextProviderWrapper.Wrap), PatternInterface.Text);
			if (VirtualizedItemPatternIdentifiers.Pattern != null)
			{
				AutomationPeer.s_patternInfo[VirtualizedItemPatternIdentifiers.Pattern.Id] = new AutomationPeer.PatternInfo(VirtualizedItemPatternIdentifiers.Pattern.Id, new AutomationPeer.WrapObject(VirtualizedItemProviderWrapper.Wrap), PatternInterface.VirtualizedItem);
			}
			if (ItemContainerPatternIdentifiers.Pattern != null)
			{
				AutomationPeer.s_patternInfo[ItemContainerPatternIdentifiers.Pattern.Id] = new AutomationPeer.PatternInfo(ItemContainerPatternIdentifiers.Pattern.Id, new AutomationPeer.WrapObject(ItemContainerProviderWrapper.Wrap), PatternInterface.ItemContainer);
			}
			if (SynchronizedInputPatternIdentifiers.Pattern != null)
			{
				AutomationPeer.s_patternInfo[SynchronizedInputPatternIdentifiers.Pattern.Id] = new AutomationPeer.PatternInfo(SynchronizedInputPatternIdentifiers.Pattern.Id, new AutomationPeer.WrapObject(SynchronizedInputProviderWrapper.Wrap), PatternInterface.SynchronizedInput);
			}
			AutomationPeer.s_propertyInfo = new Hashtable();
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.IsControlElementProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.IsControlElement);
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.ControlTypeProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.GetControlType);
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.IsContentElementProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.IsContentElement);
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.LabeledByProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.GetLabeledBy);
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.NativeWindowHandleProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.GetNativeWindowHandle);
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.AutomationIdProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.GetAutomationId);
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.ItemTypeProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.GetItemType);
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.IsPasswordProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.IsPassword);
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.LocalizedControlTypeProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.GetLocalizedControlType);
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.NameProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.GetName);
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.AcceleratorKeyProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.GetAcceleratorKey);
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.AccessKeyProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.GetAccessKey);
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.HasKeyboardFocusProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.HasKeyboardFocus);
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.IsKeyboardFocusableProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.IsKeyboardFocusable);
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.IsEnabledProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.IsEnabled);
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.BoundingRectangleProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.GetBoundingRectangle);
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.ProcessIdProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.GetCurrentProcessId);
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.RuntimeIdProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.GetRuntimeId);
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.ClassNameProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.GetClassName);
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.HelpTextProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.GetHelpText);
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.ClickablePointProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.GetClickablePoint);
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.CultureProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.GetCultureInfo);
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.IsOffscreenProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.IsOffscreen);
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.OrientationProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.GetOrientation);
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.FrameworkIdProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.GetFrameworkId);
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.IsRequiredForFormProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.IsRequiredForForm);
			AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.ItemStatusProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.GetItemStatus);
			if (!AccessibilitySwitches.UseNetFx47CompatibleAccessibilityFeatures && AutomationElementIdentifiers.LiveSettingProperty != null)
			{
				AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.LiveSettingProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.GetLiveSetting);
			}
			if (!AccessibilitySwitches.UseNetFx472CompatibleAccessibilityFeatures && AutomationElementIdentifiers.ControllerForProperty != null)
			{
				AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.ControllerForProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.GetControllerFor);
			}
			if (!AccessibilitySwitches.UseNetFx472CompatibleAccessibilityFeatures && AutomationElementIdentifiers.SizeOfSetProperty != null)
			{
				AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.SizeOfSetProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.GetSizeOfSet);
			}
			if (!AccessibilitySwitches.UseNetFx472CompatibleAccessibilityFeatures && AutomationElementIdentifiers.PositionInSetProperty != null)
			{
				AutomationPeer.s_propertyInfo[AutomationElementIdentifiers.PositionInSetProperty.Id] = new AutomationPeer.GetProperty(AutomationPeer.GetPositionInSet);
			}
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x000A3FCA File Offset: 0x000A25CA
		private static object IsControlElement(AutomationPeer peer)
		{
			return peer.IsControlElement();
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x000A3FD7 File Offset: 0x000A25D7
		private static object GetControlType(AutomationPeer peer)
		{
			return peer.GetControlType().Id;
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x000A3FE9 File Offset: 0x000A25E9
		private static object IsContentElement(AutomationPeer peer)
		{
			return peer.IsContentElement();
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x000A3FF6 File Offset: 0x000A25F6
		private static object GetLabeledBy(AutomationPeer peer)
		{
			return ElementProxy.StaticWrap(peer.GetLabeledBy(), peer);
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x000884F9 File Offset: 0x00086AF9
		private static object GetNativeWindowHandle(AutomationPeer peer)
		{
			return null;
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x000A4004 File Offset: 0x000A2604
		private static object GetAutomationId(AutomationPeer peer)
		{
			return peer.GetAutomationId();
		}

		// Token: 0x06000CE1 RID: 3297 RVA: 0x000A400C File Offset: 0x000A260C
		private static object GetItemType(AutomationPeer peer)
		{
			return peer.GetItemType();
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x000A4014 File Offset: 0x000A2614
		private static object IsPassword(AutomationPeer peer)
		{
			return peer.IsPassword();
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x000A4021 File Offset: 0x000A2621
		private static object GetLocalizedControlType(AutomationPeer peer)
		{
			return peer.GetLocalizedControlType();
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x000A4029 File Offset: 0x000A2629
		private static object GetName(AutomationPeer peer)
		{
			return peer.GetName();
		}

		// Token: 0x06000CE5 RID: 3301 RVA: 0x000A4031 File Offset: 0x000A2631
		private static object GetAcceleratorKey(AutomationPeer peer)
		{
			return peer.GetAcceleratorKey();
		}

		// Token: 0x06000CE6 RID: 3302 RVA: 0x000A4039 File Offset: 0x000A2639
		private static object GetAccessKey(AutomationPeer peer)
		{
			return peer.GetAccessKey();
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x000A4041 File Offset: 0x000A2641
		private static object HasKeyboardFocus(AutomationPeer peer)
		{
			return peer.HasKeyboardFocus();
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x000A404E File Offset: 0x000A264E
		private static object IsKeyboardFocusable(AutomationPeer peer)
		{
			return peer.IsKeyboardFocusable();
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x000A405B File Offset: 0x000A265B
		private static object IsEnabled(AutomationPeer peer)
		{
			return peer.IsEnabled();
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x000A4068 File Offset: 0x000A2668
		private static object GetBoundingRectangle(AutomationPeer peer)
		{
			return peer.GetBoundingRectangle();
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x000A4075 File Offset: 0x000A2675
		private static object GetCurrentProcessId(AutomationPeer peer)
		{
			return SafeNativeMethods.GetCurrentProcessId();
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x000A4081 File Offset: 0x000A2681
		private static object GetRuntimeId(AutomationPeer peer)
		{
			return peer.GetRuntimeId();
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x000A4089 File Offset: 0x000A2689
		private static object GetClassName(AutomationPeer peer)
		{
			return peer.GetClassName();
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x000A4091 File Offset: 0x000A2691
		private static object GetHelpText(AutomationPeer peer)
		{
			return peer.GetHelpText();
		}

		// Token: 0x06000CEF RID: 3311 RVA: 0x000A409C File Offset: 0x000A269C
		private static object GetClickablePoint(AutomationPeer peer)
		{
			Point clickablePoint = peer.GetClickablePoint();
			return new double[]
			{
				clickablePoint.X,
				clickablePoint.Y
			};
		}

		// Token: 0x06000CF0 RID: 3312 RVA: 0x000884F9 File Offset: 0x00086AF9
		private static object GetCultureInfo(AutomationPeer peer)
		{
			return null;
		}

		// Token: 0x06000CF1 RID: 3313 RVA: 0x000A40CA File Offset: 0x000A26CA
		private static object IsOffscreen(AutomationPeer peer)
		{
			return peer.IsOffscreen();
		}

		// Token: 0x06000CF2 RID: 3314 RVA: 0x000A40D7 File Offset: 0x000A26D7
		private static object GetOrientation(AutomationPeer peer)
		{
			return peer.GetOrientation();
		}

		// Token: 0x06000CF3 RID: 3315 RVA: 0x000A40E4 File Offset: 0x000A26E4
		private static object GetFrameworkId(AutomationPeer peer)
		{
			return peer.GetFrameworkId();
		}

		// Token: 0x06000CF4 RID: 3316 RVA: 0x000A40EC File Offset: 0x000A26EC
		private static object IsRequiredForForm(AutomationPeer peer)
		{
			return peer.IsRequiredForForm();
		}

		// Token: 0x06000CF5 RID: 3317 RVA: 0x000A40F9 File Offset: 0x000A26F9
		private static object GetItemStatus(AutomationPeer peer)
		{
			return peer.GetItemStatus();
		}

		// Token: 0x06000CF6 RID: 3318 RVA: 0x000A4101 File Offset: 0x000A2701
		private static object GetLiveSetting(AutomationPeer peer)
		{
			return peer.GetLiveSetting();
		}

		// Token: 0x06000CF7 RID: 3319 RVA: 0x000A410E File Offset: 0x000A270E
		private static object GetControllerFor(AutomationPeer peer)
		{
			return peer.GetControllerForProviderArray();
		}

		// Token: 0x06000CF8 RID: 3320 RVA: 0x000A4116 File Offset: 0x000A2716
		private static object GetSizeOfSet(AutomationPeer peer)
		{
			return peer.GetSizeOfSet();
		}

		// Token: 0x06000CF9 RID: 3321 RVA: 0x000A4123 File Offset: 0x000A2723
		private static object GetPositionInSet(AutomationPeer peer)
		{
			return peer.GetPositionInSet();
		}

		// Token: 0x0400077F RID: 1919
		private static Hashtable s_patternInfo;

		// Token: 0x04000780 RID: 1920
		private static Hashtable s_propertyInfo;

		// Token: 0x04000781 RID: 1921
		private int _index = -1;

		// Token: 0x04000782 RID: 1922
		private IntPtr _hwnd;

		// Token: 0x04000783 RID: 1923
		private List<AutomationPeer> _children;

		// Token: 0x04000784 RID: 1924
		private AutomationPeer _parent;

		// Token: 0x04000785 RID: 1925
		private object _eventsSourceOrPeerRecord;

		// Token: 0x04000786 RID: 1926
		private Rect _boundingRectangle;

		// Token: 0x04000787 RID: 1927
		private string _itemStatus;

		// Token: 0x04000788 RID: 1928
		private string _name;

		// Token: 0x04000789 RID: 1929
		private bool _isOffscreen;

		// Token: 0x0400078A RID: 1930
		private bool _isEnabled;

		// Token: 0x0400078B RID: 1931
		private bool _invalidated;

		// Token: 0x0400078C RID: 1932
		private bool _ancestorsInvalid;

		// Token: 0x0400078D RID: 1933
		private bool _childrenValid;

		// Token: 0x0400078E RID: 1934
		private bool _addedToEventList;

		// Token: 0x0400078F RID: 1935
		private bool _publicCallInProgress;

		// Token: 0x04000790 RID: 1936
		private bool _publicSetFocusInProgress;

		// Token: 0x04000791 RID: 1937
		private bool _isInteropPeer;

		// Token: 0x04000792 RID: 1938
		private bool _hasIterationParent;

		// Token: 0x04000793 RID: 1939
		private WeakReference _elementProxyWeakReference;

		// Token: 0x04000794 RID: 1940
		private static DispatcherOperationCallback _updatePeer = new DispatcherOperationCallback(AutomationPeer.UpdatePeer);

		// Token: 0x0200057B RID: 1403
		// (Invoke) Token: 0x06003877 RID: 14455
		private delegate object WrapObject(AutomationPeer peer, object iface);

		// Token: 0x0200057C RID: 1404
		private class PatternInfo
		{
			// Token: 0x0600387A RID: 14458 RVA: 0x0014A88C File Offset: 0x00148E8C
			internal PatternInfo(int id, AutomationPeer.WrapObject wrapObject, PatternInterface patternInterface)
			{
				this.Id = id;
				this.WrapObject = wrapObject;
				this.PatternInterface = patternInterface;
			}

			// Token: 0x040024AD RID: 9389
			internal int Id;

			// Token: 0x040024AE RID: 9390
			internal AutomationPeer.WrapObject WrapObject;

			// Token: 0x040024AF RID: 9391
			internal PatternInterface PatternInterface;
		}

		// Token: 0x0200057D RID: 1405
		// (Invoke) Token: 0x0600387C RID: 14460
		private delegate object GetProperty(AutomationPeer peer);

		// Token: 0x0200057E RID: 1406
		private class PeerRecord
		{
			// Token: 0x17000BA9 RID: 2985
			// (get) Token: 0x0600387F RID: 14463 RVA: 0x0014A8A9 File Offset: 0x00148EA9
			// (set) Token: 0x06003880 RID: 14464 RVA: 0x0014A8B1 File Offset: 0x00148EB1
			public AutomationPeer EventsSource
			{
				get
				{
					return this._eventsSource;
				}
				set
				{
					this._eventsSource = value;
				}
			}

			// Token: 0x17000BAA RID: 2986
			// (get) Token: 0x06003881 RID: 14465 RVA: 0x0014A8BA File Offset: 0x00148EBA
			// (set) Token: 0x06003882 RID: 14466 RVA: 0x0014A8C2 File Offset: 0x00148EC2
			public AutomationPeer IterationParent
			{
				get
				{
					return this._iterationParent;
				}
				set
				{
					this._iterationParent = value;
				}
			}

			// Token: 0x040024B0 RID: 9392
			private AutomationPeer _eventsSource;

			// Token: 0x040024B1 RID: 9393
			private AutomationPeer _iterationParent;
		}
	}
}
