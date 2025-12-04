using System;
using dnSpy.Contracts.MVVM;

namespace dnSpy.Hex.Commands
{
	// Token: 0x020004E7 RID: 1255
	internal sealed class PositionLengthVM : ViewModelBase
	{
		// Token: 0x17000B93 RID: 2963
		// (get) Token: 0x060028B0 RID: 10416 RVA: 0x000A93F5 File Offset: 0x000A75F5
		public SelectPositionLengthKind Kind { get; }

		// Token: 0x17000B94 RID: 2964
		// (get) Token: 0x060028B1 RID: 10417 RVA: 0x000A93FD File Offset: 0x000A75FD
		public string Text { get; }

		// Token: 0x17000B95 RID: 2965
		// (get) Token: 0x060028B2 RID: 10418 RVA: 0x000A9405 File Offset: 0x000A7605
		public string InputGestureText { get; }

		// Token: 0x060028B3 RID: 10419 RVA: 0x000A940D File Offset: 0x000A760D
		public PositionLengthVM(SelectPositionLengthKind kind, string text, string inputGestureText)
		{
			this.Kind = kind;
			this.Text = text;
			this.InputGestureText = inputGestureText;
		}
	}
}
