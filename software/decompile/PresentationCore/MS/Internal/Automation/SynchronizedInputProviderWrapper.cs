using System;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Threading;

namespace MS.Internal.Automation
{
	// Token: 0x02000305 RID: 773
	internal class SynchronizedInputProviderWrapper : MarshalByRefObject, ISynchronizedInputProvider
	{
		// Token: 0x06002050 RID: 8272 RVA: 0x000E958D File Offset: 0x000E7B8D
		private SynchronizedInputProviderWrapper(AutomationPeer peer, ISynchronizedInputProvider iface)
		{
			this._peer = peer;
			this._iface = iface;
		}

		// Token: 0x06002051 RID: 8273 RVA: 0x000E95A3 File Offset: 0x000E7BA3
		public void StartListening(SynchronizedInputType inputType)
		{
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.StartListening), inputType);
		}

		// Token: 0x06002052 RID: 8274 RVA: 0x000E95C3 File Offset: 0x000E7BC3
		public void Cancel()
		{
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.Cancel), null);
		}

		// Token: 0x06002053 RID: 8275 RVA: 0x000E95DE File Offset: 0x000E7BDE
		internal static object Wrap(AutomationPeer peer, object iface)
		{
			return new SynchronizedInputProviderWrapper(peer, (ISynchronizedInputProvider)iface);
		}

		// Token: 0x06002054 RID: 8276 RVA: 0x000E95EC File Offset: 0x000E7BEC
		private object StartListening(object arg)
		{
			this._iface.StartListening((SynchronizedInputType)arg);
			return null;
		}

		// Token: 0x06002055 RID: 8277 RVA: 0x000E9600 File Offset: 0x000E7C00
		private object Cancel(object unused)
		{
			this._iface.Cancel();
			return null;
		}

		// Token: 0x04001560 RID: 5472
		private AutomationPeer _peer;

		// Token: 0x04001561 RID: 5473
		private ISynchronizedInputProvider _iface;
	}
}
