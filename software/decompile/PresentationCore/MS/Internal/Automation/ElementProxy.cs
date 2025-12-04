using System;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Input;
using System.Windows.Threading;

namespace MS.Internal.Automation
{
	// Token: 0x020002ED RID: 749
	internal class ElementProxy : IRawElementProviderFragmentRoot, IRawElementProviderFragment, IRawElementProviderSimple, IRawElementProviderAdviseEvents
	{
		// Token: 0x06001F3B RID: 7995 RVA: 0x000E70DA File Offset: 0x000E56DA
		private ElementProxy(AutomationPeer peer)
		{
			if (ElementProxy.AutomationInteropReferenceType == ElementProxy.ReferenceType.Weak && (peer is UIElementAutomationPeer || peer is ContentElementAutomationPeer || peer is UIElement3DAutomationPeer))
			{
				this._peer = new WeakReference(peer);
				return;
			}
			this._peer = peer;
		}

		// Token: 0x06001F3C RID: 7996 RVA: 0x000E7116 File Offset: 0x000E5716
		public object GetPatternProvider(int pattern)
		{
			AutomationPeer peer = this.Peer;
			if (peer == null)
			{
				throw new ElementNotAvailableException();
			}
			return ElementUtil.Invoke(peer, new DispatcherOperationCallback(this.InContextGetPatternProvider), pattern);
		}

		// Token: 0x06001F3D RID: 7997 RVA: 0x000E713E File Offset: 0x000E573E
		public object GetPropertyValue(int property)
		{
			AutomationPeer peer = this.Peer;
			if (peer == null)
			{
				throw new ElementNotAvailableException();
			}
			return ElementUtil.Invoke(peer, new DispatcherOperationCallback(this.InContextGetPropertyValue), property);
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06001F3E RID: 7998 RVA: 0x000E7168 File Offset: 0x000E5768
		public ProviderOptions ProviderOptions
		{
			get
			{
				AutomationPeer peer = this.Peer;
				if (peer == null)
				{
					return ProviderOptions.ServerSideProvider;
				}
				return (ProviderOptions)ElementUtil.Invoke(peer, new DispatcherOperationCallback(this.InContextGetProviderOptions), null);
			}
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06001F3F RID: 7999 RVA: 0x000E719C File Offset: 0x000E579C
		public IRawElementProviderSimple HostRawElementProvider
		{
			get
			{
				IRawElementProviderSimple result = null;
				AutomationPeer peer = this.Peer;
				if (peer == null)
				{
					return null;
				}
				HostedWindowWrapper hostedWindowWrapper = (HostedWindowWrapper)ElementUtil.Invoke(peer, new DispatcherOperationCallback(this.InContextGetHostRawElementProvider), null);
				if (hostedWindowWrapper != null)
				{
					result = this.GetHostHelper(hostedWindowWrapper);
				}
				return result;
			}
		}

		// Token: 0x06001F40 RID: 8000 RVA: 0x000E71DE File Offset: 0x000E57DE
		private IRawElementProviderSimple GetHostHelper(HostedWindowWrapper hwndWrapper)
		{
			return AutomationInteropProvider.HostProviderFromHandle(hwndWrapper.Handle);
		}

		// Token: 0x06001F41 RID: 8001 RVA: 0x000E71EC File Offset: 0x000E57EC
		public IRawElementProviderFragment Navigate(NavigateDirection direction)
		{
			AutomationPeer peer = this.Peer;
			if (peer == null)
			{
				return null;
			}
			return (IRawElementProviderFragment)ElementUtil.Invoke(peer, new DispatcherOperationCallback(this.InContextNavigate), direction);
		}

		// Token: 0x06001F42 RID: 8002 RVA: 0x000E7222 File Offset: 0x000E5822
		public int[] GetRuntimeId()
		{
			AutomationPeer peer = this.Peer;
			if (peer == null)
			{
				throw new ElementNotAvailableException();
			}
			return (int[])ElementUtil.Invoke(peer, new DispatcherOperationCallback(this.InContextGetRuntimeId), null);
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06001F43 RID: 8003 RVA: 0x000E724A File Offset: 0x000E584A
		public Rect BoundingRectangle
		{
			get
			{
				AutomationPeer peer = this.Peer;
				if (peer == null)
				{
					throw new ElementNotAvailableException();
				}
				return (Rect)ElementUtil.Invoke(peer, new DispatcherOperationCallback(this.InContextBoundingRectangle), null);
			}
		}

		// Token: 0x06001F44 RID: 8004 RVA: 0x000884F9 File Offset: 0x00086AF9
		public IRawElementProviderSimple[] GetEmbeddedFragmentRoots()
		{
			return null;
		}

		// Token: 0x06001F45 RID: 8005 RVA: 0x000E7272 File Offset: 0x000E5872
		public void SetFocus()
		{
			AutomationPeer peer = this.Peer;
			if (peer == null)
			{
				throw new ElementNotAvailableException();
			}
			ElementUtil.Invoke(peer, new DispatcherOperationCallback(this.InContextSetFocus), null);
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x06001F46 RID: 8006 RVA: 0x000E7298 File Offset: 0x000E5898
		public IRawElementProviderFragmentRoot FragmentRoot
		{
			get
			{
				AutomationPeer peer = this.Peer;
				if (peer == null)
				{
					return null;
				}
				return (IRawElementProviderFragmentRoot)ElementUtil.Invoke(peer, new DispatcherOperationCallback(this.InContextFragmentRoot), null);
			}
		}

		// Token: 0x06001F47 RID: 8007 RVA: 0x000E72CC File Offset: 0x000E58CC
		public IRawElementProviderFragment ElementProviderFromPoint(double x, double y)
		{
			AutomationPeer peer = this.Peer;
			if (peer == null)
			{
				return null;
			}
			return (IRawElementProviderFragment)ElementUtil.Invoke(peer, new DispatcherOperationCallback(this.InContextElementProviderFromPoint), new Point(x, y));
		}

		// Token: 0x06001F48 RID: 8008 RVA: 0x000E7308 File Offset: 0x000E5908
		public IRawElementProviderFragment GetFocus()
		{
			AutomationPeer peer = this.Peer;
			if (peer == null)
			{
				return null;
			}
			return (IRawElementProviderFragment)ElementUtil.Invoke(peer, new DispatcherOperationCallback(this.InContextGetFocus), null);
		}

		// Token: 0x06001F49 RID: 8009 RVA: 0x000E7339 File Offset: 0x000E5939
		public void AdviseEventAdded(int eventID, int[] properties)
		{
			EventMap.AddEvent(eventID);
		}

		// Token: 0x06001F4A RID: 8010 RVA: 0x000E7341 File Offset: 0x000E5941
		public void AdviseEventRemoved(int eventID, int[] properties)
		{
			EventMap.RemoveEvent(eventID);
		}

		// Token: 0x06001F4B RID: 8011 RVA: 0x000E734C File Offset: 0x000E594C
		internal static ElementProxy StaticWrap(AutomationPeer peer, AutomationPeer referencePeer)
		{
			ElementProxy elementProxy = null;
			if (peer != null)
			{
				peer = peer.ValidateConnected(referencePeer);
				if (peer != null)
				{
					if (peer.ElementProxyWeakReference != null)
					{
						elementProxy = (peer.ElementProxyWeakReference.Target as ElementProxy);
					}
					if (elementProxy == null)
					{
						elementProxy = new ElementProxy(peer);
						peer.ElementProxyWeakReference = new WeakReference(elementProxy);
					}
					if (elementProxy != null && peer.IsDataItemAutomationPeer())
					{
						peer.AddToParentProxyWeakRefCache();
					}
				}
			}
			return elementProxy;
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06001F4C RID: 8012 RVA: 0x000E73AB File Offset: 0x000E59AB
		internal AutomationPeer Peer
		{
			get
			{
				if (this._peer is WeakReference)
				{
					return (AutomationPeer)((WeakReference)this._peer).Target;
				}
				return (AutomationPeer)this._peer;
			}
		}

		// Token: 0x06001F4D RID: 8013 RVA: 0x000E73DC File Offset: 0x000E59DC
		private object InContextElementProviderFromPoint(object arg)
		{
			Point point = (Point)arg;
			AutomationPeer peer = this.Peer;
			if (peer == null)
			{
				return null;
			}
			return ElementProxy.StaticWrap(peer.GetPeerFromPoint(point), peer);
		}

		// Token: 0x06001F4E RID: 8014 RVA: 0x000E740C File Offset: 0x000E5A0C
		private object InContextGetFocus(object unused)
		{
			AutomationPeer peer = this.Peer;
			if (peer == null)
			{
				return null;
			}
			return ElementProxy.StaticWrap(AutomationPeer.AutomationPeerFromInputElement(Keyboard.FocusedElement), peer);
		}

		// Token: 0x06001F4F RID: 8015 RVA: 0x000E7435 File Offset: 0x000E5A35
		private object InContextGetPatternProvider(object arg)
		{
			AutomationPeer peer = this.Peer;
			if (peer == null)
			{
				throw new ElementNotAvailableException();
			}
			return peer.GetWrappedPattern((int)arg);
		}

		// Token: 0x06001F50 RID: 8016 RVA: 0x000E7454 File Offset: 0x000E5A54
		private object InContextNavigate(object arg)
		{
			NavigateDirection navigateDirection = (NavigateDirection)arg;
			AutomationPeer peer = this.Peer;
			if (peer == null)
			{
				return null;
			}
			AutomationPeer peer2;
			switch (navigateDirection)
			{
			case NavigateDirection.Parent:
				peer2 = peer.GetParent();
				break;
			case NavigateDirection.NextSibling:
				peer2 = peer.GetNextSibling();
				break;
			case NavigateDirection.PreviousSibling:
				peer2 = peer.GetPreviousSibling();
				break;
			case NavigateDirection.FirstChild:
				if (peer.IsInteropPeer)
				{
					return peer.GetInteropChild();
				}
				peer2 = peer.GetFirstChild();
				break;
			case NavigateDirection.LastChild:
				if (peer.IsInteropPeer)
				{
					return peer.GetInteropChild();
				}
				peer2 = peer.GetLastChild();
				break;
			default:
				peer2 = null;
				break;
			}
			return ElementProxy.StaticWrap(peer2, peer);
		}

		// Token: 0x06001F51 RID: 8017 RVA: 0x000E74E4 File Offset: 0x000E5AE4
		private object InContextGetProviderOptions(object arg)
		{
			ProviderOptions providerOptions = ProviderOptions.ServerSideProvider;
			AutomationPeer peer = this.Peer;
			if (peer == null)
			{
				return providerOptions;
			}
			if (peer.IsHwndHost)
			{
				providerOptions |= ProviderOptions.OverrideProvider;
			}
			return providerOptions;
		}

		// Token: 0x06001F52 RID: 8018 RVA: 0x000E7516 File Offset: 0x000E5B16
		private object InContextGetPropertyValue(object arg)
		{
			AutomationPeer peer = this.Peer;
			if (peer == null)
			{
				throw new ElementNotAvailableException();
			}
			return peer.GetPropertyValue((int)arg);
		}

		// Token: 0x06001F53 RID: 8019 RVA: 0x000E7534 File Offset: 0x000E5B34
		private object InContextGetHostRawElementProvider(object unused)
		{
			AutomationPeer peer = this.Peer;
			if (peer == null)
			{
				return null;
			}
			return peer.GetHostRawElementProvider();
		}

		// Token: 0x06001F54 RID: 8020 RVA: 0x000E7553 File Offset: 0x000E5B53
		private object InContextGetRuntimeId(object unused)
		{
			AutomationPeer peer = this.Peer;
			if (peer == null)
			{
				throw new ElementNotAvailableException();
			}
			return peer.GetRuntimeId();
		}

		// Token: 0x06001F55 RID: 8021 RVA: 0x000E7569 File Offset: 0x000E5B69
		private object InContextBoundingRectangle(object unused)
		{
			AutomationPeer peer = this.Peer;
			if (peer == null)
			{
				throw new ElementNotAvailableException();
			}
			return peer.GetBoundingRectangle();
		}

		// Token: 0x06001F56 RID: 8022 RVA: 0x000E7584 File Offset: 0x000E5B84
		private object InContextSetFocus(object unused)
		{
			AutomationPeer peer = this.Peer;
			if (peer == null)
			{
				throw new ElementNotAvailableException();
			}
			peer.SetFocus();
			return null;
		}

		// Token: 0x06001F57 RID: 8023 RVA: 0x000E759C File Offset: 0x000E5B9C
		private object InContextFragmentRoot(object unused)
		{
			AutomationPeer peer = this.Peer;
			AutomationPeer automationPeer = peer;
			if (automationPeer == null)
			{
				return null;
			}
			for (;;)
			{
				AutomationPeer parent = automationPeer.GetParent();
				if (parent == null)
				{
					break;
				}
				automationPeer = parent;
			}
			return ElementProxy.StaticWrap(automationPeer, peer);
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06001F58 RID: 8024 RVA: 0x000E75CC File Offset: 0x000E5BCC
		internal static ElementProxy.ReferenceType AutomationInteropReferenceType
		{
			get
			{
				if (ElementProxy._shouldCheckInTheRegistry)
				{
					if (RegistryKeys.ReadLocalMachineBool("Software\\Microsoft\\.NETFramework\\Windows Presentation Foundation\\Features", "AutomationWeakReferenceDisallow"))
					{
						ElementProxy._automationInteropReferenceType = ElementProxy.ReferenceType.Strong;
					}
					ElementProxy._shouldCheckInTheRegistry = false;
				}
				return ElementProxy._automationInteropReferenceType;
			}
		}

		// Token: 0x0400152D RID: 5421
		private static ElementProxy.ReferenceType _automationInteropReferenceType = ElementProxy.ReferenceType.Weak;

		// Token: 0x0400152E RID: 5422
		private static bool _shouldCheckInTheRegistry = true;

		// Token: 0x0400152F RID: 5423
		private readonly object _peer;

		// Token: 0x020002EE RID: 750
		internal enum ReferenceType
		{
			// Token: 0x04001531 RID: 5425
			Strong,
			// Token: 0x04001532 RID: 5426
			Weak
		}
	}
}
