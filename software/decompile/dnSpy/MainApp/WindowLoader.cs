using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;
using dnSpy.Contracts.App;
using dnSpy.Contracts.Settings;

namespace dnSpy.MainApp
{
	// Token: 0x0200028F RID: 655
	internal sealed class WindowLoader
	{
		// Token: 0x06001752 RID: 5970 RVA: 0x0005D83D File Offset: 0x0005BA3D
		public WindowLoader(DsLoaderService dsLoaderService, ISettingsService settingsService, Lazy<IDsLoader, IDsLoaderMetadata>[] loaders)
		{
			this.dsLoaderService = dsLoaderService;
			this.settingsService = settingsService;
			this.loaders = loaders;
		}

		// Token: 0x06001753 RID: 5971 RVA: 0x0005D85C File Offset: 0x0005BA5C
		public void Initialize(IDsLoaderContentProvider content, Window window, IAppCommandLineArgs appArgs)
		{
			this.window = window;
			this.appArgs = appArgs;
			this.dsLoaderControl = new DsLoaderControl();
			this.content = content;
			this.content.SetLoadingContent(this.dsLoaderControl);
			this.window.ContentRendered += this.Window_ContentRendered;
			this.window.IsEnabled = false;
		}

		// Token: 0x06001754 RID: 5972 RVA: 0x0005D8BD File Offset: 0x0005BABD
		private void Window_ContentRendered(object sender, EventArgs e)
		{
			this.window.ContentRendered -= this.Window_ContentRendered;
			this.loaderEnumerator = this.LoadCode().GetEnumerator();
			this.StartLoadAllCodeDelay();
		}

		// Token: 0x06001755 RID: 5973 RVA: 0x0005D8ED File Offset: 0x0005BAED
		private IEnumerable<object> LoadCode()
		{
			yield return null;
			foreach (Lazy<IDsLoader, IDsLoaderMetadata> i in this.loaders)
			{
				IDsLoader o = i.Value;
				yield return null;
				foreach (object a in o.Load(this.settingsService, this.appArgs))
				{
					yield return a;
				}
				IEnumerator<object> enumerator = null;
				o = null;
			}
			Lazy<IDsLoader, IDsLoaderMetadata>[] array = null;
			yield break;
			yield break;
		}

		// Token: 0x06001756 RID: 5974 RVA: 0x0005D8FD File Offset: 0x0005BAFD
		private void StartLoadAllCodeDelay()
		{
			this.window.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(this.LoadAllCode));
		}

		// Token: 0x06001757 RID: 5975 RVA: 0x0005D920 File Offset: 0x0005BB20
		private void LoadAllCode()
		{
			Stopwatch sw = Stopwatch.StartNew();
			while (this.loaderEnumerator.MoveNext())
			{
				if (this.loaderEnumerator.Current == LoaderConstants.Delay || sw.ElapsedMilliseconds >= 40L)
				{
					this.StartLoadAllCodeDelay();
					return;
				}
			}
			this.dsLoaderControl.progressBar.IsIndeterminate = false;
			this.LoadAllCodeFinished();
		}

		// Token: 0x06001758 RID: 5976 RVA: 0x0005D97C File Offset: 0x0005BB7C
		private void LoadAllCodeFinished()
		{
			this.content.RemoveLoadingContent();
			this.window.IsEnabled = true;
			this.window.Focus();
			Lazy<IDsLoader, IDsLoaderMetadata>[] array = this.loaders;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Value.OnAppLoaded();
			}
			this.dsLoaderService.LoadAllCodeFinished();
		}

		// Token: 0x040008C9 RID: 2249
		private const int EXEC_TIME_BEFORE_DELAY_MS = 40;

		// Token: 0x040008CA RID: 2250
		private readonly DsLoaderService dsLoaderService;

		// Token: 0x040008CB RID: 2251
		private readonly ISettingsService settingsService;

		// Token: 0x040008CC RID: 2252
		private readonly Lazy<IDsLoader, IDsLoaderMetadata>[] loaders;

		// Token: 0x040008CD RID: 2253
		private Window window;

		// Token: 0x040008CE RID: 2254
		private IDsLoaderContentProvider content;

		// Token: 0x040008CF RID: 2255
		private DsLoaderControl dsLoaderControl;

		// Token: 0x040008D0 RID: 2256
		private IEnumerator<object> loaderEnumerator;

		// Token: 0x040008D1 RID: 2257
		private IAppCommandLineArgs appArgs;
	}
}
