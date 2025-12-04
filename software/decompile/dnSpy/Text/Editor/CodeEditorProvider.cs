using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000C7 RID: 199
	[Export(typeof(ICodeEditorProvider))]
	internal sealed class CodeEditorProvider : ICodeEditorProvider
	{
		// Token: 0x06000744 RID: 1860 RVA: 0x0002162E File Offset: 0x0001F82E
		[ImportingConstructor]
		private CodeEditorProvider(IDsTextEditorFactoryService dsTextEditorFactoryService, IContentTypeRegistryService contentTypeRegistryService, ITextBufferFactoryService textBufferFactoryService, IEditorOptionsFactoryService editorOptionsFactoryService)
		{
			this.dsTextEditorFactoryService = dsTextEditorFactoryService;
			this.contentTypeRegistryService = contentTypeRegistryService;
			this.textBufferFactoryService = textBufferFactoryService;
			this.editorOptionsFactoryService = editorOptionsFactoryService;
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x00021653 File Offset: 0x0001F853
		public ICodeEditor Create(CodeEditorOptions options)
		{
			return new CodeEditor(options, this.dsTextEditorFactoryService, this.contentTypeRegistryService, this.textBufferFactoryService, this.editorOptionsFactoryService);
		}

		// Token: 0x0400026A RID: 618
		private readonly IDsTextEditorFactoryService dsTextEditorFactoryService;

		// Token: 0x0400026B RID: 619
		private readonly IContentTypeRegistryService contentTypeRegistryService;

		// Token: 0x0400026C RID: 620
		private readonly ITextBufferFactoryService textBufferFactoryService;

		// Token: 0x0400026D RID: 621
		private readonly IEditorOptionsFactoryService editorOptionsFactoryService;
	}
}
