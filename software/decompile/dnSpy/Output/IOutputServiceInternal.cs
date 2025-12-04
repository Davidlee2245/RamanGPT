using System;
using System.Windows;
using dnSpy.Contracts.Output;

namespace dnSpy.Output
{
	// Token: 0x0200024A RID: 586
	internal interface IOutputServiceInternal : IOutputService
	{
		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x060015D0 RID: 5584
		IInputElement FocusedElement { get; }

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x060015D1 RID: 5585
		bool CanCopy { get; }

		// Token: 0x060015D2 RID: 5586
		void Copy();

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x060015D3 RID: 5587
		bool CanClearAll { get; }

		// Token: 0x060015D4 RID: 5588
		void ClearAll();

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x060015D5 RID: 5589
		bool CanSaveText { get; }

		// Token: 0x060015D6 RID: 5590
		void SaveText();

		// Token: 0x060015D7 RID: 5591
		OutputBufferVM SelectLog(int index);

		// Token: 0x060015D8 RID: 5592
		bool CanSelectLog(int index);

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x060015D9 RID: 5593
		// (set) Token: 0x060015DA RID: 5594
		bool WordWrap { get; set; }

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x060015DB RID: 5595
		// (set) Token: 0x060015DC RID: 5596
		bool ShowLineNumbers { get; set; }

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x060015DD RID: 5597
		// (set) Token: 0x060015DE RID: 5598
		bool ShowTimestamps { get; set; }

		// Token: 0x1700072C RID: 1836
		// (get) Token: 0x060015DF RID: 5599
		OutputBufferVM SelectedOutputBufferVM { get; }

		// Token: 0x1700072D RID: 1837
		// (get) Token: 0x060015E0 RID: 5600
		double ZoomLevel { get; }
	}
}
