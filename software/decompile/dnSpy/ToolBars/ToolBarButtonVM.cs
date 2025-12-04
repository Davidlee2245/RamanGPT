using System;
using System.Windows;
using System.Windows.Input;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.MVVM;

namespace dnSpy.ToolBars
{
	// Token: 0x02000016 RID: 22
	internal sealed class ToolBarButtonVM : ViewModelBase
	{
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x000043F7 File Offset: 0x000025F7
		public ICommand Command { get; }

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x000043FF File Offset: 0x000025FF
		public IInputElement CommandTarget { get; }

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00004407 File Offset: 0x00002607
		public string Header { get; }

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x0000440F File Offset: 0x0000260F
		public bool HasHeader
		{
			get
			{
				return !string.IsNullOrEmpty(this.Header);
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x0000441F File Offset: 0x0000261F
		public string ToolTip { get; }

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x00004427 File Offset: 0x00002627
		public ImageReference ImageReference { get; }

		// Token: 0x060000F9 RID: 249 RVA: 0x00004430 File Offset: 0x00002630
		public ToolBarButtonVM(ICommand command, IInputElement commandTarget, string header, string toolTip, ImageReference? imageReference)
		{
			this.Command = command;
			this.CommandTarget = commandTarget;
			this.Header = (string.IsNullOrEmpty(header) ? null : header);
			this.ToolTip = (string.IsNullOrEmpty(toolTip) ? null : toolTip);
			this.ImageReference = imageReference.GetValueOrDefault();
		}
	}
}
