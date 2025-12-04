using System;
using System.Collections.Generic;
using System.Linq;
using dnSpy.Contracts.Documents.Tabs;
using dnSpy.Contracts.Settings;
using dnSpy.Contracts.Tabs;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005AF RID: 1455
	internal sealed class SerializedTabGroup
	{
		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x06002DAC RID: 11692 RVA: 0x000BA941 File Offset: 0x000B8B41
		public int Index { get; }

		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x06002DAD RID: 11693 RVA: 0x000BA949 File Offset: 0x000B8B49
		public List<SerializedTab> Tabs { get; }

		// Token: 0x06002DAE RID: 11694 RVA: 0x000BA951 File Offset: 0x000B8B51
		private SerializedTabGroup(int index)
		{
			this.Index = index;
			this.Tabs = new List<SerializedTab>();
		}

		// Token: 0x06002DAF RID: 11695 RVA: 0x000BA96C File Offset: 0x000B8B6C
		public static SerializedTabGroup Load(ISettingsSection section)
		{
			SerializedTabGroup tg = new SerializedTabGroup(section.Attribute<int?>("index") ?? -1);
			ISettingsSection[] array = section.SectionsWithName("Tab");
			for (int i = 0; i < array.Length; i++)
			{
				SerializedTab tab = SerializedTab.TryLoad(array[i]);
				if (tab != null)
				{
					tg.Tabs.Add(tab);
				}
			}
			return tg;
		}

		// Token: 0x06002DB0 RID: 11696 RVA: 0x000BA9D4 File Offset: 0x000B8BD4
		public void Save(ISettingsSection section)
		{
			section.Attribute<int>("index", this.Index);
			foreach (SerializedTab serializedTab in this.Tabs)
			{
				serializedTab.Save(section.CreateSection("Tab"));
			}
		}

		// Token: 0x06002DB1 RID: 11697 RVA: 0x000BAA40 File Offset: 0x000B8C40
		public static SerializedTabGroup Create(IDocumentTabContentFactoryService documentTabContentFactoryService, ITabGroup g)
		{
			SerializedTabGroup tg = new SerializedTabGroup(g.TabContents.ToList<ITabContent>().IndexOf(g.ActiveTabContent));
			foreach (ITabContent tabContent in g.TabContents)
			{
				IDocumentTab tab = (IDocumentTab)tabContent;
				SerializedTab t = SerializedTab.TryCreate(documentTabContentFactoryService, tab);
				if (t != null)
				{
					tg.Tabs.Add(t);
				}
			}
			return tg;
		}

		// Token: 0x06002DB2 RID: 11698 RVA: 0x000BAAC0 File Offset: 0x000B8CC0
		public IEnumerable<object> Restore(DocumentTabService documentTabService, IDocumentTabContentFactoryService documentTabContentFactoryService, ITabGroup g)
		{
			foreach (SerializedTab st in this.Tabs)
			{
				foreach (object o in st.TryRestore(documentTabService, documentTabContentFactoryService, g))
				{
					yield return o;
				}
				IEnumerator<object> enumerator2 = null;
			}
			List<SerializedTab>.Enumerator enumerator = default(List<SerializedTab>.Enumerator);
			ITabContent[] ary = g.TabContents.ToArray<ITabContent>();
			if (this.Index < ary.Length)
			{
				g.ActiveTabContent = ary[this.Index];
			}
			yield return null;
			yield break;
			yield break;
		}

		// Token: 0x040011A3 RID: 4515
		private const string INDEX_ATTR = "index";

		// Token: 0x040011A4 RID: 4516
		private const string TAB_SECTION = "Tab";
	}
}
