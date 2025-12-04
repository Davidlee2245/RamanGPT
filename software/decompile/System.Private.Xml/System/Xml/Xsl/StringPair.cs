using System;

namespace System.Xml.Xsl
{
	// Token: 0x020003EC RID: 1004
	internal struct StringPair
	{
		// Token: 0x06002967 RID: 10599 RVA: 0x00141471 File Offset: 0x00140071
		public StringPair(string left, string right)
		{
			this._left = left;
			this._right = right;
		}

		// Token: 0x17000C03 RID: 3075
		// (get) Token: 0x06002968 RID: 10600 RVA: 0x00141481 File Offset: 0x00140081
		public string Left
		{
			get
			{
				return this._left;
			}
		}

		// Token: 0x17000C04 RID: 3076
		// (get) Token: 0x06002969 RID: 10601 RVA: 0x00141489 File Offset: 0x00140089
		public string Right
		{
			get
			{
				return this._right;
			}
		}

		// Token: 0x040016A0 RID: 5792
		private readonly string _left;

		// Token: 0x040016A1 RID: 5793
		private readonly string _right;
	}
}
