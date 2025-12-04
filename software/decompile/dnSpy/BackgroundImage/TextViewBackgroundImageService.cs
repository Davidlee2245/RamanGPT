using System;
using System.ComponentModel.Composition;
using System.Windows.Controls;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.BackgroundImage
{
	// Token: 0x02000758 RID: 1880
	internal sealed class TextViewBackgroundImageService : BackgroundImageService
	{
		// Token: 0x060038EC RID: 14572 RVA: 0x000DD0B2 File Offset: 0x000DB2B2
		private TextViewBackgroundImageService(IWpfTextView wpfTextView, IImageSourceService imageSourceService) : base(imageSourceService)
		{
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			this.wpfTextView = wpfTextView;
			base.Initialize();
			wpfTextView.Closed += this.WpfTextView_Closed;
		}

		// Token: 0x060038ED RID: 14573 RVA: 0x000DD0E9 File Offset: 0x000DB2E9
		private void WpfTextView_LayoutChanged(object sender, TextViewLayoutChangedEventArgs e)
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

		// Token: 0x060038EE RID: 14574 RVA: 0x000DD128 File Offset: 0x000DB328
		public static void InstallService(IWpfTextView wpfTextView, IImageSourceService imageSourceService)
		{
			if (wpfTextView == null)
			{
				throw new ArgumentNullException("wpfTextView");
			}
			if (imageSourceService == null)
			{
				throw new ArgumentNullException("imageSourceService");
			}
			wpfTextView.Properties.GetOrCreateSingletonProperty<TextViewBackgroundImageService>(typeof(BackgroundImageService), () => new TextViewBackgroundImageService(wpfTextView, imageSourceService));
		}

		// Token: 0x17000F90 RID: 3984
		// (get) Token: 0x060038EF RID: 14575 RVA: 0x000DD196 File Offset: 0x000DB396
		protected override double ViewportWidth
		{
			get
			{
				return this.wpfTextView.ViewportWidth;
			}
		}

		// Token: 0x17000F91 RID: 3985
		// (get) Token: 0x060038F0 RID: 14576 RVA: 0x000DD1A3 File Offset: 0x000DB3A3
		protected override double ViewportHeight
		{
			get
			{
				return this.wpfTextView.ViewportHeight;
			}
		}

		// Token: 0x060038F1 RID: 14577 RVA: 0x000DD1B0 File Offset: 0x000DB3B0
		protected override void OnEnabledCore()
		{
			if (this.adornmentLayer == null)
			{
				this.adornmentLayer = this.wpfTextView.GetAdornmentLayer("dnSpy-BackgroundImage");
			}
			this.wpfTextView.LayoutChanged += this.WpfTextView_LayoutChanged;
		}

		// Token: 0x060038F2 RID: 14578 RVA: 0x000DD1E7 File Offset: 0x000DB3E7
		protected override void OnDisabledCore()
		{
			this.wpfTextView.LayoutChanged -= this.WpfTextView_LayoutChanged;
			if (this.adornmentLayer != null)
			{
				this.adornmentLayer.RemoveAllAdornments();
			}
		}

		// Token: 0x060038F3 RID: 14579 RVA: 0x000DD214 File Offset: 0x000DB414
		protected override void AddImageToAdornmentLayerCore(Image image)
		{
			this.adornmentLayer.AddAdornment(AdornmentPositioningBehavior.OwnerControlled, null, null, image, null);
		}

		// Token: 0x060038F4 RID: 14580 RVA: 0x000DD23A File Offset: 0x000DB43A
		private void WpfTextView_Closed(object sender, EventArgs e)
		{
			base.ViewClosed();
			this.wpfTextView.Closed -= this.WpfTextView_Closed;
			this.wpfTextView.LayoutChanged -= this.WpfTextView_LayoutChanged;
		}

		// Token: 0x040015B8 RID: 5560
		private readonly IWpfTextView wpfTextView;

		// Token: 0x040015B9 RID: 5561
		private IAdornmentLayer adornmentLayer;

		// Token: 0x040015BA RID: 5562
		[Export(typeof(AdornmentLayerDefinition))]
		[Name("dnSpy-BackgroundImage")]
		[LayerKind(LayerKind.Underlay)]
		private static AdornmentLayerDefinition backgroundImageAdornmentLayerDefinition;
	}
}
