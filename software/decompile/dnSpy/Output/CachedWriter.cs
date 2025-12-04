using System;
using System.Collections.Generic;
using dnSpy.Contracts.Output;
using dnSpy.Contracts.Text;

namespace dnSpy.Output
{
	// Token: 0x02000238 RID: 568
	internal sealed class CachedWriter : ICachedWriter, IOutputWriter, ITextColorWriter, IDisposable
	{
		// Token: 0x06001565 RID: 5477 RVA: 0x000575F9 File Offset: 0x000557F9
		public CachedWriter(IOutputWriter owner)
		{
			this.owner = owner;
			this.cachedList = new List<ColorAndText>();
		}

		// Token: 0x06001566 RID: 5478 RVA: 0x00057613 File Offset: 0x00055813
		public void Dispose()
		{
			this.Flush();
		}

		// Token: 0x06001567 RID: 5479 RVA: 0x0005761B File Offset: 0x0005581B
		public void Write(IEnumerable<ColorAndText> text)
		{
			this.cachedList.AddRange(text);
		}

		// Token: 0x06001568 RID: 5480 RVA: 0x00057629 File Offset: 0x00055829
		public void Write(object color, string text)
		{
			this.cachedList.Add(new ColorAndText(color, text ?? string.Empty));
		}

		// Token: 0x06001569 RID: 5481 RVA: 0x00057646 File Offset: 0x00055846
		public void Write(TextColor color, string text)
		{
			this.cachedList.Add(new ColorAndText(color, text ?? string.Empty));
		}

		// Token: 0x0600156A RID: 5482 RVA: 0x00057663 File Offset: 0x00055863
		public void WriteLine(TextColor color, string text)
		{
			this.WriteLine(color.Box(), text);
		}

		// Token: 0x0600156B RID: 5483 RVA: 0x00057672 File Offset: 0x00055872
		public void Flush()
		{
			this.owner.Write(this.cachedList);
			this.cachedList.Clear();
		}

		// Token: 0x0600156C RID: 5484 RVA: 0x00057690 File Offset: 0x00055890
		public void WriteLine(object color, string text)
		{
			this.Write(color, text);
			this.Write(color, Environment.NewLine);
		}

		// Token: 0x04000801 RID: 2049
		private readonly List<ColorAndText> cachedList;

		// Token: 0x04000802 RID: 2050
		private readonly IOutputWriter owner;
	}
}
