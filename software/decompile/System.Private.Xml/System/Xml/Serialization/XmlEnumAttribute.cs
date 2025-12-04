using System;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x02000619 RID: 1561
	[NullableContext(2)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Field)]
	public class XmlEnumAttribute : Attribute
	{
		// Token: 0x06003F61 RID: 16225 RVA: 0x0007002C File Offset: 0x0006EC2C
		public XmlEnumAttribute()
		{
		}

		// Token: 0x06003F62 RID: 16226 RVA: 0x001A7125 File Offset: 0x001A5D25
		public XmlEnumAttribute(string name)
		{
			this._name = name;
		}

		// Token: 0x17000FCA RID: 4042
		// (get) Token: 0x06003F63 RID: 16227 RVA: 0x001A7134 File Offset: 0x001A5D34
		// (set) Token: 0x06003F64 RID: 16228 RVA: 0x001A713C File Offset: 0x001A5D3C
		public string Name
		{
			get
			{
				return this._name;
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x04002279 RID: 8825
		private string _name;
	}
}
