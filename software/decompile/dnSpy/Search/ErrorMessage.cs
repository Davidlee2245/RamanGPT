using System;

namespace dnSpy.Search
{
	// Token: 0x0200022A RID: 554
	internal sealed class ErrorMessage
	{
		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06001264 RID: 4708 RVA: 0x000530AE File Offset: 0x000512AE
		public string Text
		{
			get
			{
				return this.msg;
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06001265 RID: 4709 RVA: 0x000530B6 File Offset: 0x000512B6
		public object Color
		{
			get
			{
				return this.color;
			}
		}

		// Token: 0x06001266 RID: 4710 RVA: 0x000530BE File Offset: 0x000512BE
		public ErrorMessage(string msg, object color)
		{
			this.msg = msg;
			this.color = color;
		}

		// Token: 0x040007C5 RID: 1989
		private readonly string msg;

		// Token: 0x040007C6 RID: 1990
		private readonly object color;
	}
}
