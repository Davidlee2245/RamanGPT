using System;
using dnSpy.Contracts.Settings.Groups;
using dnSpy.Contracts.Settings.Repl;
using dnSpy.Text.Settings;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Repl
{
	// Token: 0x0200006F RID: 111
	internal sealed class ReplOptions : CommonEditorOptions, IReplOptions, ICommonEditorOptions
	{
		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000400 RID: 1024 RVA: 0x00012A70 File Offset: 0x00010C70
		public Guid Guid { get; }

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x00012A78 File Offset: 0x00010C78
		public string LanguageName { get; }

		// Token: 0x06000402 RID: 1026 RVA: 0x00012A80 File Offset: 0x00010C80
		private ReplOptions(ITextViewOptionsGroup group, IContentType contentType, Guid guid, string languageName) : base(group, contentType)
		{
			this.Guid = guid;
			this.LanguageName = languageName;
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00012A9C File Offset: 0x00010C9C
		public static ReplOptions TryCreate(ITextViewOptionsGroup group, IContentTypeRegistryService contentTypeRegistryService, IReplOptionsDefinitionMetadata md)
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
			return new ReplOptions(group, contentType, guid, md.LanguageName);
		}
	}
}
