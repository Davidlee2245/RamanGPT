using System;

namespace System.Xml.Xsl.Qil
{
	// Token: 0x0200053A RID: 1338
	internal class QilLiteral : QilNode
	{
		// Token: 0x0600351E RID: 13598 RVA: 0x00178B89 File Offset: 0x00177789
		public QilLiteral(QilNodeType nodeType, object value) : base(nodeType)
		{
			this.Value = value;
		}

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x0600351F RID: 13599 RVA: 0x00178B99 File Offset: 0x00177799
		// (set) Token: 0x06003520 RID: 13600 RVA: 0x00178BA1 File Offset: 0x001777A1
		public object Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x06003521 RID: 13601 RVA: 0x00178BAA File Offset: 0x001777AA
		public static implicit operator string(QilLiteral literal)
		{
			return (string)literal._value;
		}

		// Token: 0x06003522 RID: 13602 RVA: 0x00178BB7 File Offset: 0x001777B7
		public static implicit operator int(QilLiteral literal)
		{
			return (int)literal._value;
		}

		// Token: 0x06003523 RID: 13603 RVA: 0x00178BC4 File Offset: 0x001777C4
		public static implicit operator long(QilLiteral literal)
		{
			return (long)literal._value;
		}

		// Token: 0x06003524 RID: 13604 RVA: 0x00178BD1 File Offset: 0x001777D1
		public static implicit operator double(QilLiteral literal)
		{
			return (double)literal._value;
		}

		// Token: 0x06003525 RID: 13605 RVA: 0x00178BDE File Offset: 0x001777DE
		public static implicit operator decimal(QilLiteral literal)
		{
			return (decimal)literal._value;
		}

		// Token: 0x06003526 RID: 13606 RVA: 0x00178BEB File Offset: 0x001777EB
		public static implicit operator XmlQueryType(QilLiteral literal)
		{
			return (XmlQueryType)literal._value;
		}

		// Token: 0x04001D86 RID: 7558
		private object _value;
	}
}
