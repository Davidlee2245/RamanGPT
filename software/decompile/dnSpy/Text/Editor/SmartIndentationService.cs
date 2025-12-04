using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200014E RID: 334
	[Export(typeof(ISmartIndentationService))]
	internal sealed class SmartIndentationService : ISmartIndentationService
	{
		// Token: 0x06000AD2 RID: 2770 RVA: 0x0003250D File Offset: 0x0003070D
		[ImportingConstructor]
		private SmartIndentationService(IContentTypeRegistryService contentTypeRegistryService, [ImportMany] IEnumerable<Lazy<ISmartIndentProvider, IContentTypeMetadata>> smartIndentProviders)
		{
			this.contentTypeRegistryService = contentTypeRegistryService;
			this.smartIndentProviders = smartIndentProviders.ToArray<Lazy<ISmartIndentProvider, IContentTypeMetadata>>();
		}

		// Token: 0x06000AD3 RID: 2771 RVA: 0x00032528 File Offset: 0x00030728
		public int? GetDesiredIndentation(ITextView textView, ITextSnapshotLine line)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			if (line == null)
			{
				throw new ArgumentNullException("line");
			}
			return textView.Properties.GetOrCreateSingletonProperty<ISmartIndent>(typeof(SmartIndentationService), () => new SmartIndentationService.Helper(this, textView).SmartIndent).GetDesiredIndentation(line);
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x00032598 File Offset: 0x00030798
		private ISmartIndent CreateSmartIndent(ITextView textView)
		{
			if (this.providerSelector == null)
			{
				this.providerSelector = new ProviderSelector<ISmartIndentProvider, IContentTypeMetadata>(this.contentTypeRegistryService, this.smartIndentProviders);
			}
			IContentType contentType = textView.TextDataModel.ContentType;
			foreach (Lazy<ISmartIndentProvider, IContentTypeMetadata> lazy in this.providerSelector.GetProviders(contentType))
			{
				ISmartIndent smartIndent = lazy.Value.CreateSmartIndent(textView);
				if (smartIndent != null)
				{
					return smartIndent;
				}
			}
			return new DefaultSmartIndent(textView);
		}

		// Token: 0x040003AC RID: 940
		private readonly IContentTypeRegistryService contentTypeRegistryService;

		// Token: 0x040003AD RID: 941
		private readonly Lazy<ISmartIndentProvider, IContentTypeMetadata>[] smartIndentProviders;

		// Token: 0x040003AE RID: 942
		private ProviderSelector<ISmartIndentProvider, IContentTypeMetadata> providerSelector;

		// Token: 0x02000802 RID: 2050
		private sealed class Helper
		{
			// Token: 0x17001082 RID: 4226
			// (get) Token: 0x06003C8B RID: 15499 RVA: 0x000E9B97 File Offset: 0x000E7D97
			public ISmartIndent SmartIndent { get; }

			// Token: 0x06003C8C RID: 15500 RVA: 0x000E9BA0 File Offset: 0x000E7DA0
			public Helper(SmartIndentationService smartIndentationService, ITextView textView)
			{
				this.textView = textView;
				textView.Closed += this.TextView_Closed;
				textView.Options.OptionChanged += this.Options_OptionChanged;
				textView.TextDataModel.ContentTypeChanged += this.TextDataModel_ContentTypeChanged;
				this.SmartIndent = smartIndentationService.CreateSmartIndent(textView);
			}

			// Token: 0x06003C8D RID: 15501 RVA: 0x000E9C07 File Offset: 0x000E7E07
			private void Options_OptionChanged(object sender, EditorOptionChangedEventArgs e)
			{
				if (e.OptionId == "Default/IndentStyle")
				{
					this.CleanUp();
				}
			}

			// Token: 0x06003C8E RID: 15502 RVA: 0x000E9C21 File Offset: 0x000E7E21
			private void TextDataModel_ContentTypeChanged(object sender, TextDataModelContentTypeChangedEventArgs e)
			{
				this.CleanUp();
			}

			// Token: 0x06003C8F RID: 15503 RVA: 0x000E9C29 File Offset: 0x000E7E29
			private void TextView_Closed(object sender, EventArgs e)
			{
				this.CleanUp();
			}

			// Token: 0x06003C90 RID: 15504 RVA: 0x000E9C34 File Offset: 0x000E7E34
			private void CleanUp()
			{
				this.textView.Closed -= this.TextView_Closed;
				this.textView.Options.OptionChanged -= this.Options_OptionChanged;
				this.textView.TextDataModel.ContentTypeChanged -= this.TextDataModel_ContentTypeChanged;
				this.textView.Properties.RemoveProperty(typeof(SmartIndentationService));
			}

			// Token: 0x0400190D RID: 6413
			private readonly ITextView textView;
		}
	}
}
