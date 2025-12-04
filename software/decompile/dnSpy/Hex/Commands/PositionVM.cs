using System;
using dnSpy.Contracts.MVVM;

namespace dnSpy.Hex.Commands
{
	// Token: 0x020004D5 RID: 1237
	internal sealed class PositionVM : ViewModelBase
	{
		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x0600282F RID: 10287 RVA: 0x000A75D5 File Offset: 0x000A57D5
		public PositionKind Kind { get; }

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x06002830 RID: 10288 RVA: 0x000A75DD File Offset: 0x000A57DD
		public string Text { get; }

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x06002831 RID: 10289 RVA: 0x000A75E5 File Offset: 0x000A57E5
		public string InputGestureText { get; }

		// Token: 0x06002832 RID: 10290 RVA: 0x000A75ED File Offset: 0x000A57ED
		public PositionVM(PositionKind kind, string text, string inputGestureText)
		{
			this.Kind = kind;
			this.Text = text;
			this.InputGestureText = inputGestureText;
		}
	}
}
