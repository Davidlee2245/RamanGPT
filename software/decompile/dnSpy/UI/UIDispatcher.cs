using System;
using System.ComponentModel.Composition;
using System.Windows.Threading;
using dnSpy.Contracts.App;

namespace dnSpy.UI
{
	// Token: 0x02000007 RID: 7
	[Export(typeof(UIDispatcher))]
	internal sealed class UIDispatcher
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002223 File Offset: 0x00000423
		public Dispatcher Dispatcher { get; }

		// Token: 0x0600000E RID: 14 RVA: 0x0000222B File Offset: 0x0000042B
		[ImportingConstructor]
		private UIDispatcher(IAppWindow appWindow)
		{
			this.Dispatcher = appWindow.MainWindow.Dispatcher;
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002244 File Offset: 0x00000444
		public void VerifyAccess()
		{
			this.Dispatcher.VerifyAccess();
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002251 File Offset: 0x00000451
		public bool CheckAccess()
		{
			return this.Dispatcher.CheckAccess();
		}

		// Token: 0x06000011 RID: 17 RVA: 0x0000225E File Offset: 0x0000045E
		public void UI(Action callback)
		{
			this.Dispatcher.BeginInvoke(DispatcherPriority.Send, callback);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x0000226F File Offset: 0x0000046F
		public void UIBackground(Action callback)
		{
			this.Dispatcher.BeginInvoke(DispatcherPriority.Background, callback);
		}
	}
}
