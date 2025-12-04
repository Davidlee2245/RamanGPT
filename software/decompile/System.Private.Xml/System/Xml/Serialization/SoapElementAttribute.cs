using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x020005FE RID: 1534
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue)]
	[Nullable(0)]
	[NullableContext(1)]
	public class SoapElementAttribute : Attribute
	{
		// Token: 0x06003DFB RID: 15867 RVA: 0x0007002C File Offset: 0x0006EC2C
		public SoapElementAttribute()
		{
		}

		// Token: 0x06003DFC RID: 15868 RVA: 0x001A1C32 File Offset: 0x001A0832
		[NullableContext(2)]
		public SoapElementAttribute(string elementName)
		{
			this._elementName = elementName;
		}

		// Token: 0x17000F59 RID: 3929
		// (get) Token: 0x06003DFD RID: 15869 RVA: 0x001A1C41 File Offset: 0x001A0841
		// (set) Token: 0x06003DFE RID: 15870 RVA: 0x001A1C57 File Offset: 0x001A0857
		public string ElementName
		{
			get
			{
				if (this._elementName != null)
				{
					return this._elementName;
				}
				return string.Empty;
			}
			[param: AllowNull]
			set
			{
				this._elementName = value;
			}
		}

		// Token: 0x17000F5A RID: 3930
		// (get) Token: 0x06003DFF RID: 15871 RVA: 0x001A1C60 File Offset: 0x001A0860
		// (set) Token: 0x06003E00 RID: 15872 RVA: 0x001A1C76 File Offset: 0x001A0876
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

		// Token: 0x17000F5B RID: 3931
		// (get) Token: 0x06003E01 RID: 15873 RVA: 0x001A1C7F File Offset: 0x001A087F
		// (set) Token: 0x06003E02 RID: 15874 RVA: 0x001A1C87 File Offset: 0x001A0887
		public bool IsNullable
		{
			get
			{
				return this._nullable;
			}
			set
			{
				this._nullable = value;
			}
		}

		// Token: 0x040021E5 RID: 8677
		private string _elementName;

		// Token: 0x040021E6 RID: 8678
		private string _dataType;

		// Token: 0x040021E7 RID: 8679
		private bool _nullable;
	}
}
