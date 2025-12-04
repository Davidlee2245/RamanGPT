using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Hex.Editor;

namespace dnSpy.Hex.Editor.Search
{
	// Token: 0x0200047E RID: 1150
	[ExportCommandTargetFilterProvider(-950000.0)]
	internal sealed class CommandTargetFilterProviderFocus : ICommandTargetFilterProvider
	{
		// Token: 0x0600268F RID: 9871 RVA: 0x000A28A6 File Offset: 0x000A0AA6
		[ImportingConstructor]
		private CommandTargetFilterProviderFocus(Lazy<HexViewSearchServiceProvider> hexViewSearchServiceProvider)
		{
			this.hexViewSearchServiceProvider = hexViewSearchServiceProvider;
		}

		// Token: 0x06002690 RID: 9872 RVA: 0x000A28B8 File Offset: 0x000A0AB8
		public ICommandTargetFilter Create(object target)
		{
			WpfHexView hexView = target as WpfHexView;
			if (hexView == null || !hexView.Roles.Contains("hex-Interactive"))
			{
				return null;
			}
			return new CommandTargetFilterFocus(this.hexViewSearchServiceProvider.Value, hexView);
		}

		// Token: 0x04000EFC RID: 3836
		private readonly Lazy<HexViewSearchServiceProvider> hexViewSearchServiceProvider;
	}
}
