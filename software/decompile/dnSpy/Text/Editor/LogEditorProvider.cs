using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Editor;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Editor
{
	// Token: 0x0200012A RID: 298
	[Export(typeof(ILogEditorProvider))]
	internal sealed class LogEditorProvider : ILogEditorProvider
	{
		// Token: 0x060009AC RID: 2476 RVA: 0x0002C167 File Offset: 0x0002A367
		[ImportingConstructor]
		private LogEditorProvider(IDsTextEditorFactoryService dsTextEditorFactoryService, IContentTypeRegistryService contentTypeRegistryService, ITextBufferFactoryService textBufferFactoryService, IEditorOptionsFactoryService editorOptionsFactoryService)
		{
			this.dsTextEditorFactoryService = dsTextEditorFactoryService;
			this.contentTypeRegistryService = contentTypeRegistryService;
			this.textBufferFactoryService = textBufferFactoryService;
			this.editorOptionsFactoryService = editorOptionsFactoryService;
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x0002C18C File Offset: 0x0002A38C
		public ILogEditor Create(LogEditorOptions options)
		{
			return new LogEditor(options, this.dsTextEditorFactoryService, this.contentTypeRegistryService, this.textBufferFactoryService, this.editorOptionsFactoryService);
		}

		// Token: 0x0400033B RID: 827
		private readonly IDsTextEditorFactoryService dsTextEditorFactoryService;

		// Token: 0x0400033C RID: 828
		private readonly IContentTypeRegistryService contentTypeRegistryService;

		// Token: 0x0400033D RID: 829
		private readonly ITextBufferFactoryService textBufferFactoryService;

		// Token: 0x0400033E RID: 830
		private readonly IEditorOptionsFactoryService editorOptionsFactoryService;
	}
}
