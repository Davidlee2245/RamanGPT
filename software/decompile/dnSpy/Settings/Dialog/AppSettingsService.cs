using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Settings.Dialog;
using dnSpy.Contracts.Text.Classification;
using dnSpy.Contracts.TreeView;
using dnSpy.Contracts.TreeView.Text;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Utilities;

namespace dnSpy.Settings.Dialog
{
	// Token: 0x020001F9 RID: 505
	[Export(typeof(IAppSettingsService))]
	internal sealed class AppSettingsService : IAppSettingsService
	{
		// Token: 0x06001121 RID: 4385 RVA: 0x0004B814 File Offset: 0x00049A14
		[ImportingConstructor]
		private AppSettingsService(IClassificationFormatMapService classificationFormatMapService, ITextElementProvider textElementProvider, IAppWindow appWindow, ITreeViewService treeViewService, ITreeViewNodeTextElementProvider treeViewNodeTextElementProvider, [ImportMany] IEnumerable<Lazy<IAppSettingsPageContainer, IAppSettingsPageContainerMetadata>> appSettingsPageContainers, [ImportMany] IEnumerable<Lazy<IAppSettingsPageProvider>> appSettingsPageProviders, [ImportMany] IEnumerable<Lazy<IAppSettingsModifiedListener, IAppSettingsModifiedListenerMetadata>> appSettingsModifiedListeners)
		{
			this.classificationFormatMap = classificationFormatMapService.GetClassificationFormatMap("UIMisc");
			this.textElementProvider = textElementProvider;
			this.appWindow = appWindow;
			this.treeViewService = treeViewService;
			this.treeViewNodeTextElementProvider = treeViewNodeTextElementProvider;
			this.appSettingsPageContainers = (from a in appSettingsPageContainers
			orderby a.Metadata.Order
			select a).ToArray<Lazy<IAppSettingsPageContainer, IAppSettingsPageContainerMetadata>>();
			this.appSettingsPageProviders = appSettingsPageProviders.ToArray<Lazy<IAppSettingsPageProvider>>();
			this.appSettingsModifiedListeners = (from a in appSettingsModifiedListeners
			orderby a.Metadata.Order
			select a).ToArray<Lazy<IAppSettingsModifiedListener, IAppSettingsModifiedListenerMetadata>>();
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x0004B8C8 File Offset: 0x00049AC8
		public void Show(Window owner)
		{
			this.Show2(null, owner);
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x0004B8E5 File Offset: 0x00049AE5
		public void Show(Guid guid, Window owner)
		{
			this.Show2(new Guid?(guid), owner);
		}

		// Token: 0x06001124 RID: 4388 RVA: 0x0004B8F4 File Offset: 0x00049AF4
		private void Show2(Guid? guid, Window owner)
		{
			if (this.showAppSettings != null)
			{
				if (guid != null)
				{
					this.showAppSettings.Select(guid.Value);
				}
				return;
			}
			try
			{
				this.showAppSettings = new ShowAppSettingsDialog(this.classificationFormatMap, this.textElementProvider, this.treeViewService, this.treeViewNodeTextElementProvider, this.appSettingsPageContainers, this.appSettingsPageProviders, this.appSettingsModifiedListeners);
				ShowAppSettingsDialog showAppSettingsDialog = this.showAppSettings;
				Guid? guid2 = guid;
				showAppSettingsDialog.Show((guid2 != null) ? guid2 : this.lastSelectedGuid, owner ?? this.appWindow.MainWindow);
				this.lastSelectedGuid = this.showAppSettings.LastSelectedGuid;
			}
			finally
			{
				ShowAppSettingsDialog showAppSettingsDialog2 = this.showAppSettings;
				if (showAppSettingsDialog2 != null)
				{
					showAppSettingsDialog2.Dispose();
				}
				this.showAppSettings = null;
			}
		}

		// Token: 0x04000735 RID: 1845
		private readonly IClassificationFormatMap classificationFormatMap;

		// Token: 0x04000736 RID: 1846
		private readonly ITextElementProvider textElementProvider;

		// Token: 0x04000737 RID: 1847
		private readonly IAppWindow appWindow;

		// Token: 0x04000738 RID: 1848
		private readonly ITreeViewService treeViewService;

		// Token: 0x04000739 RID: 1849
		private readonly ITreeViewNodeTextElementProvider treeViewNodeTextElementProvider;

		// Token: 0x0400073A RID: 1850
		private readonly Lazy<IAppSettingsPageContainer, IAppSettingsPageContainerMetadata>[] appSettingsPageContainers;

		// Token: 0x0400073B RID: 1851
		private readonly Lazy<IAppSettingsPageProvider>[] appSettingsPageProviders;

		// Token: 0x0400073C RID: 1852
		private readonly Lazy<IAppSettingsModifiedListener, IAppSettingsModifiedListenerMetadata>[] appSettingsModifiedListeners;

		// Token: 0x0400073D RID: 1853
		private Guid? lastSelectedGuid;

		// Token: 0x0400073E RID: 1854
		private ShowAppSettingsDialog showAppSettings;

		// Token: 0x0400073F RID: 1855
		[Export]
		[Name("OptionsDialogText")]
		[BaseDefinition("text")]
		private static readonly ContentTypeDefinition OptionsDialogTextContentTypeDefinition;
	}
}
