using System;

namespace System.Xml.Serialization
{
	// Token: 0x020005B1 RID: 1457
	internal class NullableMapping : TypeMapping
	{
		// Token: 0x17000EE5 RID: 3813
		// (get) Token: 0x06003C19 RID: 15385 RVA: 0x00197651 File Offset: 0x00196251
		// (set) Token: 0x06003C1A RID: 15386 RVA: 0x00197659 File Offset: 0x00196259
		internal TypeMapping BaseMapping
		{
			get
			{
				return this._baseMapping;
			}
			set
			{
				this._baseMapping = value;
			}
		}

		// Token: 0x17000EE6 RID: 3814
		// (get) Token: 0x06003C1B RID: 15387 RVA: 0x00197662 File Offset: 0x00196262
		internal override string DefaultElementName
		{
			get
			{
				return this.BaseMapping.DefaultElementName;
			}
		}

		// Token: 0x04002118 RID: 8472
		private TypeMapping _baseMapping;
	}
}
