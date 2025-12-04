using System;
using dnSpy.Contracts.MVVM;

namespace dnSpy.Hex.Commands
{
	// Token: 0x020004D2 RID: 1234
	internal sealed class GoToMetadataKindVM : ViewModelBase
	{
		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x06002813 RID: 10259 RVA: 0x000A724B File Offset: 0x000A544B
		public GoToMetadataKind Kind { get; }

		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x06002814 RID: 10260 RVA: 0x000A7253 File Offset: 0x000A5453
		public string Text { get; }

		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x06002815 RID: 10261 RVA: 0x000A725B File Offset: 0x000A545B
		public string InputGestureText { get; }

		// Token: 0x06002816 RID: 10262 RVA: 0x000A7263 File Offset: 0x000A5463
		public GoToMetadataKindVM(GoToMetadataKind kind, string text, string inputGestureText)
		{
			this.Kind = kind;
			this.Text = text;
			this.InputGestureText = inputGestureText;
		}
	}
}
