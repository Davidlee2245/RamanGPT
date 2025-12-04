using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Text;
using dnSpy.Text.MEF;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002E9 RID: 745
	[Export(typeof(IIntellisensePresenterFactoryService))]
	internal sealed class IntellisensePresenterFactoryService : IIntellisensePresenterFactoryService
	{
		// Token: 0x06001984 RID: 6532 RVA: 0x00064974 File Offset: 0x00062B74
		[ImportingConstructor]
		private IntellisensePresenterFactoryService([ImportMany] IEnumerable<Lazy<IIntellisensePresenterProvider, IOrderableContentTypeMetadata>> intellisensePresenterProviders)
		{
			this.intellisensePresenterProviders = Orderer.Order<IIntellisensePresenterProvider, IOrderableContentTypeMetadata>(intellisensePresenterProviders).ToArray<Lazy<IIntellisensePresenterProvider, IOrderableContentTypeMetadata>>();
		}

		// Token: 0x06001985 RID: 6533 RVA: 0x00064990 File Offset: 0x00062B90
		public IIntellisensePresenter TryCreateIntellisensePresenter(IIntellisenseSession session)
		{
			if (session == null)
			{
				throw new ArgumentNullException("session");
			}
			IContentType[] contentTypes = (from a in session.TextView.BufferGraph.GetTextBuffers((ITextBuffer a) => session.GetTriggerPoint(a) != null)
			select a.ContentType).ToArray<IContentType>();
			foreach (Lazy<IIntellisensePresenterProvider, IOrderableContentTypeMetadata> lz in this.intellisensePresenterProviders)
			{
				IContentType[] array2 = contentTypes;
				for (int j = 0; j < array2.Length; j++)
				{
					if (array2[j].IsOfAnyType(lz.Metadata.ContentTypes))
					{
						IIntellisensePresenter presenter = lz.Value.TryCreateIntellisensePresenter(session);
						if (presenter != null)
						{
							return presenter;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x0400099F RID: 2463
		private readonly Lazy<IIntellisensePresenterProvider, IOrderableContentTypeMetadata>[] intellisensePresenterProviders;
	}
}
