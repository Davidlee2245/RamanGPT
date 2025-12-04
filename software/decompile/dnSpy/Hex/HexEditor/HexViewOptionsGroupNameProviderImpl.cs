using System;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Settings.HexGroups;

namespace dnSpy.Hex.HexEditor
{
	// Token: 0x0200038E RID: 910
	[ExportHexViewOptionsGroupNameProvider(1.7976931348623157E+308)]
	internal sealed class HexViewOptionsGroupNameProviderImpl : HexViewOptionsGroupNameProvider
	{
		// Token: 0x06001EF7 RID: 7927 RVA: 0x00078A70 File Offset: 0x00076C70
		public override string TryGetGroupName(WpfHexView hexView)
		{
			if (hexView.Roles.Contains("hex-HexEditorGroup"))
			{
				return "HexEditor";
			}
			return null;
		}
	}
}
