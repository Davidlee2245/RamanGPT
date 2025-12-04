using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Settings.Groups;
using dnSpy.Contracts.Settings.Repl;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Text.Repl
{
	// Token: 0x02000071 RID: 113
	[Export(typeof(IReplOptionsService))]
	internal sealed class ReplOptionsService : IReplOptionsService
	{
		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x00012B22 File Offset: 0x00010D22
		public IReplOptions[] Options { get; }

		// Token: 0x06000406 RID: 1030 RVA: 0x00012B2C File Offset: 0x00010D2C
		[ImportingConstructor]
		private ReplOptionsService(ITextViewOptionsGroupService textViewOptionsGroupService, IContentTypeRegistryService contentTypeRegistryService, [ImportMany] IEnumerable<Lazy<ReplOptionsDefinition, IReplOptionsDefinitionMetadata>> replOptionsDefinitions)
		{
			ITextViewOptionsGroup group = textViewOptionsGroupService.GetGroup("REPL");
			IReplOptions[] array = (from a in replOptionsDefinitions
			select ReplOptions.TryCreate(@group, contentTypeRegistryService, a.Metadata)).OfType<ReplOptions>().ToArray<ReplOptions>();
			this.Options = array;
		}
	}
}
