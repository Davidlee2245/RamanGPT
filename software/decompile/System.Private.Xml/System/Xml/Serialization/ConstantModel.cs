using System;
using System.Reflection;

namespace System.Xml.Serialization
{
	// Token: 0x020005C5 RID: 1477
	internal class ConstantModel
	{
		// Token: 0x06003CC1 RID: 15553 RVA: 0x0019915C File Offset: 0x00197D5C
		internal ConstantModel(FieldInfo fieldInfo, long value)
		{
			this._fieldInfo = fieldInfo;
			this._value = value;
		}

		// Token: 0x17000F33 RID: 3891
		// (get) Token: 0x06003CC2 RID: 15554 RVA: 0x00199172 File Offset: 0x00197D72
		internal string Name
		{
			get
			{
				return this._fieldInfo.Name;
			}
		}

		// Token: 0x17000F34 RID: 3892
		// (get) Token: 0x06003CC3 RID: 15555 RVA: 0x0019917F File Offset: 0x00197D7F
		internal long Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x17000F35 RID: 3893
		// (get) Token: 0x06003CC4 RID: 15556 RVA: 0x00199187 File Offset: 0x00197D87
		internal FieldInfo FieldInfo
		{
			get
			{
				return this._fieldInfo;
			}
		}

		// Token: 0x04002165 RID: 8549
		private readonly FieldInfo _fieldInfo;

		// Token: 0x04002166 RID: 8550
		private readonly long _value;
	}
}
