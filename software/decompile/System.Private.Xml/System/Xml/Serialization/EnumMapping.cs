using System;

namespace System.Xml.Serialization
{
	// Token: 0x020005B3 RID: 1459
	internal class EnumMapping : PrimitiveMapping
	{
		// Token: 0x17000EEB RID: 3819
		// (get) Token: 0x06003C25 RID: 15397 RVA: 0x0019770D File Offset: 0x0019630D
		// (set) Token: 0x06003C26 RID: 15398 RVA: 0x00197715 File Offset: 0x00196315
		internal bool IsFlags
		{
			get
			{
				return this._isFlags;
			}
			set
			{
				this._isFlags = value;
			}
		}

		// Token: 0x17000EEC RID: 3820
		// (get) Token: 0x06003C27 RID: 15399 RVA: 0x0019771E File Offset: 0x0019631E
		// (set) Token: 0x06003C28 RID: 15400 RVA: 0x00197726 File Offset: 0x00196326
		internal ConstantMapping[] Constants
		{
			get
			{
				return this._constants;
			}
			set
			{
				this._constants = value;
			}
		}

		// Token: 0x0400211D RID: 8477
		private ConstantMapping[] _constants;

		// Token: 0x0400211E RID: 8478
		private bool _isFlags;
	}
}
