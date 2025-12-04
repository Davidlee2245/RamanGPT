using System;
using dnSpy.Contracts.Settings.CodeEditor;
using dnSpy.Contracts.Settings.Groups;
using dnSpy.Text.Settings;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.CodeEditor
{
	// Token: 0x0200019E RID: 414
	internal sealed class CodeEditorOptions : CommonEditorOptions, ICodeEditorOptions, ICommonEditorOptions
	{
		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000E2A RID: 3626 RVA: 0x000400FB File Offset: 0x0003E2FB
		public Guid Guid { get; }

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000E2B RID: 3627 RVA: 0x00040103 File Offset: 0x0003E303
		public string LanguageName { get; }

		// Token: 0x06000E2C RID: 3628 RVA: 0x0004010B File Offset: 0x0003E30B
		private CodeEditorOptions(ITextViewOptionsGroup group, IContentType contentType, Guid guid, string languageName) : base(group, contentType)
		{
			this.Guid = guid;
			this.LanguageName = languageName;
		}

		// Token: 0x06000E2D RID: 3629 RVA: 0x00040124 File Offset: 0x0003E324
		public static CodeEditorOptions TryCreate(ITextViewOptionsGroup group, IContentTypeRegistryService contentTypeRegistryService, ICodeEditorOptionsDefinitionMetadata md)
		{
			if (group == null)
			{
				throw new ArgumentNullException("group");
			}
			if (contentTypeRegistryService == null)
			{
				throw new ArgumentNullException("contentTypeRegistryService");
			}
			if (md == null)
			{
				throw new ArgumentNullException("md");
			}
			if (md.ContentType == null)
			{
				return null;
			}
			IContentType contentType = contentTypeRegistryService.GetContentType(md.ContentType);
			if (contentType == null)
			{
				return null;
			}
			if (md.Guid == null)
			{
				return null;
			}
			Guid guid;
			if (!Guid.TryParse(md.Guid, out guid))
			{
				return null;
			}
			if (md.LanguageName == null)
			{
				return null;
			}
			return new CodeEditorOptions(group, contentType, guid, md.LanguageName);
		}
	}
}
