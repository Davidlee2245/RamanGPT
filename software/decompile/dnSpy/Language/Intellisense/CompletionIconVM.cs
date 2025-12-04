using System;

namespace dnSpy.Language.Intellisense
{
	// Token: 0x020002D1 RID: 721
	internal sealed class CompletionIconVM
	{
		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x060018AC RID: 6316 RVA: 0x00061B7B File Offset: 0x0005FD7B
		public object ImageUIObject { get; }

		// Token: 0x060018AD RID: 6317 RVA: 0x00061B83 File Offset: 0x0005FD83
		public CompletionIconVM(object imageUIObject)
		{
			this.ImageUIObject = imageUIObject;
		}
	}
}
