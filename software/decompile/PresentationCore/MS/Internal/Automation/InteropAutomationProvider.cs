using System;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using MS.Internal.PresentationCore;

namespace MS.Internal.Automation
{
	// Token: 0x020002F4 RID: 756
	[FriendAccessAllowed]
	internal class InteropAutomationProvider : IRawElementProviderFragmentRoot, IRawElementProviderFragment, IRawElementProviderSimple
	{
		// Token: 0x06001FD0 RID: 8144 RVA: 0x000E87E7 File Offset: 0x000E6DE7
		internal InteropAutomationProvider(HostedWindowWrapper wrapper, AutomationPeer parent)
		{
			if (wrapper == null)
			{
				throw new ArgumentNullException("wrapper");
			}
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			this._wrapper = wrapper;
			this._parent = parent;
		}

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x06001FD1 RID: 8145 RVA: 0x000E8819 File Offset: 0x000E6E19
		ProviderOptions IRawElementProviderSimple.ProviderOptions
		{
			get
			{
				return ProviderOptions.ServerSideProvider | ProviderOptions.OverrideProvider;
			}
		}

		// Token: 0x06001FD2 RID: 8146 RVA: 0x000884F9 File Offset: 0x00086AF9
		object IRawElementProviderSimple.GetPatternProvider(int patternId)
		{
			return null;
		}

		// Token: 0x06001FD3 RID: 8147 RVA: 0x000884F9 File Offset: 0x00086AF9
		object IRawElementProviderSimple.GetPropertyValue(int propertyId)
		{
			return null;
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06001FD4 RID: 8148 RVA: 0x000E881D File Offset: 0x000E6E1D
		IRawElementProviderSimple IRawElementProviderSimple.HostRawElementProvider
		{
			get
			{
				return AutomationInteropProvider.HostProviderFromHandle(this._wrapper.Handle);
			}
		}

		// Token: 0x06001FD5 RID: 8149 RVA: 0x000E882F File Offset: 0x000E6E2F
		IRawElementProviderFragment IRawElementProviderFragment.Navigate(NavigateDirection direction)
		{
			if (direction == NavigateDirection.Parent)
			{
				return (IRawElementProviderFragment)this._parent.ProviderFromPeer(this._parent);
			}
			return null;
		}

		// Token: 0x06001FD6 RID: 8150 RVA: 0x000884F9 File Offset: 0x00086AF9
		int[] IRawElementProviderFragment.GetRuntimeId()
		{
			return null;
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06001FD7 RID: 8151 RVA: 0x000890B8 File Offset: 0x000876B8
		Rect IRawElementProviderFragment.BoundingRectangle
		{
			get
			{
				return Rect.Empty;
			}
		}

		// Token: 0x06001FD8 RID: 8152 RVA: 0x000884F9 File Offset: 0x00086AF9
		IRawElementProviderSimple[] IRawElementProviderFragment.GetEmbeddedFragmentRoots()
		{
			return null;
		}

		// Token: 0x06001FD9 RID: 8153 RVA: 0x00087AF7 File Offset: 0x000860F7
		void IRawElementProviderFragment.SetFocus()
		{
			throw new NotSupportedException();
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06001FDA RID: 8154 RVA: 0x000884F9 File Offset: 0x00086AF9
		IRawElementProviderFragmentRoot IRawElementProviderFragment.FragmentRoot
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001FDB RID: 8155 RVA: 0x000884F9 File Offset: 0x00086AF9
		IRawElementProviderFragment IRawElementProviderFragmentRoot.ElementProviderFromPoint(double x, double y)
		{
			return null;
		}

		// Token: 0x06001FDC RID: 8156 RVA: 0x000884F9 File Offset: 0x00086AF9
		IRawElementProviderFragment IRawElementProviderFragmentRoot.GetFocus()
		{
			return null;
		}

		// Token: 0x0400153C RID: 5436
		private HostedWindowWrapper _wrapper;

		// Token: 0x0400153D RID: 5437
		private AutomationPeer _parent;
	}
}
