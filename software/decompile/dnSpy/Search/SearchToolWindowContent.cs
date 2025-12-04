using System;
using System.Windows;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.ToolWindows;
using dnSpy.Contracts.ToolWindows.App;
using dnSpy.Properties;

namespace dnSpy.Search
{
	// Token: 0x02000233 RID: 563
	internal sealed class SearchToolWindowContent : ToolWindowContent, IFocusable
	{
		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x060012C0 RID: 4800 RVA: 0x00053C12 File Offset: 0x00051E12
		public override IInputElement FocusedElement
		{
			get
			{
				return this.searchService.Value.FocusedElement;
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x060012C1 RID: 4801 RVA: 0x00053C24 File Offset: 0x00051E24
		public override FrameworkElement ZoomElement
		{
			get
			{
				return this.searchService.Value.ZoomElement;
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x060012C2 RID: 4802 RVA: 0x00053C36 File Offset: 0x00051E36
		public override Guid Guid
		{
			get
			{
				return SearchToolWindowContent.THE_GUID;
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x060012C3 RID: 4803 RVA: 0x00053C3D File Offset: 0x00051E3D
		public override string Title
		{
			get
			{
				return dnSpy_Resources.SearchWindow_Title;
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x060012C4 RID: 4804 RVA: 0x00053C44 File Offset: 0x00051E44
		public override object UIObject
		{
			get
			{
				return this.searchService.Value.UIObject;
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x060012C5 RID: 4805 RVA: 0x00053C56 File Offset: 0x00051E56
		public bool CanFocus
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060012C6 RID: 4806 RVA: 0x00053C59 File Offset: 0x00051E59
		public SearchToolWindowContent(Lazy<ISearchService> searchService)
		{
			this.searchService = searchService;
		}

		// Token: 0x060012C7 RID: 4807 RVA: 0x00053C68 File Offset: 0x00051E68
		public override void OnVisibilityChanged(ToolWindowContentVisibilityEvent visEvent)
		{
			if (visEvent == ToolWindowContentVisibilityEvent.Removed)
			{
				this.searchService.Value.OnClose();
				return;
			}
			if (visEvent == ToolWindowContentVisibilityEvent.Added)
			{
				this.searchService.Value.OnShow();
			}
		}

		// Token: 0x060012C8 RID: 4808 RVA: 0x00053C92 File Offset: 0x00051E92
		public void Focus()
		{
			this.searchService.Value.Focus();
		}

		// Token: 0x040007DC RID: 2012
		public static readonly Guid THE_GUID = new Guid("8E359BE0-C8CD-4CA7-B228-8C836219AF85");

		// Token: 0x040007DD RID: 2013
		public const AppToolWindowLocation DEFAULT_LOCATION = AppToolWindowLocation.DefaultHorizontal;

		// Token: 0x040007DE RID: 2014
		private readonly Lazy<ISearchService> searchService;
	}
}
