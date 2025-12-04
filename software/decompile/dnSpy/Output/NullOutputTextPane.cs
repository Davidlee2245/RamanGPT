using System;
using System.Collections.Generic;
using dnSpy.Contracts.Output;
using dnSpy.Contracts.Text;

namespace dnSpy.Output
{
	// Token: 0x02000244 RID: 580
	internal sealed class NullOutputTextPane : IOutputTextPane, IOutputWriter, ITextColorWriter
	{
		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x0600158C RID: 5516 RVA: 0x000578A1 File Offset: 0x00055AA1
		public Guid Guid
		{
			get
			{
				return Guid.Empty;
			}
		}

		// Token: 0x0600158D RID: 5517 RVA: 0x000578A8 File Offset: 0x00055AA8
		public void Clear()
		{
		}

		// Token: 0x0600158E RID: 5518 RVA: 0x000578AA File Offset: 0x00055AAA
		public ICachedWriter CreateWriter()
		{
			return new CachedWriter(this);
		}

		// Token: 0x0600158F RID: 5519 RVA: 0x000578B2 File Offset: 0x00055AB2
		public string GetText()
		{
			return string.Empty;
		}

		// Token: 0x06001590 RID: 5520 RVA: 0x000578B9 File Offset: 0x00055AB9
		public void Write(IEnumerable<ColorAndText> text)
		{
		}

		// Token: 0x06001591 RID: 5521 RVA: 0x000578BB File Offset: 0x00055ABB
		public void Write(object color, string s)
		{
		}

		// Token: 0x06001592 RID: 5522 RVA: 0x000578BD File Offset: 0x00055ABD
		public void Write(TextColor color, string s)
		{
		}

		// Token: 0x06001593 RID: 5523 RVA: 0x000578BF File Offset: 0x00055ABF
		public void WriteLine(object color, string s)
		{
		}

		// Token: 0x06001594 RID: 5524 RVA: 0x000578C1 File Offset: 0x00055AC1
		public void WriteLine(TextColor color, string s)
		{
		}

		// Token: 0x0400080E RID: 2062
		public static readonly NullOutputTextPane Instance = new NullOutputTextPane();
	}
}
