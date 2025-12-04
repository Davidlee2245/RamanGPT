using System;
using dnSpy.Contracts.Controls;

namespace dnSpy.Output
{
	// Token: 0x02000247 RID: 583
	internal interface IOutputContent : IUIObjectProvider
	{
		// Token: 0x060015B2 RID: 5554
		void OnShow();

		// Token: 0x060015B3 RID: 5555
		void OnClose();

		// Token: 0x060015B4 RID: 5556
		void OnVisible();

		// Token: 0x060015B5 RID: 5557
		void OnHidden();

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x060015B6 RID: 5558
		double ZoomLevel { get; }
	}
}
