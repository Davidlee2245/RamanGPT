using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x020005FF RID: 1535
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Field)]
	public class SoapEnumAttribute : Attribute
	{
		// Token: 0x06003E03 RID: 15875 RVA: 0x0007002C File Offset: 0x0006EC2C
		public SoapEnumAttribute()
		{
		}

		// Token: 0x06003E04 RID: 15876 RVA: 0x001A1C90 File Offset: 0x001A0890
		public SoapEnumAttribute(string name)
		{
			this._name = name;
		}

		// Token: 0x17000F5C RID: 3932
		// (get) Token: 0x06003E05 RID: 15877 RVA: 0x001A1C9F File Offset: 0x001A089F
		// (set) Token: 0x06003E06 RID: 15878 RVA: 0x001A1CB5 File Offset: 0x001A08B5
		public string Name
		{
			get
			{
				if (this._name != null)
				{
					return this._name;
				}
				return string.Empty;
			}
			[param: AllowNull]
			set
			{
				this._name = value;
			}
		}

		// Token: 0x040021E8 RID: 8680
		private string _name;
	}
}
