using System;
using System.Windows;
using dnSpy.Contracts.App;

namespace dnSpy.MainApp
{
	// Token: 0x0200028C RID: 652
	internal interface IDsLoaderService
	{
		// Token: 0x06001746 RID: 5958
		void Initialize(IDsLoaderContentProvider content, Window window, IAppCommandLineArgs args);

		// Token: 0x06001747 RID: 5959
		void Save();

		// Token: 0x14000060 RID: 96
		// (add) Token: 0x06001748 RID: 5960
		// (remove) Token: 0x06001749 RID: 5961
		event EventHandler OnAppLoaded;
	}
}
