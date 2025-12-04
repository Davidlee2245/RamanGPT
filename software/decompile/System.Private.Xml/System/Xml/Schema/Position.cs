using System;

namespace System.Xml.Schema
{
	// Token: 0x020002C4 RID: 708
	internal struct Position
	{
		// Token: 0x06001DDF RID: 7647 RVA: 0x001093DC File Offset: 0x00107FDC
		public Position(int symbol, object particle)
		{
			this.symbol = symbol;
			this.particle = particle;
		}

		// Token: 0x04000FF3 RID: 4083
		public int symbol;

		// Token: 0x04000FF4 RID: 4084
		public object particle;
	}
}
