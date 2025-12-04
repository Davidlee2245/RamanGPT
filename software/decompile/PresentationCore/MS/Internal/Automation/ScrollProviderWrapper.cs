using System;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Threading;

namespace MS.Internal.Automation
{
	// Token: 0x02000301 RID: 769
	internal class ScrollProviderWrapper : MarshalByRefObject, IScrollProvider
	{
		// Token: 0x06002027 RID: 8231 RVA: 0x000E90D9 File Offset: 0x000E76D9
		private ScrollProviderWrapper(AutomationPeer peer, IScrollProvider iface)
		{
			this._peer = peer;
			this._iface = iface;
		}

		// Token: 0x06002028 RID: 8232 RVA: 0x000E90EF File Offset: 0x000E76EF
		public void Scroll(ScrollAmount horizontalAmount, ScrollAmount verticalAmount)
		{
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.Scroll), new ScrollAmount[]
			{
				horizontalAmount,
				verticalAmount
			});
		}

		// Token: 0x06002029 RID: 8233 RVA: 0x000E9117 File Offset: 0x000E7717
		public void SetScrollPercent(double horizontalPercent, double verticalPercent)
		{
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.SetScrollPercent), new double[]
			{
				horizontalPercent,
				verticalPercent
			});
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x0600202A RID: 8234 RVA: 0x000E913F File Offset: 0x000E773F
		public double HorizontalScrollPercent
		{
			get
			{
				return (double)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetHorizontalScrollPercent), null);
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x0600202B RID: 8235 RVA: 0x000E915E File Offset: 0x000E775E
		public double VerticalScrollPercent
		{
			get
			{
				return (double)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetVerticalScrollPercent), null);
			}
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x0600202C RID: 8236 RVA: 0x000E917D File Offset: 0x000E777D
		public double HorizontalViewSize
		{
			get
			{
				return (double)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetHorizontalViewSize), null);
			}
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x0600202D RID: 8237 RVA: 0x000E919C File Offset: 0x000E779C
		public double VerticalViewSize
		{
			get
			{
				return (double)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetVerticalViewSize), null);
			}
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x0600202E RID: 8238 RVA: 0x000E91BB File Offset: 0x000E77BB
		public bool HorizontallyScrollable
		{
			get
			{
				return (bool)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetHorizontallyScrollable), null);
			}
		}

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x0600202F RID: 8239 RVA: 0x000E91DA File Offset: 0x000E77DA
		public bool VerticallyScrollable
		{
			get
			{
				return (bool)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetVerticallyScrollable), null);
			}
		}

		// Token: 0x06002030 RID: 8240 RVA: 0x000E91F9 File Offset: 0x000E77F9
		internal static object Wrap(AutomationPeer peer, object iface)
		{
			return new ScrollProviderWrapper(peer, (IScrollProvider)iface);
		}

		// Token: 0x06002031 RID: 8241 RVA: 0x000E9208 File Offset: 0x000E7808
		private object Scroll(object arg)
		{
			ScrollAmount[] array = (ScrollAmount[])arg;
			this._iface.Scroll(array[0], array[1]);
			return null;
		}

		// Token: 0x06002032 RID: 8242 RVA: 0x000E9230 File Offset: 0x000E7830
		private object SetScrollPercent(object arg)
		{
			double[] array = (double[])arg;
			this._iface.SetScrollPercent(array[0], array[1]);
			return null;
		}

		// Token: 0x06002033 RID: 8243 RVA: 0x000E9256 File Offset: 0x000E7856
		private object GetHorizontalScrollPercent(object unused)
		{
			return this._iface.HorizontalScrollPercent;
		}

		// Token: 0x06002034 RID: 8244 RVA: 0x000E9268 File Offset: 0x000E7868
		private object GetVerticalScrollPercent(object unused)
		{
			return this._iface.VerticalScrollPercent;
		}

		// Token: 0x06002035 RID: 8245 RVA: 0x000E927A File Offset: 0x000E787A
		private object GetHorizontalViewSize(object unused)
		{
			return this._iface.HorizontalViewSize;
		}

		// Token: 0x06002036 RID: 8246 RVA: 0x000E928C File Offset: 0x000E788C
		private object GetVerticalViewSize(object unused)
		{
			return this._iface.VerticalViewSize;
		}

		// Token: 0x06002037 RID: 8247 RVA: 0x000E929E File Offset: 0x000E789E
		private object GetHorizontallyScrollable(object unused)
		{
			return this._iface.HorizontallyScrollable;
		}

		// Token: 0x06002038 RID: 8248 RVA: 0x000E92B0 File Offset: 0x000E78B0
		private object GetVerticallyScrollable(object unused)
		{
			return this._iface.VerticallyScrollable;
		}

		// Token: 0x04001559 RID: 5465
		private AutomationPeer _peer;

		// Token: 0x0400155A RID: 5466
		private IScrollProvider _iface;
	}
}
