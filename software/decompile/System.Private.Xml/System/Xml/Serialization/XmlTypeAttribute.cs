using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x02000650 RID: 1616
	[NullableContext(2)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface)]
	public class XmlTypeAttribute : Attribute
	{
		// Token: 0x060043A6 RID: 17318 RVA: 0x001D8592 File Offset: 0x001D7192
		public XmlTypeAttribute()
		{
		}

		// Token: 0x060043A7 RID: 17319 RVA: 0x001D85A1 File Offset: 0x001D71A1
		public XmlTypeAttribute(string typeName)
		{
			this._typeName = typeName;
		}

		// Token: 0x1700105E RID: 4190
		// (get) Token: 0x060043A8 RID: 17320 RVA: 0x001D85B7 File Offset: 0x001D71B7
		// (set) Token: 0x060043A9 RID: 17321 RVA: 0x001D85BF File Offset: 0x001D71BF
		public bool AnonymousType
		{
			get
			{
				return this._anonymousType;
			}
			set
			{
				this._anonymousType = value;
			}
		}

		// Token: 0x1700105F RID: 4191
		// (get) Token: 0x060043AA RID: 17322 RVA: 0x001D85C8 File Offset: 0x001D71C8
		// (set) Token: 0x060043AB RID: 17323 RVA: 0x001D85D0 File Offset: 0x001D71D0
		public bool IncludeInSchema
		{
			get
			{
				return this._includeInSchema;
			}
			set
			{
				this._includeInSchema = value;
			}
		}

		// Token: 0x17001060 RID: 4192
		// (get) Token: 0x060043AC RID: 17324 RVA: 0x001D85D9 File Offset: 0x001D71D9
		// (set) Token: 0x060043AD RID: 17325 RVA: 0x001D85EF File Offset: 0x001D71EF
		[Nullable(1)]
		public string TypeName
		{
			[NullableContext(1)]
			get
			{
				if (this._typeName != null)
				{
					return this._typeName;
				}
				return string.Empty;
			}
			[NullableContext(1)]
			[param: AllowNull]
			set
			{
				this._typeName = value;
			}
		}

		// Token: 0x17001061 RID: 4193
		// (get) Token: 0x060043AE RID: 17326 RVA: 0x001D85F8 File Offset: 0x001D71F8
		// (set) Token: 0x060043AF RID: 17327 RVA: 0x001D8600 File Offset: 0x001D7200
		public string Namespace
		{
			get
			{
				return this._ns;
			}
			set
			{
				this._ns = value;
			}
		}

		// Token: 0x040023A1 RID: 9121
		private bool _includeInSchema = true;

		// Token: 0x040023A2 RID: 9122
		private bool _anonymousType;

		// Token: 0x040023A3 RID: 9123
		private string _ns;

		// Token: 0x040023A4 RID: 9124
		private string _typeName;
	}
}
