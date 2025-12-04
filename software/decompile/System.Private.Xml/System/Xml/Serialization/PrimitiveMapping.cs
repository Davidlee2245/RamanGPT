using System;

namespace System.Xml.Serialization
{
	// Token: 0x020005B0 RID: 1456
	internal class PrimitiveMapping : TypeMapping
	{
		// Token: 0x17000EE4 RID: 3812
		// (get) Token: 0x06003C16 RID: 15382 RVA: 0x00197638 File Offset: 0x00196238
		// (set) Token: 0x06003C17 RID: 15383 RVA: 0x00197640 File Offset: 0x00196240
		internal override bool IsList
		{
			get
			{
				return this._isList;
			}
			set
			{
				this._isList = value;
			}
		}

		// Token: 0x04002117 RID: 8471
		private bool _isList;
	}
}
