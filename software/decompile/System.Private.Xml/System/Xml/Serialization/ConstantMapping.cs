using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Xml.Serialization
{
	// Token: 0x020005B4 RID: 1460
	internal class ConstantMapping : Mapping
	{
		// Token: 0x17000EED RID: 3821
		// (get) Token: 0x06003C2A RID: 15402 RVA: 0x00197737 File Offset: 0x00196337
		// (set) Token: 0x06003C2B RID: 15403 RVA: 0x0019774D File Offset: 0x0019634D
		internal string XmlName
		{
			get
			{
				if (this._xmlName != null)
				{
					return this._xmlName;
				}
				return string.Empty;
			}
			[param: AllowNull]
			set
			{
				this._xmlName = value;
			}
		}

		// Token: 0x17000EEE RID: 3822
		// (get) Token: 0x06003C2C RID: 15404 RVA: 0x00197756 File Offset: 0x00196356
		// (set) Token: 0x06003C2D RID: 15405 RVA: 0x0019776C File Offset: 0x0019636C
		internal string Name
		{
			get
			{
				if (this._name != null)
				{
					return this._name;
				}
				return string.Empty;
			}
			[param: AllowNull]
			set
			{
				this._name = value;
			}
		}

		// Token: 0x17000EEF RID: 3823
		// (get) Token: 0x06003C2E RID: 15406 RVA: 0x00197775 File Offset: 0x00196375
		// (set) Token: 0x06003C2F RID: 15407 RVA: 0x0019777D File Offset: 0x0019637D
		internal long Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x0400211F RID: 8479
		private string _xmlName;

		// Token: 0x04002120 RID: 8480
		private string _name;

		// Token: 0x04002121 RID: 8481
		private long _value;
	}
}
