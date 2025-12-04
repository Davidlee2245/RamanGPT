using System;
using dnSpy.Contracts.Hex.Intellisense;

namespace dnSpy.Hex.Intellisense
{
	// Token: 0x02000365 RID: 869
	internal abstract class HexIntellisensePresenterFactoryService
	{
		// Token: 0x06001E00 RID: 7680
		public abstract HexIntellisensePresenter TryCreateIntellisensePresenter(HexIntellisenseSession session);
	}
}
