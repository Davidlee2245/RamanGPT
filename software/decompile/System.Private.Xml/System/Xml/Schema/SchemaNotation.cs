using System;

namespace System.Xml.Schema
{
	// Token: 0x02000345 RID: 837
	internal sealed class SchemaNotation
	{
		// Token: 0x060021E7 RID: 8679 RVA: 0x0011FF1C File Offset: 0x0011EB1C
		internal SchemaNotation(XmlQualifiedName name)
		{
			this._name = name;
		}

		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x060021E8 RID: 8680 RVA: 0x0011FF2B File Offset: 0x0011EB2B
		internal XmlQualifiedName Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x060021E9 RID: 8681 RVA: 0x0011FF33 File Offset: 0x0011EB33
		// (set) Token: 0x060021EA RID: 8682 RVA: 0x0011FF3B File Offset: 0x0011EB3B
		internal string SystemLiteral
		{
			get
			{
				return this._systemLiteral;
			}
			set
			{
				this._systemLiteral = value;
			}
		}

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x060021EB RID: 8683 RVA: 0x0011FF44 File Offset: 0x0011EB44
		// (set) Token: 0x060021EC RID: 8684 RVA: 0x0011FF4C File Offset: 0x0011EB4C
		internal string Pubid
		{
			get
			{
				return this._pubid;
			}
			set
			{
				this._pubid = value;
			}
		}

		// Token: 0x040012B0 RID: 4784
		private readonly XmlQualifiedName _name;

		// Token: 0x040012B1 RID: 4785
		private string _systemLiteral;

		// Token: 0x040012B2 RID: 4786
		private string _pubid;
	}
}
