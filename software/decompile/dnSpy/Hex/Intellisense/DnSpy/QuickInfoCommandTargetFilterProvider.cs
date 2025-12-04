using System;
using System.ComponentModel.Composition;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Hex.Editor;
using dnSpy.Contracts.Hex.Intellisense;

namespace dnSpy.Hex.Intellisense.DnSpy
{
	// Token: 0x0200037E RID: 894
	[ExportCommandTargetFilterProvider(45000.0)]
	internal sealed class QuickInfoCommandTargetFilterProvider : ICommandTargetFilterProvider
	{
		// Token: 0x06001EA8 RID: 7848 RVA: 0x00077876 File Offset: 0x00075A76
		[ImportingConstructor]
		private QuickInfoCommandTargetFilterProvider(HexQuickInfoBroker quickInfoBroker)
		{
			this.quickInfoBroker = quickInfoBroker;
		}

		// Token: 0x06001EA9 RID: 7849 RVA: 0x00077888 File Offset: 0x00075A88
		public ICommandTargetFilter Create(object target)
		{
			HexView hexView = target as HexView;
			if (hexView != null)
			{
				return new QuickInfoCommandTargetFilter(this.quickInfoBroker, hexView);
			}
			return null;
		}

		// Token: 0x04000B24 RID: 2852
		private readonly HexQuickInfoBroker quickInfoBroker;
	}
}
