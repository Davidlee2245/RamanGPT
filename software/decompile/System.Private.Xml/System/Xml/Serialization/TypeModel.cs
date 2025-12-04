using System;

namespace System.Xml.Serialization
{
	// Token: 0x020005BE RID: 1470
	internal abstract class TypeModel
	{
		// Token: 0x06003CA5 RID: 15525 RVA: 0x00198BFA File Offset: 0x001977FA
		protected TypeModel(Type type, TypeDesc typeDesc, ModelScope scope)
		{
			this._scope = scope;
			this._type = type;
			this._typeDesc = typeDesc;
		}

		// Token: 0x17000F25 RID: 3877
		// (get) Token: 0x06003CA6 RID: 15526 RVA: 0x00198C17 File Offset: 0x00197817
		internal Type Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x17000F26 RID: 3878
		// (get) Token: 0x06003CA7 RID: 15527 RVA: 0x00198C1F File Offset: 0x0019781F
		internal ModelScope ModelScope
		{
			get
			{
				return this._scope;
			}
		}

		// Token: 0x17000F27 RID: 3879
		// (get) Token: 0x06003CA8 RID: 15528 RVA: 0x00198C27 File Offset: 0x00197827
		internal TypeDesc TypeDesc
		{
			get
			{
				return this._typeDesc;
			}
		}

		// Token: 0x04002154 RID: 8532
		private readonly TypeDesc _typeDesc;

		// Token: 0x04002155 RID: 8533
		private readonly Type _type;

		// Token: 0x04002156 RID: 8534
		private readonly ModelScope _scope;
	}
}
