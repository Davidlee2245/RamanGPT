using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Tabs;

namespace dnSpy.Tabs
{
	// Token: 0x020001DC RID: 476
	internal sealed class TabItemImpl : TabItem
	{
		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06001074 RID: 4212 RVA: 0x0004960F File Offset: 0x0004780F
		internal ITabContent TabContent
		{
			get
			{
				return this.tabContent;
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06001075 RID: 4213 RVA: 0x00049617 File Offset: 0x00047817
		// (set) Token: 0x06001076 RID: 4214 RVA: 0x00049620 File Offset: 0x00047820
		public bool IsActive
		{
			get
			{
				return this.isActive;
			}
			set
			{
				if (this.isActive != value)
				{
					this.isActive = value;
					TabItemImpl.TheHeader hdr = base.Header as TabItemImpl.TheHeader;
					if (hdr != null)
					{
						hdr.IsActiveChanged();
					}
				}
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06001077 RID: 4215 RVA: 0x00049652 File Offset: 0x00047852
		// (set) Token: 0x06001078 RID: 4216 RVA: 0x0004965A File Offset: 0x0004785A
		internal TabGroup Owner
		{
			get
			{
				return this.tabGroup;
			}
			set
			{
				this.tabGroup = value;
			}
		}

		// Token: 0x06001079 RID: 4217 RVA: 0x00049664 File Offset: 0x00047864
		public TabItemImpl(TabGroup tabGroup, ITabContent tabContent, object objStyle)
		{
			this.tabGroup = tabGroup;
			this.tabContent = tabContent;
			base.Content = tabContent.UIObject;
			this.theHeader = new TabItemImpl.TheHeader(this);
			base.DataContext = this.theHeader;
			base.Header = this.theHeader;
			base.AllowDrop = true;
			base.AddHandler(UIElement.GotKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(this.GotKeyboardFocus2), true);
			base.AddHandler(UIElement.LostKeyboardFocusEvent, new KeyboardFocusChangedEventHandler(this.LostKeyboardFocus2), true);
			this.SetStyle(objStyle ?? "FileTabGroupTabItemStyle");
			this.AddEvents();
		}

		// Token: 0x0600107A RID: 4218 RVA: 0x00049704 File Offset: 0x00047904
		protected override void OnMouseDown(MouseButtonEventArgs e)
		{
			base.OnMouseDown(e);
			if (!e.Handled)
			{
				if (e.Source == this && e.ChangedButton == MouseButton.Middle)
				{
					this.Owner.Close(this);
				}
				else
				{
					this.tabGroup.SetFocus(this.TabContent);
				}
				e.Handled = true;
				return;
			}
		}

		// Token: 0x0600107B RID: 4219 RVA: 0x00049759 File Offset: 0x00047959
		private void GotKeyboardFocus2(object sender, KeyboardFocusChangedEventArgs e)
		{
			this.tabContent.OnVisibilityChanged(TabContentVisibilityEvent.GotKeyboardFocus);
		}

		// Token: 0x0600107C RID: 4220 RVA: 0x00049767 File Offset: 0x00047967
		private void LostKeyboardFocus2(object sender, KeyboardFocusChangedEventArgs e)
		{
			this.tabContent.OnVisibilityChanged(TabContentVisibilityEvent.LostKeyboardFocus);
		}

		// Token: 0x0600107D RID: 4221 RVA: 0x00049775 File Offset: 0x00047975
		protected override void OnSelected(RoutedEventArgs e)
		{
			base.OnSelected(e);
			this.theHeader.IsSelected = base.IsSelected;
			this.tabContent.OnVisibilityChanged(TabContentVisibilityEvent.Visible);
		}

		// Token: 0x0600107E RID: 4222 RVA: 0x0004979B File Offset: 0x0004799B
		protected override void OnUnselected(RoutedEventArgs e)
		{
			base.OnUnselected(e);
			this.theHeader.IsSelected = base.IsSelected;
			this.tabContent.OnVisibilityChanged(TabContentVisibilityEvent.Hidden);
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x0600107F RID: 4223 RVA: 0x000497C1 File Offset: 0x000479C1
		private bool CanClose
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001080 RID: 4224 RVA: 0x000497C4 File Offset: 0x000479C4
		private void Close()
		{
			this.tabGroup.Close(this);
		}

		// Token: 0x06001081 RID: 4225 RVA: 0x000497D2 File Offset: 0x000479D2
		internal void Dispose()
		{
			base.Content = null;
			this.RemoveEvents();
		}

		// Token: 0x06001082 RID: 4226 RVA: 0x000497E4 File Offset: 0x000479E4
		private void AddEvents()
		{
			INotifyPropertyChanged npc = this.tabContent as INotifyPropertyChanged;
			if (npc != null)
			{
				npc.PropertyChanged += this.TabContent_PropertyChanged;
			}
		}

		// Token: 0x06001083 RID: 4227 RVA: 0x00049814 File Offset: 0x00047A14
		private void RemoveEvents()
		{
			INotifyPropertyChanged npc = this.tabContent as INotifyPropertyChanged;
			if (npc != null)
			{
				npc.PropertyChanged -= this.TabContent_PropertyChanged;
			}
		}

		// Token: 0x06001084 RID: 4228 RVA: 0x00049842 File Offset: 0x00047A42
		private void TabContent_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			this.theHeader.TabContentPropertyChanged(e.PropertyName);
			if (e.PropertyName == "UIObject")
			{
				base.Content = this.tabContent.UIObject;
			}
		}

		// Token: 0x040006E2 RID: 1762
		private readonly ITabContent tabContent;

		// Token: 0x040006E3 RID: 1763
		private bool isActive;

		// Token: 0x040006E4 RID: 1764
		private TabGroup tabGroup;

		// Token: 0x040006E5 RID: 1765
		private readonly TabItemImpl.TheHeader theHeader;

		// Token: 0x02000999 RID: 2457
		private sealed class TheHeader : ViewModelBase
		{
			// Token: 0x170010CC RID: 4300
			// (get) Token: 0x06003F52 RID: 16210 RVA: 0x000EF0FE File Offset: 0x000ED2FE
			// (set) Token: 0x06003F53 RID: 16211 RVA: 0x000EF106 File Offset: 0x000ED306
			public bool IsSelected
			{
				get
				{
					return this.isSelected;
				}
				set
				{
					if (this.isSelected != value)
					{
						this.isSelected = value;
						base.OnPropertyChanged("IsSelected");
					}
				}
			}

			// Token: 0x170010CD RID: 4301
			// (get) Token: 0x06003F54 RID: 16212 RVA: 0x000EF123 File Offset: 0x000ED323
			public bool IsActive
			{
				get
				{
					return this.impl.IsActive;
				}
			}

			// Token: 0x06003F55 RID: 16213 RVA: 0x000EF130 File Offset: 0x000ED330
			internal void IsActiveChanged()
			{
				base.OnPropertyChanged("IsActive");
			}

			// Token: 0x170010CE RID: 4302
			// (get) Token: 0x06003F56 RID: 16214 RVA: 0x000EF13D File Offset: 0x000ED33D
			public object ToolTip
			{
				get
				{
					return this.impl.tabContent.ToolTip;
				}
			}

			// Token: 0x170010CF RID: 4303
			// (get) Token: 0x06003F57 RID: 16215 RVA: 0x000EF14F File Offset: 0x000ED34F
			public string Header
			{
				get
				{
					return this.impl.tabContent.Title;
				}
			}

			// Token: 0x170010D0 RID: 4304
			// (get) Token: 0x06003F58 RID: 16216 RVA: 0x000EF161 File Offset: 0x000ED361
			public ICommand CloseCommand
			{
				get
				{
					return new RelayCommand(delegate(object a)
					{
						this.impl.Close();
					}, (object a) => this.impl.CanClose);
				}
			}

			// Token: 0x06003F59 RID: 16217 RVA: 0x000EF180 File Offset: 0x000ED380
			public TheHeader(TabItemImpl impl)
			{
				this.impl = impl;
				this.isSelected = impl.IsSelected;
			}

			// Token: 0x06003F5A RID: 16218 RVA: 0x000EF19B File Offset: 0x000ED39B
			internal void TabContentPropertyChanged(string propName)
			{
				if (propName == "ToolTip")
				{
					base.OnPropertyChanged("ToolTip");
					return;
				}
				if (propName == "Title")
				{
					base.OnPropertyChanged("Header");
				}
			}

			// Token: 0x04001A2C RID: 6700
			private readonly TabItemImpl impl;

			// Token: 0x04001A2D RID: 6701
			private bool isSelected;
		}
	}
}
