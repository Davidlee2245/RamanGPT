using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Documents;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x0200058B RID: 1419
	[Export]
	internal sealed class DocumentTabSerializer
	{
		// Token: 0x06002CCF RID: 11471 RVA: 0x000B6A54 File Offset: 0x000B4C54
		[ImportingConstructor]
		private DocumentTabSerializer(IDocumentTabContentFactoryService documentTabContentFactoryService, DocumentTabService documentTabService)
		{
			this.documentTabContentFactoryService = documentTabContentFactoryService;
			this.documentTabService = documentTabService;
		}

		// Token: 0x06002CD0 RID: 11472 RVA: 0x000B6A6A File Offset: 0x000B4C6A
		public IEnumerable<object> Restore(List<SerializedTabGroupWindow> tgws)
		{
			SerializedTabGroupWindow mainTgw = tgws.FirstOrDefault((SerializedTabGroupWindow a) => a.Name == "Main");
			if (mainTgw != null)
			{
				foreach (object o in this.Load(mainTgw))
				{
					yield return o;
				}
				IEnumerator<object> enumerator = null;
				yield return null;
			}
			yield break;
			yield break;
		}

		// Token: 0x06002CD1 RID: 11473 RVA: 0x000B6A81 File Offset: 0x000B4C81
		private IEnumerable<object> Load(SerializedTabGroupWindow tgw)
		{
			bool addedAutoLoadedAssembly = false;
			foreach (DsDocumentInfo f in this.GetAutoLoadedAssemblies(tgw))
			{
				addedAutoLoadedAssembly = true;
				this.documentTabService.DocumentTreeView.DocumentService.TryGetOrCreate(f, true);
				yield return null;
			}
			IEnumerator<DsDocumentInfo> enumerator = null;
			if (addedAutoLoadedAssembly)
			{
				yield return LoaderConstants.Delay;
			}
			foreach (object o in tgw.Restore(this.documentTabService, this.documentTabContentFactoryService, this.documentTabService.TabGroupService))
			{
				yield return o;
			}
			IEnumerator<object> enumerator2 = null;
			yield break;
			yield break;
		}

		// Token: 0x06002CD2 RID: 11474 RVA: 0x000B6A98 File Offset: 0x000B4C98
		private IEnumerable<DsDocumentInfo> GetAutoLoadedAssemblies(SerializedTabGroupWindow tgw)
		{
			foreach (SerializedTabGroup g in tgw.TabGroups)
			{
				foreach (SerializedTab t in g.Tabs)
				{
					foreach (DsDocumentInfo f in t.AutoLoadedDocuments)
					{
						yield return f;
					}
					List<DsDocumentInfo>.Enumerator enumerator3 = default(List<DsDocumentInfo>.Enumerator);
				}
				List<SerializedTab>.Enumerator enumerator2 = default(List<SerializedTab>.Enumerator);
			}
			List<SerializedTabGroup>.Enumerator enumerator = default(List<SerializedTabGroup>.Enumerator);
			yield break;
			yield break;
		}

		// Token: 0x06002CD3 RID: 11475 RVA: 0x000B6AA8 File Offset: 0x000B4CA8
		public List<SerializedTabGroupWindow> SaveTabs()
		{
			return new List<SerializedTabGroupWindow>
			{
				SerializedTabGroupWindow.Create(this.documentTabContentFactoryService, this.documentTabService.TabGroupService, "Main")
			};
		}

		// Token: 0x04001138 RID: 4408
		private readonly IDocumentTabContentFactoryService documentTabContentFactoryService;

		// Token: 0x04001139 RID: 4409
		private readonly DocumentTabService documentTabService;
	}
}
