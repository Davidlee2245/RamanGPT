using System;
using System.Collections.Generic;
using System.Linq;
using dnSpy.Contracts.Tabs;
using dnSpy.Contracts.ToolWindows;
using dnSpy.Controls;
using dnSpy.Events;
using dnSpy.Tabs;

namespace dnSpy.ToolWindows
{
	// Token: 0x02000013 RID: 19
	internal sealed class ToolWindowGroupService : IToolWindowGroupService, IStackedContentChild
	{
		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060000B8 RID: 184 RVA: 0x00003E71 File Offset: 0x00002071
		// (remove) Token: 0x060000B9 RID: 185 RVA: 0x00003E7F File Offset: 0x0000207F
		public event EventHandler<ToolWindowSelectedEventArgs> TabSelectionChanged
		{
			add
			{
				this.tabSelectionChanged.Add(value);
			}
			remove
			{
				this.tabSelectionChanged.Remove(value);
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060000BA RID: 186 RVA: 0x00003E8D File Offset: 0x0000208D
		// (remove) Token: 0x060000BB RID: 187 RVA: 0x00003E9B File Offset: 0x0000209B
		public event EventHandler<ToolWindowGroupSelectedEventArgs> TabGroupSelectionChanged
		{
			add
			{
				this.tabGroupSelectionChanged.Add(value);
			}
			remove
			{
				this.tabGroupSelectionChanged.Remove(value);
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060000BC RID: 188 RVA: 0x00003EA9 File Offset: 0x000020A9
		// (remove) Token: 0x060000BD RID: 189 RVA: 0x00003EB7 File Offset: 0x000020B7
		public event EventHandler<ToolWindowGroupCollectionChangedEventArgs> TabGroupCollectionChanged
		{
			add
			{
				this.toolWindowGroupCollectionChanged.Add(value);
			}
			remove
			{
				this.toolWindowGroupCollectionChanged.Remove(value);
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000BE RID: 190 RVA: 0x00003EC5 File Offset: 0x000020C5
		public object UIObject
		{
			get
			{
				return this.tabGroupService.UIObject;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00003ED2 File Offset: 0x000020D2
		public IEnumerable<IToolWindowGroup> TabGroups
		{
			get
			{
				return from a in this.tabGroupService.TabGroups
				select this.GetToolWindowGroup(a);
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000C0 RID: 192 RVA: 0x00003EF0 File Offset: 0x000020F0
		// (set) Token: 0x060000C1 RID: 193 RVA: 0x00003F04 File Offset: 0x00002104
		public IToolWindowGroup ActiveTabGroup
		{
			get
			{
				return this.GetToolWindowGroup(this.tabGroupService.ActiveTabGroup);
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				ITabGroup tg = this.GetTabGroup(value);
				ITabGroupService tabGroupService = this.tabGroupService;
				ITabGroup tabGroup = tg;
				if (tabGroup == null)
				{
					throw new InvalidOperationException();
				}
				tabGroupService.ActiveTabGroup = tabGroup;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x00003F3D File Offset: 0x0000213D
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x00003F4A File Offset: 0x0000214A
		public bool IsHorizontal
		{
			get
			{
				return this.tabGroupService.IsHorizontal;
			}
			set
			{
				this.tabGroupService.IsHorizontal = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00003F58 File Offset: 0x00002158
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x00003F6A File Offset: 0x0000216A
		public StackedContentState StackedContentState
		{
			get
			{
				return ((TabGroupService)this.tabGroupService).StackedContentState;
			}
			set
			{
				((TabGroupService)this.tabGroupService).StackedContentState = value;
			}
		}

		// Token: 0x060000C6 RID: 198 RVA: 0x00003F80 File Offset: 0x00002180
		private ITabGroup GetTabGroup(IToolWindowGroup g)
		{
			return this.tabGroupService.TabGroups.FirstOrDefault((ITabGroup a) => a.Tag == g);
		}

		// Token: 0x060000C7 RID: 199 RVA: 0x00003FB8 File Offset: 0x000021B8
		public ToolWindowGroupService(ITabGroupService tabGroupService)
		{
			this.tabGroupService = tabGroupService;
			this.tabSelectionChanged = new WeakEventList<ToolWindowSelectedEventArgs>();
			this.tabGroupSelectionChanged = new WeakEventList<ToolWindowGroupSelectedEventArgs>();
			this.toolWindowGroupCollectionChanged = new WeakEventList<ToolWindowGroupCollectionChangedEventArgs>();
			this.tabGroupService.TabSelectionChanged += this.TabGroupService_TabSelectionChanged;
			this.tabGroupService.TabGroupSelectionChanged += this.TabGroupService_TabGroupSelectionChanged;
			this.tabGroupService.TabGroupCollectionChanged += this.TabGroupService_TabGroupCollectionChanged;
		}

		// Token: 0x060000C8 RID: 200 RVA: 0x00004038 File Offset: 0x00002238
		internal IToolWindowGroup GetToolWindowGroup(ITabGroup tabGroup)
		{
			return ToolWindowGroup.GetToolWindowGroup(tabGroup);
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00004040 File Offset: 0x00002240
		private static ToolWindowContent GetToolWindowContent(ITabContent selected)
		{
			TabContentImpl tabContentImpl = (TabContentImpl)selected;
			if (tabContentImpl == null)
			{
				return null;
			}
			return tabContentImpl.Content;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00004054 File Offset: 0x00002254
		private void TabGroupService_TabSelectionChanged(object sender, TabSelectedEventArgs e)
		{
			if (e.Selected != null)
			{
				e.TabGroup.SetFocus(e.Selected);
			}
			this.tabSelectionChanged.Raise(this, new ToolWindowSelectedEventArgs(this.GetToolWindowGroup(e.TabGroup), ToolWindowGroupService.GetToolWindowContent(e.Selected), ToolWindowGroupService.GetToolWindowContent(e.Unselected)));
		}

		// Token: 0x060000CB RID: 203 RVA: 0x000040AD File Offset: 0x000022AD
		private void TabGroupService_TabGroupSelectionChanged(object sender, TabGroupSelectedEventArgs e)
		{
			this.tabGroupSelectionChanged.Raise(this, new ToolWindowGroupSelectedEventArgs(this.GetToolWindowGroup(e.Selected), this.GetToolWindowGroup(e.Unselected)));
		}

		// Token: 0x060000CC RID: 204 RVA: 0x000040D8 File Offset: 0x000022D8
		private void TabGroupService_TabGroupCollectionChanged(object sender, TabGroupCollectionChangedEventArgs e)
		{
			this.toolWindowGroupCollectionChanged.Raise(this, new ToolWindowGroupCollectionChangedEventArgs(e.Added, this.GetToolWindowGroup(e.TabGroup)));
		}

		// Token: 0x060000CD RID: 205 RVA: 0x000040FD File Offset: 0x000022FD
		public IToolWindowGroup Create()
		{
			return new ToolWindowGroup(this, this.tabGroupService.Create());
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00004110 File Offset: 0x00002310
		public void Close(IToolWindowGroup group)
		{
			if (group == null)
			{
				throw new ArgumentNullException("group");
			}
			ToolWindowGroup impl = group as ToolWindowGroup;
			if (impl == null)
			{
				throw new InvalidOperationException();
			}
			this.tabGroupService.Close(impl.TabGroup);
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000CF RID: 207 RVA: 0x0000414C File Offset: 0x0000234C
		public bool CloseAllTabsCanExecute
		{
			get
			{
				return this.tabGroupService.ActiveTabGroup != null && this.tabGroupService.ActiveTabGroup.TabContents.Count<ITabContent>() > 1 && this.tabGroupService.CloseAllTabsCanExecute;
			}
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00004180 File Offset: 0x00002380
		public void CloseAllTabs()
		{
			this.tabGroupService.CloseAllTabs();
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x0000418D File Offset: 0x0000238D
		public bool NewHorizontalTabGroupCanExecute
		{
			get
			{
				return this.tabGroupService.NewHorizontalTabGroupCanExecute;
			}
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x0000419A File Offset: 0x0000239A
		public void NewHorizontalTabGroup()
		{
			this.tabGroupService.NewHorizontalTabGroup(delegate(ITabGroup a)
			{
				new ToolWindowGroup(this, a);
			});
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x000041B3 File Offset: 0x000023B3
		public bool NewVerticalTabGroupCanExecute
		{
			get
			{
				return this.tabGroupService.NewVerticalTabGroupCanExecute;
			}
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x000041C0 File Offset: 0x000023C0
		public void NewVerticalTabGroup()
		{
			this.tabGroupService.NewVerticalTabGroup(delegate(ITabGroup a)
			{
				new ToolWindowGroup(this, a);
			});
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x000041D9 File Offset: 0x000023D9
		public bool MoveToNextTabGroupCanExecute
		{
			get
			{
				return this.tabGroupService.MoveToNextTabGroupCanExecute;
			}
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x000041E6 File Offset: 0x000023E6
		public void MoveToNextTabGroup()
		{
			this.tabGroupService.MoveToNextTabGroup();
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x000041F3 File Offset: 0x000023F3
		public bool MoveToPreviousTabGroupCanExecute
		{
			get
			{
				return this.tabGroupService.MoveToPreviousTabGroupCanExecute;
			}
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00004200 File Offset: 0x00002400
		public void MoveToPreviousTabGroup()
		{
			this.tabGroupService.MoveToPreviousTabGroup();
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x0000420D File Offset: 0x0000240D
		public bool MoveAllToNextTabGroupCanExecute
		{
			get
			{
				return this.tabGroupService.MoveAllToNextTabGroupCanExecute;
			}
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000421A File Offset: 0x0000241A
		public void MoveAllToNextTabGroup()
		{
			this.tabGroupService.MoveAllToNextTabGroup();
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00004227 File Offset: 0x00002427
		public bool MoveAllToPreviousTabGroupCanExecute
		{
			get
			{
				return this.tabGroupService.MoveAllToPreviousTabGroupCanExecute;
			}
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00004234 File Offset: 0x00002434
		public void MoveAllToPreviousTabGroup()
		{
			this.tabGroupService.MoveAllToPreviousTabGroup();
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00004241 File Offset: 0x00002441
		public bool CloseTabGroupCanExecute
		{
			get
			{
				return this.tabGroupService.CloseTabGroupCanExecute;
			}
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0000424E File Offset: 0x0000244E
		public void CloseTabGroup()
		{
			this.tabGroupService.CloseTabGroup();
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000DF RID: 223 RVA: 0x0000425B File Offset: 0x0000245B
		public bool CloseAllTabGroupsButThisCanExecute
		{
			get
			{
				return this.tabGroupService.CloseAllTabGroupsButThisCanExecute;
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00004268 File Offset: 0x00002468
		public void CloseAllTabGroupsButThis()
		{
			this.tabGroupService.CloseAllTabGroupsButThis();
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00004275 File Offset: 0x00002475
		public bool MoveTabGroupAfterNextTabGroupCanExecute
		{
			get
			{
				return this.tabGroupService.MoveTabGroupAfterNextTabGroupCanExecute;
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00004282 File Offset: 0x00002482
		public void MoveTabGroupAfterNextTabGroup()
		{
			this.tabGroupService.MoveTabGroupAfterNextTabGroup();
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x0000428F File Offset: 0x0000248F
		public bool MoveTabGroupBeforePreviousTabGroupCanExecute
		{
			get
			{
				return this.tabGroupService.MoveTabGroupBeforePreviousTabGroupCanExecute;
			}
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000429C File Offset: 0x0000249C
		public void MoveTabGroupBeforePreviousTabGroup()
		{
			this.tabGroupService.MoveTabGroupBeforePreviousTabGroup();
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x000042A9 File Offset: 0x000024A9
		public bool MergeAllTabGroupsCanExecute
		{
			get
			{
				return this.tabGroupService.MergeAllTabGroupsCanExecute;
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x000042B6 File Offset: 0x000024B6
		public void MergeAllTabGroups()
		{
			this.tabGroupService.MergeAllTabGroups();
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x000042C3 File Offset: 0x000024C3
		public bool UseVerticalTabGroupsCanExecute
		{
			get
			{
				return this.tabGroupService.UseVerticalTabGroupsCanExecute;
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x000042D0 File Offset: 0x000024D0
		public void UseVerticalTabGroups()
		{
			this.tabGroupService.UseVerticalTabGroups();
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x000042DD File Offset: 0x000024DD
		public bool UseHorizontalTabGroupsCanExecute
		{
			get
			{
				return this.tabGroupService.UseHorizontalTabGroupsCanExecute;
			}
		}

		// Token: 0x060000EA RID: 234 RVA: 0x000042EA File Offset: 0x000024EA
		public void UseHorizontalTabGroups()
		{
			this.tabGroupService.UseHorizontalTabGroups();
		}

		// Token: 0x04000029 RID: 41
		private readonly ITabGroupService tabGroupService;

		// Token: 0x0400002A RID: 42
		private readonly WeakEventList<ToolWindowSelectedEventArgs> tabSelectionChanged;

		// Token: 0x0400002B RID: 43
		private readonly WeakEventList<ToolWindowGroupSelectedEventArgs> tabGroupSelectionChanged;

		// Token: 0x0400002C RID: 44
		private readonly WeakEventList<ToolWindowGroupCollectionChangedEventArgs> toolWindowGroupCollectionChanged;
	}
}
