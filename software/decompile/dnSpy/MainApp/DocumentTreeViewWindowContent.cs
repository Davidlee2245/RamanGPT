using System;
using System.Windows;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.ToolWindows;
using dnSpy.Contracts.ToolWindows.App;
using dnSpy.Contracts.TreeView;
using dnSpy.Properties;

namespace dnSpy.MainApp
{
	// Token: 0x02000287 RID: 647
	internal sealed class DocumentTreeViewWindowContent : ToolWindowContent, IFocusable
	{
		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06001733 RID: 5939 RVA: 0x0005D473 File Offset: 0x0005B673
		public override IInputElement FocusedElement
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x06001734 RID: 5940 RVA: 0x0005D476 File Offset: 0x0005B676
		public override FrameworkElement ZoomElement
		{
			get
			{
				return this.treeView.UIObject;
			}
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x06001735 RID: 5941 RVA: 0x0005D483 File Offset: 0x0005B683
		public override Guid Guid
		{
			get
			{
				return DocumentTreeViewWindowContent.THE_GUID;
			}
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x06001736 RID: 5942 RVA: 0x0005D48A File Offset: 0x0005B68A
		public override string Title
		{
			get
			{
				return dnSpy_Resources.AssemblyExplorerTitle;
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x06001737 RID: 5943 RVA: 0x0005D491 File Offset: 0x0005B691
		public override object UIObject
		{
			get
			{
				return this.treeView.UIObject;
			}
		}

		// Token: 0x17000796 RID: 1942
		// (get) Token: 0x06001738 RID: 5944 RVA: 0x0005D49E File Offset: 0x0005B69E
		public bool CanFocus
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001739 RID: 5945 RVA: 0x0005D4A4 File Offset: 0x0005B6A4
		public DocumentTreeViewWindowContent(ITreeView treeView)
		{
			this.treeView = treeView;
			treeView.UIObject.Padding = new Thickness(0.0, 2.0, 0.0, 0.0);
		}

		// Token: 0x0600173A RID: 5946 RVA: 0x0005D4F2 File Offset: 0x0005B6F2
		public void Focus()
		{
			this.treeView.Focus();
		}

		// Token: 0x040008BC RID: 2236
		public static readonly Guid THE_GUID = new Guid("5495EE9F-1EF2-45F3-A320-22A89BFDF731");

		// Token: 0x040008BD RID: 2237
		public const AppToolWindowLocation DEFAULT_LOCATION = AppToolWindowLocation.DefaultVertical;

		// Token: 0x040008BE RID: 2238
		private readonly ITreeView treeView;
	}
}
