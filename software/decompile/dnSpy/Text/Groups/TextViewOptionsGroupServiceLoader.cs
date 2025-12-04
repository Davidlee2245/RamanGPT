using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Extension;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Text.Groups
{
	// Token: 0x020000A1 RID: 161
	[ExportAutoLoaded(LoadType = AutoLoadedLoadType.BeforeExtensions)]
	internal sealed class TextViewOptionsGroupServiceLoader : IAutoLoaded
	{
		// Token: 0x06000620 RID: 1568 RVA: 0x0001B8A0 File Offset: 0x00019AA0
		[ImportingConstructor]
		private TextViewOptionsGroupServiceLoader(Lazy<ITextViewOptionsGroupServiceImpl> textViewOptionsGroupService, ITextEditorFactoryService textEditorFactoryService)
		{
			this.textViewOptionsGroupService = textViewOptionsGroupService;
			textEditorFactoryService.TextViewCreated += this.TextEditorFactoryService_TextViewCreated;
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x0001B8C1 File Offset: 0x00019AC1
		private void TextEditorFactoryService_TextViewCreated(object sender, TextViewCreatedEventArgs e)
		{
			this.textViewOptionsGroupService.Value.TextViewCreated(e.TextView);
		}

		// Token: 0x040001D2 RID: 466
		private readonly Lazy<ITextViewOptionsGroupServiceImpl> textViewOptionsGroupService;
	}
}
