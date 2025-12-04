using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Text.Formatting;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Operations;

namespace dnSpy.Text.Operations
{
	// Token: 0x0200007B RID: 123
	[Export(typeof(IEditorOperationsFactoryService))]
	internal sealed class EditorOperationsFactoryService : IEditorOperationsFactoryService
	{
		// Token: 0x060004D6 RID: 1238 RVA: 0x00017890 File Offset: 0x00015A90
		[ImportingConstructor]
		private EditorOperationsFactoryService(ITextStructureNavigatorSelectorService textStructureNavigatorSelectorService, ISmartIndentationService smartIndentationService, IHtmlBuilderService htmlBuilderService)
		{
			this.textStructureNavigatorSelectorService = textStructureNavigatorSelectorService;
			this.smartIndentationService = smartIndentationService;
			this.htmlBuilderService = htmlBuilderService;
		}

		// Token: 0x060004D7 RID: 1239 RVA: 0x000178B0 File Offset: 0x00015AB0
		public IEditorOperations GetEditorOperations(ITextView textView)
		{
			if (textView == null)
			{
				throw new ArgumentNullException("textView");
			}
			return textView.Properties.GetOrCreateSingletonProperty<EditorOperations>(typeof(IEditorOperations), () => new EditorOperations(textView, this.textStructureNavigatorSelectorService, this.smartIndentationService, this.htmlBuilderService));
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x0001790A File Offset: 0x00015B0A
		internal static void RemoveFromProperties(EditorOperations editorOperations)
		{
			editorOperations.TextView.Properties.RemoveProperty(typeof(IEditorOperations));
		}

		// Token: 0x04000182 RID: 386
		private readonly ITextStructureNavigatorSelectorService textStructureNavigatorSelectorService;

		// Token: 0x04000183 RID: 387
		private readonly ISmartIndentationService smartIndentationService;

		// Token: 0x04000184 RID: 388
		private readonly IHtmlBuilderService htmlBuilderService;
	}
}
