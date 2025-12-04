using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x02000603 RID: 1539
	[NullableContext(1)]
	[Nullable(0)]
	public class SoapSchemaMember
	{
		// Token: 0x17000F5E RID: 3934
		// (get) Token: 0x06003E31 RID: 15921 RVA: 0x001A3440 File Offset: 0x001A2040
		// (set) Token: 0x06003E32 RID: 15922 RVA: 0x001A3448 File Offset: 0x001A2048
		[Nullable(2)]
		public XmlQualifiedName MemberType
		{
			[NullableContext(2)]
			get
			{
				return this._type;
			}
			[NullableContext(2)]
			set
			{
				this._type = value;
			}
		}

		// Token: 0x17000F5F RID: 3935
		// (get) Token: 0x06003E33 RID: 15923 RVA: 0x001A3451 File Offset: 0x001A2051
		// (set) Token: 0x06003E34 RID: 15924 RVA: 0x001A3467 File Offset: 0x001A2067
		public string MemberName
		{
			get
			{
				if (this._memberName != null)
				{
					return this._memberName;
				}
				return string.Empty;
			}
			[param: AllowNull]
			set
			{
				this._memberName = value;
			}
		}

		// Token: 0x040021F1 RID: 8689
		private string _memberName;

		// Token: 0x040021F2 RID: 8690
		private XmlQualifiedName _type = XmlQualifiedName.Empty;
	}
}
