using System;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Threading;

namespace MS.Internal.Automation
{
	// Token: 0x020002FD RID: 765
	internal class ItemContainerProviderWrapper : MarshalByRefObject, IItemContainerProvider
	{
		// Token: 0x06002005 RID: 8197 RVA: 0x000E8D86 File Offset: 0x000E7386
		private ItemContainerProviderWrapper(AutomationPeer peer, IItemContainerProvider iface)
		{
			this._peer = peer;
			this._iface = iface;
		}

		// Token: 0x06002006 RID: 8198 RVA: 0x000E8D9C File Offset: 0x000E739C
		public IRawElementProviderSimple FindItemByProperty(IRawElementProviderSimple startAfter, int propertyId, object value)
		{
			object[] arg = new object[]
			{
				startAfter,
				propertyId,
				value
			};
			return (IRawElementProviderSimple)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.FindItemByProperty), arg);
		}

		// Token: 0x06002007 RID: 8199 RVA: 0x000E8DDE File Offset: 0x000E73DE
		internal static object Wrap(AutomationPeer peer, object iface)
		{
			return new ItemContainerProviderWrapper(peer, (IItemContainerProvider)iface);
		}

		// Token: 0x06002008 RID: 8200 RVA: 0x000E8DEC File Offset: 0x000E73EC
		private object FindItemByProperty(object arg)
		{
			object[] array = (object[])arg;
			IRawElementProviderSimple startAfter = (IRawElementProviderSimple)array[0];
			int propertyId = (int)array[1];
			object value = array[2];
			return this._iface.FindItemByProperty(startAfter, propertyId, value);
		}

		// Token: 0x04001551 RID: 5457
		private AutomationPeer _peer;

		// Token: 0x04001552 RID: 5458
		private IItemContainerProvider _iface;
	}
}
