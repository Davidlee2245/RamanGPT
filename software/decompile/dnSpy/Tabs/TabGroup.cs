using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.Menus;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Tabs;
using dnSpy.Controls;
using dnSpy.Events;

namespace dnSpy.Tabs
{
	// Token: 0x020001DA RID: 474
	internal sealed class TabGroup : ViewModelBase, ITabGroup, IStackedContentChild
	{
		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000FF0 RID: 4080 RVA: 0x00047C8B File Offset: 0x00045E8B
		// (set) Token: 0x06000FF1 RID: 4081 RVA: 0x00047C93 File Offset: 0x00045E93
		public object Tag { get; set; }

		// Token: 0x14000050 RID: 80
		// (add) Token: 0x06000FF2 RID: 4082 RVA: 0x00047C9C File Offset: 0x00045E9C
		// (remove) Token: 0x06000FF3 RID: 4083 RVA: 0x00047CAA File Offset: 0x00045EAA
		public event EventHandler<TabContentAttachedEventArgs> TabContentAttached
		{
			add
			{
				this.tabContentAttached.Add(value);
			}
			remove
			{
				this.tabContentAttached.Remove(value);
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000FF4 RID: 4084 RVA: 0x00047CB8 File Offset: 0x00045EB8
		public IEnumerable<ITabContent> TabContents
		{
			get
			{
				return from a in this.AllTabItemImpls
				select a.TabContent;
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000FF5 RID: 4085 RVA: 0x00047CE4 File Offset: 0x00045EE4
		internal IEnumerable<TabItemImpl> AllTabItemImpls
		{
			get
			{
				return this.tabControl.Items.Cast<TabItemImpl>();
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000FF6 RID: 4086 RVA: 0x00047CF6 File Offset: 0x00045EF6
		// (set) Token: 0x06000FF7 RID: 4087 RVA: 0x00047D00 File Offset: 0x00045F00
		public bool IsActive
		{
			get
			{
				return this.isActive;
			}
			internal set
			{
				if (this.isActive != value)
				{
					this.isActive = value;
					foreach (TabItemImpl tabItemImpl in this.AllTabItemImpls)
					{
						tabItemImpl.IsActive = this.IsActive;
					}
					base.OnPropertyChanged("IsActive");
					base.OnPropertyChanged("TabGroupState");
				}
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000FF8 RID: 4088 RVA: 0x00047D78 File Offset: 0x00045F78
		public TabGroupState TabGroupState
		{
			get
			{
				if (this.Count == 0)
				{
					return TabGroupState.Empty;
				}
				if (!this.IsActive)
				{
					return TabGroupState.Inactive;
				}
				return TabGroupState.Active;
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000FF9 RID: 4089 RVA: 0x00047D8F File Offset: 0x00045F8F
		public bool HasOpenedDoc
		{
			get
			{
				return this.Count != 0;
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06000FFA RID: 4090 RVA: 0x00047D9A File Offset: 0x00045F9A
		internal int Count
		{
			get
			{
				return this.tabControl.Items.Count;
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06000FFB RID: 4091 RVA: 0x00047DAC File Offset: 0x00045FAC
		public bool IsKeyboardFocusWithin
		{
			get
			{
				return this.tabControl.IsKeyboardFocusWithin;
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06000FFC RID: 4092 RVA: 0x00047DB9 File Offset: 0x00045FB9
		// (set) Token: 0x06000FFD RID: 4093 RVA: 0x00047DCC File Offset: 0x00045FCC
		public ITabContent ActiveTabContent
		{
			get
			{
				TabItemImpl activeTabItemImpl = this.ActiveTabItemImpl;
				if (activeTabItemImpl == null)
				{
					return null;
				}
				return activeTabItemImpl.TabContent;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				TabItemImpl impl = this.GetTabItemImpl(value);
				Selector selector = this.tabControl;
				TabItemImpl tabItemImpl = impl;
				if (tabItemImpl == null)
				{
					throw new InvalidOperationException();
				}
				selector.SelectedItem = tabItemImpl;
			}
		}

		// Token: 0x06000FFE RID: 4094 RVA: 0x00047E08 File Offset: 0x00046008
		public void SetFocus(ITabContent content)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			TabItemImpl impl = this.GetTabItemImpl(content);
			Selector selector = this.tabControl;
			TabItemImpl tabItemImpl = impl;
			if (tabItemImpl == null)
			{
				throw new InvalidOperationException();
			}
			selector.SelectedItem = tabItemImpl;
			this.tabGroupService.SetActive(this);
			this.SetFocus2(impl.TabContent);
		}

		// Token: 0x06000FFF RID: 4095 RVA: 0x00047E5C File Offset: 0x0004605C
		private void SetFocus2(ITabContent content)
		{
			IInputElement fel = content.FocusedElement;
			if (fel == null)
			{
				fel = (content.UIObject as IInputElement);
			}
			ScrollViewer sv = fel as ScrollViewer;
			if (sv != null)
			{
				fel = ((sv.Content as IInputElement) ?? fel);
			}
			IFocusable focusable = content as IFocusable;
			if (focusable != null && focusable.CanFocus)
			{
				UIElement uiel = fel as UIElement;
				if (uiel != null && !uiel.IsVisible)
				{
					new TabGroup.SetFocusWhenVisible(this, content, uiel, delegate()
					{
						if (this.wpfFocusService.CanFocus)
						{
							focusable.Focus();
						}
					});
					return;
				}
				if (this.wpfFocusService.CanFocus)
				{
					focusable.Focus();
					return;
				}
			}
			else
			{
				if (fel == null || !fel.Focusable)
				{
					return;
				}
				UIElement uiel2 = fel as UIElement;
				if (uiel2 != null && !uiel2.IsVisible)
				{
					new TabGroup.SetFocusWhenVisible(this, content, uiel2, delegate()
					{
						this.SetFocusNoChecks(fel);
					});
					return;
				}
				this.SetFocusNoChecks(fel);
			}
		}

		// Token: 0x06001000 RID: 4096 RVA: 0x00047F7B File Offset: 0x0004617B
		private void SetFocusNoChecks(IInputElement uiel)
		{
			if (uiel == null)
			{
				return;
			}
			this.wpfFocusService.Focus(uiel);
		}

		// Token: 0x06001001 RID: 4097 RVA: 0x00047F90 File Offset: 0x00046190
		private bool IsActiveTab(ITabContent content)
		{
			TabItemImpl impl = this.GetTabItemImpl(content);
			return impl != null && impl == this.ActiveTabItemImpl && this.TabGroupService.ActiveTabGroup == this && this.TabGroupService.TabService.ActiveTabGroupService == this.TabGroupService;
		}

		// Token: 0x06001002 RID: 4098 RVA: 0x00047FE0 File Offset: 0x000461E0
		private TabItemImpl GetTabItemImpl(ITabContent content)
		{
			foreach (object obj in ((IEnumerable)this.tabControl.Items))
			{
				TabItemImpl impl = (TabItemImpl)obj;
				if (impl.TabContent == content)
				{
					return impl;
				}
			}
			return null;
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06001003 RID: 4099 RVA: 0x00048048 File Offset: 0x00046248
		internal TabItemImpl ActiveTabItemImpl
		{
			get
			{
				int index = (this.tabControl.SelectedIndex == -1) ? 0 : this.tabControl.SelectedIndex;
				if (index >= this.tabControl.Items.Count)
				{
					return null;
				}
				return (TabItemImpl)this.tabControl.Items[index];
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06001004 RID: 4100 RVA: 0x0004809D File Offset: 0x0004629D
		public ITabGroupService TabGroupService
		{
			get
			{
				return this.tabGroupService;
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06001005 RID: 4101 RVA: 0x000480A5 File Offset: 0x000462A5
		object IStackedContentChild.UIObject
		{
			get
			{
				return this.tabControl;
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06001006 RID: 4102 RVA: 0x000480AD File Offset: 0x000462AD
		public IContextMenuProvider ContextMenuProvider
		{
			get
			{
				IContextMenuProvider contextMenuProvider = this.contextMenuProvider;
				if (contextMenuProvider == null)
				{
					throw new InvalidOperationException();
				}
				return contextMenuProvider;
			}
		}

		// Token: 0x06001007 RID: 4103 RVA: 0x000480C0 File Offset: 0x000462C0
		public TabGroup(TabGroupService tabGroupService, IMenuService menuService, IWpfFocusService wpfFocusService, TabGroupServiceOptions options)
		{
			this.options = options;
			this.tabContentAttached = new WeakEventList<TabContentAttachedEventArgs>();
			this.tabGroupService = tabGroupService;
			this.wpfFocusService = wpfFocusService;
			this.tabControl = new TabControl();
			AutomationPeerMemoryLeakWorkaround.SetInitialize(this.tabControl, true);
			this.tabControl.DataContext = this;
			this.tabControl.SetStyle(options.TabControlStyle ?? "FileTabGroupTabControlStyle");
			this.tabControl.SelectionChanged += this.TabControl_SelectionChanged;
			this.tabControl.PreviewKeyDown += this.TabControl_PreviewKeyDown;
			if (options.InitializeContextMenu != null)
			{
				this.contextMenuProvider = options.InitializeContextMenu(menuService, this, this.tabControl);
				return;
			}
			if (options.TabGroupGuid != Guid.Empty)
			{
				this.contextMenuProvider = menuService.InitializeContextMenu(this.tabControl, options.TabGroupGuid, new TabGroup.GuidObjectsProvider(this), null, null);
			}
		}

		// Token: 0x06001008 RID: 4104 RVA: 0x000481C0 File Offset: 0x000463C0
		private void TabControl_PreviewKeyDown(object sender, KeyEventArgs e)
		{
			if (this.tabControl.Items.Count == 1 && e.Key == Key.Tab && (Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control)
			{
				e.Handled = true;
				return;
			}
		}

		// Token: 0x06001009 RID: 4105 RVA: 0x000481F0 File Offset: 0x000463F0
		private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			if (sender != this.tabControl || e.Source != this.tabControl)
			{
				return;
			}
			TabItemImpl selected = null;
			TabItemImpl unselected = null;
			if (e.RemovedItems.Count >= 1)
			{
				unselected = (e.RemovedItems[0] as TabItemImpl);
				if (unselected == null)
				{
					return;
				}
			}
			if (e.AddedItems.Count >= 1)
			{
				selected = (e.AddedItems[0] as TabItemImpl);
				if (selected == null)
				{
					return;
				}
			}
			this.tabGroupService.SetActive(this);
			this.tabGroupService.OnSelectionChanged(this, selected, unselected);
		}

		// Token: 0x0600100A RID: 4106 RVA: 0x0004827B File Offset: 0x0004647B
		internal bool Contains(TabItemImpl impl)
		{
			return this.tabControl.Items.Contains(impl);
		}

		// Token: 0x0600100B RID: 4107 RVA: 0x0004828E File Offset: 0x0004648E
		private void OnStylePropChange()
		{
			base.OnPropertyChanged("TabGroupState");
			base.OnPropertyChanged("HasOpenedDoc");
		}

		// Token: 0x0600100C RID: 4108 RVA: 0x000482A8 File Offset: 0x000464A8
		private void AddEvents(TabItemImpl impl)
		{
			impl.MouseRightButtonDown += this.tabItem_MouseRightButtonDown;
			impl.PreviewMouseDown += this.tabItem_PreviewMouseDown;
			impl.PreviewMouseUp += this.tabItem_PreviewMouseUp;
			impl.PreviewMouseMove += this.tabItem_PreviewMouseMove;
			impl.DragOver += this.tabItem_DragOver;
			impl.Drop += this.tabItem_Drop;
			impl.AddHandler(UIElement.GotKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(this.tabItem_GotKeyboardFocus), true);
			impl.AddHandler(UIElement.LostKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(this.tabItem_LostKeyboardFocus), true);
		}

		// Token: 0x0600100D RID: 4109 RVA: 0x00048354 File Offset: 0x00046554
		private void RemoveEvents(TabItemImpl impl)
		{
			impl.MouseRightButtonDown -= this.tabItem_MouseRightButtonDown;
			impl.PreviewMouseDown -= this.tabItem_PreviewMouseDown;
			impl.PreviewMouseUp -= this.tabItem_PreviewMouseUp;
			impl.PreviewMouseMove -= this.tabItem_PreviewMouseMove;
			impl.DragOver -= this.tabItem_DragOver;
			impl.Drop -= this.tabItem_Drop;
			impl.RemoveHandler(UIElement.GotKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(this.tabItem_GotKeyboardFocus));
			impl.RemoveHandler(UIElement.LostKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(this.tabItem_LostKeyboardFocus));
		}

		// Token: 0x0600100E RID: 4110 RVA: 0x000483FC File Offset: 0x000465FC
		private void tabItem_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
		{
			this.tabGroupService.SetActive(this);
			TabItemImpl tabItem = this.GetTabItemImpl(sender);
			if (tabItem != null)
			{
				tabItem.IsActive = true;
			}
			this.IsActive = true;
		}

		// Token: 0x0600100F RID: 4111 RVA: 0x00048430 File Offset: 0x00046630
		private void tabItem_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
		{
			TabItemImpl tabItem = this.GetTabItemImpl(sender);
			if (tabItem != null)
			{
				tabItem.IsActive = false;
			}
			this.IsActive = false;
		}

		// Token: 0x06001010 RID: 4112 RVA: 0x00048458 File Offset: 0x00046658
		private TabItemImpl GetTabItemImpl(object o)
		{
			TabItemImpl tabItem = o as TabItemImpl;
			if (tabItem == null)
			{
				return null;
			}
			if (this.tabControl.Items.IndexOf(tabItem) < 0)
			{
				return null;
			}
			return tabItem;
		}

		// Token: 0x06001011 RID: 4113 RVA: 0x00048488 File Offset: 0x00046688
		private void tabItem_MouseRightButtonDown(object sender, MouseButtonEventArgs e)
		{
			TabItemImpl tabItem = this.GetTabItemImpl(sender);
			if (tabItem == null)
			{
				return;
			}
			this.tabControl.SelectedItem = tabItem;
		}

		// Token: 0x06001012 RID: 4114 RVA: 0x000484AD File Offset: 0x000466AD
		private bool IsDragArea(object sender, MouseEventArgs e, TabItem tabItem)
		{
			return IsDraggableAP.GetIsDraggable(e.OriginalSource as FrameworkElement);
		}

		// Token: 0x06001013 RID: 4115 RVA: 0x000484BF File Offset: 0x000466BF
		private bool GetTabItem(object sender, MouseEventArgs e, [NotNullWhen(true)] out TabItemImpl tabItem, [NotNullWhen(true)] out TabControl tabControl)
		{
			tabItem = null;
			tabControl = null;
			tabItem = this.GetTabItemImpl(sender);
			if (tabItem == null)
			{
				return false;
			}
			tabControl = (tabItem.Parent as TabControl);
			return tabControl != null && this.IsDragArea(sender, e, tabItem);
		}

		// Token: 0x06001014 RID: 4116 RVA: 0x000484FC File Offset: 0x000466FC
		private void tabItem_PreviewMouseDown(object sender, MouseButtonEventArgs e)
		{
			TabItemImpl tabItem;
			TabControl tabControl;
			if (!this.GetTabItem(sender, e, out tabItem, out tabControl))
			{
				return;
			}
			if (tabControl.SelectedItem == tabItem)
			{
				this.SetFocus2(tabItem.TabContent);
			}
			if (e.LeftButton == MouseButtonState.Pressed || e.RightButton == MouseButtonState.Pressed)
			{
				this.tabGroupService.SetActive(this);
				tabControl.SelectedItem = tabItem;
			}
			this.possibleDrag = true;
		}

		// Token: 0x06001015 RID: 4117 RVA: 0x00048559 File Offset: 0x00046759
		private void tabItem_PreviewMouseUp(object sender, MouseButtonEventArgs e)
		{
			this.possibleDrag = false;
		}

		// Token: 0x06001016 RID: 4118 RVA: 0x00048564 File Offset: 0x00046764
		private void tabItem_PreviewMouseMove(object sender, MouseEventArgs e)
		{
			bool flag = this.possibleDrag;
			this.possibleDrag = false;
			if (!flag)
			{
				return;
			}
			if (Keyboard.Modifiers != ModifierKeys.None || e.LeftButton != MouseButtonState.Pressed)
			{
				return;
			}
			TabItemImpl tabItem;
			TabControl tabControl;
			if (!this.GetTabItem(sender, e, out tabItem, out tabControl))
			{
				return;
			}
			if (tabControl.SelectedItem == tabItem)
			{
				try
				{
					DragDrop.DoDragDrop(tabItem, tabItem, DragDropEffects.Move);
				}
				catch (COMException)
				{
				}
			}
		}

		// Token: 0x06001017 RID: 4119 RVA: 0x000485C8 File Offset: 0x000467C8
		private bool GetInfo(object sender, DragEventArgs e, [NotNullWhen(true)] out TabItemImpl tabItemSource, [NotNullWhen(true)] out TabItemImpl tabItemTarget, [NotNullWhen(true)] out TabGroup tabGroupSource, [NotNullWhen(true)] out TabGroup tabGroupTarget, bool canBeSame)
		{
			TabItemImpl tabItemImpl;
			tabItemTarget = (tabItemImpl = null);
			tabItemSource = tabItemImpl;
			TabGroup tabGroup;
			tabGroupTarget = (tabGroup = null);
			tabGroupSource = tabGroup;
			if (!e.Data.GetDataPresent(typeof(TabItemImpl)))
			{
				return false;
			}
			tabItemTarget = (sender as TabItemImpl);
			tabItemSource = (TabItemImpl)e.Data.GetData(typeof(TabItemImpl));
			if (tabItemTarget == null || tabItemSource == null || (!canBeSame && tabItemTarget == tabItemSource))
			{
				return false;
			}
			TabControl tabControlTarget = tabItemTarget.Parent as TabControl;
			if (tabControlTarget == null)
			{
				return false;
			}
			TabControl tabControlSource = tabItemSource.Parent as TabControl;
			if (tabControlSource == null)
			{
				return false;
			}
			tabGroupTarget = (tabControlTarget.DataContext as TabGroup);
			tabGroupSource = (tabControlSource.DataContext as TabGroup);
			return tabGroupTarget != null && tabGroupSource != null && tabGroupTarget.tabGroupService.TabService == tabGroupSource.tabGroupService.TabService && tabGroupTarget.tabGroupService == this.tabGroupService;
		}

		// Token: 0x06001018 RID: 4120 RVA: 0x000486BC File Offset: 0x000468BC
		private void tabItem_DragOver(object sender, DragEventArgs e)
		{
			if (this.GetTabItemImpl(sender) == null)
			{
				return;
			}
			bool canDrag = false;
			TabItemImpl tabItemSource;
			TabItemImpl tabItemTarget;
			TabGroup tabGroupSource;
			TabGroup tabGroupTarget;
			if (this.GetInfo(sender, e, out tabItemSource, out tabItemTarget, out tabGroupSource, out tabGroupTarget, true))
			{
				canDrag = true;
			}
			e.Effects = (canDrag ? DragDropEffects.Move : DragDropEffects.None);
			e.Handled = true;
		}

		// Token: 0x06001019 RID: 4121 RVA: 0x00048700 File Offset: 0x00046900
		private void tabItem_Drop(object sender, DragEventArgs e)
		{
			TabItemImpl tabItemSource;
			TabItemImpl tabItemTarget;
			TabGroup tabGroupSource;
			TabGroup tabGroupTarget;
			if (!this.GetInfo(sender, e, out tabItemSource, out tabItemTarget, out tabGroupSource, out tabGroupTarget, false))
			{
				return;
			}
			if (tabGroupSource.MoveToAndSelect(tabGroupTarget, tabItemSource, tabItemTarget))
			{
				tabGroupTarget.tabGroupService.SetActive(tabGroupTarget);
			}
		}

		// Token: 0x0600101A RID: 4122 RVA: 0x00048738 File Offset: 0x00046938
		public void Add(ITabContent content)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			TabItemImpl impl = new TabItemImpl(this, content, this.options.TabItemStyle);
			this.AddEvents(impl);
			content.OnVisibilityChanged(TabContentVisibilityEvent.Added);
			this.UpdateState(impl);
			this.AddToTabControl(impl, this.tabControl.Items.Count);
		}

		// Token: 0x0600101B RID: 4123 RVA: 0x00048794 File Offset: 0x00046994
		private int IndexOf(ITabContent content)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			for (int i = 0; i < this.tabControl.Items.Count; i++)
			{
				if (((TabItemImpl)this.tabControl.Items[i]).TabContent == content)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600101C RID: 4124 RVA: 0x000487EC File Offset: 0x000469EC
		private void Remove(ITabContent content)
		{
			int index = this.IndexOf(content);
			if (index >= 0)
			{
				this.RemoveTabItem((TabItemImpl)this.tabControl.Items[index]);
			}
		}

		// Token: 0x0600101D RID: 4125 RVA: 0x00048821 File Offset: 0x00046A21
		private void NotifyIfEmtpy()
		{
			if (this.tabControl.Items.Count == 0)
			{
				this.OnStylePropChange();
				this.tabGroupService.Remove(this);
			}
		}

		// Token: 0x0600101E RID: 4126 RVA: 0x00048847 File Offset: 0x00046A47
		internal void SetSelectedTab(TabItemImpl tabItem)
		{
			this.tabControl.SelectedItem = tabItem;
		}

		// Token: 0x0600101F RID: 4127 RVA: 0x00048855 File Offset: 0x00046A55
		public bool MoveToAndSelect(TabGroup dstTabGroup, TabItemImpl srcTabItem, TabItemImpl insertBeforeThis)
		{
			bool flag = this.MoveTo(dstTabGroup, srcTabItem, insertBeforeThis);
			if (flag)
			{
				dstTabGroup.SetSelectedTab(srcTabItem);
			}
			return flag;
		}

		// Token: 0x06001020 RID: 4128 RVA: 0x0004886A File Offset: 0x00046A6A
		public bool MoveToAndSelect(TabGroup dstTabGroup, TabItemImpl srcTabItem, int insertIndex)
		{
			bool flag = this.MoveTo(dstTabGroup, srcTabItem, insertIndex);
			if (flag)
			{
				dstTabGroup.SetSelectedTab(srcTabItem);
			}
			return flag;
		}

		// Token: 0x06001021 RID: 4129 RVA: 0x0004887F File Offset: 0x00046A7F
		public bool MoveTo(TabGroup dstTabGroup, TabItemImpl srcTabItem, TabItemImpl insertBeforeThis)
		{
			if (insertBeforeThis != null)
			{
				return this.MoveTo(dstTabGroup, srcTabItem, dstTabGroup.tabControl.Items.IndexOf(insertBeforeThis));
			}
			return this.MoveTo(dstTabGroup, srcTabItem, -1);
		}

		// Token: 0x06001022 RID: 4130 RVA: 0x000488A7 File Offset: 0x00046AA7
		public bool MoveTo(TabGroup dstTabGroup, TabItemImpl srcTabItem, int insertIndex)
		{
			if (srcTabItem == null)
			{
				return false;
			}
			this.DetachTabItem(srcTabItem);
			dstTabGroup.AttachTabItem(srcTabItem, insertIndex);
			if (srcTabItem.IsKeyboardFocusWithin)
			{
				this.tabGroupService.SetActiveTab(srcTabItem);
				this.IsActive = false;
				dstTabGroup.IsActive = true;
			}
			return true;
		}

		// Token: 0x06001023 RID: 4131 RVA: 0x000488E4 File Offset: 0x00046AE4
		private TabItemImpl AttachTabItem(TabItemImpl tabItem, int insertIndex)
		{
			tabItem.Owner = this;
			this.AddEvents(tabItem);
			if (insertIndex < 0 || insertIndex > this.tabControl.Items.Count)
			{
				insertIndex = this.tabControl.Items.Count;
			}
			this.UpdateState(tabItem);
			this.AddToTabControl(tabItem, insertIndex);
			this.tabContentAttached.Raise(this, new TabContentAttachedEventArgs(true, tabItem.TabContent));
			return tabItem;
		}

		// Token: 0x06001024 RID: 4132 RVA: 0x00048950 File Offset: 0x00046B50
		private void AddToTabControl(TabItemImpl tabItem, int insertIndex)
		{
			this.tabControl.Items.Insert(insertIndex, tabItem);
			if (this.tabControl.Items.Count == 1)
			{
				this.OnStylePropChange();
			}
		}

		// Token: 0x06001025 RID: 4133 RVA: 0x0004897D File Offset: 0x00046B7D
		private void UpdateState(TabItemImpl tabItem)
		{
			tabItem.IsSelected = false;
			tabItem.IsActive = (this.IsActive && this.tabControl.IsKeyboardFocusWithin);
		}

		// Token: 0x06001026 RID: 4134 RVA: 0x000489A4 File Offset: 0x00046BA4
		private void DetachNoEvents(TabItemImpl tabItem)
		{
			if (tabItem == null)
			{
				return;
			}
			int index = this.tabControl.Items.IndexOf(tabItem);
			if (index < 0)
			{
				return;
			}
			if (this.tabControl.Items.Count == 1)
			{
				this.tabControl.Items.RemoveAt(index);
				this.tabControl.SelectedIndex = -1;
				return;
			}
			if (index == 0)
			{
				this.tabControl.SelectedIndex = index + 1;
				this.tabControl.Items.RemoveAt(index);
				return;
			}
			this.tabControl.SelectedIndex = index - 1;
			this.tabControl.Items.RemoveAt(index);
		}

		// Token: 0x06001027 RID: 4135 RVA: 0x00048A3F File Offset: 0x00046C3F
		private void DetachTabItem(TabItemImpl tabItem)
		{
			this.DetachNoEvents(tabItem);
			this.RemoveEvents(tabItem);
			this.tabContentAttached.Raise(this, new TabContentAttachedEventArgs(false, tabItem.TabContent));
			this.NotifyIfEmtpy();
		}

		// Token: 0x06001028 RID: 4136 RVA: 0x00048A6D File Offset: 0x00046C6D
		internal bool SetActiveTab(TabItemImpl tabItem)
		{
			if (tabItem == null || !this.Contains(tabItem))
			{
				return false;
			}
			this.tabControl.SelectedItem = tabItem;
			return true;
		}

		// Token: 0x06001029 RID: 4137 RVA: 0x00048A8C File Offset: 0x00046C8C
		void ITabGroup.Close(ITabContent content)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			TabItemImpl impl = this.GetTabItemImpl(content);
			if (impl == null)
			{
				throw new InvalidOperationException();
			}
			this.Close(impl);
		}

		// Token: 0x0600102A RID: 4138 RVA: 0x00048ABF File Offset: 0x00046CBF
		internal void Close(TabItemImpl impl)
		{
			this.Remove(impl.TabContent);
		}

		// Token: 0x0600102B RID: 4139 RVA: 0x00048AD0 File Offset: 0x00046CD0
		private void SelectTab(int index)
		{
			if (this.tabControl.Items.Count == 0)
			{
				return;
			}
			if (index < 0)
			{
				index += this.tabControl.Items.Count;
			}
			index %= this.tabControl.Items.Count;
			this.tabControl.SelectedIndex = index;
		}

		// Token: 0x0600102C RID: 4140 RVA: 0x00048B28 File Offset: 0x00046D28
		public void SelectNextTab()
		{
			this.SelectTab(this.tabControl.SelectedIndex + 1);
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x0600102D RID: 4141 RVA: 0x00048B3D File Offset: 0x00046D3D
		public bool SelectNextTabCanExecute
		{
			get
			{
				return this.tabControl.Items.Count > 1;
			}
		}

		// Token: 0x0600102E RID: 4142 RVA: 0x00048B52 File Offset: 0x00046D52
		public void SelectPreviousTab()
		{
			this.SelectTab(this.tabControl.SelectedIndex - 1);
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x0600102F RID: 4143 RVA: 0x00048B67 File Offset: 0x00046D67
		public bool SelectPreviousTabCanExecute
		{
			get
			{
				return this.tabControl.Items.Count > 1;
			}
		}

		// Token: 0x06001030 RID: 4144 RVA: 0x00048B7C File Offset: 0x00046D7C
		public void CloseActiveTab()
		{
			this.RemoveTabItem(this.ActiveTabItemImpl);
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06001031 RID: 4145 RVA: 0x00048B8A File Offset: 0x00046D8A
		public bool CloseActiveTabCanExecute
		{
			get
			{
				return this.ActiveTabItemImpl != null;
			}
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x00048B98 File Offset: 0x00046D98
		public void CloseAllButActiveTab()
		{
			TabItemImpl activeTab = this.ActiveTabItemImpl;
			if (activeTab == null)
			{
				return;
			}
			foreach (TabItemImpl tabItem in this.AllTabItemImpls.ToArray<TabItemImpl>())
			{
				if (tabItem != activeTab)
				{
					this.RemoveTabItem(tabItem);
				}
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06001033 RID: 4147 RVA: 0x00048BD9 File Offset: 0x00046DD9
		public bool CloseAllButActiveTabCanExecute
		{
			get
			{
				return this.tabControl.Items.Count > 1;
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06001034 RID: 4148 RVA: 0x00048BEE File Offset: 0x00046DEE
		public bool CloseAllTabsCanExecute
		{
			get
			{
				return this.tabControl.Items.Count > 0;
			}
		}

		// Token: 0x06001035 RID: 4149 RVA: 0x00048C04 File Offset: 0x00046E04
		public void CloseAllTabs()
		{
			foreach (TabItemImpl tabItem in this.AllTabItemImpls.ToArray<TabItemImpl>())
			{
				this.RemoveTabItem(tabItem);
			}
			this.NotifyIfEmtpy();
		}

		// Token: 0x06001036 RID: 4150 RVA: 0x00048C3C File Offset: 0x00046E3C
		private void RemoveTabItem(TabItemImpl tabItem)
		{
			if (tabItem == null)
			{
				return;
			}
			this.DetachNoEvents(tabItem);
			this.RemoveEvents(tabItem);
			tabItem.TabContent.OnVisibilityChanged(TabContentVisibilityEvent.Removed);
			tabItem.Dispose();
			this.NotifyIfEmtpy();
		}

		// Token: 0x040006D0 RID: 1744
		private readonly WeakEventList<TabContentAttachedEventArgs> tabContentAttached;

		// Token: 0x040006D1 RID: 1745
		private bool isActive;

		// Token: 0x040006D2 RID: 1746
		private readonly TabGroupService tabGroupService;

		// Token: 0x040006D3 RID: 1747
		private readonly TabControl tabControl;

		// Token: 0x040006D4 RID: 1748
		private readonly IWpfFocusService wpfFocusService;

		// Token: 0x040006D5 RID: 1749
		private readonly TabGroupServiceOptions options;

		// Token: 0x040006D6 RID: 1750
		private readonly IContextMenuProvider contextMenuProvider;

		// Token: 0x040006D7 RID: 1751
		private bool possibleDrag;

		// Token: 0x02000995 RID: 2453
		private sealed class SetFocusWhenVisible
		{
			// Token: 0x06003F48 RID: 16200 RVA: 0x000EF01B File Offset: 0x000ED21B
			public SetFocusWhenVisible(TabGroup tabGroup, ITabContent content, UIElement uiElem, Action callback)
			{
				this.tabGroup = tabGroup;
				this.content = content;
				this.uiElem = uiElem;
				this.callback = callback;
				uiElem.IsVisibleChanged += this.uiElem_IsVisibleChanged;
			}

			// Token: 0x06003F49 RID: 16201 RVA: 0x000EF052 File Offset: 0x000ED252
			private void uiElem_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
			{
				this.uiElem.IsVisibleChanged -= this.uiElem_IsVisibleChanged;
				if (this.tabGroup.IsActiveTab(this.content))
				{
					this.callback();
				}
			}

			// Token: 0x04001A22 RID: 6690
			private readonly TabGroup tabGroup;

			// Token: 0x04001A23 RID: 6691
			private readonly ITabContent content;

			// Token: 0x04001A24 RID: 6692
			private readonly UIElement uiElem;

			// Token: 0x04001A25 RID: 6693
			private readonly Action callback;
		}

		// Token: 0x02000996 RID: 2454
		private sealed class GuidObjectsProvider : IGuidObjectsProvider
		{
			// Token: 0x06003F4A RID: 16202 RVA: 0x000EF089 File Offset: 0x000ED289
			public GuidObjectsProvider(TabGroup tabGroup)
			{
				this.tabGroup = tabGroup;
			}

			// Token: 0x06003F4B RID: 16203 RVA: 0x000EF098 File Offset: 0x000ED298
			public IEnumerable<GuidObject> GetGuidObjects(GuidObjectsProviderArgs args)
			{
				yield return new GuidObject(MenuConstants.GUIDOBJ_TABGROUP_GUID, this.tabGroup);
				yield break;
			}

			// Token: 0x04001A26 RID: 6694
			private readonly TabGroup tabGroup;
		}
	}
}
