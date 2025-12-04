using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor.Search
{
	// Token: 0x0200047D RID: 1149
	[ExportCommandTargetFilterProvider(49000.0)]
	internal sealed class CommandTargetFilterProvider : ICommandTargetFilterProvider
	{
		// Token: 0x0600268D RID: 9869 RVA: 0x000A2854 File Offset: 0x000A0A54
		[ImportingConstructor]
		private CommandTargetFilterProvider(Lazy<HexViewSearchServiceProvider> hexViewSearchServiceProvider)
		{
			this.hexViewSearchServiceProvider = hexViewSearchServiceProvider;
		}

		// Token: 0x0600268E RID: 9870 RVA: 0x000A2864 File Offset: 0x000A0A64
		public ICommandTargetFilter Create(object target)
		{
			WpfHexView hexView = target as WpfHexView;
			if (hexView == null || !hexView.Roles.Contains("hex-Interactive"))
			{
				return null;
			}
			return new CommandTargetFilter(this.hexViewSearchServiceProvider.Value, hexView);
		}

		// Token: 0x04000EFB RID: 3835
		private readonly Lazy<HexViewSearchServiceProvider> hexViewSearchServiceProvider;
	}
}
