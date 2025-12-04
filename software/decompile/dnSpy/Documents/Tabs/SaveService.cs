using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Properties;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005AC RID: 1452
	[Export(typeof(ISaveService))]
	internal sealed class SaveService : ISaveService
	{
		// Token: 0x06002D91 RID: 11665 RVA: 0x000B9FF8 File Offset: 0x000B81F8
		[ImportingConstructor]
		private SaveService([ImportMany] IEnumerable<Lazy<ITabSaverProvider, ITabSaverProviderMetadata>> tabSaverProviders)
		{
			this.tabSaverProviders = (from a in tabSaverProviders
			orderby a.Metadata.Order
			select a.Value).ToArray<ITabSaverProvider>();
		}

		// Token: 0x06002D92 RID: 11666 RVA: 0x000BA060 File Offset: 0x000B8260
		private ITabSaver GetTabSaver(IDocumentTab tab)
		{
			if (tab == null)
			{
				return null;
			}
			ITabSaverProvider[] array = this.tabSaverProviders;
			for (int i = 0; i < array.Length; i++)
			{
				ITabSaver ts = array[i].Create(tab);
				if (ts != null)
				{
					return ts;
				}
			}
			return null;
		}

		// Token: 0x06002D93 RID: 11667 RVA: 0x000BA098 File Offset: 0x000B8298
		public bool CanSave(IDocumentTab tab)
		{
			ITabSaver ts = this.GetTabSaver(tab);
			return ts != null && ts.CanSave;
		}

		// Token: 0x06002D94 RID: 11668 RVA: 0x000BA0B8 File Offset: 0x000B82B8
		public string GetMenuHeader(IDocumentTab tab)
		{
			ITabSaver tabSaver = this.GetTabSaver(tab);
			return ((tabSaver != null) ? tabSaver.MenuHeader : null) ?? dnSpy_Resources.Button_Save;
		}

		// Token: 0x06002D95 RID: 11669 RVA: 0x000BA0D8 File Offset: 0x000B82D8
		public void Save(IDocumentTab tab)
		{
			ITabSaver ts = this.GetTabSaver(tab);
			if (ts == null || !ts.CanSave)
			{
				return;
			}
			ts.Save();
		}

		// Token: 0x04001196 RID: 4502
		private readonly ITabSaverProvider[] tabSaverProviders;
	}
}
