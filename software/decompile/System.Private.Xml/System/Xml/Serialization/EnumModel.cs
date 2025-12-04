using System;
using System.Collections.Generic;
using System.Reflection;

namespace System.Xml.Serialization
{
	// Token: 0x020005C6 RID: 1478
	internal class EnumModel : TypeModel
	{
		// Token: 0x06003CC5 RID: 15557 RVA: 0x00198C2F File Offset: 0x0019782F
		internal EnumModel(Type type, TypeDesc typeDesc, ModelScope scope) : base(type, typeDesc, scope)
		{
		}

		// Token: 0x17000F36 RID: 3894
		// (get) Token: 0x06003CC6 RID: 15558 RVA: 0x00199190 File Offset: 0x00197D90
		internal ConstantModel[] Constants
		{
			get
			{
				if (this._constants == null)
				{
					List<ConstantModel> list = new List<ConstantModel>();
					foreach (FieldInfo fieldInfo in base.Type.GetFields())
					{
						ConstantModel constantModel = this.GetConstantModel(fieldInfo);
						if (constantModel != null)
						{
							list.Add(constantModel);
						}
					}
					this._constants = list.ToArray();
				}
				return this._constants;
			}
		}

		// Token: 0x06003CC7 RID: 15559 RVA: 0x001991F0 File Offset: 0x00197DF0
		private ConstantModel GetConstantModel(FieldInfo fieldInfo)
		{
			if (fieldInfo.IsSpecialName)
			{
				return null;
			}
			return new ConstantModel(fieldInfo, ((IConvertible)fieldInfo.GetValue(null)).ToInt64(null));
		}

		// Token: 0x04002167 RID: 8551
		private ConstantModel[] _constants;
	}
}
