using System;
using System.Globalization;

namespace System.Xml
{
	// Token: 0x02000079 RID: 121
	internal struct BinXmlSqlMoney
	{
		// Token: 0x06000845 RID: 2117 RVA: 0x00084BC8 File Offset: 0x000837C8
		public BinXmlSqlMoney(int v)
		{
			this._data = (long)v;
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x00084BD2 File Offset: 0x000837D2
		public BinXmlSqlMoney(long v)
		{
			this._data = v;
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x00084BDC File Offset: 0x000837DC
		public decimal ToDecimal()
		{
			bool isNegative;
			ulong num;
			if (this._data < 0L)
			{
				isNegative = true;
				num = (ulong)(-(ulong)this._data);
			}
			else
			{
				isNegative = false;
				num = (ulong)this._data;
			}
			return new decimal((int)num, (int)(num >> 32), 0, isNegative, 4);
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x00084C18 File Offset: 0x00083818
		public override string ToString()
		{
			return this.ToDecimal().ToString("#0.00##", CultureInfo.InvariantCulture);
		}

		// Token: 0x04000222 RID: 546
		private readonly long _data;
	}
}
