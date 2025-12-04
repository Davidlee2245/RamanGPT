using System;
using Microsoft.VisualStudio.Language.Intellisense;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002E8 RID: 744
	internal interface IIntellisensePresenterFactoryService
	{
		// Token: 0x06001983 RID: 6531
		IIntellisensePresenter TryCreateIntellisensePresenter(IIntellisenseSession session);
	}
}
