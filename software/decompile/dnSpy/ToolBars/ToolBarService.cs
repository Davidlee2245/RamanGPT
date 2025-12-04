using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using dnSpy.Contracts.Command;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.MVVM;
using dnSpy.Contracts.Resources;
using dnSpy.Contracts.ToolBars;
using dnSpy.Images;
using dnSpy.Menus;

namespace dnSpy.ToolBars
{
	// Token: 0x0200001C RID: 28
	[Export(typeof(IToolBarService))]
	internal sealed class ToolBarService : IToolBarService
	{
		// Token: 0x06000106 RID: 262 RVA: 0x0000450F File Offset: 0x0000270F
		[ImportingConstructor]
		private ToolBarService([ImportMany] IEnumerable<Lazy<IToolBarButton, IToolBarButtonMetadata>> tbButtonMef, [ImportMany] IEnumerable<Lazy<IToolBarObject, IToolBarObjectMetadata>> tbObjectMef)
		{
			this.tbButtonMef = tbButtonMef;
			this.tbObjectMef = tbObjectMef;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00004528 File Offset: 0x00002728
		private void InitializeToolBarItems()
		{
			if (this.guidToGroups != null)
			{
				return;
			}
			Dictionary<Guid, Dictionary<string, ToolBarItemGroupMD>> dict = new Dictionary<Guid, Dictionary<string, ToolBarItemGroupMD>>();
			foreach (ToolBarItemMD md in this.GetToolBarItemMDs())
			{
				Guid ownerGuid;
				double groupOrder;
				string groupName;
				if (Guid.TryParse(md.Metadata.OwnerGuid ?? "DCDABF16-B5AF-484F-92FD-E852918BF367", out ownerGuid) && !string.IsNullOrEmpty(md.Metadata.Group) && MenuService.ParseGroup(md.Metadata.Group, out groupOrder, out groupName))
				{
					Dictionary<string, ToolBarItemGroupMD> groupDict;
					if (!dict.TryGetValue(ownerGuid, out groupDict))
					{
						dict.Add(ownerGuid, groupDict = new Dictionary<string, ToolBarItemGroupMD>());
					}
					ToolBarItemGroupMD mdGroup;
					if (!groupDict.TryGetValue(groupName, out mdGroup))
					{
						groupDict.Add(groupName, mdGroup = new ToolBarItemGroupMD(groupOrder));
					}
					mdGroup.Items.Add(md);
				}
			}
			this.guidToGroups = new Dictionary<Guid, List<ToolBarItemGroupMD>>();
			foreach (KeyValuePair<Guid, Dictionary<string, ToolBarItemGroupMD>> kv in dict)
			{
				List<ToolBarItemGroupMD> groups = new List<ToolBarItemGroupMD>(from a in kv.Value
				select a.Value into a
				orderby a.Order
				select a);
				foreach (ToolBarItemGroupMD toolBarItemGroupMD in groups)
				{
					toolBarItemGroupMD.Items.Sort((ToolBarItemMD a, ToolBarItemMD b) => a.Metadata.Order.CompareTo(b.Metadata.Order));
				}
				this.guidToGroups.Add(kv.Key, groups);
			}
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00004728 File Offset: 0x00002928
		private IEnumerable<ToolBarItemMD> GetToolBarItemMDs()
		{
			foreach (Lazy<IToolBarButton, IToolBarButtonMetadata> i in this.tbButtonMef)
			{
				yield return new ToolBarButtonMD(i);
			}
			IEnumerator<Lazy<IToolBarButton, IToolBarButtonMetadata>> enumerator = null;
			foreach (Lazy<IToolBarObject, IToolBarObjectMetadata> j in this.tbObjectMef)
			{
				yield return new ToolBarObjectMD(j);
			}
			IEnumerator<Lazy<IToolBarObject, IToolBarObjectMetadata>> enumerator2 = null;
			yield break;
			yield break;
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00004738 File Offset: 0x00002938
		public ToolBar InitializeToolBar(ToolBar toolBar, Guid toolBarGuid, IInputElement commandTarget)
		{
			this.InitializeToolBarItems();
			if (toolBar == null)
			{
				toolBar = new ToolBar();
				toolBar.FocusVisualStyle = null;
			}
			toolBar.Items.Clear();
			List<ToolBarItemGroupMD> groups;
			if (this.guidToGroups.TryGetValue(toolBarGuid, out groups))
			{
				ToolBarItemContext ctx = new ToolBarItemContext(toolBarGuid);
				List<ToolBarItemMD> items = new List<ToolBarItemMD>();
				bool needSeparator = false;
				foreach (ToolBarItemGroupMD toolBarItemGroupMD in groups)
				{
					items.Clear();
					foreach (ToolBarItemMD item in toolBarItemGroupMD.Items)
					{
						if (item.ToolBarItem.IsVisible(ctx))
						{
							items.Add(item);
						}
					}
					if (items.Count != 0)
					{
						if (needSeparator)
						{
							toolBar.Items.Add(new Separator());
						}
						needSeparator = true;
						foreach (ToolBarItemMD item2 in items)
						{
							object obj = this.Create(item2, ctx, commandTarget);
							if (obj != null)
							{
								toolBar.Items.Add(obj);
							}
						}
					}
				}
			}
			CommandManager.InvalidateRequerySuggested();
			return toolBar;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x0000489C File Offset: 0x00002A9C
		private object Create(ToolBarItemMD md, IToolBarItemContext ctx, IInputElement commandTarget)
		{
			ToolBarButtonMD mdButton = md as ToolBarButtonMD;
			if (mdButton != null)
			{
				return this.Create(mdButton, ctx, commandTarget);
			}
			ToolBarObjectMD mdObj = md as ToolBarObjectMD;
			if (mdObj != null)
			{
				return this.Create(mdObj, ctx, commandTarget);
			}
			return null;
		}

		// Token: 0x0600010B RID: 267 RVA: 0x000048D4 File Offset: 0x00002AD4
		private object Create(ToolBarButtonMD md, IToolBarItemContext ctx, IInputElement commandTarget)
		{
			IToolBarButton item = (IToolBarButton)md.ToolBarItem;
			IToolBarButtonMetadata md2 = (IToolBarButtonMetadata)md.Metadata;
			ICommandHolder cmdHolder = item as ICommandHolder;
			ICommand command2;
			if (cmdHolder == null)
			{
				ICommand command = new RelayCommand(delegate(object a)
				{
					item.Execute(ctx);
				}, (object a) => item.IsEnabled(ctx));
				command2 = command;
			}
			else
			{
				command2 = cmdHolder.Command;
			}
			ICommand cmd = command2;
			string header = ResourceHelper.GetStringOrNull(item, md2.Header);
			string icon = md2.Icon;
			string toolTip = ResourceHelper.GetStringOrNull(item, md2.ToolTip);
			header = (item.GetHeader(ctx) ?? header);
			toolTip = (item.GetToolTip(ctx) ?? toolTip);
			ImageReference imgRef = item.GetIcon(ctx) ?? ImageReferenceHelper.GetImageReference(item, icon).GetValueOrDefault();
			IToolBarToggleButton toggleButtonCmd = item as IToolBarToggleButton;
			if (toggleButtonCmd != null)
			{
				return this.CreateToggleButton(toggleButtonCmd.GetBinding(ctx), cmd, commandTarget, header, toolTip, imgRef);
			}
			return new ToolBarButtonVM(cmd, commandTarget, header, toolTip, new ImageReference?(imgRef));
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00004A20 File Offset: 0x00002C20
		private object CreateToggleButton(Binding binding, ICommand command, IInputElement commandTarget, string header, string toolTip, ImageReference imgRef)
		{
			StackPanel sp = new StackPanel();
			sp.Orientation = Orientation.Horizontal;
			if (!imgRef.IsDefault)
			{
				sp.Children.Add(new DsImage
				{
					ImageReference = imgRef
				});
			}
			if (!string.IsNullOrEmpty(header))
			{
				sp.Children.Add(new TextBlock
				{
					Text = header,
					Margin = new Thickness(5.0, 0.0, 5.0, 0.0)
				});
			}
			CheckBox checkBox = new CheckBox
			{
				Content = sp
			};
			if (binding != null)
			{
				checkBox.SetBinding(ToggleButton.IsCheckedProperty, binding);
			}
			if (!string.IsNullOrEmpty(toolTip))
			{
				checkBox.ToolTip = toolTip;
			}
			checkBox.FocusVisualStyle = null;
			return checkBox;
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00004AE3 File Offset: 0x00002CE3
		private object Create(ToolBarObjectMD md, IToolBarItemContext ctx, IInputElement commandTarget)
		{
			return ((IToolBarObject)md.ToolBarItem).GetUIObject(ctx, commandTarget);
		}

		// Token: 0x04000039 RID: 57
		private Dictionary<Guid, List<ToolBarItemGroupMD>> guidToGroups;

		// Token: 0x0400003A RID: 58
		private readonly IEnumerable<Lazy<IToolBarButton, IToolBarButtonMetadata>> tbButtonMef;

		// Token: 0x0400003B RID: 59
		private readonly IEnumerable<Lazy<IToolBarObject, IToolBarObjectMetadata>> tbObjectMef;
	}
}
