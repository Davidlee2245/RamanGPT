using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000BD RID: 189
	internal sealed class AdornmentLayerCollection : Canvas
	{
		// Token: 0x060006FD RID: 1789 RVA: 0x000200B4 File Offset: 0x0001E2B4
		public AdornmentLayerCollection(IWpfTextView wpfTextView, LayerKind layerKind)
		{
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			this.wpfTextView = wpfTextView;
			this.layerKind = layerKind;
			this.adornmentLayers = new List<AdornmentLayer>();
			if (layerKind != LayerKind.Normal)
			{
				base.ClipToBounds = true;
			}
			wpfTextView.Closed += this.WpfTextView_Closed;
			wpfTextView.LayoutChanged += this.WpfTextView_LayoutChanged;
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00020120 File Offset: 0x0001E320
		public IAdornmentLayer GetAdornmentLayer(MetadataAndOrder<IAdornmentLayersMetadata> info)
		{
			AdornmentLayer layer = this.adornmentLayers.FirstOrDefault((AdornmentLayer a) => a.Info.Metadata == info.Metadata);
			if (layer == null)
			{
				layer = this.Create(info);
			}
			return layer;
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x00020164 File Offset: 0x0001E364
		private AdornmentLayer Create(MetadataAndOrder<IAdornmentLayersMetadata> info)
		{
			AdornmentLayer layer = new AdornmentLayer(this.wpfTextView, this.layerKind, info);
			int index = this.GetInsertIndex(info);
			this.adornmentLayers.Insert(index, layer);
			base.Children.Insert(index, layer);
			return layer;
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x000201A8 File Offset: 0x0001E3A8
		private int GetInsertIndex(MetadataAndOrder<IAdornmentLayersMetadata> info)
		{
			for (int i = 0; i < this.adornmentLayers.Count; i++)
			{
				if (info.Order < this.adornmentLayers[i].Info.Order)
				{
					return i;
				}
			}
			return this.adornmentLayers.Count;
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x000201FC File Offset: 0x0001E3FC
		private void WpfTextView_LayoutChanged(object sender, TextViewLayoutChangedEventArgs e)
		{
			if (base.Width != this.wpfTextView.VisualElement.ActualWidth || base.Height != this.wpfTextView.VisualElement.ActualHeight)
			{
				base.Width = this.wpfTextView.VisualElement.ActualWidth;
				base.Height = this.wpfTextView.VisualElement.ActualHeight;
				if (this.layerKind == LayerKind.Normal)
				{
					base.VisualScrollableAreaClip = new Rect?(new Rect(0.0, 0.0, base.Width, base.Height));
				}
			}
			if (this.layerKind == LayerKind.Normal)
			{
				foreach (AdornmentLayer adornmentLayer in this.adornmentLayers)
				{
					adornmentLayer.OnLayoutChanged(e);
				}
			}
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x000202E8 File Offset: 0x0001E4E8
		private void WpfTextView_Closed(object sender, EventArgs e)
		{
			this.wpfTextView.Closed -= this.WpfTextView_Closed;
			this.wpfTextView.LayoutChanged -= this.WpfTextView_LayoutChanged;
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x00020318 File Offset: 0x0001E518
		internal bool IsMouseOverOverlayLayerElement(MouseEventArgs e)
		{
			using (List<AdornmentLayer>.Enumerator enumerator = this.adornmentLayers.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.IsMouseOverOverlayLayerElement(e))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x04000247 RID: 583
		private readonly IWpfTextView wpfTextView;

		// Token: 0x04000248 RID: 584
		private readonly List<AdornmentLayer> adornmentLayers;

		// Token: 0x04000249 RID: 585
		private readonly LayerKind layerKind;
	}
}
