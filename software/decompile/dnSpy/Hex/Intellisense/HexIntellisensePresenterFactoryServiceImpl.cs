using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Hex.Intellisense;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Hex.Intellisense
{
	// Token: 0x02000366 RID: 870
	[Export(typeof(HexIntellisensePresenterFactoryService))]
	internal sealed class HexIntellisensePresenterFactoryServiceImpl : HexIntellisensePresenterFactoryService
	{
		// Token: 0x06001E02 RID: 7682 RVA: 0x000753FC File Offset: 0x000735FC
		[ImportingConstructor]
		private HexIntellisensePresenterFactoryServiceImpl([ImportMany] IEnumerable<Lazy<HexIntellisensePresenterProvider, IOrderable>> intellisensePresenterProviders)
		{
			this.intellisensePresenterProviders = Orderer.Order<HexIntellisensePresenterProvider, IOrderable>(intellisensePresenterProviders).ToArray<Lazy<HexIntellisensePresenterProvider, IOrderable>>();
		}

		// Token: 0x06001E03 RID: 7683 RVA: 0x00075418 File Offset: 0x00073618
		public override HexIntellisensePresenter TryCreateIntellisensePresenter(HexIntellisenseSession session)
		{
			if (session == null)
			{
				throw new ArgumentNullException("session");
			}
			Lazy<HexIntellisensePresenterProvider, IOrderable>[] array = this.intellisensePresenterProviders;
			for (int i = 0; i < array.Length; i++)
			{
				HexIntellisensePresenter presenter = array[i].Value.TryCreateIntellisensePresenter(session);
				if (presenter != null)
				{
					return presenter;
				}
			}
			return null;
		}

		// Token: 0x04000AEA RID: 2794
		private readonly Lazy<HexIntellisensePresenterProvider, IOrderable>[] intellisensePresenterProviders;
	}
}
