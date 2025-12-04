using System;
using System.Windows;
using dnSpy.Contracts.Controls;
using dnSpy.Contracts.ToolWindows;
using dnSpy.Contracts.ToolWindows.App;
using dnSpy.Properties;

namespace dnSpy.Output
{
	// Token: 0x02000250 RID: 592
	internal sealed class OutputToolWindowContent : ToolWindowContent, IZoomable
	{
		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06001617 RID: 5655 RVA: 0x00058A62 File Offset: 0x00056C62
		public override IInputElement FocusedElement
		{
			get
			{
				return this.outputContent.Value.FocusedElement;
			}
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06001618 RID: 5656 RVA: 0x00058A74 File Offset: 0x00056C74
		public override FrameworkElement ZoomElement
		{
			get
			{
				return this.outputContent.Value.ZoomElement;
			}
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06001619 RID: 5657 RVA: 0x00058A86 File Offset: 0x00056C86
		public override Guid Guid
		{
			get
			{
				return OutputToolWindowContent.THE_GUID;
			}
		}

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x0600161A RID: 5658 RVA: 0x00058A8D File Offset: 0x00056C8D
		public override string Title
		{
			get
			{
				return dnSpy_Resources.Window_Output;
			}
		}

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x0600161B RID: 5659 RVA: 0x00058A94 File Offset: 0x00056C94
		public override object UIObject
		{
			get
			{
				return this.outputContent.Value.UIObject;
			}
		}

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x0600161C RID: 5660 RVA: 0x00058AA6 File Offset: 0x00056CA6
		double IZoomable.ZoomValue
		{
			get
			{
				return this.outputContent.Value.ZoomLevel / 100.0;
			}
		}

		// Token: 0x0600161D RID: 5661 RVA: 0x00058AC2 File Offset: 0x00056CC2
		public OutputToolWindowContent(Lazy<IOutputContent> outputContent)
		{
			this.outputContent = outputContent;
		}

		// Token: 0x0600161E RID: 5662 RVA: 0x00058AD4 File Offset: 0x00056CD4
		public override void OnVisibilityChanged(ToolWindowContentVisibilityEvent visEvent)
		{
			switch (visEvent)
			{
			case ToolWindowContentVisibilityEvent.Added:
				this.outputContent.Value.OnShow();
				return;
			case ToolWindowContentVisibilityEvent.Removed:
				this.outputContent.Value.OnClose();
				return;
			case ToolWindowContentVisibilityEvent.Visible:
				this.outputContent.Value.OnVisible();
				return;
			case ToolWindowContentVisibilityEvent.Hidden:
				this.outputContent.Value.OnHidden();
				return;
			default:
				return;
			}
		}

		// Token: 0x0400082F RID: 2095
		public static readonly Guid THE_GUID = new Guid("90A45E97-727E-4F31-8692-06E19218D99A");

		// Token: 0x04000830 RID: 2096
		public const AppToolWindowLocation DEFAULT_LOCATION = AppToolWindowLocation.DefaultHorizontal;

		// Token: 0x04000831 RID: 2097
		private readonly Lazy<IOutputContent> outputContent;
	}
}
