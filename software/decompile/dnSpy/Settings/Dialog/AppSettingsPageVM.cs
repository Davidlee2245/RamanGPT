using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Settings.Dialog;
using dnSpy.Contracts.Text;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Contracts.TreeView;

namespace dnSpy.Settings.Dialog
{
	// Token: 0x020001F6 RID: 502
	internal sealed class AppSettingsPageVM : TreeNodeData, INotifyPropertyChanged
	{
		// Token: 0x14000055 RID: 85
		// (add) Token: 0x06001102 RID: 4354 RVA: 0x0004B34C File Offset: 0x0004954C
		// (remove) Token: 0x06001103 RID: 4355 RVA: 0x0004B384 File Offset: 0x00049584
		public event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06001104 RID: 4356 RVA: 0x0004B3B9 File Offset: 0x000495B9
		// (set) Token: 0x06001105 RID: 4357 RVA: 0x0004B3C1 File Offset: 0x000495C1
		public AppSettingsPageVM Parent { get; set; }

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06001106 RID: 4358 RVA: 0x0004B3CA File Offset: 0x000495CA
		public override Guid Guid
		{
			get
			{
				return Guid.Empty;
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06001107 RID: 4359 RVA: 0x0004B3D1 File Offset: 0x000495D1
		public override object ToolTip
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06001108 RID: 4360 RVA: 0x0004B3D4 File Offset: 0x000495D4
		public override ImageReference Icon
		{
			get
			{
				return this.Page.Icon;
			}
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06001109 RID: 4361 RVA: 0x0004B3E1 File Offset: 0x000495E1
		public double Order
		{
			get
			{
				return this.Page.Order;
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x0600110A RID: 4362 RVA: 0x0004B3EE File Offset: 0x000495EE
		public List<AppSettingsPageVM> Children { get; }

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x0600110B RID: 4363 RVA: 0x0004B3F6 File Offset: 0x000495F6
		internal AppSettingsPage Page { get; }

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x0600110C RID: 4364 RVA: 0x0004B3FE File Offset: 0x000495FE
		public object UIObject
		{
			get
			{
				AppSettingsPageVM.PageAndUIObject visiblePageAndUIObject = this.VisiblePageAndUIObject;
				if (visiblePageAndUIObject == null)
				{
					return null;
				}
				return visiblePageAndUIObject.UIObject;
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x0600110D RID: 4365 RVA: 0x0004B411 File Offset: 0x00049611
		internal AppSettingsPageVM VisiblePage
		{
			get
			{
				AppSettingsPageVM.PageAndUIObject visiblePageAndUIObject = this.VisiblePageAndUIObject;
				if (visiblePageAndUIObject == null)
				{
					return null;
				}
				return visiblePageAndUIObject.Page;
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x0600110E RID: 4366 RVA: 0x0004B424 File Offset: 0x00049624
		private AppSettingsPageVM.PageAndUIObject VisiblePageAndUIObject
		{
			get
			{
				AppSettingsPageVM.PageAndUIObject result;
				if ((result = this.pageAndUIObject) == null)
				{
					result = (this.pageAndUIObject = this.GetOrCreatePageAndUIObject());
				}
				return result;
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x0600110F RID: 4367 RVA: 0x0004B44A File Offset: 0x0004964A
		// (set) Token: 0x06001110 RID: 4368 RVA: 0x0004B452 File Offset: 0x00049652
		public bool SavedIsExpanded { get; set; }

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06001111 RID: 4369 RVA: 0x0004B45C File Offset: 0x0004965C
		public override object Text
		{
			get
			{
				TextClassifierTextColorWriter writer = new TextClassifierTextColorWriter();
				writer.Write(BoxedTextColor.Text, this.Page.Title);
				AppSettingsTreeViewNodeClassifierContext classifierContext = new AppSettingsTreeViewNodeClassifierContext(this.context.SearchMatcher, writer.Text, this.context.TreeView, this, false, true, writer.Colors);
				return this.context.TreeViewNodeTextElementProvider.CreateTextElement(classifierContext, "TreeViewNodeAppSettings", TextElementFlags.FilterOutNewLines);
			}
		}

		// Token: 0x06001112 RID: 4370 RVA: 0x0004B4C7 File Offset: 0x000496C7
		public AppSettingsPageVM(AppSettingsPage page, PageContext context)
		{
			if (page == null)
			{
				throw new ArgumentNullException("page");
			}
			this.Page = page;
			this.Children = new List<AppSettingsPageVM>();
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			this.context = context;
		}

		// Token: 0x06001113 RID: 4371 RVA: 0x0004B508 File Offset: 0x00049708
		private AppSettingsPageVM.PageAndUIObject GetOrCreatePageAndUIObject()
		{
			object uiObj = this.context.PageUIObjectLoader.GetUIObject(this.Page);
			if (uiObj != null)
			{
				AppSettingsPageVM.PageAndUIObject result;
				if ((result = this.createdPageAndUIObject) == null)
				{
					AppSettingsPageVM.PageAndUIObject pageAndUIObject = this.createdPageAndUIObject = new AppSettingsPageVM.PageAndUIObject(this, AppSettingsPageVM.CreateUIObject(uiObj));
					result = pageAndUIObject;
				}
				return result;
			}
			foreach (AppSettingsPageVM child in this.Children)
			{
				if (!child.TreeNode.IsHidden)
				{
					return child.VisiblePageAndUIObject;
				}
			}
			if (this.Children.Count == 0)
			{
				return null;
			}
			return this.Children[0].VisiblePageAndUIObject;
		}

		// Token: 0x06001114 RID: 4372 RVA: 0x0004B5C8 File Offset: 0x000497C8
		private static object CreateUIObject(object uiObj)
		{
			if (uiObj is ScrollViewer)
			{
				return uiObj;
			}
			return new ScrollViewer
			{
				HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
				VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
				Content = uiObj
			};
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x0004B5EE File Offset: 0x000497EE
		public void ClearUICache()
		{
			this.pageAndUIObject = null;
		}

		// Token: 0x06001116 RID: 4374 RVA: 0x0004B5F7 File Offset: 0x000497F7
		public void RefreshUI()
		{
			PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
			if (propertyChanged != null)
			{
				propertyChanged(this, new PropertyChangedEventArgs("UIObject"));
			}
			base.TreeNode.RefreshUI();
		}

		// Token: 0x06001117 RID: 4375 RVA: 0x0004B620 File Offset: 0x00049820
		public IEnumerable<string> GetSearchableStrings(FrameworkElement fwElem)
		{
			if (this.searchableStrings == null)
			{
				List<string> list = new List<string>();
				foreach (string s in this.GetDataTemplateStrings(fwElem))
				{
					list.Add(UIHelpers.RemoveAccessKeys(s));
				}
				foreach (string s2 in this.Page.GetSearchStrings() ?? Array.Empty<string>())
				{
					list.Add(UIHelpers.RemoveAccessKeys(s2));
				}
				this.searchableStrings = list.ToArray();
			}
			return this.searchableStrings;
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x0004B6D0 File Offset: 0x000498D0
		private IEnumerable<string> GetDataTemplateStrings(FrameworkElement fwElem)
		{
			object obj = this.Page.GetStringsObject();
			if (obj == null)
			{
				return Array.Empty<string>();
			}
			UIElement uiElem = obj as UIElement;
			if (uiElem != null)
			{
				return AppSettingsPageVM.GetStrings(uiElem);
			}
			DataTemplateKey key = new DataTemplateKey((obj as Type) ?? obj.GetType());
			DataTemplate dt = fwElem.TryFindResource(key) as DataTemplate;
			if (dt == null)
			{
				return Array.Empty<string>();
			}
			return AppSettingsPageVM.GetStrings(dt.LoadContent());
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x0004B73A File Offset: 0x0004993A
		private static IEnumerable<string> GetStrings(DependencyObject obj)
		{
			if (obj == null)
			{
				yield break;
			}
			string objString = AppSettingsPageVM.TryGetString(obj);
			if (objString != null)
			{
				yield return objString;
			}
			foreach (object obj2 in LogicalTreeHelper.GetChildren(obj))
			{
				DependencyObject child = obj2 as DependencyObject;
				if (child != null)
				{
					foreach (string s in AppSettingsPageVM.GetStrings(child))
					{
						yield return s;
					}
					IEnumerator<string> enumerator2 = null;
				}
			}
			IEnumerator enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x0600111A RID: 4378 RVA: 0x0004B74C File Offset: 0x0004994C
		private static string TryGetString(DependencyObject obj)
		{
			GroupBox groupBox = obj as GroupBox;
			string s = ((groupBox != null) ? groupBox.Header : null) as string;
			if (s != null)
			{
				return s;
			}
			ContentControl contentControl = obj as ContentControl;
			s = (((contentControl != null) ? contentControl.Content : null) as string);
			if (s != null)
			{
				return s;
			}
			TextBlock textBlock = obj as TextBlock;
			s = ((textBlock != null) ? textBlock.Text : null);
			if (s != null)
			{
				return s;
			}
			return null;
		}

		// Token: 0x0600111B RID: 4379 RVA: 0x0004B7AC File Offset: 0x000499AC
		public override IEnumerable<TreeNodeData> CreateChildren()
		{
			return this.Children;
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x0004B7B4 File Offset: 0x000499B4
		public override void OnRefreshUI()
		{
		}

		// Token: 0x0400072E RID: 1838
		private AppSettingsPageVM.PageAndUIObject pageAndUIObject;

		// Token: 0x04000730 RID: 1840
		private readonly PageContext context;

		// Token: 0x04000731 RID: 1841
		private AppSettingsPageVM.PageAndUIObject createdPageAndUIObject;

		// Token: 0x04000732 RID: 1842
		private string[] searchableStrings;

		// Token: 0x020009A0 RID: 2464
		private sealed class PageAndUIObject
		{
			// Token: 0x170010D1 RID: 4305
			// (get) Token: 0x06003F6E RID: 16238 RVA: 0x000EF326 File Offset: 0x000ED526
			public AppSettingsPageVM Page { get; }

			// Token: 0x170010D2 RID: 4306
			// (get) Token: 0x06003F6F RID: 16239 RVA: 0x000EF32E File Offset: 0x000ED52E
			public object UIObject { get; }

			// Token: 0x06003F70 RID: 16240 RVA: 0x000EF336 File Offset: 0x000ED536
			public PageAndUIObject(AppSettingsPageVM page, object uiObject)
			{
				this.Page = page;
				this.UIObject = uiObject;
			}
		}
	}
}
