using System;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x0200061B RID: 1563
	[NullableContext(2)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Interface, AllowMultiple = true)]
	public class XmlIncludeAttribute : Attribute
	{
		// Token: 0x06003F66 RID: 16230 RVA: 0x001A7145 File Offset: 0x001A5D45
		public XmlIncludeAttribute(Type type)
		{
			this._type = type;
		}

		// Token: 0x17000FCB RID: 4043
		// (get) Token: 0x06003F67 RID: 16231 RVA: 0x001A7154 File Offset: 0x001A5D54
		// (set) Token: 0x06003F68 RID: 16232 RVA: 0x001A715C File Offset: 0x001A5D5C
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

		// Token: 0x0400227A RID: 8826
		private Type _type;
	}
}
