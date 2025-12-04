using System;
using System.Collections.Generic;
using System.Linq;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.Tabs;
using dnSpy.Controls;
using dnSpy.Events;

namespace dnSpy.Tabs
{
	// Token: 0x020001DB RID: 475
	internal sealed class TabGroupService : ITabGroupService, IStackedContentChild
	{
		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06001037 RID: 4151 RVA: 0x00048C68 File Offset: 0x00046E68
		// (set) Token: 0x06001038 RID: 4152 RVA: 0x00048C70 File Offset: 0x00046E70
		internal int ActiveIndex
		{
			get
			{
				return this._activeIndex;
			}
			private set
			{
				this._activeIndex = value;
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06001039 RID: 4153 RVA: 0x00048C79 File Offset: 0x00046E79
		// (set) Token: 0x0600103A RID: 4154 RVA: 0x00048C81 File Offset: 0x00046E81
		public object Tag { get; set; }

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x0600103B RID: 4155 RVA: 0x00048C8A File Offset: 0x00046E8A
		// (set) Token: 0x0600103C RID: 4156 RVA: 0x00048CA8 File Offset: 0x00046EA8
		public ITabGroup ActiveTabGroup
		{
			get
			{
				if (this.ActiveIndex >= 0)
				{
					return this.stackedContent[this.ActiveIndex];
				}
				return null;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				TabGroup g = value as TabGroup;
				if (g == null)
				{
					throw new InvalidOperationException();
				}
				this.SetActive(g);
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x0600103D RID: 4157 RVA: 0x00048CDA File Offset: 0x00046EDA
		public IEnumerable<ITabGroup> TabGroups
		{
			get
			{
				return this.stackedContent.Children;
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x0600103E RID: 4158 RVA: 0x00048CE7 File Offset: 0x00046EE7
		public object UIObject
		{
			get
			{
				return this.stackedContent.UIObject;
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x0600103F RID: 4159 RVA: 0x00048CF4 File Offset: 0x00046EF4
		// (set) Token: 0x06001040 RID: 4160 RVA: 0x00048D04 File Offset: 0x00046F04
		public bool IsHorizontal
		{
			get
			{
				return !this.stackedContent.IsHorizontal;
			}
			set
			{
				this.stackedContent.IsHorizontal = !value;
			}
		}

		// Token: 0x14000051 RID: 81
		// (add) Token: 0x06001041 RID: 4161 RVA: 0x00048D15 File Offset: 0x00046F15
		// (remove) Token: 0x06001042 RID: 4162 RVA: 0x00048D23 File Offset: 0x00046F23
		public event EventHandler<TabSelectedEventArgs> TabSelectionChanged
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

		// Token: 0x14000052 RID: 82
		// (add) Token: 0x06001043 RID: 4163 RVA: 0x00048D31 File Offset: 0x00046F31
		// (remove) Token: 0x06001044 RID: 4164 RVA: 0x00048D3F File Offset: 0x00046F3F
		public event EventHandler<TabGroupSelectedEventArgs> TabGroupSelectionChanged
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

		// Token: 0x14000053 RID: 83
		// (add) Token: 0x06001045 RID: 4165 RVA: 0x00048D4D File Offset: 0x00046F4D
		// (remove) Token: 0x06001046 RID: 4166 RVA: 0x00048D5B File Offset: 0x00046F5B
		public event EventHandler<TabGroupCollectionChangedEventArgs> TabGroupCollectionChanged
		{
			add
			{
				this.tabGroupCollectionChanged.Add(value);
			}
			remove
			{
				this.tabGroupCollectionChanged.Remove(value);
			}
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06001047 RID: 4167 RVA: 0x00048D69 File Offset: 0x00046F69
		// (set) Token: 0x06001048 RID: 4168 RVA: 0x00048D76 File Offset: 0x00046F76
		public StackedContentState StackedContentState
		{
			get
			{
				return this.stackedContent.State;
			}
			set
			{
				this.stackedContent.State = value;
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06001049 RID: 4169 RVA: 0x00048D84 File Offset: 0x00046F84
		ITabService ITabGroupService.TabService
		{
			get
			{
				return this.tabService;
			}
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x0600104A RID: 4170 RVA: 0x00048D8C File Offset: 0x00046F8C
		public TabService TabService
		{
			get
			{
				return this.tabService;
			}
		}

		// Token: 0x0600104B RID: 4171 RVA: 0x00048D94 File Offset: 0x00046F94
		public TabGroupService(TabService tabService, IMenuService menuService, IWpfFocusService wpfFocusService, TabGroupServiceOptions options)
		{
			this.options = (options ?? new TabGroupServiceOptions()).Clone();
			this.stackedContent = new StackedContent<TabGroup>(true, 6.0, null);
			this.tabSelectionChanged = new WeakEventList<TabSelectedEventArgs>();
			this.tabGroupSelectionChanged = new WeakEventList<TabGroupSelectedEventArgs>();
			this.tabGroupCollectionChanged = new WeakEventList<TabGroupCollectionChangedEventArgs>();
			this.tabService = tabService;
			this.menuService = menuService;
			this.wpfFocusService = wpfFocusService;
			this._activeIndex = -1;
		}

		// Token: 0x0600104C RID: 4172 RVA: 0x00048E18 File Offset: 0x00047018
		ITabGroup ITabGroupService.Create()
		{
			return this.Create(this.stackedContent.Count, null);
		}

		// Token: 0x0600104D RID: 4173 RVA: 0x00048E2C File Offset: 0x0004702C
		private TabGroup Create(int index, Action<ITabGroup> onCreated)
		{
			TabGroup tg = new TabGroup(this, this.menuService, this.wpfFocusService, this.options);
			this.stackedContent.AddChild(tg, null, index);
			if (this.ActiveIndex < 0)
			{
				this.ActiveIndex = index;
			}
			if (onCreated != null)
			{
				onCreated(tg);
			}
			this.tabGroupCollectionChanged.Raise(this, new TabGroupCollectionChangedEventArgs(true, tg));
			return tg;
		}

		// Token: 0x0600104E RID: 4174 RVA: 0x00048E90 File Offset: 0x00047090
		internal void SetActive(TabGroup tabGroup)
		{
			this.tabService.SetActive(this);
			if (tabGroup == this.ActiveTabGroup)
			{
				return;
			}
			int newIndex = this.stackedContent.IndexOf(tabGroup);
			if (newIndex < 0)
			{
				throw new InvalidOperationException();
			}
			ITabGroup oldTabGroup = this.ActiveTabGroup;
			this.ActiveIndex = newIndex;
			this.tabGroupSelectionChanged.Raise(this, new TabGroupSelectedEventArgs(this.ActiveTabGroup, oldTabGroup));
		}

		// Token: 0x0600104F RID: 4175 RVA: 0x00048EF0 File Offset: 0x000470F0
		internal void Remove(TabGroup tabGroup)
		{
			int index = this.stackedContent.IndexOf(tabGroup);
			if (index < 0)
			{
				return;
			}
			if (this.stackedContent.Count == 1)
			{
				this.ActiveIndex = -1;
				this.stackedContent.Remove(tabGroup);
			}
			else
			{
				if (this.ActiveIndex == index)
				{
					int newIndex = (index == 0) ? (index + 1) : (index - 1);
					this.SetActive(this.stackedContent[newIndex]);
					this.ActiveIndex = newIndex;
				}
				TabGroup current = this.stackedContent[this.ActiveIndex];
				this.stackedContent.Remove(tabGroup);
				this.ActiveIndex = this.stackedContent.IndexOf(current);
			}
			this.tabGroupCollectionChanged.Raise(this, new TabGroupCollectionChangedEventArgs(false, tabGroup));
		}

		// Token: 0x06001050 RID: 4176 RVA: 0x00048FA3 File Offset: 0x000471A3
		internal bool SetActiveTab(TabItemImpl tabItem)
		{
			if (!this.stackedContent.Contains(tabItem.Owner))
			{
				return false;
			}
			if (!tabItem.Owner.SetActiveTab(tabItem))
			{
				return false;
			}
			this.SetActive(tabItem.Owner);
			return true;
		}

		// Token: 0x06001051 RID: 4177 RVA: 0x00048FD7 File Offset: 0x000471D7
		internal void OnSelectionChanged(TabGroup tabGroup, TabItemImpl selected, TabItemImpl unselected)
		{
			this.tabSelectionChanged.Raise(this, new TabSelectedEventArgs(tabGroup, (selected != null) ? selected.TabContent : null, (unselected != null) ? unselected.TabContent : null));
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06001052 RID: 4178 RVA: 0x00049003 File Offset: 0x00047203
		public bool NewHorizontalTabGroupCanExecute
		{
			get
			{
				return this.ActiveIndex >= 0 && (this.stackedContent.Count == 1 || this.IsHorizontal) && this.stackedContent[this.ActiveIndex].Count > 1;
			}
		}

		// Token: 0x06001053 RID: 4179 RVA: 0x0004903F File Offset: 0x0004723F
		public void NewHorizontalTabGroup(Action<ITabGroup> onCreated = null)
		{
			if (!this.NewHorizontalTabGroupCanExecute)
			{
				return;
			}
			this.AddNewTabGroup(true, onCreated);
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06001054 RID: 4180 RVA: 0x00049052 File Offset: 0x00047252
		public bool NewVerticalTabGroupCanExecute
		{
			get
			{
				return this.ActiveIndex >= 0 && (this.stackedContent.Count == 1 || !this.IsHorizontal) && this.stackedContent[this.ActiveIndex].Count > 1;
			}
		}

		// Token: 0x06001055 RID: 4181 RVA: 0x0004908E File Offset: 0x0004728E
		public void NewVerticalTabGroup(Action<ITabGroup> onCreated = null)
		{
			if (!this.NewVerticalTabGroupCanExecute)
			{
				return;
			}
			this.AddNewTabGroup(false, onCreated);
		}

		// Token: 0x06001056 RID: 4182 RVA: 0x000490A4 File Offset: 0x000472A4
		private void AddNewTabGroup(bool horizontal, Action<ITabGroup> onCreated)
		{
			TabGroup newTabGroup = this.Create(this.ActiveIndex + 1, onCreated);
			this.IsHorizontal = horizontal;
			this.Move(newTabGroup, this.stackedContent[this.ActiveIndex], this.stackedContent[this.ActiveIndex].ActiveTabItemImpl, 0);
			this.SetActive(newTabGroup);
		}

		// Token: 0x06001057 RID: 4183 RVA: 0x000490FE File Offset: 0x000472FE
		private void Move(TabGroup dstTabGroup, TabGroup srcTabGroup, TabItemImpl srcTabItemImpl, int insertIndex = 0)
		{
			if (srcTabGroup.MoveToAndSelect(dstTabGroup, srcTabItemImpl, insertIndex))
			{
				this.SetActive(dstTabGroup);
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06001058 RID: 4184 RVA: 0x00049113 File Offset: 0x00047313
		public bool MoveToNextTabGroupCanExecute
		{
			get
			{
				return this.ActiveIndex >= 0 && this.ActiveIndex + 1 < this.stackedContent.Count && this.stackedContent[this.ActiveIndex].ActiveTabItemImpl != null;
			}
		}

		// Token: 0x06001059 RID: 4185 RVA: 0x00049150 File Offset: 0x00047350
		public void MoveToNextTabGroup()
		{
			if (!this.MoveToNextTabGroupCanExecute)
			{
				return;
			}
			this.Move(this.stackedContent[this.ActiveIndex + 1], this.stackedContent[this.ActiveIndex], this.stackedContent[this.ActiveIndex].ActiveTabItemImpl, 0);
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x0600105A RID: 4186 RVA: 0x000491A7 File Offset: 0x000473A7
		public bool MoveToPreviousTabGroupCanExecute
		{
			get
			{
				return this.ActiveIndex > 0 && this.stackedContent[this.ActiveIndex].ActiveTabItemImpl != null;
			}
		}

		// Token: 0x0600105B RID: 4187 RVA: 0x000491D0 File Offset: 0x000473D0
		public void MoveToPreviousTabGroup()
		{
			if (!this.MoveToPreviousTabGroupCanExecute)
			{
				return;
			}
			this.Move(this.stackedContent[this.ActiveIndex - 1], this.stackedContent[this.ActiveIndex], this.stackedContent[this.ActiveIndex].ActiveTabItemImpl, 0);
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x0600105C RID: 4188 RVA: 0x00049227 File Offset: 0x00047427
		public bool MoveAllToNextTabGroupCanExecute
		{
			get
			{
				return this.ActiveIndex >= 0 && this.ActiveIndex + 1 < this.stackedContent.Count && this.stackedContent[this.ActiveIndex].Count > 1;
			}
		}

		// Token: 0x0600105D RID: 4189 RVA: 0x00049262 File Offset: 0x00047462
		public void MoveAllToNextTabGroup()
		{
			if (!this.MoveAllToNextTabGroupCanExecute)
			{
				return;
			}
			this.MoveAllToOtherTabGroup(this.stackedContent[this.ActiveIndex + 1], this.stackedContent[this.ActiveIndex]);
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x0600105E RID: 4190 RVA: 0x00049297 File Offset: 0x00047497
		public bool MoveAllToPreviousTabGroupCanExecute
		{
			get
			{
				return this.ActiveIndex > 0 && this.stackedContent[this.ActiveIndex].Count > 1;
			}
		}

		// Token: 0x0600105F RID: 4191 RVA: 0x000492BD File Offset: 0x000474BD
		public void MoveAllToPreviousTabGroup()
		{
			if (!this.MoveToPreviousTabGroupCanExecute)
			{
				return;
			}
			this.MoveAllToOtherTabGroup(this.stackedContent[this.ActiveIndex - 1], this.stackedContent[this.ActiveIndex]);
		}

		// Token: 0x06001060 RID: 4192 RVA: 0x000492F4 File Offset: 0x000474F4
		private void MoveAllToOtherTabGroup(TabGroup dst, TabGroup src)
		{
			TabItemImpl activeTab = src.ActiveTabItemImpl;
			this.Merge(dst, src, 0);
			dst.SetSelectedTab(activeTab);
			this.SetActive(dst);
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06001061 RID: 4193 RVA: 0x00049320 File Offset: 0x00047520
		public bool CloseAllTabsCanExecute
		{
			get
			{
				TabGroup[] children = this.stackedContent.Children;
				for (int i = 0; i < children.Length; i++)
				{
					if (children[i].CloseAllTabsCanExecute)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x06001062 RID: 4194 RVA: 0x00049354 File Offset: 0x00047554
		public void CloseAllTabs()
		{
			if (!this.CloseAllTabsCanExecute)
			{
				return;
			}
			TabGroup[] children = this.stackedContent.Children;
			for (int i = 0; i < children.Length; i++)
			{
				children[i].CloseAllTabs();
			}
		}

		// Token: 0x06001063 RID: 4195 RVA: 0x0004938C File Offset: 0x0004758C
		private void Merge(TabGroup dstTabGroup, TabGroup srcTabGroup, int insertIndex)
		{
			if (dstTabGroup == srcTabGroup)
			{
				return;
			}
			if (insertIndex < 0 || insertIndex > dstTabGroup.Count)
			{
				insertIndex = dstTabGroup.Count;
			}
			foreach (TabItemImpl srcTabItemImpl in srcTabGroup.AllTabItemImpls.ToArray<TabItemImpl>())
			{
				srcTabGroup.MoveTo(dstTabGroup, srcTabItemImpl, insertIndex++);
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06001064 RID: 4196 RVA: 0x000493E0 File Offset: 0x000475E0
		public bool MergeAllTabGroupsCanExecute
		{
			get
			{
				return this.ActiveIndex >= 0 && this.stackedContent.Count > 1;
			}
		}

		// Token: 0x06001065 RID: 4197 RVA: 0x000493FC File Offset: 0x000475FC
		public void MergeAllTabGroups()
		{
			if (!this.MergeAllTabGroupsCanExecute)
			{
				return;
			}
			TabGroup dstTabGroup = this.stackedContent[this.ActiveIndex];
			foreach (TabGroup tabGroup in this.stackedContent.Children)
			{
				if (tabGroup != dstTabGroup)
				{
					this.Merge(dstTabGroup, tabGroup, -1);
				}
			}
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06001066 RID: 4198 RVA: 0x0004944F File Offset: 0x0004764F
		public bool UseVerticalTabGroupsCanExecute
		{
			get
			{
				return this.stackedContent.Count > 1 && this.IsHorizontal;
			}
		}

		// Token: 0x06001067 RID: 4199 RVA: 0x00049467 File Offset: 0x00047667
		public void UseVerticalTabGroups()
		{
			if (!this.UseVerticalTabGroupsCanExecute)
			{
				return;
			}
			this.IsHorizontal = false;
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06001068 RID: 4200 RVA: 0x00049479 File Offset: 0x00047679
		public bool UseHorizontalTabGroupsCanExecute
		{
			get
			{
				return this.stackedContent.Count > 1 && !this.IsHorizontal;
			}
		}

		// Token: 0x06001069 RID: 4201 RVA: 0x00049494 File Offset: 0x00047694
		public void UseHorizontalTabGroups()
		{
			if (!this.UseHorizontalTabGroupsCanExecute)
			{
				return;
			}
			this.IsHorizontal = true;
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x0600106A RID: 4202 RVA: 0x000494A6 File Offset: 0x000476A6
		public bool CloseTabGroupCanExecute
		{
			get
			{
				return this.ActiveIndex >= 0 && this.stackedContent.Count > 1;
			}
		}

		// Token: 0x0600106B RID: 4203 RVA: 0x000494C1 File Offset: 0x000476C1
		public void CloseTabGroup()
		{
			if (!this.CloseTabGroupCanExecute)
			{
				return;
			}
			this.stackedContent[this.ActiveIndex].CloseAllTabs();
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x0600106C RID: 4204 RVA: 0x000494E2 File Offset: 0x000476E2
		public bool CloseAllTabGroupsButThisCanExecute
		{
			get
			{
				return this.ActiveIndex >= 0 && this.stackedContent.Count > 1;
			}
		}

		// Token: 0x0600106D RID: 4205 RVA: 0x00049500 File Offset: 0x00047700
		public void CloseAllTabGroupsButThis()
		{
			if (!this.CloseAllTabGroupsButThisCanExecute)
			{
				return;
			}
			TabGroup activeTabGroup = this.stackedContent[this.ActiveIndex];
			foreach (TabGroup tabGroup in this.stackedContent.Children)
			{
				if (activeTabGroup != tabGroup)
				{
					tabGroup.CloseAllTabs();
				}
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x0600106E RID: 4206 RVA: 0x00049550 File Offset: 0x00047750
		public bool MoveTabGroupAfterNextTabGroupCanExecute
		{
			get
			{
				return this.ActiveIndex >= 0 && this.ActiveIndex + 1 < this.stackedContent.Count;
			}
		}

		// Token: 0x0600106F RID: 4207 RVA: 0x00049572 File Offset: 0x00047772
		public void MoveTabGroupAfterNextTabGroup()
		{
			if (!this.MoveTabGroupAfterNextTabGroupCanExecute)
			{
				return;
			}
			this.SwapTabGroups(this.ActiveIndex, this.ActiveIndex + 1);
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06001070 RID: 4208 RVA: 0x00049591 File Offset: 0x00047791
		public bool MoveTabGroupBeforePreviousTabGroupCanExecute
		{
			get
			{
				return this.ActiveIndex > 0;
			}
		}

		// Token: 0x06001071 RID: 4209 RVA: 0x0004959C File Offset: 0x0004779C
		public void MoveTabGroupBeforePreviousTabGroup()
		{
			if (!this.MoveTabGroupBeforePreviousTabGroupCanExecute)
			{
				return;
			}
			this.SwapTabGroups(this.ActiveIndex - 1, this.ActiveIndex);
		}

		// Token: 0x06001072 RID: 4210 RVA: 0x000495BB File Offset: 0x000477BB
		private void SwapTabGroups(int index1, int index2)
		{
			this.stackedContent.SwapChildren(index1, index2);
			if (this.ActiveIndex == index1)
			{
				this.ActiveIndex = index2;
				return;
			}
			if (this.ActiveIndex == index2)
			{
				this.ActiveIndex = index1;
			}
		}

		// Token: 0x06001073 RID: 4211 RVA: 0x000495EB File Offset: 0x000477EB
		public void Close(ITabGroup tabGroup)
		{
			if (tabGroup == null)
			{
				throw new ArgumentNullException("tabGroup");
			}
			TabGroup tabGroup2 = tabGroup as TabGroup;
			if (tabGroup2 == null)
			{
				throw new InvalidOperationException();
			}
			tabGroup2.CloseAllTabs();
		}

		// Token: 0x040006D8 RID: 1752
		private int _activeIndex;

		// Token: 0x040006DA RID: 1754
		private readonly WeakEventList<TabSelectedEventArgs> tabSelectionChanged;

		// Token: 0x040006DB RID: 1755
		private readonly WeakEventList<TabGroupSelectedEventArgs> tabGroupSelectionChanged;

		// Token: 0x040006DC RID: 1756
		private readonly WeakEventList<TabGroupCollectionChangedEventArgs> tabGroupCollectionChanged;

		// Token: 0x040006DD RID: 1757
		private readonly TabService tabService;

		// Token: 0x040006DE RID: 1758
		private readonly StackedContent<TabGroup> stackedContent;

		// Token: 0x040006DF RID: 1759
		private readonly IMenuService menuService;

		// Token: 0x040006E0 RID: 1760
		private readonly IWpfFocusService wpfFocusService;

		// Token: 0x040006E1 RID: 1761
		private readonly TabGroupServiceOptions options;
	}
}
