using System;

namespace System.Xml.Serialization
{
	// Token: 0x020005BF RID: 1471
	internal class ArrayModel : TypeModel
	{
		// Token: 0x06003CA9 RID: 15529 RVA: 0x00198C2F File Offset: 0x0019782F
		internal ArrayModel(Type type, TypeDesc typeDesc, ModelScope scope) : base(type, typeDesc, scope)
		{
		}

		// Token: 0x17000F28 RID: 3880
		// (get) Token: 0x06003CAA RID: 15530 RVA: 0x00198C3A File Offset: 0x0019783A
		internal TypeModel Element
		{
			get
			{
				return base.ModelScope.GetTypeModel(TypeScope.GetArrayElementType(base.Type, null));
			}
		}
	}
}
