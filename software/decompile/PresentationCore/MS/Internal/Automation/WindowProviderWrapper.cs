using System;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Threading;

namespace MS.Internal.Automation
{
	// Token: 0x0200030E RID: 782
	internal class WindowProviderWrapper : MarshalByRefObject, IWindowProvider
	{
		// Token: 0x060020CA RID: 8394 RVA: 0x000EA4D5 File Offset: 0x000E8AD5
		private WindowProviderWrapper(AutomationPeer peer, IWindowProvider iface)
		{
			this._peer = peer;
			this._iface = iface;
		}

		// Token: 0x060020CB RID: 8395 RVA: 0x000EA4EB File Offset: 0x000E8AEB
		public void SetVisualState(WindowVisualState state)
		{
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.SetVisualState), state);
		}

		// Token: 0x060020CC RID: 8396 RVA: 0x000EA50B File Offset: 0x000E8B0B
		public void Close()
		{
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.Close), null);
		}

		// Token: 0x060020CD RID: 8397 RVA: 0x000EA526 File Offset: 0x000E8B26
		public bool WaitForInputIdle(int milliseconds)
		{
			return (bool)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.WaitForInputIdle), milliseconds);
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x060020CE RID: 8398 RVA: 0x000EA54A File Offset: 0x000E8B4A
		public bool Maximizable
		{
			get
			{
				return (bool)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetMaximizable), null);
			}
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x060020CF RID: 8399 RVA: 0x000EA569 File Offset: 0x000E8B69
		public bool Minimizable
		{
			get
			{
				return (bool)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetMinimizable), null);
			}
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x060020D0 RID: 8400 RVA: 0x000EA588 File Offset: 0x000E8B88
		public bool IsModal
		{
			get
			{
				return (bool)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetIsModal), null);
			}
		}

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x060020D1 RID: 8401 RVA: 0x000EA5A7 File Offset: 0x000E8BA7
		public WindowVisualState VisualState
		{
			get
			{
				return (WindowVisualState)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetVisualState), null);
			}
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x060020D2 RID: 8402 RVA: 0x000EA5C6 File Offset: 0x000E8BC6
		public WindowInteractionState InteractionState
		{
			get
			{
				return (WindowInteractionState)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetInteractionState), null);
			}
		}

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x060020D3 RID: 8403 RVA: 0x000EA5E5 File Offset: 0x000E8BE5
		public bool IsTopmost
		{
			get
			{
				return (bool)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetIsTopmost), null);
			}
		}

		// Token: 0x060020D4 RID: 8404 RVA: 0x000EA604 File Offset: 0x000E8C04
		internal static object Wrap(AutomationPeer peer, object iface)
		{
			return new WindowProviderWrapper(peer, (IWindowProvider)iface);
		}

		// Token: 0x060020D5 RID: 8405 RVA: 0x000EA612 File Offset: 0x000E8C12
		private object SetVisualState(object arg)
		{
			this._iface.SetVisualState((WindowVisualState)arg);
			return null;
		}

		// Token: 0x060020D6 RID: 8406 RVA: 0x000EA626 File Offset: 0x000E8C26
		private object WaitForInputIdle(object arg)
		{
			return this._iface.WaitForInputIdle((int)arg);
		}

		// Token: 0x060020D7 RID: 8407 RVA: 0x000EA63E File Offset: 0x000E8C3E
		private object Close(object unused)
		{
			this._iface.Close();
			return null;
		}

		// Token: 0x060020D8 RID: 8408 RVA: 0x000EA64C File Offset: 0x000E8C4C
		private object GetMaximizable(object unused)
		{
			return this._iface.Maximizable;
		}

		// Token: 0x060020D9 RID: 8409 RVA: 0x000EA65E File Offset: 0x000E8C5E
		private object GetMinimizable(object unused)
		{
			return this._iface.Minimizable;
		}

		// Token: 0x060020DA RID: 8410 RVA: 0x000EA670 File Offset: 0x000E8C70
		private object GetIsModal(object unused)
		{
			return this._iface.IsModal;
		}

		// Token: 0x060020DB RID: 8411 RVA: 0x000EA682 File Offset: 0x000E8C82
		private object GetVisualState(object unused)
		{
			return this._iface.VisualState;
		}

		// Token: 0x060020DC RID: 8412 RVA: 0x000EA694 File Offset: 0x000E8C94
		private object GetInteractionState(object unused)
		{
			return this._iface.InteractionState;
		}

		// Token: 0x060020DD RID: 8413 RVA: 0x000EA6A6 File Offset: 0x000E8CA6
		private object GetIsTopmost(object unused)
		{
			return this._iface.IsTopmost;
		}

		// Token: 0x04001572 RID: 5490
		private AutomationPeer _peer;

		// Token: 0x04001573 RID: 5491
		private IWindowProvider _iface;
	}
}
