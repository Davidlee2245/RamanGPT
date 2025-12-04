using System;
using System.Collections.Generic;
using System.Linq;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Hex.MEF;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000476 RID: 1142
	internal sealed class WpfHexViewMarginProviderCollectionImpl : WpfHexViewMarginProviderCollection
	{
		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x06002668 RID: 9832 RVA: 0x000A20C7 File Offset: 0x000A02C7
		public override WpfHexViewMarginInfo[] Margins
		{
			get
			{
				return this.currentMargins;
			}
		}

		// Token: 0x140000BE RID: 190
		// (add) Token: 0x06002669 RID: 9833 RVA: 0x000A20D0 File Offset: 0x000A02D0
		// (remove) Token: 0x0600266A RID: 9834 RVA: 0x000A2108 File Offset: 0x000A0308
		public override event EventHandler MarginsChanged;

		// Token: 0x0600266B RID: 9835 RVA: 0x000A2140 File Offset: 0x000A0340
		public WpfHexViewMarginProviderCollectionImpl(Lazy<WpfHexViewMarginProvider, IWpfHexViewMarginMetadata>[] wpfHexViewMarginProviders, WpfHexViewHost wpfHexViewHost, WpfHexViewMargin marginContainer, string marginContainerName)
		{
			if (wpfHexViewMarginProviders == null)
			{
				throw new ArgumentNullException("wpfHexViewMarginProviders");
			}
			if (wpfHexViewHost == null)
			{
				throw new ArgumentNullException("wpfHexViewHost");
			}
			if (marginContainerName == null)
			{
				throw new ArgumentNullException("marginContainerName");
			}
			this.wpfHexViewMarginProviders = (from a in wpfHexViewMarginProviders
			where StringComparer.OrdinalIgnoreCase.Equals(marginContainerName, a.Metadata.MarginContainer) && wpfHexViewHost.HexView.Roles.ContainsAny(a.Metadata.TextViewRoles)
			select a).ToArray<Lazy<WpfHexViewMarginProvider, IWpfHexViewMarginMetadata>>();
			this.wpfHexViewHost = wpfHexViewHost;
			if (marginContainer == null)
			{
				throw new ArgumentNullException("marginContainer");
			}
			this.marginContainer = marginContainer;
			this.currentMargins = Array.Empty<WpfHexViewMarginInfo>();
			wpfHexViewHost.Closed += this.WpfHexViewHost_Closed;
			this.UpdateMargins();
		}

		// Token: 0x0600266C RID: 9836 RVA: 0x000A2204 File Offset: 0x000A0404
		private void UpdateMargins()
		{
			List<WpfHexViewMarginInfo> newInfos = new List<WpfHexViewMarginInfo>();
			Dictionary<WpfHexViewMarginProvider, WpfHexViewMarginInfo> existingInfos = new Dictionary<WpfHexViewMarginProvider, WpfHexViewMarginInfo>();
			foreach (WpfHexViewMarginInfo info in this.currentMargins)
			{
				existingInfos[info.Provider] = info;
			}
			foreach (Lazy<WpfHexViewMarginProvider, IWpfHexViewMarginMetadata> lazy in this.wpfHexViewMarginProviders)
			{
				WpfHexViewMarginInfo info2;
				if (existingInfos.TryGetValue(lazy.Value, out info2))
				{
					newInfos.Add(info2);
					existingInfos.Remove(lazy.Value);
				}
				else
				{
					WpfHexViewMargin margin = lazy.Value.CreateMargin(this.wpfHexViewHost, this.marginContainer);
					if (margin != null)
					{
						newInfos.Add(new WpfHexViewMarginInfo(lazy.Value, lazy.Metadata, margin));
					}
				}
			}
			if (!this.MarginsEquals(this.currentMargins, newInfos))
			{
				this.currentMargins = newInfos.ToArray();
				EventHandler marginsChanged = this.MarginsChanged;
				if (marginsChanged != null)
				{
					marginsChanged(this, EventArgs.Empty);
				}
			}
			foreach (WpfHexViewMarginInfo info3 in existingInfos.Values)
			{
				info3.Margin.Dispose();
			}
		}

		// Token: 0x0600266D RID: 9837 RVA: 0x000A2348 File Offset: 0x000A0548
		private bool MarginsEquals(WpfHexViewMarginInfo[] a, List<WpfHexViewMarginInfo> b)
		{
			if (a.Length != b.Count)
			{
				return false;
			}
			for (int i = 0; i < a.Length; i++)
			{
				if (a[i].Provider != b[i].Provider)
				{
					return false;
				}
				if (a[i].Margin != b[i].Margin)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600266E RID: 9838 RVA: 0x000A23AF File Offset: 0x000A05AF
		private void WpfHexViewHost_Closed(object sender, EventArgs e)
		{
			this.Dispose();
		}

		// Token: 0x0600266F RID: 9839 RVA: 0x000A23B8 File Offset: 0x000A05B8
		public override void Dispose()
		{
			this.wpfHexViewHost.Closed -= this.WpfHexViewHost_Closed;
			foreach (WpfHexViewMarginInfo info in this.currentMargins)
			{
				info.Margin.Dispose();
			}
			this.currentMargins = Array.Empty<WpfHexViewMarginInfo>();
		}

		// Token: 0x04000EEE RID: 3822
		private readonly Lazy<WpfHexViewMarginProvider, IWpfHexViewMarginMetadata>[] wpfHexViewMarginProviders;

		// Token: 0x04000EEF RID: 3823
		private readonly WpfHexViewHost wpfHexViewHost;

		// Token: 0x04000EF0 RID: 3824
		private readonly WpfHexViewMargin marginContainer;

		// Token: 0x04000EF1 RID: 3825
		private WpfHexViewMarginInfo[] currentMargins;
	}
}
