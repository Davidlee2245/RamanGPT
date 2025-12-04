using System;
using System.Collections.Generic;

namespace System.Xml.Serialization
{
	// Token: 0x020005BD RID: 1469
	internal class ModelScope
	{
		// Token: 0x06003CA0 RID: 15520 RVA: 0x00198AAB File Offset: 0x001976AB
		internal ModelScope(TypeScope typeScope)
		{
			this._typeScope = typeScope;
		}

		// Token: 0x17000F24 RID: 3876
		// (get) Token: 0x06003CA1 RID: 15521 RVA: 0x00198AD0 File Offset: 0x001976D0
		internal TypeScope TypeScope
		{
			get
			{
				return this._typeScope;
			}
		}

		// Token: 0x06003CA2 RID: 15522 RVA: 0x00198AD8 File Offset: 0x001976D8
		internal TypeModel GetTypeModel(Type type)
		{
			return this.GetTypeModel(type, true);
		}

		// Token: 0x06003CA3 RID: 15523 RVA: 0x00198AE4 File Offset: 0x001976E4
		internal TypeModel GetTypeModel(Type type, bool directReference)
		{
			TypeModel typeModel;
			if (this._models.TryGetValue(type, out typeModel))
			{
				return typeModel;
			}
			TypeDesc typeDesc = this._typeScope.GetTypeDesc(type, null, directReference);
			switch (typeDesc.Kind)
			{
			case TypeKind.Root:
			case TypeKind.Struct:
			case TypeKind.Class:
				typeModel = new StructModel(type, typeDesc, this);
				break;
			case TypeKind.Primitive:
				typeModel = new PrimitiveModel(type, typeDesc, this);
				break;
			case TypeKind.Enum:
				typeModel = new EnumModel(type, typeDesc, this);
				break;
			case TypeKind.Array:
			case TypeKind.Collection:
			case TypeKind.Enumerable:
				typeModel = new ArrayModel(type, typeDesc, this);
				break;
			default:
				if (!typeDesc.IsSpecial)
				{
					throw new NotSupportedException(SR.Format(SR.XmlUnsupportedTypeKind, type.FullName));
				}
				typeModel = new SpecialModel(type, typeDesc, this);
				break;
			}
			this._models.Add(type, typeModel);
			return typeModel;
		}

		// Token: 0x06003CA4 RID: 15524 RVA: 0x00198BA4 File Offset: 0x001977A4
		internal ArrayModel GetArrayModel(Type type)
		{
			TypeModel typeModel;
			if (!this._arrayModels.TryGetValue(type, out typeModel))
			{
				typeModel = this.GetTypeModel(type);
				if (!(typeModel is ArrayModel))
				{
					TypeDesc arrayTypeDesc = this._typeScope.GetArrayTypeDesc(type);
					typeModel = new ArrayModel(type, arrayTypeDesc, this);
				}
				this._arrayModels.Add(type, typeModel);
			}
			return (ArrayModel)typeModel;
		}

		// Token: 0x04002151 RID: 8529
		private readonly TypeScope _typeScope;

		// Token: 0x04002152 RID: 8530
		private readonly Dictionary<Type, TypeModel> _models = new Dictionary<Type, TypeModel>();

		// Token: 0x04002153 RID: 8531
		private readonly Dictionary<Type, TypeModel> _arrayModels = new Dictionary<Type, TypeModel>();
	}
}
