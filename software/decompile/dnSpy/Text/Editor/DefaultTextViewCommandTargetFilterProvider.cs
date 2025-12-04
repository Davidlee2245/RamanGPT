using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Command;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Text.Operations;

namespace dnSpy.Text.Editor
{
	// Token: 0x020000D6 RID: 214
	[ExportCommandTargetFilterProvider(50000.0)]
	internal sealed class DefaultTextViewCommandTargetFilterProvider : ICommandTargetFilterProvider
	{
		// Token: 0x0600079D RID: 1949 RVA: 0x00022307 File Offset: 0x00020507
		[ImportingConstructor]
		private DefaultTextViewCommandTargetFilterProvider(Lazy<IEditorOperationsFactoryService> editorOperationsFactoryService)
		{
			this.editorOperationsFactoryService = editorOperationsFactoryService;
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x00022318 File Offset: 0x00020518
		public ICommandTargetFilter Create(object target)
		{
			ITextView textView = target as ITextView;
			if (textView != null)
			{
				return new DefaultTextViewCommandTarget(textView, this.editorOperationsFactoryService.Value);
			}
			return null;
		}

		// Token: 0x04000286 RID: 646
		private readonly Lazy<IEditorOperationsFactoryService> editorOperationsFactoryService;
	}
}
