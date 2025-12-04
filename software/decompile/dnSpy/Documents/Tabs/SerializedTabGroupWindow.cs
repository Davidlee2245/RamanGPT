using System;
using System.Collections.Generic;
using System.Linq;
using dnSpy.Contracts.Settings;
using dnSpy.Contracts.Tabs;
using dnSpy.Controls;
using dnSpy.Tabs;

namespace dnSpy.Documents.Tabs
{
	// Token: 0x020005AE RID: 1454
	internal sealed class SerializedTabGroupWindow
	{
		// Token: 0x17000C99 RID: 3225
		// (get) Token: 0x06002DA2 RID: 11682 RVA: 0x000BA6DC File Offset: 0x000B88DC
		public string Name { get; }

		// Token: 0x17000C9A RID: 3226
		// (get) Token: 0x06002DA3 RID: 11683 RVA: 0x000BA6E4 File Offset: 0x000B88E4
		public int Index { get; }

		// Token: 0x17000C9B RID: 3227
		// (get) Token: 0x06002DA4 RID: 11684 RVA: 0x000BA6EC File Offset: 0x000B88EC
		public bool IsHorizontal { get; }

		// Token: 0x17000C9C RID: 3228
		// (get) Token: 0x06002DA5 RID: 11685 RVA: 0x000BA6F4 File Offset: 0x000B88F4
		public List<SerializedTabGroup> TabGroups { get; }

		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x06002DA6 RID: 11686 RVA: 0x000BA6FC File Offset: 0x000B88FC
		public StackedContentState StackedContentState { get; }

		// Token: 0x06002DA7 RID: 11687 RVA: 0x000BA704 File Offset: 0x000B8904
		private SerializedTabGroupWindow(string name, int index, bool isHorizontal, StackedContentState stackedContentState)
		{
			this.Name = name;
			this.Index = index;
			this.IsHorizontal = isHorizontal;
			this.TabGroups = new List<SerializedTabGroup>();
			this.StackedContentState = stackedContentState;
		}

		// Token: 0x06002DA8 RID: 11688 RVA: 0x000BA734 File Offset: 0x000B8934
		public static SerializedTabGroupWindow Load(ISettingsSection section)
		{
			string name = section.Attribute<string>("name") ?? "Main";
			int index = section.Attribute<int?>("index") ?? -1;
			bool isHorizontal = section.Attribute<bool?>("is-horizontal").GetValueOrDefault();
			StackedContentState stackedContentState = StackedContentStateSerializer.TryDeserialize(section.GetOrCreateSection("StackedContent"));
			SerializedTabGroupWindow tgw = new SerializedTabGroupWindow(name, index, isHorizontal, stackedContentState);
			foreach (ISettingsSection tgSection in section.SectionsWithName("TabGroup"))
			{
				tgw.TabGroups.Add(SerializedTabGroup.Load(tgSection));
			}
			return tgw;
		}

		// Token: 0x06002DA9 RID: 11689 RVA: 0x000BA7E0 File Offset: 0x000B89E0
		public void Save(ISettingsSection section)
		{
			section.Attribute<string>("name", this.Name);
			section.Attribute<int>("index", this.Index);
			section.Attribute<bool>("is-horizontal", this.IsHorizontal);
			if (this.StackedContentState != null)
			{
				StackedContentStateSerializer.Serialize(section.GetOrCreateSection("StackedContent"), this.StackedContentState);
			}
			foreach (SerializedTabGroup serializedTabGroup in this.TabGroups)
			{
				serializedTabGroup.Save(section.CreateSection("TabGroup"));
			}
		}

		// Token: 0x06002DAA RID: 11690 RVA: 0x000BA88C File Offset: 0x000B8A8C
		public static SerializedTabGroupWindow Create(IDocumentTabContentFactoryService factory, ITabGroupService tabGroupService, string name)
		{
			int index = tabGroupService.TabGroups.ToList<ITabGroup>().IndexOf(tabGroupService.ActiveTabGroup);
			StackedContentState stackedContentState = ((TabGroupService)tabGroupService).StackedContentState;
			SerializedTabGroupWindow tgw = new SerializedTabGroupWindow(name, index, tabGroupService.IsHorizontal, stackedContentState);
			foreach (ITabGroup g in tabGroupService.TabGroups)
			{
				tgw.TabGroups.Add(SerializedTabGroup.Create(factory, g));
			}
			return tgw;
		}

		// Token: 0x06002DAB RID: 11691 RVA: 0x000BA91C File Offset: 0x000B8B1C
		public IEnumerable<object> Restore(DocumentTabService documentTabService, IDocumentTabContentFactoryService documentTabContentFactoryService, ITabGroupService mgr)
		{
			mgr.IsHorizontal = this.IsHorizontal;
			int num;
			for (int i = 0; i < this.TabGroups.Count; i = num + 1)
			{
				SerializedTabGroup stg = this.TabGroups[i];
				ITabGroup g = (i == 0) ? (mgr.ActiveTabGroup ?? mgr.Create()) : mgr.Create();
				yield return null;
				foreach (object o in stg.Restore(documentTabService, documentTabContentFactoryService, g))
				{
					yield return o;
				}
				IEnumerator<object> enumerator = null;
				stg = null;
				g = null;
				num = i;
			}
			if (this.StackedContentState != null)
			{
				((TabGroupService)mgr).StackedContentState = this.StackedContentState;
			}
			ITabGroup[] ary = mgr.TabGroups.ToArray<ITabGroup>();
			if (this.Index < ary.Length)
			{
				mgr.ActiveTabGroup = ary[this.Index];
			}
			yield return null;
			yield break;
			yield break;
		}

		// Token: 0x04001198 RID: 4504
		public const string MAIN_NAME = "Main";

		// Token: 0x04001199 RID: 4505
		private const string NAME_ATTR = "name";

		// Token: 0x0400119A RID: 4506
		private const string INDEX_ATTR = "index";

		// Token: 0x0400119B RID: 4507
		private const string ISHORIZONTAL_ATTR = "is-horizontal";

		// Token: 0x0400119C RID: 4508
		private const string TABGROUP_SECTION = "TabGroup";

		// Token: 0x0400119D RID: 4509
		private const string STACKEDCONTENTSTATE_SECTION = "StackedContent";
	}
}
