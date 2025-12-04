using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Settings.HexEditor;
using dnSpy.Contracts.Settings.HexGroups;

namespace dnSpy.Hex.HexEditor
{
	// Token: 0x0200038D RID: 909
	[Export(typeof(HexEditorOptionsService))]
	internal sealed class HexEditorOptionsServiceImpl : HexEditorOptionsService
	{
		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x06001EF5 RID: 7925 RVA: 0x00078A1A File Offset: 0x00076C1A
		public override HexEditorOptions[] Options { get; }

		// Token: 0x06001EF6 RID: 7926 RVA: 0x00078A24 File Offset: 0x00076C24
		[ImportingConstructor]
		private HexEditorOptionsServiceImpl(HexViewOptionsGroupService hexViewOptionsGroupService, [ImportMany] IEnumerable<Lazy<HexEditorOptionsDefinition, IHexEditorOptionsDefinitionMetadata>> hexEditorOptionsDefinitions)
		{
			HexViewOptionsGroup group = hexViewOptionsGroupService.GetGroup("HexEditor");
			this.Options = (from a in hexEditorOptionsDefinitions
			select HexEditorOptions.TryCreate(@group, a.Metadata)).OfType<HexEditorOptions>().ToArray<HexEditorOptions>();
		}
	}
}
