using System;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Threading;

namespace MS.Internal.Automation
{
	// Token: 0x020002FE RID: 766
	internal class MultipleViewProviderWrapper : MarshalByRefObject, IMultipleViewProvider
	{
		// Token: 0x06002009 RID: 8201 RVA: 0x000E8E22 File Offset: 0x000E7422
		private MultipleViewProviderWrapper(AutomationPeer peer, IMultipleViewProvider iface)
		{
			this._peer = peer;
			this._iface = iface;
		}

		// Token: 0x0600200A RID: 8202 RVA: 0x000E8E38 File Offset: 0x000E7438
		public string GetViewName(int viewID)
		{
			return (string)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetViewName), viewID);
		}

		// Token: 0x0600200B RID: 8203 RVA: 0x000E8E5C File Offset: 0x000E745C
		public void SetCurrentView(int viewID)
		{
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.SetCurrentView), viewID);
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x0600200C RID: 8204 RVA: 0x000E8E7C File Offset: 0x000E747C
		public int CurrentView
		{
			get
			{
				return (int)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetCurrentView), null);
			}
		}

		// Token: 0x0600200D RID: 8205 RVA: 0x000E8E9B File Offset: 0x000E749B
		public int[] GetSupportedViews()
		{
			return (int[])ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetSupportedViews), null);
		}

		// Token: 0x0600200E RID: 8206 RVA: 0x000E8EBA File Offset: 0x000E74BA
		internal static object Wrap(AutomationPeer peer, object iface)
		{
			return new MultipleViewProviderWrapper(peer, (IMultipleViewProvider)iface);
		}

		// Token: 0x0600200F RID: 8207 RVA: 0x000E8EC8 File Offset: 0x000E74C8
		private object GetViewName(object arg)
		{
			return this._iface.GetViewName((int)arg);
		}

		// Token: 0x06002010 RID: 8208 RVA: 0x000E8EDB File Offset: 0x000E74DB
		private object SetCurrentView(object arg)
		{
			this._iface.SetCurrentView((int)arg);
			return null;
		}

		// Token: 0x06002011 RID: 8209 RVA: 0x000E8EEF File Offset: 0x000E74EF
		private object GetCurrentView(object unused)
		{
			return this._iface.CurrentView;
		}

		// Token: 0x06002012 RID: 8210 RVA: 0x000E8F01 File Offset: 0x000E7501
		private object GetSupportedViews(object unused)
		{
			return this._iface.GetSupportedViews();
		}

		// Token: 0x04001553 RID: 5459
		private AutomationPeer _peer;

		// Token: 0x04001554 RID: 5460
		private IMultipleViewProvider _iface;
	}
}
