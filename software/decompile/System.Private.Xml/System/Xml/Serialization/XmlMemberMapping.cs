using System;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x0200061E RID: 1566
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlMemberMapping
	{
		// Token: 0x06003F7C RID: 16252 RVA: 0x001A72DD File Offset: 0x001A5EDD
		internal XmlMemberMapping(MemberMapping mapping)
		{
			this._mapping = mapping;
		}

		// Token: 0x17000FD6 RID: 4054
		// (get) Token: 0x06003F7D RID: 16253 RVA: 0x001A72EC File Offset: 0x001A5EEC
		internal MemberMapping Mapping
		{
			get
			{
				return this._mapping;
			}
		}

		// Token: 0x17000FD7 RID: 4055
		// (get) Token: 0x06003F7E RID: 16254 RVA: 0x001A72F4 File Offset: 0x001A5EF4
		[Nullable(2)]
		internal Accessor Accessor
		{
			get
			{
				return this._mapping.Accessor;
			}
		}

		// Token: 0x17000FD8 RID: 4056
		// (get) Token: 0x06003F7F RID: 16255 RVA: 0x001A7301 File Offset: 0x001A5F01
		public bool Any
		{
			get
			{
				return this.Accessor.Any;
			}
		}

		// Token: 0x17000FD9 RID: 4057
		// (get) Token: 0x06003F80 RID: 16256 RVA: 0x001A730E File Offset: 0x001A5F0E
		public string ElementName
		{
			get
			{
				return Accessor.UnescapeName(this.Accessor.Name);
			}
		}

		// Token: 0x17000FDA RID: 4058
		// (get) Token: 0x06003F81 RID: 16257 RVA: 0x001A7320 File Offset: 0x001A5F20
		public string XsdElementName
		{
			get
			{
				return this.Accessor.Name;
			}
		}

		// Token: 0x17000FDB RID: 4059
		// (get) Token: 0x06003F82 RID: 16258 RVA: 0x001A732D File Offset: 0x001A5F2D
		[Nullable(2)]
		public string Namespace
		{
			[NullableContext(2)]
			get
			{
				return this.Accessor.Namespace;
			}
		}

		// Token: 0x17000FDC RID: 4060
		// (get) Token: 0x06003F83 RID: 16259 RVA: 0x001A733A File Offset: 0x001A5F3A
		public string MemberName
		{
			get
			{
				return this._mapping.Name;
			}
		}

		// Token: 0x17000FDD RID: 4061
		// (get) Token: 0x06003F84 RID: 16260 RVA: 0x001A7347 File Offset: 0x001A5F47
		[Nullable(2)]
		public string TypeName
		{
			[NullableContext(2)]
			get
			{
				if (this.Accessor.Mapping == null)
				{
					return string.Empty;
				}
				return this.Accessor.Mapping.TypeName;
			}
		}

		// Token: 0x17000FDE RID: 4062
		// (get) Token: 0x06003F85 RID: 16261 RVA: 0x001A736C File Offset: 0x001A5F6C
		[Nullable(2)]
		public string TypeNamespace
		{
			[NullableContext(2)]
			get
			{
				if (this.Accessor.Mapping == null)
				{
					return null;
				}
				return this.Accessor.Mapping.Namespace;
			}
		}

		// Token: 0x17000FDF RID: 4063
		// (get) Token: 0x06003F86 RID: 16262 RVA: 0x001A738D File Offset: 0x001A5F8D
		public string TypeFullName
		{
			get
			{
				return this._mapping.TypeDesc.FullName;
			}
		}

		// Token: 0x17000FE0 RID: 4064
		// (get) Token: 0x06003F87 RID: 16263 RVA: 0x001A739F File Offset: 0x001A5F9F
		public bool CheckSpecified
		{
			get
			{
				return this._mapping.CheckSpecified > SpecifiedAccessor.None;
			}
		}

		// Token: 0x04002286 RID: 8838
		private readonly MemberMapping _mapping;
	}
}
