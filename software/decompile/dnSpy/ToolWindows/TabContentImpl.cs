using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Tabs;
using dnSpy.Contracts.ToolWindows;
using dnSpy.Tabs;

namespace dnSpy.ToolWindows
{
	// Token: 0x02000011 RID: 17
	internal sealed class TabContentImpl : ITabContent, IFocusable, INotifyPropertyChanged
	{
		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000081 RID: 129 RVA: 0x0000360E File Offset: 0x0000180E
		public ICommand CloseCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.Close();
				}, (object a) => this.CanClose);
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000082 RID: 130 RVA: 0x0000362D File Offset: 0x0000182D
		public ICommand ShowWindowPositionCommand
		{
			get
			{
				return new RelayCommand(delegate(object a)
				{
					this.ShowWindowPositionMenu(a);
				}, (object a) => this.CanShowWindowPositionMenu);
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000083 RID: 131 RVA: 0x0000364C File Offset: 0x0000184C
		bool IFocusable.CanFocus
		{
			get
			{
				IFocusable focusable = this.Content as IFocusable;
				return focusable != null && focusable.CanFocus;
			}
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00003670 File Offset: 0x00001870
		void IFocusable.Focus()
		{
			IFocusable focusable = this.Content as IFocusable;
			if (focusable != null)
			{
				focusable.Focus();
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00003692 File Offset: 0x00001892
		public IInputElement FocusedElement
		{
			get
			{
				return this.Content.FocusedElement ?? (this.Content.UIObject as IInputElement);
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000086 RID: 134 RVA: 0x000036B3 File Offset: 0x000018B3
		// (set) Token: 0x06000087 RID: 135 RVA: 0x000036BB File Offset: 0x000018BB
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
					this.OnPropertyChanged("IsActive");
				}
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000088 RID: 136 RVA: 0x000036D8 File Offset: 0x000018D8
		public string Title
		{
			get
			{
				return this.Content.Title;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000089 RID: 137 RVA: 0x000036E5 File Offset: 0x000018E5
		public object ToolTip
		{
			get
			{
				return this.Content.ToolTip;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600008A RID: 138 RVA: 0x000036F4 File Offset: 0x000018F4
		public object UIObject
		{
			get
			{
				if (this.contentPresenter == null)
				{
					this.contentPresenter = new ContentPresenter
					{
						Content = this
					};
					this.contentPresenter.MouseDown += delegate(object s, MouseButtonEventArgs e)
					{
						if (!e.Handled && this.Owner != null)
						{
							this.Owner.SetFocus(this);
							e.Handled = true;
						}
					};
					this.contentPresenter.InputBindings.Add(new KeyBinding(this.CloseCommand, Key.Escape, ModifierKeys.Shift));
					this.contentPresenter.IsVisibleChanged += this.ContentPresenter_IsVisibleChanged;
				}
				return this.contentPresenter;
			}
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000376E File Offset: 0x0000196E
		private void UpdateZoomElement()
		{
			this.elementZoomer.InstallZoom(this.Content, this.Content.ZoomElement);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x0000378C File Offset: 0x0000198C
		private void ContentPresenter_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
		{
			((ContentPresenter)sender).IsVisibleChanged -= this.ContentPresenter_IsVisibleChanged;
			if ((bool)e.NewValue)
			{
				this.IsActive = this.IsKeyboardFocusWithin;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600008D RID: 141 RVA: 0x000037C0 File Offset: 0x000019C0
		private bool IsKeyboardFocusWithin
		{
			get
			{
				ContentPresenter contentPresenter = this.contentPresenter;
				if (contentPresenter != null && contentPresenter.IsKeyboardFocusWithin)
				{
					return true;
				}
				IInputElement f = this.ContentUIObject as IInputElement;
				return f != null && f.IsKeyboardFocusWithin;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600008E RID: 142 RVA: 0x000037FA File Offset: 0x000019FA
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00003822 File Offset: 0x00001A22
		public object ContentUIObject
		{
			get
			{
				if (!this.contentUIObject_initd)
				{
					this.contentUIObject_initd = true;
					this.contentUIObject = this.Content.UIObject;
				}
				return this.contentUIObject;
			}
			set
			{
				this.contentUIObject_initd = true;
				if (this.contentUIObject != value)
				{
					this.contentUIObject = value;
					this.OnPropertyChanged("ContentUIObject");
				}
			}
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x06000090 RID: 144 RVA: 0x00003848 File Offset: 0x00001A48
		// (remove) Token: 0x06000091 RID: 145 RVA: 0x00003880 File Offset: 0x00001A80
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000092 RID: 146 RVA: 0x000038B5 File Offset: 0x00001AB5
		public ToolWindowContent Content { get; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000093 RID: 147 RVA: 0x000038BD File Offset: 0x00001ABD
		// (set) Token: 0x06000094 RID: 148 RVA: 0x000038C5 File Offset: 0x00001AC5
		public ToolWindowGroup Owner
		{
			get
			{
				return this.owner;
			}
			set
			{
				this.owner = value;
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x000038CE File Offset: 0x00001ACE
		public TabContentImpl(ToolWindowGroup owner, ToolWindowContent content)
		{
			this.elementZoomer = new TabElementZoomer();
			this.owner = owner;
			this.Content = content;
			this.AddEvents();
		}

		// Token: 0x06000096 RID: 150 RVA: 0x000038F5 File Offset: 0x00001AF5
		public void PrepareMove()
		{
			this.moving = true;
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00003900 File Offset: 0x00001B00
		public void OnVisibilityChanged(TabContentVisibilityEvent visEvent)
		{
			ToolWindowContentVisibilityEvent? ev = TabContentImpl.Convert(visEvent);
			if (ev != null)
			{
				if (this.moving && (visEvent == TabContentVisibilityEvent.Added || visEvent == TabContentVisibilityEvent.Removed))
				{
					this.moving = false;
				}
				else
				{
					this.Content.OnVisibilityChanged(ev.Value);
				}
			}
			switch (visEvent)
			{
			case TabContentVisibilityEvent.Added:
				this.installZoom = true;
				return;
			case TabContentVisibilityEvent.Removed:
				this.elementZoomer.Dispose();
				this.RemoveEvents();
				if (this.contentPresenter != null)
				{
					this.contentPresenter.Content = null;
				}
				this.contentPresenter = null;
				this.OnPropertyChanged("UIObject");
				this.ContentUIObject = null;
				return;
			case TabContentVisibilityEvent.Visible:
				if (this.installZoom)
				{
					this.installZoom = false;
					this.UpdateZoomElement();
					return;
				}
				break;
			case TabContentVisibilityEvent.Hidden:
				break;
			case TabContentVisibilityEvent.GotKeyboardFocus:
				this.IsActive = true;
				return;
			case TabContentVisibilityEvent.LostKeyboardFocus:
				this.IsActive = false;
				break;
			default:
				return;
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x000039D4 File Offset: 0x00001BD4
		private static ToolWindowContentVisibilityEvent? Convert(TabContentVisibilityEvent ev)
		{
			switch (ev)
			{
			case TabContentVisibilityEvent.Added:
				return new ToolWindowContentVisibilityEvent?(ToolWindowContentVisibilityEvent.Added);
			case TabContentVisibilityEvent.Removed:
				return new ToolWindowContentVisibilityEvent?(ToolWindowContentVisibilityEvent.Removed);
			case TabContentVisibilityEvent.Visible:
				return new ToolWindowContentVisibilityEvent?(ToolWindowContentVisibilityEvent.Visible);
			case TabContentVisibilityEvent.Hidden:
				return new ToolWindowContentVisibilityEvent?(ToolWindowContentVisibilityEvent.Hidden);
			case TabContentVisibilityEvent.GotKeyboardFocus:
				return new ToolWindowContentVisibilityEvent?(ToolWindowContentVisibilityEvent.GotKeyboardFocus);
			case TabContentVisibilityEvent.LostKeyboardFocus:
				return new ToolWindowContentVisibilityEvent?(ToolWindowContentVisibilityEvent.LostKeyboardFocus);
			default:
				return null;
			}
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00003A34 File Offset: 0x00001C34
		private void OnPropertyChanged(string name)
		{
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged == null)
			{
				return;
			}
			propertyChanged(this, new PropertyChangedEventArgs(name));
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00003A50 File Offset: 0x00001C50
		private void AddEvents()
		{
			INotifyPropertyChanged npc = this.Content as INotifyPropertyChanged;
			if (npc != null)
			{
				npc.PropertyChanged += this.ToolWindowContent_PropertyChanged;
			}
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00003A80 File Offset: 0x00001C80
		private void RemoveEvents()
		{
			INotifyPropertyChanged npc = this.Content as INotifyPropertyChanged;
			if (npc != null)
			{
				npc.PropertyChanged -= this.ToolWindowContent_PropertyChanged;
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00003AB0 File Offset: 0x00001CB0
		private void ToolWindowContent_PropertyChanged(object sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == "Title")
			{
				this.OnPropertyChanged("Title");
				return;
			}
			if (e.PropertyName == "ToolTip")
			{
				this.OnPropertyChanged("ToolTip");
				return;
			}
			if (e.PropertyName == "UIObject" && this.contentUIObject_initd)
			{
				this.ContentUIObject = this.Content.UIObject;
				return;
			}
			if (e.PropertyName == "ZoomElement" && this.contentUIObject_initd)
			{
				this.UpdateZoomElement();
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00003B45 File Offset: 0x00001D45
		private bool CanClose
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00003B48 File Offset: 0x00001D48
		private void Close()
		{
			if (!this.CanClose)
			{
				return;
			}
			if (this.Owner != null)
			{
				this.Owner.Close(this);
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00003B67 File Offset: 0x00001D67
		private bool CanShowWindowPositionMenu
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00003B6C File Offset: 0x00001D6C
		private void ShowWindowPositionMenu(object uiObj)
		{
			FrameworkElement fe = uiObj as FrameworkElement;
			if (fe == null)
			{
				return;
			}
			this.Owner.SetFocus(this);
			this.Owner.TabGroup.ContextMenuProvider.Show(fe);
		}

		// Token: 0x0400001D RID: 29
		private bool isActive;

		// Token: 0x0400001E RID: 30
		private ContentPresenter contentPresenter;

		// Token: 0x0400001F RID: 31
		private object contentUIObject;

		// Token: 0x04000020 RID: 32
		private bool contentUIObject_initd;

		// Token: 0x04000023 RID: 35
		private ToolWindowGroup owner;

		// Token: 0x04000024 RID: 36
		private readonly TabElementZoomer elementZoomer;

		// Token: 0x04000025 RID: 37
		private bool moving;

		// Token: 0x04000026 RID: 38
		private bool installZoom;
	}
}
