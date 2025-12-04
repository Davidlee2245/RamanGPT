using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x02000604 RID: 1540
	[NullableContext(2)]
	[Nullable(0)]
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface)]
	public class SoapTypeAttribute : Attribute
	{
		// Token: 0x06003E36 RID: 15926 RVA: 0x001A3483 File Offset: 0x001A2083
		public SoapTypeAttribute()
		{
		}

		// Token: 0x06003E37 RID: 15927 RVA: 0x001A3492 File Offset: 0x001A2092
		public SoapTypeAttribute(string typeName)
		{
			this._typeName = typeName;
		}

		// Token: 0x06003E38 RID: 15928 RVA: 0x001A34A8 File Offset: 0x001A20A8
		public SoapTypeAttribute(string typeName, string ns)
		{
			this._typeName = typeName;
			this._ns = ns;
		}

		// Token: 0x17000F60 RID: 3936
		// (get) Token: 0x06003E39 RID: 15929 RVA: 0x001A34C5 File Offset: 0x001A20C5
		// (set) Token: 0x06003E3A RID: 15930 RVA: 0x001A34CD File Offset: 0x001A20CD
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

		// Token: 0x17000F61 RID: 3937
		// (get) Token: 0x06003E3B RID: 15931 RVA: 0x001A34D6 File Offset: 0x001A20D6
		// (set) Token: 0x06003E3C RID: 15932 RVA: 0x001A34EC File Offset: 0x001A20EC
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

		// Token: 0x17000F62 RID: 3938
		// (get) Token: 0x06003E3D RID: 15933 RVA: 0x001A34F5 File Offset: 0x001A20F5
		// (set) Token: 0x06003E3E RID: 15934 RVA: 0x001A34FD File Offset: 0x001A20FD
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

		// Token: 0x040021F3 RID: 8691
		private string _ns;

		// Token: 0x040021F4 RID: 8692
		private string _typeName;

		// Token: 0x040021F5 RID: 8693
		private bool _includeInSchema = true;
	}
}
