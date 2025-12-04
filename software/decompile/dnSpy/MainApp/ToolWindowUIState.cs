using System;
using System.Collections.Generic;
using System.Linq;
using dnSpy.Contracts.Settings;
using dnSpy.Contracts.ToolWindows;
using dnSpy.Contracts.ToolWindows.App;
using dnSpy.Controls;
using dnSpy.ToolWindows;

namespace dnSpy.MainApp
{
	// Token: 0x020002AE RID: 686
	internal sealed class ToolWindowUIState
	{
		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x060017B1 RID: 6065 RVA: 0x0005E187 File Offset: 0x0005C387
		public List<ToolWindowGroupState> Groups { get; }

		// Token: 0x060017B2 RID: 6066 RVA: 0x0005E18F File Offset: 0x0005C38F
		public ToolWindowUIState()
		{
			this.Groups = new List<ToolWindowGroupState>();
		}

		// Token: 0x060017B3 RID: 6067 RVA: 0x0005E1A4 File Offset: 0x0005C3A4
		public ToolWindowUIState Save(AppToolWindowLocation location, MainWindowControl.ToolWindowUI ui)
		{
			this.Location = location;
			this.StackedContentState = ((ToolWindowGroupService)ui.ToolWindowGroupService).StackedContentState;
			List<IToolWindowGroup> groups = ui.ToolWindowGroupService.TabGroups.ToList<IToolWindowGroup>();
			this.Index = groups.IndexOf(ui.ToolWindowGroupService.ActiveTabGroup);
			this.IsHorizontal = ui.ToolWindowGroupService.IsHorizontal;
			foreach (IToolWindowGroup g in groups)
			{
				this.Groups.Add(new ToolWindowGroupState().Save(g));
			}
			return this;
		}

		// Token: 0x060017B4 RID: 6068 RVA: 0x0005E258 File Offset: 0x0005C458
		public void Restore(MainWindowControl mainWindowControl, MainWindowControl.ToolWindowUI ui)
		{
			if (this.Groups.Count == 0)
			{
				return;
			}
			IToolWindowGroupService mgr = ui.ToolWindowGroupService;
			mgr.IsHorizontal = this.IsHorizontal;
			foreach (ToolWindowGroupState gs in this.Groups)
			{
				if (gs.Contents.Count != 0)
				{
					IToolWindowGroup g = mgr.Create();
					foreach (ToolWindowContentState cs in gs.Contents)
					{
						mainWindowControl.TryAdd(ui, g, cs.Guid);
					}
					List<ToolWindowContent> cl = g.TabContents.ToList<ToolWindowContent>();
					if (gs.Index < cl.Count)
					{
						g.ActiveTabContent = cl[gs.Index];
					}
					else if (cl.Count > 0)
					{
						g.ActiveTabContent = cl[0];
					}
				}
			}
			mainWindowControl.Show(ui);
			List<IToolWindowGroup> groups = mgr.TabGroups.ToList<IToolWindowGroup>();
			if (this.Index < groups.Count)
			{
				mgr.ActiveTabGroup = groups[this.Index];
			}
			else if (groups.Count > 0)
			{
				mgr.ActiveTabGroup = groups[0];
			}
			((ToolWindowGroupService)mgr).StackedContentState = this.StackedContentState;
			foreach (IToolWindowGroup g2 in groups)
			{
				if (!g2.TabContents.Any<ToolWindowContent>())
				{
					mgr.Close(g2);
				}
			}
		}

		// Token: 0x060017B5 RID: 6069 RVA: 0x0005E428 File Offset: 0x0005C628
		public static ToolWindowUIState TryDeserialize(ISettingsSection section)
		{
			AppToolWindowLocation? location = section.Attribute<AppToolWindowLocation?>("location");
			int? index = section.Attribute<int?>("index");
			bool? isHorizontal = section.Attribute<bool?>("is-horizontal");
			if (location == null || index == null || isHorizontal == null)
			{
				return null;
			}
			ToolWindowUIState state = new ToolWindowUIState();
			state.Location = location.Value;
			state.Index = index.Value;
			state.IsHorizontal = isHorizontal.Value;
			ISettingsSection[] array = section.SectionsWithName("Group");
			for (int i = 0; i < array.Length; i++)
			{
				ToolWindowGroupState content = ToolWindowGroupState.TryDeserialize(array[i]);
				if (content == null)
				{
					return null;
				}
				state.Groups.Add(content);
			}
			state.StackedContentState = StackedContentStateSerializer.TryDeserialize(section.GetOrCreateSection("StackedContent"));
			if (state.StackedContentState == null)
			{
				return null;
			}
			return state;
		}

		// Token: 0x060017B6 RID: 6070 RVA: 0x0005E504 File Offset: 0x0005C704
		public static void Serialize(ISettingsSection section, ToolWindowUIState state)
		{
			section.Attribute<AppToolWindowLocation>("location", state.Location);
			section.Attribute<int>("index", state.Index);
			section.Attribute<bool>("is-horizontal", state.IsHorizontal);
			foreach (ToolWindowGroupState content in state.Groups)
			{
				ToolWindowGroupState.Serialize(section.CreateSection("Group"), content);
			}
			if (state.StackedContentState != null)
			{
				StackedContentStateSerializer.Serialize(section.GetOrCreateSection("StackedContent"), state.StackedContentState);
			}
		}

		// Token: 0x040008EA RID: 2282
		private const string LOCATION_ATTR = "location";

		// Token: 0x040008EB RID: 2283
		private const string INDEX_ATTR = "index";

		// Token: 0x040008EC RID: 2284
		private const string ISHORIZONTAL_ATTR = "is-horizontal";

		// Token: 0x040008ED RID: 2285
		private const string GROUP_SECT = "Group";

		// Token: 0x040008EE RID: 2286
		private const string STACKEDCONTENTSTATE_SECTION = "StackedContent";

		// Token: 0x040008EF RID: 2287
		public AppToolWindowLocation Location;

		// Token: 0x040008F0 RID: 2288
		public StackedContentState StackedContentState;

		// Token: 0x040008F1 RID: 2289
		public int Index;

		// Token: 0x040008F2 RID: 2290
		public bool IsHorizontal;
	}
}
