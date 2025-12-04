using System;
using System.Windows.Automation.Peers;
using System.Windows.Automation.Provider;
using System.Windows.Threading;

namespace MS.Internal.Automation
{
	// Token: 0x020002FF RID: 767
	internal class RangeValueProviderWrapper : MarshalByRefObject, IRangeValueProvider
	{
		// Token: 0x06002013 RID: 8211 RVA: 0x000E8F0E File Offset: 0x000E750E
		private RangeValueProviderWrapper(AutomationPeer peer, IRangeValueProvider iface)
		{
			this._peer = peer;
			this._iface = iface;
		}

		// Token: 0x06002014 RID: 8212 RVA: 0x000E8F24 File Offset: 0x000E7524
		public void SetValue(double val)
		{
			ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.SetValueInternal), val);
		}

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06002015 RID: 8213 RVA: 0x000E8F44 File Offset: 0x000E7544
		public double Value
		{
			get
			{
				return (double)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetValue), null);
			}
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06002016 RID: 8214 RVA: 0x000E8F63 File Offset: 0x000E7563
		public bool IsReadOnly
		{
			get
			{
				return (bool)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetIsReadOnly), null);
			}
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06002017 RID: 8215 RVA: 0x000E8F82 File Offset: 0x000E7582
		public double Maximum
		{
			get
			{
				return (double)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetMaximum), null);
			}
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06002018 RID: 8216 RVA: 0x000E8FA1 File Offset: 0x000E75A1
		public double Minimum
		{
			get
			{
				return (double)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetMinimum), null);
			}
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06002019 RID: 8217 RVA: 0x000E8FC0 File Offset: 0x000E75C0
		public double LargeChange
		{
			get
			{
				return (double)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetLargeChange), null);
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x0600201A RID: 8218 RVA: 0x000E8FDF File Offset: 0x000E75DF
		public double SmallChange
		{
			get
			{
				return (double)ElementUtil.Invoke(this._peer, new DispatcherOperationCallback(this.GetSmallChange), null);
			}
		}

		// Token: 0x0600201B RID: 8219 RVA: 0x000E8FFE File Offset: 0x000E75FE
		internal static object Wrap(AutomationPeer peer, object iface)
		{
			return new RangeValueProviderWrapper(peer, (IRangeValueProvider)iface);
		}

		// Token: 0x0600201C RID: 8220 RVA: 0x000E900C File Offset: 0x000E760C
		private object SetValueInternal(object arg)
		{
			this._iface.SetValue((double)arg);
			return null;
		}

		// Token: 0x0600201D RID: 8221 RVA: 0x000E9020 File Offset: 0x000E7620
		private object GetValue(object unused)
		{
			return this._iface.Value;
		}

		// Token: 0x0600201E RID: 8222 RVA: 0x000E9032 File Offset: 0x000E7632
		private object GetIsReadOnly(object unused)
		{
			return this._iface.IsReadOnly;
		}

		// Token: 0x0600201F RID: 8223 RVA: 0x000E9044 File Offset: 0x000E7644
		private object GetMaximum(object unused)
		{
			return this._iface.Maximum;
		}

		// Token: 0x06002020 RID: 8224 RVA: 0x000E9056 File Offset: 0x000E7656
		private object GetMinimum(object unused)
		{
			return this._iface.Minimum;
		}

		// Token: 0x06002021 RID: 8225 RVA: 0x000E9068 File Offset: 0x000E7668
		private object GetLargeChange(object unused)
		{
			return this._iface.LargeChange;
		}

		// Token: 0x06002022 RID: 8226 RVA: 0x000E907A File Offset: 0x000E767A
		private object GetSmallChange(object unused)
		{
			return this._iface.SmallChange;
		}

		// Token: 0x04001555 RID: 5461
		private AutomationPeer _peer;

		// Token: 0x04001556 RID: 5462
		private IRangeValueProvider _iface;
	}
}
