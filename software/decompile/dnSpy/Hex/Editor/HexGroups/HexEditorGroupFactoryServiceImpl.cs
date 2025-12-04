using System;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Hex;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Editor.HexGroups;
using Microsoft.VisualStudio.Text.Editor;

namespace dnSpy.Hex.Editor.HexGroups
{
	// Token: 0x0200048F RID: 1167
	[Export(typeof(HexEditorGroupFactoryService))]
	internal sealed class HexEditorGroupFactoryServiceImpl : HexEditorGroupFactoryService
	{
		// Token: 0x06002772 RID: 10098 RVA: 0x000A5C4A File Offset: 0x000A3E4A
		[ImportingConstructor]
		private HexEditorGroupFactoryServiceImpl(HexEditorFactoryService hexEditorFactoryService)
		{
			this.hexEditorFactoryService = hexEditorFactoryService;
		}

		// Token: 0x06002773 RID: 10099 RVA: 0x000A5C5C File Offset: 0x000A3E5C
		public override WpfHexViewHost Create(HexBuffer buffer, string group, string subGroup, Guid? menuGuid)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (group == null)
			{
				throw new ArgumentNullException("group");
			}
			if (subGroup == null)
			{
				throw new ArgumentNullException("subGroup");
			}
			ITextViewRoleSet roles = this.hexEditorFactoryService.CreateTextViewRoleSet(this.hexEditorFactoryService.DefaultRoles.Concat(new string[]
			{
				group,
				subGroup
			}));
			HexViewCreatorOptions options = new HexViewCreatorOptions
			{
				MenuGuid = menuGuid
			};
			WpfHexView hexView = this.hexEditorFactoryService.Create(buffer, roles, options);
			this.GetDefaultLocalOptions(hexView).WriteTo(hexView);
			return this.hexEditorFactoryService.CreateHost(hexView, false);
		}

		// Token: 0x06002774 RID: 10100 RVA: 0x000A5CF8 File Offset: 0x000A3EF8
		public override LocalGroupOptions GetDefaultLocalOptions(HexView hexView)
		{
			if (hexView == null)
			{
				throw new ArgumentNullException("hexView");
			}
			return new LocalGroupOptions
			{
				ShowOffsetColumn = true,
				ShowValuesColumn = true,
				ShowAsciiColumn = true,
				StartPosition = hexView.Buffer.Span.Start,
				EndPosition = hexView.Buffer.Span.End,
				BasePosition = HexPosition.Zero,
				UseRelativePositions = false,
				OffsetBitSize = 0,
				HexValuesDisplayFormat = HexValuesDisplayFormat.HexByte,
				BytesPerLine = 0
			};
		}

		// Token: 0x04000F3E RID: 3902
		private readonly HexEditorFactoryService hexEditorFactoryService;
	}
}
