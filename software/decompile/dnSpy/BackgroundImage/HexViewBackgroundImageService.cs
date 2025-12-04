using System;
using System.ComponentModel.Composition;
using System.Windows.Controls;
using dnSpy.Contracts.Hex.Editor;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.BackgroundImage
{
	// Token: 0x02000751 RID: 1873
	internal sealed class HexViewBackgroundImageService : BackgroundImageService
	{
		// Token: 0x06003877 RID: 14455 RVA: 0x000DBCA3 File Offset: 0x000D9EA3
		private HexViewBackgroundImageService(WpfHexView wpfHexView, IImageSourceService imageSourceService) : base(imageSourceService)
		{
			if (wpfHexView == null)
			{
				throw new ArgumentNullException("wpfHexView");
			}
			this.wpfHexView = wpfHexView;
			base.Initialize();
			wpfHexView.Closed += this.WpfHexView_Closed;
		}

		// Token: 0x06003878 RID: 14456 RVA: 0x000DBCDA File Offset: 0x000D9EDA
		private void WpfHexView_LayoutChanged(object sender, HexViewLayoutChangedEventArgs e)
		{
			if (e.OldViewState.ViewportWidth != e.NewViewState.ViewportWidth)
			{
				base.UpdateImagePosition();
				return;
			}
			if (e.OldViewState.ViewportHeight != e.NewViewState.ViewportHeight)
			{
				base.UpdateImagePosition();
			}
		}

		// Token: 0x06003879 RID: 14457 RVA: 0x000DBD1C File Offset: 0x000D9F1C
		public static void InstallService(WpfHexView wpfHexView, IImageSourceService imageSourceService)
		{
			if (wpfHexView == null)
			{
				throw new ArgumentNullException("wpfHexView");
			}
			if (imageSourceService == null)
			{
				throw new ArgumentNullException("imageSourceService");
			}
			wpfHexView.Properties.GetOrCreateSingletonProperty<HexViewBackgroundImageService>(typeof(BackgroundImageService), () => new HexViewBackgroundImageService(wpfHexView, imageSourceService));
		}

		// Token: 0x17000F5F RID: 3935
		// (get) Token: 0x0600387A RID: 14458 RVA: 0x000DBD8A File Offset: 0x000D9F8A
		protected override double ViewportWidth
		{
			get
			{
				return this.wpfHexView.ViewportWidth;
			}
		}

		// Token: 0x17000F60 RID: 3936
		// (get) Token: 0x0600387B RID: 14459 RVA: 0x000DBD97 File Offset: 0x000D9F97
		protected override double ViewportHeight
		{
			get
			{
				return this.wpfHexView.ViewportHeight;
			}
		}

		// Token: 0x0600387C RID: 14460 RVA: 0x000DBDA4 File Offset: 0x000D9FA4
		protected override void OnEnabledCore()
		{
			if (this.adornmentLayer == null)
			{
				this.adornmentLayer = this.wpfHexView.GetAdornmentLayer("hex-BackgroundImage");
			}
			this.wpfHexView.LayoutChanged += this.WpfHexView_LayoutChanged;
		}

		// Token: 0x0600387D RID: 14461 RVA: 0x000DBDDB File Offset: 0x000D9FDB
		protected override void OnDisabledCore()
		{
			this.wpfHexView.LayoutChanged -= this.WpfHexView_LayoutChanged;
			if (this.adornmentLayer != null)
			{
				this.adornmentLayer.RemoveAllAdornments();
			}
		}

		// Token: 0x0600387E RID: 14462 RVA: 0x000DBE08 File Offset: 0x000DA008
		protected override void AddImageToAdornmentLayerCore(Image image)
		{
			this.adornmentLayer.AddAdornment(AdornmentPositioningBehavior.OwnerControlled, null, null, image, null);
		}

		// Token: 0x0600387F RID: 14463 RVA: 0x000DBE2E File Offset: 0x000DA02E
		private void WpfHexView_Closed(object sender, EventArgs e)
		{
			base.ViewClosed();
			this.wpfHexView.Closed -= this.WpfHexView_Closed;
			this.wpfHexView.LayoutChanged -= this.WpfHexView_LayoutChanged;
		}

		// Token: 0x04001598 RID: 5528
		private readonly WpfHexView wpfHexView;

		// Token: 0x04001599 RID: 5529
		private HexAdornmentLayer adornmentLayer;

		// Token: 0x0400159A RID: 5530
		[Export(typeof(HexAdornmentLayerDefinition))]
		[Name("hex-BackgroundImage")]
		[HexLayerKind(HexLayerKind.Underlay)]
		private static HexAdornmentLayerDefinition backgroundImageAdornmentLayerDefinition;
	}
}
