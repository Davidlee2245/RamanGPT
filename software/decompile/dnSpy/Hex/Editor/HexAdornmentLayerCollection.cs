using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Hex.MEF;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000425 RID: 1061
	internal sealed class HexAdornmentLayerCollection : Canvas
	{
		// Token: 0x06002346 RID: 9030 RVA: 0x00092174 File Offset: 0x00090374
		public HexAdornmentLayerCollection(WpfHexView wpfHexView, HexLayerKind layerKind)
		{
			if (wpfHexView == null)
			{
				throw new ArgumentNullException("wpfHexView");
			}
			this.wpfHexView = wpfHexView;
			this.layerKind = layerKind;
			this.adornmentLayers = new List<HexAdornmentLayerImpl>();
			if (layerKind != HexLayerKind.Normal)
			{
				base.ClipToBounds = true;
			}
			wpfHexView.Closed += this.WpfHexView_Closed;
			wpfHexView.LayoutChanged += this.WpfHexView_LayoutChanged;
		}

		// Token: 0x06002347 RID: 9031 RVA: 0x000921E0 File Offset: 0x000903E0
		public HexAdornmentLayer GetAdornmentLayer(MetadataAndOrder<IAdornmentLayersMetadata> info)
		{
			HexAdornmentLayerImpl layer = this.adornmentLayers.FirstOrDefault((HexAdornmentLayerImpl a) => a.Info.Metadata == info.Metadata);
			if (layer == null)
			{
				layer = this.Create(info);
			}
			return layer;
		}

		// Token: 0x06002348 RID: 9032 RVA: 0x00092224 File Offset: 0x00090424
		private HexAdornmentLayerImpl Create(MetadataAndOrder<IAdornmentLayersMetadata> info)
		{
			HexAdornmentLayerImpl layer = new HexAdornmentLayerImpl(this.wpfHexView, this.layerKind, info);
			int index = this.GetInsertIndex(info);
			this.adornmentLayers.Insert(index, layer);
			base.Children.Insert(index, layer.VisualElement);
			return layer;
		}

		// Token: 0x06002349 RID: 9033 RVA: 0x0009226C File Offset: 0x0009046C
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

		// Token: 0x0600234A RID: 9034 RVA: 0x000922C0 File Offset: 0x000904C0
		private void WpfHexView_LayoutChanged(object sender, HexViewLayoutChangedEventArgs e)
		{
			if (base.Width != this.wpfHexView.VisualElement.ActualWidth || base.Height != this.wpfHexView.VisualElement.ActualHeight)
			{
				base.Width = this.wpfHexView.VisualElement.ActualWidth;
				base.Height = this.wpfHexView.VisualElement.ActualHeight;
				if (this.layerKind == HexLayerKind.Normal)
				{
					base.VisualScrollableAreaClip = new Rect?(new Rect(0.0, 0.0, base.Width, base.Height));
				}
			}
			if (this.layerKind == HexLayerKind.Normal)
			{
				foreach (HexAdornmentLayerImpl hexAdornmentLayerImpl in this.adornmentLayers)
				{
					hexAdornmentLayerImpl.OnLayoutChanged(e);
				}
			}
		}

		// Token: 0x0600234B RID: 9035 RVA: 0x000923AC File Offset: 0x000905AC
		private void WpfHexView_Closed(object sender, EventArgs e)
		{
			this.wpfHexView.Closed -= this.WpfHexView_Closed;
			this.wpfHexView.LayoutChanged -= this.WpfHexView_LayoutChanged;
		}

		// Token: 0x0600234C RID: 9036 RVA: 0x000923DC File Offset: 0x000905DC
		internal bool IsMouseOverOverlayLayerElement(MouseEventArgs e)
		{
			using (List<HexAdornmentLayerImpl>.Enumerator enumerator = this.adornmentLayers.GetEnumerator())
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

		// Token: 0x04000DAF RID: 3503
		private readonly WpfHexView wpfHexView;

		// Token: 0x04000DB0 RID: 3504
		private readonly List<HexAdornmentLayerImpl> adornmentLayers;

		// Token: 0x04000DB1 RID: 3505
		private readonly HexLayerKind layerKind;
	}
}
