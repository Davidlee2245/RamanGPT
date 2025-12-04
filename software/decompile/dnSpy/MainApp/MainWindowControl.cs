using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.ToolWindows;
using dnSpy.Contracts.ToolWindows.App;
using dnSpy.Controls;

namespace dnSpy.MainApp
{
	// Token: 0x020002B1 RID: 689
	[Export]
	[Export(typeof(IDsToolWindowService))]
	internal sealed class MainWindowControl : IStackedContentChild, IDsToolWindowService
	{
		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x060017C1 RID: 6081 RVA: 0x0005E796 File Offset: 0x0005C996
		public object UIObject
		{
			get
			{
				return this.horizontalContent.UIObject;
			}
		}

		// Token: 0x060017C2 RID: 6082 RVA: 0x0005E7A4 File Offset: 0x0005C9A4
		[ImportingConstructor]
		private MainWindowControl(IToolWindowServiceProvider toolWindowServiceProvider, [ImportMany] Lazy<IToolWindowContentProvider>[] mainToolWindowContentProviders)
		{
			this.horizontalContent = new StackedContent<IStackedContentChild>(true, 6.0, null);
			this.verticalContent = new StackedContent<IStackedContentChild>(false, 6.0, null);
			this.toolWindowUIs = new Dictionary<AppToolWindowLocation, MainWindowControl.ToolWindowUI>();
			IToolWindowService toolWindowService = toolWindowServiceProvider.Create();
			this.mainToolWindowContentProviders = mainToolWindowContentProviders.ToArray<Lazy<IToolWindowContentProvider>>();
			this.savedLocations = new Dictionary<Guid, AppToolWindowLocation>();
			Guid guid = new Guid(MenuConstants.GUIDOBJ_TOOLWINDOW_TABCONTROL_GUID);
			this.toolWindowUIs.Add(AppToolWindowLocation.Left, new MainWindowControl.ToolWindowUI(this, AppToolWindowLocation.Left, 250.0, this.horizontalContent, false, toolWindowService.Create(new ToolWindowGroupServiceOptions(guid))));
			this.toolWindowUIs.Add(AppToolWindowLocation.Right, new MainWindowControl.ToolWindowUI(this, AppToolWindowLocation.Right, 250.0, this.horizontalContent, true, toolWindowService.Create(new ToolWindowGroupServiceOptions(guid))));
			this.toolWindowUIs.Add(AppToolWindowLocation.Top, new MainWindowControl.ToolWindowUI(this, AppToolWindowLocation.Top, 250.0, this.verticalContent, false, toolWindowService.Create(new ToolWindowGroupServiceOptions(guid))));
			this.toolWindowUIs.Add(AppToolWindowLocation.Bottom, new MainWindowControl.ToolWindowUI(this, AppToolWindowLocation.Bottom, 250.0, this.verticalContent, true, toolWindowService.Create(new ToolWindowGroupServiceOptions(guid))));
		}

		// Token: 0x060017C3 RID: 6083 RVA: 0x0005E8E4 File Offset: 0x0005CAE4
		public void Initialize(IStackedContentChild mainChild, MainWindowControlState state)
		{
			this.horizontalContent.AddChild(this.verticalContent, null, -1);
			this.verticalContent.AddChild(mainChild, StackedContentChildInfo.CreateVertical(new GridLength(1.0, GridUnitType.Star), new double?((double)30), null), -1);
			foreach (KeyValuePair<Guid, AppToolWindowLocation> kv in state.SavedLocations)
			{
				this.savedLocations[kv.Key] = kv.Value;
			}
			if (state.LeftState != null && state.RightState != null && state.TopState != null && state.BottomState != null)
			{
				state.LeftState.Restore(this, this.toolWindowUIs[AppToolWindowLocation.Left]);
				state.RightState.Restore(this, this.toolWindowUIs[AppToolWindowLocation.Right]);
				state.TopState.Restore(this, this.toolWindowUIs[AppToolWindowLocation.Top]);
				state.BottomState.Restore(this, this.toolWindowUIs[AppToolWindowLocation.Bottom]);
			}
			else
			{
				this.RestoreDefault();
			}
			if (state.HorizontalContentState != null && state.VerticalContentState != null)
			{
				this.horizontalContent.State = state.HorizontalContentState;
				this.verticalContent.State = state.VerticalContentState;
			}
		}

		// Token: 0x060017C4 RID: 6084 RVA: 0x0005EA48 File Offset: 0x0005CC48
		private void RestoreDefault()
		{
			ToolWindowContentInfo[] infos = (from a in this.mainToolWindowContentProviders.SelectMany((Lazy<IToolWindowContentProvider> a) => from b in a.Value.ContentInfos
			where b.IsDefault
			select b)
			orderby a.Order
			select a).ToArray<ToolWindowContentInfo>();
			foreach (ToolWindowContentInfo info in infos)
			{
				this.Show(info.Guid, info.Location, false, false);
			}
			HashSet<AppToolWindowLocation> hash = new HashSet<AppToolWindowLocation>();
			foreach (ToolWindowContentInfo info2 in infos)
			{
				AppToolWindowLocation location = this.Convert(info2.Location);
				if (!hash.Contains(location))
				{
					hash.Add(location);
					this.Show(info2.Guid, info2.Location, true, false);
				}
			}
		}

		// Token: 0x060017C5 RID: 6085 RVA: 0x0005EB34 File Offset: 0x0005CD34
		public MainWindowControlState CreateState()
		{
			MainWindowControlState state = new MainWindowControlState();
			state.HorizontalContentState = this.horizontalContent.State;
			state.VerticalContentState = this.verticalContent.State;
			state.LeftState = new ToolWindowUIState().Save(AppToolWindowLocation.Left, this.toolWindowUIs[AppToolWindowLocation.Left]);
			state.RightState = new ToolWindowUIState().Save(AppToolWindowLocation.Right, this.toolWindowUIs[AppToolWindowLocation.Right]);
			state.TopState = new ToolWindowUIState().Save(AppToolWindowLocation.Top, this.toolWindowUIs[AppToolWindowLocation.Top]);
			state.BottomState = new ToolWindowUIState().Save(AppToolWindowLocation.Bottom, this.toolWindowUIs[AppToolWindowLocation.Bottom]);
			foreach (KeyValuePair<Guid, AppToolWindowLocation> kv in this.savedLocations)
			{
				state.SavedLocations[kv.Key] = kv.Value;
			}
			foreach (MainWindowControl.ToolWindowUI ui in this.toolWindowUIs.Values)
			{
				foreach (IToolWindowGroup toolWindowGroup in ui.ToolWindowGroupService.TabGroups)
				{
					foreach (ToolWindowContent c in toolWindowGroup.TabContents)
					{
						state.SavedLocations[c.Guid] = ui.Location;
					}
				}
			}
			return state;
		}

		// Token: 0x060017C6 RID: 6086 RVA: 0x0005ED10 File Offset: 0x0005CF10
		private AppToolWindowLocation Convert(AppToolWindowLocation location)
		{
			switch (location)
			{
			case AppToolWindowLocation.Left:
			case AppToolWindowLocation.Right:
			case AppToolWindowLocation.Top:
			case AppToolWindowLocation.Bottom:
				return location;
			case AppToolWindowLocation.DefaultHorizontal:
				return AppToolWindowLocation.Bottom;
			case AppToolWindowLocation.DefaultVertical:
				return AppToolWindowLocation.Left;
			default:
				throw new ArgumentException();
			}
		}

		// Token: 0x060017C7 RID: 6087 RVA: 0x0005ED40 File Offset: 0x0005CF40
		private AppToolWindowLocation? GetSavedLocation(Guid guid)
		{
			AppToolWindowLocation location;
			if (this.savedLocations.TryGetValue(guid, out location))
			{
				return new AppToolWindowLocation?(location);
			}
			return null;
		}

		// Token: 0x060017C8 RID: 6088 RVA: 0x0005ED70 File Offset: 0x0005CF70
		private AppToolWindowLocation GetLocation(Guid guid, AppToolWindowLocation? location)
		{
			AppToolWindowLocation? savedLocation = this.GetSavedLocation(guid);
			if (savedLocation != null)
			{
				return savedLocation.GetValueOrDefault();
			}
			AppToolWindowLocation? appToolWindowLocation = location;
			if (appToolWindowLocation == null)
			{
				return this.GetDefaultLocation(guid);
			}
			return appToolWindowLocation.GetValueOrDefault();
		}

		// Token: 0x060017C9 RID: 6089 RVA: 0x0005EDB0 File Offset: 0x0005CFB0
		private AppToolWindowLocation GetDefaultLocation(Guid guid)
		{
			Lazy<IToolWindowContentProvider>[] array = this.mainToolWindowContentProviders;
			for (int i = 0; i < array.Length; i++)
			{
				foreach (ToolWindowContentInfo info in array[i].Value.ContentInfos)
				{
					if (info.Guid == guid)
					{
						return info.Location;
					}
				}
			}
			return AppToolWindowLocation.DefaultHorizontal;
		}

		// Token: 0x060017CA RID: 6090 RVA: 0x0005EE30 File Offset: 0x0005D030
		public void Show(ToolWindowContent content, AppToolWindowLocation? location)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			this.Show(content, this.GetLocation(content.Guid, location), true, true);
		}

		// Token: 0x060017CB RID: 6091 RVA: 0x0005EE58 File Offset: 0x0005D058
		private void Show(ToolWindowContent content, AppToolWindowLocation location, bool active, bool focus)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			ValueTuple<MainWindowControl.ToolWindowUI, IToolWindowGroup>? t = this.GetToolWindowGroup(content);
			if (t != null)
			{
				if (active)
				{
					t.Value.Item2.ActiveTabContent = content;
				}
				if (focus)
				{
					t.Value.Item2.SetFocus(content);
				}
				return;
			}
			IToolWindowGroup g = this.GetOrCreateGroup(location);
			g.Add(content);
			this.SaveLocationAndActivate(g, content, location, active, focus);
		}

		// Token: 0x060017CC RID: 6092 RVA: 0x0005EECC File Offset: 0x0005D0CC
		private IToolWindowGroup GetOrCreateGroup(AppToolWindowLocation location)
		{
			MainWindowControl.ToolWindowUI ui;
			if (!this.toolWindowUIs.TryGetValue(this.Convert(location), out ui))
			{
				throw new ArgumentException();
			}
			this.Show(ui);
			IToolWindowGroup g = ui.ToolWindowGroupService.ActiveTabGroup;
			if (g == null)
			{
				g = ui.ToolWindowGroupService.Create();
			}
			return g;
		}

		// Token: 0x060017CD RID: 6093 RVA: 0x0005EF18 File Offset: 0x0005D118
		private void SaveLocationAndActivate(IToolWindowGroup g, ToolWindowContent content, AppToolWindowLocation location, bool active, bool focus)
		{
			if (active)
			{
				g.ActiveTabContent = content;
			}
			if (focus)
			{
				g.SetFocus(content);
			}
			this.savedLocations[content.Guid] = location;
		}

		// Token: 0x060017CE RID: 6094 RVA: 0x0005EF44 File Offset: 0x0005D144
		internal bool TryAdd(MainWindowControl.ToolWindowUI ui, IToolWindowGroup g, Guid guid)
		{
			ToolWindowContent content = this.Create(guid);
			if (content == null)
			{
				return false;
			}
			if (this.GetToolWindowGroup(content) != null)
			{
				return false;
			}
			g.Add(content);
			return true;
		}

		// Token: 0x060017CF RID: 6095 RVA: 0x0005EF7C File Offset: 0x0005D17C
		internal void Show(MainWindowControl.ToolWindowUI ui)
		{
			if (ui.IsAdded)
			{
				return;
			}
			this.SaveUILengths();
			int index = ui.InsertLast ? ui.StackedContent.Count : 0;
			if (ui.StackedContentChild == null)
			{
				ui.StackedContentChild = StackedContentChildImpl.GetOrCreate(ui.ToolWindowGroupService, ui.ToolWindowGroupService.UIObject);
			}
			ui.StackedContent.AddChild(ui.StackedContentChild, ui.GetSizeInfo(), index);
			ui.IsAdded = true;
		}

		// Token: 0x060017D0 RID: 6096 RVA: 0x0005EFF4 File Offset: 0x0005D1F4
		public bool IsShown(ToolWindowContent content)
		{
			return this.GetToolWindowGroup(content) != null;
		}

		// Token: 0x060017D1 RID: 6097 RVA: 0x0005F010 File Offset: 0x0005D210
		public bool IsShown(Guid guid)
		{
			return this.GetToolWindowGroup(guid) != null;
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x0005F02C File Offset: 0x0005D22C
		private void Hide(MainWindowControl.ToolWindowUI ui)
		{
			this.SaveLength(ui);
			ui.StackedContent.Remove(ui.StackedContentChild);
			ui.IsAdded = false;
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x0005F050 File Offset: 0x0005D250
		private void SaveUILengths()
		{
			foreach (MainWindowControl.ToolWindowUI ui in this.toolWindowUIs.Values)
			{
				if (ui.IsAdded)
				{
					this.SaveLength(ui);
					ui.StackedContent.UpdateSize(ui.StackedContentChild, ui.GetSizeInfo());
				}
			}
		}

		// Token: 0x060017D4 RID: 6100 RVA: 0x0005F0C8 File Offset: 0x0005D2C8
		private void SaveLength(MainWindowControl.ToolWindowUI ui)
		{
			ui.Length = ui.StackedContent.GetLength(ui.StackedContentChild).Value;
		}

		// Token: 0x060017D5 RID: 6101 RVA: 0x0005F0F4 File Offset: 0x0005D2F4
		public ToolWindowContent Show(Guid guid, AppToolWindowLocation? location)
		{
			return this.Show(guid, this.GetLocation(guid, location), true, true);
		}

		// Token: 0x060017D6 RID: 6102 RVA: 0x0005F108 File Offset: 0x0005D308
		private ToolWindowContent Show(Guid guid, AppToolWindowLocation location, bool active, bool focus)
		{
			ToolWindowContent content = this.Create(guid);
			if (content == null)
			{
				return null;
			}
			this.Show(content, location, active, focus);
			return content;
		}

		// Token: 0x060017D7 RID: 6103 RVA: 0x0005F130 File Offset: 0x0005D330
		private ToolWindowContent Create(Guid guid)
		{
			Lazy<IToolWindowContentProvider>[] array = this.mainToolWindowContentProviders;
			for (int i = 0; i < array.Length; i++)
			{
				ToolWindowContent content = array[i].Value.GetOrCreate(guid);
				if (content != null)
				{
					return content;
				}
			}
			return null;
		}

		// Token: 0x060017D8 RID: 6104 RVA: 0x0005F167 File Offset: 0x0005D367
		private void TabGroupCollectionChanged(MainWindowControl.ToolWindowUI ui)
		{
			if (!ui.ToolWindowGroupService.TabGroups.Any<IToolWindowGroup>())
			{
				this.Hide(ui);
			}
		}

		// Token: 0x060017D9 RID: 6105 RVA: 0x0005F184 File Offset: 0x0005D384
		[return: TupleElementNames(new string[]
		{
			"ui",
			"group"
		})]
		private ValueTuple<MainWindowControl.ToolWindowUI, IToolWindowGroup>? GetToolWindowGroup(Guid guid)
		{
			foreach (MainWindowControl.ToolWindowUI ui in this.toolWindowUIs.Values)
			{
				foreach (IToolWindowGroup g in ui.ToolWindowGroupService.TabGroups)
				{
					using (IEnumerator<ToolWindowContent> enumerator3 = g.TabContents.GetEnumerator())
					{
						while (enumerator3.MoveNext())
						{
							if (enumerator3.Current.Guid == guid)
							{
								return new ValueTuple<MainWindowControl.ToolWindowUI, IToolWindowGroup>?(new ValueTuple<MainWindowControl.ToolWindowUI, IToolWindowGroup>(ui, g));
							}
						}
					}
				}
			}
			return null;
		}

		// Token: 0x060017DA RID: 6106 RVA: 0x0005F278 File Offset: 0x0005D478
		[return: TupleElementNames(new string[]
		{
			"ui",
			"group"
		})]
		private ValueTuple<MainWindowControl.ToolWindowUI, IToolWindowGroup>? GetToolWindowGroup(ToolWindowContent content)
		{
			foreach (MainWindowControl.ToolWindowUI ui in this.toolWindowUIs.Values)
			{
				foreach (IToolWindowGroup g in ui.ToolWindowGroupService.TabGroups)
				{
					if (g.TabContents.Contains(content))
					{
						return new ValueTuple<MainWindowControl.ToolWindowUI, IToolWindowGroup>?(new ValueTuple<MainWindowControl.ToolWindowUI, IToolWindowGroup>(ui, g));
					}
				}
			}
			return null;
		}

		// Token: 0x060017DB RID: 6107 RVA: 0x0005F330 File Offset: 0x0005D530
		[return: TupleElementNames(new string[]
		{
			"ui",
			"group"
		})]
		private ValueTuple<MainWindowControl.ToolWindowUI, IToolWindowGroup>? GetToolWindowGroup(IToolWindowGroup group)
		{
			foreach (MainWindowControl.ToolWindowUI ui in this.toolWindowUIs.Values)
			{
				if (ui.ToolWindowGroupService.TabGroups.Contains(group))
				{
					return new ValueTuple<MainWindowControl.ToolWindowUI, IToolWindowGroup>?(new ValueTuple<MainWindowControl.ToolWindowUI, IToolWindowGroup>(ui, group));
				}
			}
			return null;
		}

		// Token: 0x060017DC RID: 6108 RVA: 0x0005F3B0 File Offset: 0x0005D5B0
		public void Close(ToolWindowContent content)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			ValueTuple<MainWindowControl.ToolWindowUI, IToolWindowGroup>? t = this.GetToolWindowGroup(content);
			if (t == null)
			{
				throw new InvalidOperationException();
			}
			t.Value.Item2.Close(content);
		}

		// Token: 0x060017DD RID: 6109 RVA: 0x0005F3F4 File Offset: 0x0005D5F4
		public void Close(Guid guid)
		{
			if (!this.IsShown(guid))
			{
				return;
			}
			ToolWindowContent content = this.Create(guid);
			if (content != null)
			{
				this.Close(content);
			}
		}

		// Token: 0x060017DE RID: 6110 RVA: 0x0005F420 File Offset: 0x0005D620
		public bool Owns(IToolWindowGroup toolWindowGroup)
		{
			if (toolWindowGroup == null)
			{
				return false;
			}
			using (Dictionary<AppToolWindowLocation, MainWindowControl.ToolWindowUI>.ValueCollection.Enumerator enumerator = this.toolWindowUIs.Values.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.ToolWindowGroupService.TabGroups.Contains(toolWindowGroup))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060017DF RID: 6111 RVA: 0x0005F490 File Offset: 0x0005D690
		public bool CanMove(ToolWindowContent content, AppToolWindowLocation location)
		{
			ValueTuple<MainWindowControl.ToolWindowUI, IToolWindowGroup>? t = this.GetToolWindowGroup(content);
			location = this.Convert(location);
			return t != null && t.Value.Item1.Location != location;
		}

		// Token: 0x060017E0 RID: 6112 RVA: 0x0005F4D0 File Offset: 0x0005D6D0
		public void Move(ToolWindowContent content, AppToolWindowLocation location)
		{
			ValueTuple<MainWindowControl.ToolWindowUI, IToolWindowGroup>? t = this.GetToolWindowGroup(content);
			location = this.Convert(location);
			if (t == null || t.Value.Item1.Location == location)
			{
				return;
			}
			IToolWindowGroup g = this.GetOrCreateGroup(location);
			t.Value.Item2.MoveTo(g, content);
			this.SaveLocationAndActivate(g, content, location, true, true);
		}

		// Token: 0x060017E1 RID: 6113 RVA: 0x0005F534 File Offset: 0x0005D734
		public bool CanMove(IToolWindowGroup group, AppToolWindowLocation location)
		{
			if (group == null)
			{
				return false;
			}
			ValueTuple<MainWindowControl.ToolWindowUI, IToolWindowGroup>? t = this.GetToolWindowGroup(group);
			location = this.Convert(location);
			return t != null && t.Value.Item1.Location != location && t.Value.Item2.TabContents.Any<ToolWindowContent>();
		}

		// Token: 0x060017E2 RID: 6114 RVA: 0x0005F590 File Offset: 0x0005D790
		public void Move(IToolWindowGroup group, AppToolWindowLocation location)
		{
			if (group == null)
			{
				return;
			}
			ValueTuple<MainWindowControl.ToolWindowUI, IToolWindowGroup>? t = this.GetToolWindowGroup(group);
			location = this.Convert(location);
			if (t == null || t.Value.Item1.Location == location || !t.Value.Item2.TabContents.Any<ToolWindowContent>())
			{
				return;
			}
			ToolWindowContent activeContent = t.Value.Item2.ActiveTabContent;
			foreach (ToolWindowContent c in t.Value.Item2.TabContents.ToArray<ToolWindowContent>())
			{
				this.Move(c, location);
			}
			if (activeContent != null)
			{
				ValueTuple<MainWindowControl.ToolWindowUI, IToolWindowGroup>? t2 = this.GetToolWindowGroup(activeContent);
				if (t2 != null)
				{
					t2.Value.Item2.ActiveTabContent = activeContent;
				}
			}
		}

		// Token: 0x040008FA RID: 2298
		private readonly StackedContent<IStackedContentChild> horizontalContent;

		// Token: 0x040008FB RID: 2299
		private readonly StackedContent<IStackedContentChild> verticalContent;

		// Token: 0x040008FC RID: 2300
		private readonly Dictionary<AppToolWindowLocation, MainWindowControl.ToolWindowUI> toolWindowUIs;

		// Token: 0x040008FD RID: 2301
		private readonly Lazy<IToolWindowContentProvider>[] mainToolWindowContentProviders;

		// Token: 0x040008FE RID: 2302
		private readonly Dictionary<Guid, AppToolWindowLocation> savedLocations;

		// Token: 0x020009EB RID: 2539
		public sealed class ToolWindowUI
		{
			// Token: 0x1700110C RID: 4364
			// (get) Token: 0x060040A3 RID: 16547 RVA: 0x000F1E54 File Offset: 0x000F0054
			// (set) Token: 0x060040A4 RID: 16548 RVA: 0x000F1E5C File Offset: 0x000F005C
			public double Length { get; set; }

			// Token: 0x1700110D RID: 4365
			// (get) Token: 0x060040A5 RID: 16549 RVA: 0x000F1E65 File Offset: 0x000F0065
			// (set) Token: 0x060040A6 RID: 16550 RVA: 0x000F1E6D File Offset: 0x000F006D
			public bool IsAdded { get; set; }

			// Token: 0x1700110E RID: 4366
			// (get) Token: 0x060040A7 RID: 16551 RVA: 0x000F1E76 File Offset: 0x000F0076
			// (set) Token: 0x060040A8 RID: 16552 RVA: 0x000F1E7E File Offset: 0x000F007E
			public IStackedContentChild StackedContentChild { get; set; }

			// Token: 0x060040A9 RID: 16553 RVA: 0x000F1E88 File Offset: 0x000F0088
			public ToolWindowUI(MainWindowControl mainWindowControl, AppToolWindowLocation location, double length, StackedContent<IStackedContentChild> stackedContent, bool insertLast, IToolWindowGroupService mgr)
			{
				this.mainWindowControl = mainWindowControl;
				this.Location = location;
				this.Length = length;
				this.StackedContent = stackedContent;
				this.InsertLast = insertLast;
				this.ToolWindowGroupService = mgr;
				this.ToolWindowGroupService.TabGroupCollectionChanged += this.ToolWindowGroupService_TabGroupCollectionChanged;
			}

			// Token: 0x060040AA RID: 16554 RVA: 0x000F1EDF File Offset: 0x000F00DF
			private void ToolWindowGroupService_TabGroupCollectionChanged(object sender, ToolWindowGroupCollectionChangedEventArgs e)
			{
				this.mainWindowControl.TabGroupCollectionChanged(this);
			}

			// Token: 0x060040AB RID: 16555 RVA: 0x000F1EF0 File Offset: 0x000F00F0
			public StackedContentChildInfo GetSizeInfo()
			{
				return new StackedContentChildInfo
				{
					Horizontal = new GridChildLength(new GridLength(this.Length, GridUnitType.Pixel), new double?(20.0), null),
					Vertical = new GridChildLength(new GridLength(this.Length, GridUnitType.Pixel), new double?(20.0), null)
				};
			}

			// Token: 0x04001B13 RID: 6931
			private readonly MainWindowControl mainWindowControl;

			// Token: 0x04001B14 RID: 6932
			public readonly AppToolWindowLocation Location;

			// Token: 0x04001B15 RID: 6933
			public readonly StackedContent<IStackedContentChild> StackedContent;

			// Token: 0x04001B16 RID: 6934
			public readonly bool InsertLast;

			// Token: 0x04001B17 RID: 6935
			public readonly IToolWindowGroupService ToolWindowGroupService;

			// Token: 0x04001B1B RID: 6939
			private const double DEFAULT_MIN_HEIGHT = 20.0;

			// Token: 0x04001B1C RID: 6940
			private const double DEFAULT_MIN_WIDTH = 20.0;
		}
	}
}
