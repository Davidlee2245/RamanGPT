using System;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using dnSpy.Contracts.App;
using dnSpy.Controls;

namespace dnSpy.MainApp
{
	// Token: 0x0200027E RID: 638
	[Export]
	internal sealed class AppStatusBar : IAppStatusBar, IStackedContentChild
	{
		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x060016F7 RID: 5879 RVA: 0x0005C75D File Offset: 0x0005A95D
		public object UIObject
		{
			get
			{
				return this.statusBar;
			}
		}

		// Token: 0x060016F8 RID: 5880 RVA: 0x0005C768 File Offset: 0x0005A968
		public AppStatusBar()
		{
			this.statusBar = new StatusBar
			{
				Visibility = Visibility.Collapsed
			};
			this.textBlock = new TextBlock();
			this.statusBar.Items.Add(new StatusBarItem
			{
				Content = this.textBlock
			});
		}

		// Token: 0x060016F9 RID: 5881 RVA: 0x0005C7BA File Offset: 0x0005A9BA
		public void Close()
		{
			this.openCounter--;
			if (this.openCounter == 0)
			{
				this.statusBar.Visibility = Visibility.Collapsed;
			}
		}

		// Token: 0x060016FA RID: 5882 RVA: 0x0005C7DE File Offset: 0x0005A9DE
		public void Open()
		{
			this.openCounter++;
			if (this.openCounter == 1)
			{
				this.textBlock.Text = string.Empty;
				this.statusBar.Visibility = Visibility.Visible;
			}
		}

		// Token: 0x060016FB RID: 5883 RVA: 0x0005C813 File Offset: 0x0005AA13
		public void Show(string text)
		{
			TextBlock textBlock = this.textBlock;
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			textBlock.Text = text;
		}

		// Token: 0x0400089A RID: 2202
		private int openCounter;

		// Token: 0x0400089B RID: 2203
		private readonly StatusBar statusBar;

		// Token: 0x0400089C RID: 2204
		private readonly TextBlock textBlock;
	}
}
