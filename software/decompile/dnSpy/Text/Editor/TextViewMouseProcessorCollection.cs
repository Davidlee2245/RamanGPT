using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Input;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Operations;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000166 RID: 358
	internal sealed class TextViewMouseProcessorCollection
	{
		// Token: 0x06000BE0 RID: 3040 RVA: 0x00036F80 File Offset: 0x00035180
		public TextViewMouseProcessorCollection(IWpfTextView wpfTextView, Lazy<IMouseProcessorProvider, IOrderableContentTypeAndTextViewRoleMetadata>[] mouseProcessorProviders, IEditorOperationsFactoryService editorOperationsFactoryService)
		{
			this.wpfTextView = wpfTextView;
			this.dsWpfTextView = (wpfTextView as IDsWpfTextViewImpl);
			this.mouseProcessorProviders = mouseProcessorProviders;
			this.editorOperationsFactoryService = editorOperationsFactoryService;
			this.allowEventDelegate = new Func<MouseEventArgs, bool>(this.AllowMouseEvent);
			wpfTextView.Closed += this.WpfTextView_Closed;
			wpfTextView.TextDataModel.ContentTypeChanged += this.TextDataModel_ContentTypeChanged;
			this.Reinitialize();
		}

		// Token: 0x06000BE1 RID: 3041 RVA: 0x00036FF5 File Offset: 0x000351F5
		private bool AllowMouseEvent(MouseEventArgs e)
		{
			if (this.dsWpfTextView != null && this.dsWpfTextView.IsMouseOverOverlayLayerElement(e))
			{
				e.Handled = true;
				return false;
			}
			return true;
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x00037018 File Offset: 0x00035218
		private void Reinitialize()
		{
			MouseProcessorCollection mouseProcessorCollection = this.mouseProcessorCollection;
			if (mouseProcessorCollection != null)
			{
				mouseProcessorCollection.Dispose();
			}
			List<IMouseProcessor> list = new List<IMouseProcessor>();
			foreach (Lazy<IMouseProcessorProvider, IOrderableContentTypeAndTextViewRoleMetadata> provider in this.mouseProcessorProviders)
			{
				if (this.wpfTextView.Roles.ContainsAny(provider.Metadata.TextViewRoles) && this.wpfTextView.TextDataModel.ContentType.IsOfAnyType(provider.Metadata.ContentTypes))
				{
					IMouseProcessor mouseProcessor = provider.Value.GetAssociatedProcessor(this.wpfTextView);
					if (mouseProcessor != null)
					{
						list.Add(mouseProcessor);
					}
				}
			}
			UIElement manipulationElem = null;
			this.mouseProcessorCollection = new MouseProcessorCollection(this.wpfTextView.VisualElement, manipulationElem, new DefaultTextViewMouseProcessor(this.wpfTextView, this.editorOperationsFactoryService), list.ToArray(), this.allowEventDelegate);
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x000370ED File Offset: 0x000352ED
		private void TextDataModel_ContentTypeChanged(object sender, TextDataModelContentTypeChangedEventArgs e)
		{
			this.Reinitialize();
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x000370F8 File Offset: 0x000352F8
		private void WpfTextView_Closed(object sender, EventArgs e)
		{
			this.wpfTextView.Closed -= this.WpfTextView_Closed;
			this.wpfTextView.TextDataModel.ContentTypeChanged -= this.TextDataModel_ContentTypeChanged;
			MouseProcessorCollection mouseProcessorCollection = this.mouseProcessorCollection;
			if (mouseProcessorCollection == null)
			{
				return;
			}
			mouseProcessorCollection.Dispose();
		}

		// Token: 0x04000419 RID: 1049
		private readonly IWpfTextView wpfTextView;

		// Token: 0x0400041A RID: 1050
		private readonly IDsWpfTextViewImpl dsWpfTextView;

		// Token: 0x0400041B RID: 1051
		private readonly Lazy<IMouseProcessorProvider, IOrderableContentTypeAndTextViewRoleMetadata>[] mouseProcessorProviders;

		// Token: 0x0400041C RID: 1052
		private readonly IEditorOperationsFactoryService editorOperationsFactoryService;

		// Token: 0x0400041D RID: 1053
		private readonly Func<MouseEventArgs, bool> allowEventDelegate;

		// Token: 0x0400041E RID: 1054
		private MouseProcessorCollection mouseProcessorCollection;
	}
}
