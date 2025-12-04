using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x0200064F RID: 1615
	[NullableContext(2)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue)]
	public class XmlTextAttribute : Attribute
	{
		// Token: 0x060043A0 RID: 17312 RVA: 0x0007002C File Offset: 0x0006EC2C
		public XmlTextAttribute()
		{
		}

		// Token: 0x060043A1 RID: 17313 RVA: 0x001D8553 File Offset: 0x001D7153
		public XmlTextAttribute(Type type)
		{
			this._type = type;
		}

		// Token: 0x1700105C RID: 4188
		// (get) Token: 0x060043A2 RID: 17314 RVA: 0x001D8562 File Offset: 0x001D7162
		// (set) Token: 0x060043A3 RID: 17315 RVA: 0x001D856A File Offset: 0x001D716A
		public Type Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x1700105D RID: 4189
		// (get) Token: 0x060043A4 RID: 17316 RVA: 0x001D8573 File Offset: 0x001D7173
		// (set) Token: 0x060043A5 RID: 17317 RVA: 0x001D8589 File Offset: 0x001D7189
		[Nullable(1)]
		public string DataType
		{
			[NullableContext(1)]
			get
			{
				if (this._dataType != null)
				{
					return this._dataType;
				}
				return string.Empty;
			}
			[NullableContext(1)]
			[param: AllowNull]
			set
			{
				this._dataType = value;
			}
		}

		// Token: 0x0400239F RID: 9119
		private Type _type;

		// Token: 0x040023A0 RID: 9120
		private string _dataType;
	}
}
