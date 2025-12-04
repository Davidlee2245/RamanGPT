using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x020005FA RID: 1530
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue)]
	[Nullable(0)]
	[NullableContext(1)]
	public class SoapAttributeAttribute : Attribute
	{
		// Token: 0x06003DDE RID: 15838 RVA: 0x0007002C File Offset: 0x0006EC2C
		public SoapAttributeAttribute()
		{
		}

		// Token: 0x06003DDF RID: 15839 RVA: 0x001A1963 File Offset: 0x001A0563
		public SoapAttributeAttribute(string attributeName)
		{
			this._attributeName = attributeName;
		}

		// Token: 0x17000F4D RID: 3917
		// (get) Token: 0x06003DE0 RID: 15840 RVA: 0x001A1972 File Offset: 0x001A0572
		// (set) Token: 0x06003DE1 RID: 15841 RVA: 0x001A1988 File Offset: 0x001A0588
		public string AttributeName
		{
			get
			{
				if (this._attributeName != null)
				{
					return this._attributeName;
				}
				return string.Empty;
			}
			[param: AllowNull]
			set
			{
				this._attributeName = value;
			}
		}

		// Token: 0x17000F4E RID: 3918
		// (get) Token: 0x06003DE2 RID: 15842 RVA: 0x001A1991 File Offset: 0x001A0591
		// (set) Token: 0x06003DE3 RID: 15843 RVA: 0x001A1999 File Offset: 0x001A0599
		[Nullable(2)]
		public string Namespace
		{
			[NullableContext(2)]
			get
			{
				return this._ns;
			}
			[NullableContext(2)]
			set
			{
				this._ns = value;
			}
		}

		// Token: 0x17000F4F RID: 3919
		// (get) Token: 0x06003DE4 RID: 15844 RVA: 0x001A19A2 File Offset: 0x001A05A2
		// (set) Token: 0x06003DE5 RID: 15845 RVA: 0x001A19B8 File Offset: 0x001A05B8
		public string DataType
		{
			get
			{
				if (this._dataType != null)
				{
					return this._dataType;
				}
				return string.Empty;
			}
			[param: AllowNull]
			set
			{
				this._dataType = value;
			}
		}

		// Token: 0x040021D6 RID: 8662
		private string _attributeName;

		// Token: 0x040021D7 RID: 8663
		private string _ns;

		// Token: 0x040021D8 RID: 8664
		private string _dataType;
	}
}
