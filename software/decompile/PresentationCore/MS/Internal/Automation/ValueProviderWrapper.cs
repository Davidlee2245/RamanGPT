using System;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Threading;

namespace MS.Internal.Automation
{
	// Token: 0x0200030C RID: 780
	internal class ValueProviderWrapper : MarshalByRefObject, IValueProvider
	{
		// Token: 0x060020BE RID: 8382 RVA: 0x000EA3D8 File Offset: 0x000E89D8
		private ValueProviderWrapper(AutomationPeer peer, IValueProvider iface)
		{
			this._peer = peer;
			this._iface = iface;
		}

		// Token: 0x060020BF RID: 8383 RVA: 0x000EA3EE File Offset: 0x000E89EE
		public void SetValue(string val)
		{
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.SetValueInternal), val);
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x060020C0 RID: 8384 RVA: 0x000EA409 File Offset: 0x000E8A09
		public string Value
		{
			get
			{
				return (string)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetValue), null);
			}
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x060020C1 RID: 8385 RVA: 0x000EA428 File Offset: 0x000E8A28
		public bool IsReadOnly
		{
			get
			{
				return (bool)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetIsReadOnly), null);
			}
		}

		// Token: 0x060020C2 RID: 8386 RVA: 0x000EA447 File Offset: 0x000E8A47
		internal static object Wrap(AutomationPeer peer, object iface)
		{
			return new ValueProviderWrapper(peer, (IValueProvider)iface);
		}

		// Token: 0x060020C3 RID: 8387 RVA: 0x000EA455 File Offset: 0x000E8A55
		private object SetValueInternal(object arg)
		{
			this._iface.SetValue((string)arg);
			return null;
		}

		// Token: 0x060020C4 RID: 8388 RVA: 0x000EA469 File Offset: 0x000E8A69
		private object GetValue(object unused)
		{
			return this._iface.Value;
		}

		// Token: 0x060020C5 RID: 8389 RVA: 0x000EA476 File Offset: 0x000E8A76
		private object GetIsReadOnly(object unused)
		{
			return this._iface.IsReadOnly;
		}

		// Token: 0x0400156E RID: 5486
		private AutomationPeer _peer;

		// Token: 0x0400156F RID: 5487
		private IValueProvider _iface;
	}
}
