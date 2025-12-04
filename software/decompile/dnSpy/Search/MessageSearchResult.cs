using System;

namespace dnSpy.Search
{
	// Token: 0x0200022B RID: 555
	internal sealed class MessageSearchResult : SearchResult
	{
		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06001267 RID: 4711 RVA: 0x000530D4 File Offset: 0x000512D4
		public int Order
		{
			get
			{
				return this.order;
			}
		}

		// Token: 0x06001268 RID: 4712 RVA: 0x000530DC File Offset: 0x000512DC
		public MessageSearchResult(string msg, object color, bool first)
		{
			this.msg = msg;
			base.NameObject = new ErrorMessage(msg, color);
			this.order = (first ? int.MinValue : int.MaxValue);
		}

		// Token: 0x06001269 RID: 4713 RVA: 0x0005310D File Offset: 0x0005130D
		public override string ToString()
		{
			return this.msg;
		}

		// Token: 0x040007C7 RID: 1991
		private readonly string msg;

		// Token: 0x040007C8 RID: 1992
		private readonly int order;
	}
}
