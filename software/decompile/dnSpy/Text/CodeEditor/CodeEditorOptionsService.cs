using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Settings.CodeEditor;
using dnSpy.Contracts.Settings.Groups;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.CodeEditor
{
	// Token: 0x020001A0 RID: 416
	[Export(typeof(ICodeEditorOptionsService))]
	internal sealed class CodeEditorOptionsService : ICodeEditorOptionsService
	{
		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000E2F RID: 3631 RVA: 0x000401AA File Offset: 0x0003E3AA
		public ICodeEditorOptions[] Options { get; }

		// Token: 0x06000E30 RID: 3632 RVA: 0x000401B4 File Offset: 0x0003E3B4
		[ImportingConstructor]
		private CodeEditorOptionsService(ITextViewOptionsGroupService textViewOptionsGroupService, IContentTypeRegistryService contentTypeRegistryService, [ImportMany] IEnumerable<Lazy<CodeEditorOptionsDefinition, ICodeEditorOptionsDefinitionMetadata>> codeEditorOptionsDefinitions)
		{
			ITextViewOptionsGroup group = textViewOptionsGroupService.GetGroup("CodeEditor");
			ICodeEditorOptions[] array = (from a in codeEditorOptionsDefinitions
			select CodeEditorOptions.TryCreate(@group, contentTypeRegistryService, a.Metadata)).OfType<CodeEditorOptions>().ToArray<CodeEditorOptions>();
			this.Options = array;
		}
	}
}
