using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Contracts.Text.Editor;
using dnSpy.Contracts.Text.Editor.Operations;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Operations;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000145 RID: 325
	[Export(typeof(IReplEditorProvider))]
	internal sealed class ReplEditorProvider : IReplEditorProvider
	{
		// Token: 0x06000AAA RID: 2730 RVA: 0x00031D14 File Offset: 0x0002FF14
		[ImportingConstructor]
		private ReplEditorProvider(IDsTextEditorFactoryService dsTextEditorFactoryService, IContentTypeRegistryService contentTypeRegistryService, ITextBufferFactoryService textBufferFactoryService, IEditorOperationsFactoryService editorOperationsFactoryService, IEditorOptionsFactoryService editorOptionsFactoryService, IClassificationTypeRegistryService classificationTypeRegistryService, IThemeClassificationTypeService themeClassificationTypeService, IPickSaveFilename pickSaveFilename, ITextViewUndoManagerProvider textViewUndoManagerProvider)
		{
			this.dsTextEditorFactoryService = dsTextEditorFactoryService;
			this.contentTypeRegistryService = contentTypeRegistryService;
			this.textBufferFactoryService = textBufferFactoryService;
			this.editorOperationsFactoryService = editorOperationsFactoryService;
			this.editorOptionsFactoryService = editorOptionsFactoryService;
			this.classificationTypeRegistryService = classificationTypeRegistryService;
			this.themeClassificationTypeService = themeClassificationTypeService;
			this.pickSaveFilename = pickSaveFilename;
			this.textViewUndoManagerProvider = textViewUndoManagerProvider;
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x00031D6C File Offset: 0x0002FF6C
		public IReplEditor Create(ReplEditorOptions options)
		{
			return new ReplEditor(options, this.dsTextEditorFactoryService, this.contentTypeRegistryService, this.textBufferFactoryService, this.editorOperationsFactoryService, this.editorOptionsFactoryService, this.classificationTypeRegistryService, this.themeClassificationTypeService, this.pickSaveFilename, this.textViewUndoManagerProvider);
		}

		// Token: 0x0400039A RID: 922
		private readonly IDsTextEditorFactoryService dsTextEditorFactoryService;

		// Token: 0x0400039B RID: 923
		private readonly IContentTypeRegistryService contentTypeRegistryService;

		// Token: 0x0400039C RID: 924
		private readonly ITextBufferFactoryService textBufferFactoryService;

		// Token: 0x0400039D RID: 925
		private readonly IEditorOperationsFactoryService editorOperationsFactoryService;

		// Token: 0x0400039E RID: 926
		private readonly IEditorOptionsFactoryService editorOptionsFactoryService;

		// Token: 0x0400039F RID: 927
		private readonly IClassificationTypeRegistryService classificationTypeRegistryService;

		// Token: 0x040003A0 RID: 928
		private readonly IThemeClassificationTypeService themeClassificationTypeService;

		// Token: 0x040003A1 RID: 929
		private readonly IPickSaveFilename pickSaveFilename;

		// Token: 0x040003A2 RID: 930
		private readonly ITextViewUndoManagerProvider textViewUndoManagerProvider;
	}
}
