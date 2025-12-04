using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace System.Xml.Serialization
{
	// Token: 0x0200061F RID: 1567
	[NullableContext(2)]
	[Nullable(0)]
	public class XmlMembersMapping : XmlMapping
	{
		// Token: 0x06003F88 RID: 16264 RVA: 0x001A73B0 File Offset: 0x001A5FB0
		internal XmlMembersMapping(TypeScope scope, ElementAccessor accessor, XmlMappingAccess access) : base(scope, accessor, access)
		{
			MembersMapping membersMapping = (MembersMapping)accessor.Mapping;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(':');
			this._mappings = new XmlMemberMapping[membersMapping.Members.Length];
			for (int i = 0; i < this._mappings.Length; i++)
			{
				if (membersMapping.Members[i].TypeDesc.Type != null)
				{
					stringBuilder.Append(XmlMapping.GenerateKey(membersMapping.Members[i].TypeDesc.Type, null, null));
					stringBuilder.Append(':');
				}
				this._mappings[i] = new XmlMemberMapping(membersMapping.Members[i]);
			}
			base.SetKeyInternal(stringBuilder.ToString());
		}

		// Token: 0x17000FE1 RID: 4065
		// (get) Token: 0x06003F89 RID: 16265 RVA: 0x001A746B File Offset: 0x001A606B
		public string TypeName
		{
			get
			{
				return base.Accessor.Mapping.TypeName;
			}
		}

		// Token: 0x17000FE2 RID: 4066
		// (get) Token: 0x06003F8A RID: 16266 RVA: 0x001A747D File Offset: 0x001A607D
		public string TypeNamespace
		{
			get
			{
				return base.Accessor.Mapping.Namespace;
			}
		}

		// Token: 0x17000FE3 RID: 4067
		[Nullable(1)]
		public XmlMemberMapping this[int index]
		{
			[NullableContext(1)]
			get
			{
				return this._mappings[index];
			}
		}

		// Token: 0x17000FE4 RID: 4068
		// (get) Token: 0x06003F8C RID: 16268 RVA: 0x001A7499 File Offset: 0x001A6099
		public int Count
		{
			get
			{
				return this._mappings.Length;
			}
		}

		// Token: 0x04002287 RID: 8839
		private readonly XmlMemberMapping[] _mappings;
	}
}
