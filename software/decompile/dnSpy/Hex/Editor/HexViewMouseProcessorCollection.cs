using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Operations;
using dnSpy.Hex.MEF;

namespace dnSpy.Hex.Editor
{
	// Token: 0x02000455 RID: 1109
	internal sealed class HexViewMouseProcessorCollection
	{
		// Token: 0x06002539 RID: 9529 RVA: 0x0009C964 File Offset: 0x0009AB64
		public HexViewMouseProcessorCollection(WpfHexView wpfHexView, HexEditorOperationsFactoryService editorOperationsFactoryService, Lazy<HexMouseProcessorProvider, IOrderableTextViewRoleMetadata>[] mouseProcessorProviders)
		{
			this.wpfHexView = wpfHexView;
			this.wpfHexViewImpl = (wpfHexView as WpfHexViewImpl);
			this.editorOperationsFactoryService = editorOperationsFactoryService;
			this.mouseProcessorProviders = mouseProcessorProviders;
			this.allowEventDelegate = new Func<MouseEventArgs, bool>(this.AllowMouseEvent);
			wpfHexView.Closed += this.WpfHexView_Closed;
			this.Reinitialize();
		}

		// Token: 0x0600253A RID: 9530 RVA: 0x0009C9C2 File Offset: 0x0009ABC2
		private bool AllowMouseEvent(MouseEventArgs e)
		{
			if (this.wpfHexViewImpl != null && this.wpfHexViewImpl.IsMouseOverOverlayLayerElement(e))
			{
				e.Handled = true;
				return false;
			}
			return true;
		}

		// Token: 0x0600253B RID: 9531 RVA: 0x0009C9E4 File Offset: 0x0009ABE4
		private void Reinitialize()
		{
			HexMouseProcessorCollection hexMouseProcessorCollection = this.mouseProcessorCollection;
			if (hexMouseProcessorCollection != null)
			{
				hexMouseProcessorCollection.Dispose();
			}
			List<HexMouseProcessor> list = new List<HexMouseProcessor>();
			foreach (Lazy<HexMouseProcessorProvider, IOrderableTextViewRoleMetadata> provider in this.mouseProcessorProviders)
			{
				if (this.wpfHexView.Roles.ContainsAny(provider.Metadata.TextViewRoles))
				{
					HexMouseProcessor mouseProcessor = provider.Value.GetAssociatedProcessor(this.wpfHexView);
					if (mouseProcessor != null)
					{
						list.Add(mouseProcessor);
					}
				}
			}
			UIElement manipulationElem = null;
			this.mouseProcessorCollection = new HexMouseProcessorCollection(this.wpfHexView.VisualElement, manipulationElem, new DefaultHexViewMouseProcessor(this.wpfHexView, this.editorOperationsFactoryService), list.ToArray(), this.allowEventDelegate);
		}

		// Token: 0x0600253C RID: 9532 RVA: 0x0009CA96 File Offset: 0x0009AC96
		private void WpfHexView_Closed(object sender, EventArgs e)
		{
			this.wpfHexView.Closed -= this.WpfHexView_Closed;
			HexMouseProcessorCollection hexMouseProcessorCollection = this.mouseProcessorCollection;
			if (hexMouseProcessorCollection == null)
			{
				return;
			}
			hexMouseProcessorCollection.Dispose();
		}

		// Token: 0x04000E6A RID: 3690
		private readonly WpfHexView wpfHexView;

		// Token: 0x04000E6B RID: 3691
		private readonly WpfHexViewImpl wpfHexViewImpl;

		// Token: 0x04000E6C RID: 3692
		private readonly HexEditorOperationsFactoryService editorOperationsFactoryService;

		// Token: 0x04000E6D RID: 3693
		private readonly Lazy<HexMouseProcessorProvider, IOrderableTextViewRoleMetadata>[] mouseProcessorProviders;

		// Token: 0x04000E6E RID: 3694
		private readonly Func<MouseEventArgs, bool> allowEventDelegate;

		// Token: 0x04000E6F RID: 3695
		private HexMouseProcessorCollection mouseProcessorCollection;
	}
}
