using System;
using System.Collections.Generic;
using System.Linq;
using dnSpy.Contracts.Settings;
using dnSpy.Contracts.ToolWindows;

namespace dnSpy.MainApp
{
	// Token: 0x020002AF RID: 687
	internal sealed class ToolWindowGroupState
	{
		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x060017B7 RID: 6071 RVA: 0x0005E5B4 File Offset: 0x0005C7B4
		public List<ToolWindowContentState> Contents { get; }

		// Token: 0x060017B8 RID: 6072 RVA: 0x0005E5BC File Offset: 0x0005C7BC
		public ToolWindowGroupState()
		{
			this.Contents = new List<ToolWindowContentState>();
		}

		// Token: 0x060017B9 RID: 6073 RVA: 0x0005E5D0 File Offset: 0x0005C7D0
		public static ToolWindowGroupState TryDeserialize(ISettingsSection section)
		{
			int? index = section.Attribute<int?>("index");
			if (index == null)
			{
				return null;
			}
			ToolWindowGroupState state = new ToolWindowGroupState();
			state.Index = index.Value;
			ISettingsSection[] array = section.SectionsWithName("Content");
			for (int i = 0; i < array.Length; i++)
			{
				ToolWindowContentState content = ToolWindowContentState.TryDeserialize(array[i]);
				if (content == null)
				{
					return null;
				}
				state.Contents.Add(content);
			}
			return state;
		}

		// Token: 0x060017BA RID: 6074 RVA: 0x0005E640 File Offset: 0x0005C840
		public static void Serialize(ISettingsSection section, ToolWindowGroupState state)
		{
			section.Attribute<int>("index", state.Index);
			foreach (ToolWindowContentState content in state.Contents)
			{
				ToolWindowContentState.Serialize(section.CreateSection("Content"), content);
			}
		}

		// Token: 0x060017BB RID: 6075 RVA: 0x0005E6B0 File Offset: 0x0005C8B0
		public ToolWindowGroupState Save(IToolWindowGroup g)
		{
			List<ToolWindowContent> contents = g.TabContents.ToList<ToolWindowContent>();
			this.Index = contents.IndexOf(g.ActiveTabContent);
			foreach (ToolWindowContent c in contents)
			{
				this.Contents.Add(new ToolWindowContentState().Save(c));
			}
			return this;
		}

		// Token: 0x040008F4 RID: 2292
		private const string INDEX_ATTR = "index";

		// Token: 0x040008F5 RID: 2293
		private const string CONTENT_SECT = "Content";

		// Token: 0x040008F6 RID: 2294
		public int Index;
	}
}
