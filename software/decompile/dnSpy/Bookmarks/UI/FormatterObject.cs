using System;

namespace dnSpy.Bookmarks.UI
{
	// Token: 0x020006DB RID: 1755
	internal sealed class FormatterObject<TVM> where TVM : class
	{
		// Token: 0x17000E56 RID: 3670
		// (get) Token: 0x060034E1 RID: 13537 RVA: 0x000D3A50 File Offset: 0x000D1C50
		public TVM VM { get; }

		// Token: 0x17000E57 RID: 3671
		// (get) Token: 0x060034E2 RID: 13538 RVA: 0x000D3A58 File Offset: 0x000D1C58
		public string Tag { get; }

		// Token: 0x060034E3 RID: 13539 RVA: 0x000D3A60 File Offset: 0x000D1C60
		public FormatterObject(TVM vm, string tag)
		{
			if (vm == null)
			{
				throw new ArgumentNullException("vm");
			}
			this.VM = vm;
			if (tag == null)
			{
				throw new ArgumentNullException("tag");
			}
			this.Tag = tag;
		}
	}
}
