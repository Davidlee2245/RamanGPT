using System;
using System.Collections.Generic;
using System.Linq;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000182 RID: 386
	internal sealed class WpfTextViewMarginProviderCollection : IWpfTextViewMarginProviderCollection
	{
		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000D19 RID: 3353 RVA: 0x0003C5DC File Offset: 0x0003A7DC
		public WpfTextViewMarginInfo[] Margins
		{
			get
			{
				return this.currentMargins;
			}
		}

		// Token: 0x14000047 RID: 71
		// (add) Token: 0x06000D1A RID: 3354 RVA: 0x0003C5E4 File Offset: 0x0003A7E4
		// (remove) Token: 0x06000D1B RID: 3355 RVA: 0x0003C61C File Offset: 0x0003A81C
		public event EventHandler MarginsChanged;

		// Token: 0x06000D1C RID: 3356 RVA: 0x0003C654 File Offset: 0x0003A854
		public WpfTextViewMarginProviderCollection(Lazy<IWpfTextViewMarginProvider, IWpfTextViewMarginMetadata>[] wpfTextViewMarginProviders, IWpfTextViewHost wpfTextViewHost, IWpfTextViewMargin marginContainer, string marginContainerName)
		{
			if (wpfTextViewMarginProviders == null)
			{
				throw new ArgumentNullException("wpfTextViewMarginProviders");
			}
			if (wpfTextViewHost == null)
			{
				throw new ArgumentNullException("wpfTextViewHost");
			}
			if (marginContainerName == null)
			{
				throw new ArgumentNullException("marginContainerName");
			}
			this.wpfTextViewMarginProviders = (from a in wpfTextViewMarginProviders
			where StringComparer.OrdinalIgnoreCase.Equals(marginContainerName, a.Metadata.MarginContainer) && wpfTextViewHost.TextView.Roles.ContainsAny(a.Metadata.TextViewRoles)
			select a).ToArray<Lazy<IWpfTextViewMarginProvider, IWpfTextViewMarginMetadata>>();
			this.wpfTextViewHost = wpfTextViewHost;
			if (marginContainer == null)
			{
				throw new ArgumentNullException("marginContainer");
			}
			this.marginContainer = marginContainer;
			this.currentMargins = Array.Empty<WpfTextViewMarginInfo>();
			wpfTextViewHost.Closed += this.WpfTextViewHost_Closed;
			wpfTextViewHost.TextView.TextDataModel.ContentTypeChanged += this.TextDataModel_ContentTypeChanged;
			this.UpdateMargins();
		}

		// Token: 0x06000D1D RID: 3357 RVA: 0x0003C738 File Offset: 0x0003A938
		private void UpdateMargins()
		{
			List<WpfTextViewMarginInfo> newInfos = new List<WpfTextViewMarginInfo>();
			Dictionary<IWpfTextViewMarginProvider, WpfTextViewMarginInfo> existingInfos = new Dictionary<IWpfTextViewMarginProvider, WpfTextViewMarginInfo>();
			foreach (WpfTextViewMarginInfo info in this.currentMargins)
			{
				existingInfos[info.Provider] = info;
			}
			foreach (Lazy<IWpfTextViewMarginProvider, IWpfTextViewMarginMetadata> lazy in this.wpfTextViewMarginProviders)
			{
				if (this.CanUse(lazy.Metadata))
				{
					WpfTextViewMarginInfo info2;
					if (existingInfos.TryGetValue(lazy.Value, out info2))
					{
						newInfos.Add(info2);
						existingInfos.Remove(lazy.Value);
					}
					else
					{
						IWpfTextViewMargin margin = lazy.Value.CreateMargin(this.wpfTextViewHost, this.marginContainer);
						if (margin != null)
						{
							newInfos.Add(new WpfTextViewMarginInfo(lazy.Value, lazy.Metadata, margin));
						}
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
			foreach (WpfTextViewMarginInfo info3 in existingInfos.Values)
			{
				info3.Margin.Dispose();
			}
		}

		// Token: 0x06000D1E RID: 3358 RVA: 0x0003C890 File Offset: 0x0003AA90
		private bool MarginsEquals(WpfTextViewMarginInfo[] a, List<WpfTextViewMarginInfo> b)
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

		// Token: 0x06000D1F RID: 3359 RVA: 0x0003C8F7 File Offset: 0x0003AAF7
		private bool CanUse(IWpfTextViewMarginMetadata md)
		{
			return this.wpfTextViewHost.TextView.TextDataModel.ContentType.IsOfAnyType(md.ContentTypes);
		}

		// Token: 0x06000D20 RID: 3360 RVA: 0x0003C919 File Offset: 0x0003AB19
		private void TextDataModel_ContentTypeChanged(object sender, TextDataModelContentTypeChangedEventArgs e)
		{
			this.UpdateMargins();
		}

		// Token: 0x06000D21 RID: 3361 RVA: 0x0003C921 File Offset: 0x0003AB21
		private void WpfTextViewHost_Closed(object sender, EventArgs e)
		{
			this.Dispose();
		}

		// Token: 0x06000D22 RID: 3362 RVA: 0x0003C92C File Offset: 0x0003AB2C
		public void Dispose()
		{
			this.wpfTextViewHost.Closed -= this.WpfTextViewHost_Closed;
			this.wpfTextViewHost.TextView.TextDataModel.ContentTypeChanged -= this.TextDataModel_ContentTypeChanged;
			foreach (WpfTextViewMarginInfo info in this.currentMargins)
			{
				info.Margin.Dispose();
			}
			this.currentMargins = Array.Empty<WpfTextViewMarginInfo>();
		}

		// Token: 0x04000496 RID: 1174
		private readonly Lazy<IWpfTextViewMarginProvider, IWpfTextViewMarginMetadata>[] wpfTextViewMarginProviders;

		// Token: 0x04000497 RID: 1175
		private readonly IWpfTextViewHost wpfTextViewHost;

		// Token: 0x04000498 RID: 1176
		private readonly IWpfTextViewMargin marginContainer;

		// Token: 0x04000499 RID: 1177
		private WpfTextViewMarginInfo[] currentMargins;
	}
}
