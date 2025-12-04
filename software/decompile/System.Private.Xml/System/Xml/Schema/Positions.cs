using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020002C5 RID: 709
	internal class Positions
	{
		// Token: 0x06001DE0 RID: 7648 RVA: 0x001093EC File Offset: 0x00107FEC
		public int Add(int symbol, object particle)
		{
			return this._positions.Add(new Position(symbol, particle));
		}

		// Token: 0x1700090E RID: 2318
		public Position this[int pos]
		{
			get
			{
				return (Position)this._positions[pos];
			}
		}

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x06001DE2 RID: 7650 RVA: 0x00109418 File Offset: 0x00108018
		public int Count
		{
			get
			{
				return this._positions.Count;
			}
		}

		// Token: 0x04000FF5 RID: 4085
		private readonly ArrayList _positions = new ArrayList();
	}
}
