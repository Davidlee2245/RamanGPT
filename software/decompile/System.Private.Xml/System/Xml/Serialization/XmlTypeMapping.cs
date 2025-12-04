using System;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x02000651 RID: 1617
	[NullableContext(2)]
	[Nullable(0)]
	public class XmlTypeMapping : XmlMapping
	{
		// Token: 0x060043B0 RID: 17328 RVA: 0x001D8609 File Offset: 0x001D7209
		internal XmlTypeMapping(TypeScope scope, ElementAccessor accessor) : base(scope, accessor)
		{
		}

		// Token: 0x17001062 RID: 4194
		// (get) Token: 0x060043B1 RID: 17329 RVA: 0x001D8613 File Offset: 0x001D7213
		internal TypeMapping Mapping
		{
			get
			{
				return base.Accessor.Mapping;
			}
		}

		// Token: 0x17001063 RID: 4195
		// (get) Token: 0x060043B2 RID: 17330 RVA: 0x001D8620 File Offset: 0x001D7220
		[Nullable(1)]
		public string TypeName
		{
			[NullableContext(1)]
			get
			{
				return this.Mapping.TypeDesc.Name;
			}
		}

		// Token: 0x17001064 RID: 4196
		// (get) Token: 0x060043B3 RID: 17331 RVA: 0x001D8632 File Offset: 0x001D7232
		[Nullable(1)]
		public string TypeFullName
		{
			[NullableContext(1)]
			get
			{
				return this.Mapping.TypeDesc.FullName;
			}
		}

		// Token: 0x17001065 RID: 4197
		// (get) Token: 0x060043B4 RID: 17332 RVA: 0x001D8644 File Offset: 0x001D7244
		public string XsdTypeName
		{
			get
			{
				return this.Mapping.TypeName;
			}
		}

		// Token: 0x17001066 RID: 4198
		// (get) Token: 0x060043B5 RID: 17333 RVA: 0x001D8651 File Offset: 0x001D7251
		public string XsdTypeNamespace
		{
			get
			{
				return this.Mapping.Namespace;
			}
		}
	}
}
