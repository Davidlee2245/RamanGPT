using System;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x02000601 RID: 1537
	[NullableContext(1)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Interface, AllowMultiple = true)]
	public class SoapIncludeAttribute : Attribute
	{
		// Token: 0x06003E08 RID: 15880 RVA: 0x001A1CBE File Offset: 0x001A08BE
		public SoapIncludeAttribute(Type type)
		{
			this._type = type;
		}

		// Token: 0x17000F5D RID: 3933
		// (get) Token: 0x06003E09 RID: 15881 RVA: 0x001A1CCD File Offset: 0x001A08CD
		// (set) Token: 0x06003E0A RID: 15882 RVA: 0x001A1CD5 File Offset: 0x001A08D5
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

		// Token: 0x040021E9 RID: 8681
		private Type _type;
	}
}
