using System;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x02000609 RID: 1545
	internal class TypeDesc
	{
		// Token: 0x06003E4E RID: 15950 RVA: 0x001A3AFC File Offset: 0x001A26FC
		internal TypeDesc(string name, string fullName, XmlSchemaType dataType, TypeKind kind, TypeDesc baseTypeDesc, TypeFlags flags, string formatterName)
		{
			this._name = name.Replace('+', '.');
			this._fullName = fullName.Replace('+', '.');
			this._kind = kind;
			this._baseTypeDesc = baseTypeDesc;
			this._flags = flags;
			this._isXsdType = (kind == TypeKind.Primitive);
			if (this._isXsdType)
			{
				this._weight = 1;
			}
			else if (kind == TypeKind.Enum)
			{
				this._weight = 2;
			}
			else if (this._kind == TypeKind.Root)
			{
				this._weight = -1;
			}
			else
			{
				this._weight = ((baseTypeDesc == null) ? 0 : (baseTypeDesc.Weight + 1));
			}
			this._dataType = dataType;
			this._formatterName = formatterName;
		}

		// Token: 0x06003E4F RID: 15951 RVA: 0x001A3BA7 File Offset: 0x001A27A7
		internal TypeDesc(string name, string fullName, TypeKind kind, TypeDesc baseTypeDesc, TypeFlags flags) : this(name, fullName, null, kind, baseTypeDesc, flags, null)
		{
		}

		// Token: 0x06003E50 RID: 15952 RVA: 0x001A3BB8 File Offset: 0x001A27B8
		internal TypeDesc(Type type, bool isXsdType, XmlSchemaType dataType, string formatterName, TypeFlags flags) : this(type.Name, type.FullName, dataType, TypeKind.Primitive, null, flags, formatterName)
		{
			this._isXsdType = isXsdType;
			this._type = type;
		}

		// Token: 0x06003E51 RID: 15953 RVA: 0x001A3BE1 File Offset: 0x001A27E1
		internal TypeDesc(Type type, string name, string fullName, TypeKind kind, TypeDesc baseTypeDesc, TypeFlags flags, TypeDesc arrayElementTypeDesc) : this(name, fullName, null, kind, baseTypeDesc, flags, null)
		{
			this._arrayElementTypeDesc = arrayElementTypeDesc;
			this._type = type;
		}

		// Token: 0x06003E52 RID: 15954 RVA: 0x001A3C02 File Offset: 0x001A2802
		public override string ToString()
		{
			return this._fullName;
		}

		// Token: 0x17000F63 RID: 3939
		// (get) Token: 0x06003E53 RID: 15955 RVA: 0x001A3C0A File Offset: 0x001A280A
		internal TypeFlags Flags
		{
			get
			{
				return this._flags;
			}
		}

		// Token: 0x17000F64 RID: 3940
		// (get) Token: 0x06003E54 RID: 15956 RVA: 0x001A3C12 File Offset: 0x001A2812
		internal bool IsXsdType
		{
			get
			{
				return this._isXsdType;
			}
		}

		// Token: 0x17000F65 RID: 3941
		// (get) Token: 0x06003E55 RID: 15957 RVA: 0x00070238 File Offset: 0x0006EE38
		internal bool IsMappedType
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000F66 RID: 3942
		// (get) Token: 0x06003E56 RID: 15958 RVA: 0x001A3C1A File Offset: 0x001A281A
		internal string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000F67 RID: 3943
		// (get) Token: 0x06003E57 RID: 15959 RVA: 0x001A3C02 File Offset: 0x001A2802
		internal string FullName
		{
			get
			{
				return this._fullName;
			}
		}

		// Token: 0x17000F68 RID: 3944
		// (get) Token: 0x06003E58 RID: 15960 RVA: 0x001A3C22 File Offset: 0x001A2822
		internal string CSharpName
		{
			get
			{
				if (this._cSharpName == null)
				{
					this._cSharpName = ((this._type == null) ? CodeIdentifier.GetCSharpName(this._fullName) : CodeIdentifier.GetCSharpName(this._type));
				}
				return this._cSharpName;
			}
		}

		// Token: 0x17000F69 RID: 3945
		// (get) Token: 0x06003E59 RID: 15961 RVA: 0x001A3C5E File Offset: 0x001A285E
		internal XmlSchemaType DataType
		{
			get
			{
				return this._dataType;
			}
		}

		// Token: 0x17000F6A RID: 3946
		// (get) Token: 0x06003E5A RID: 15962 RVA: 0x001A3C66 File Offset: 0x001A2866
		internal Type Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x17000F6B RID: 3947
		// (get) Token: 0x06003E5B RID: 15963 RVA: 0x001A3C6E File Offset: 0x001A286E
		internal string FormatterName
		{
			get
			{
				return this._formatterName;
			}
		}

		// Token: 0x17000F6C RID: 3948
		// (get) Token: 0x06003E5C RID: 15964 RVA: 0x001A3C76 File Offset: 0x001A2876
		internal TypeKind Kind
		{
			get
			{
				return this._kind;
			}
		}

		// Token: 0x17000F6D RID: 3949
		// (get) Token: 0x06003E5D RID: 15965 RVA: 0x001A3C7E File Offset: 0x001A287E
		internal bool IsValueType
		{
			get
			{
				return (this._flags & TypeFlags.Reference) == TypeFlags.None;
			}
		}

		// Token: 0x17000F6E RID: 3950
		// (get) Token: 0x06003E5E RID: 15966 RVA: 0x001A3C8B File Offset: 0x001A288B
		internal bool CanBeAttributeValue
		{
			get
			{
				return (this._flags & TypeFlags.CanBeAttributeValue) > TypeFlags.None;
			}
		}

		// Token: 0x17000F6F RID: 3951
		// (get) Token: 0x06003E5F RID: 15967 RVA: 0x001A3C98 File Offset: 0x001A2898
		internal bool XmlEncodingNotRequired
		{
			get
			{
				return (this._flags & TypeFlags.XmlEncodingNotRequired) > TypeFlags.None;
			}
		}

		// Token: 0x17000F70 RID: 3952
		// (get) Token: 0x06003E60 RID: 15968 RVA: 0x001A3CA9 File Offset: 0x001A28A9
		internal bool CanBeElementValue
		{
			get
			{
				return (this._flags & TypeFlags.CanBeElementValue) > TypeFlags.None;
			}
		}

		// Token: 0x17000F71 RID: 3953
		// (get) Token: 0x06003E61 RID: 15969 RVA: 0x001A3CB7 File Offset: 0x001A28B7
		internal bool CanBeTextValue
		{
			get
			{
				return (this._flags & TypeFlags.CanBeTextValue) > TypeFlags.None;
			}
		}

		// Token: 0x17000F72 RID: 3954
		// (get) Token: 0x06003E62 RID: 15970 RVA: 0x001A3CC5 File Offset: 0x001A28C5
		// (set) Token: 0x06003E63 RID: 15971 RVA: 0x001A3CD7 File Offset: 0x001A28D7
		internal bool IsMixed
		{
			get
			{
				return this._isMixed || this.CanBeTextValue;
			}
			set
			{
				this._isMixed = value;
			}
		}

		// Token: 0x17000F73 RID: 3955
		// (get) Token: 0x06003E64 RID: 15972 RVA: 0x001A3CE0 File Offset: 0x001A28E0
		internal bool IsSpecial
		{
			get
			{
				return (this._flags & TypeFlags.Special) > TypeFlags.None;
			}
		}

		// Token: 0x17000F74 RID: 3956
		// (get) Token: 0x06003E65 RID: 15973 RVA: 0x001A3CED File Offset: 0x001A28ED
		internal bool IsAmbiguousDataType
		{
			get
			{
				return (this._flags & TypeFlags.AmbiguousDataType) > TypeFlags.None;
			}
		}

		// Token: 0x17000F75 RID: 3957
		// (get) Token: 0x06003E66 RID: 15974 RVA: 0x001A3CFE File Offset: 0x001A28FE
		internal bool HasCustomFormatter
		{
			get
			{
				return (this._flags & TypeFlags.HasCustomFormatter) > TypeFlags.None;
			}
		}

		// Token: 0x17000F76 RID: 3958
		// (get) Token: 0x06003E67 RID: 15975 RVA: 0x001A3D0C File Offset: 0x001A290C
		internal bool HasDefaultSupport
		{
			get
			{
				return (this._flags & TypeFlags.IgnoreDefault) == TypeFlags.None;
			}
		}

		// Token: 0x17000F77 RID: 3959
		// (get) Token: 0x06003E68 RID: 15976 RVA: 0x001A3D1D File Offset: 0x001A291D
		internal bool HasIsEmpty
		{
			get
			{
				return (this._flags & TypeFlags.HasIsEmpty) > TypeFlags.None;
			}
		}

		// Token: 0x17000F78 RID: 3960
		// (get) Token: 0x06003E69 RID: 15977 RVA: 0x001A3D2E File Offset: 0x001A292E
		internal bool CollapseWhitespace
		{
			get
			{
				return (this._flags & TypeFlags.CollapseWhitespace) > TypeFlags.None;
			}
		}

		// Token: 0x17000F79 RID: 3961
		// (get) Token: 0x06003E6A RID: 15978 RVA: 0x001A3D3F File Offset: 0x001A293F
		internal bool HasDefaultConstructor
		{
			get
			{
				return (this._flags & TypeFlags.HasDefaultConstructor) > TypeFlags.None;
			}
		}

		// Token: 0x17000F7A RID: 3962
		// (get) Token: 0x06003E6B RID: 15979 RVA: 0x001A3D50 File Offset: 0x001A2950
		internal bool IsUnsupported
		{
			get
			{
				return (this._flags & TypeFlags.Unsupported) > TypeFlags.None;
			}
		}

		// Token: 0x17000F7B RID: 3963
		// (get) Token: 0x06003E6C RID: 15980 RVA: 0x001A3D61 File Offset: 0x001A2961
		internal bool IsGenericInterface
		{
			get
			{
				return (this._flags & TypeFlags.GenericInterface) > TypeFlags.None;
			}
		}

		// Token: 0x17000F7C RID: 3964
		// (get) Token: 0x06003E6D RID: 15981 RVA: 0x001A3D72 File Offset: 0x001A2972
		internal bool IsPrivateImplementation
		{
			get
			{
				return (this._flags & TypeFlags.UsePrivateImplementation) > TypeFlags.None;
			}
		}

		// Token: 0x17000F7D RID: 3965
		// (get) Token: 0x06003E6E RID: 15982 RVA: 0x001A3D83 File Offset: 0x001A2983
		internal bool CannotNew
		{
			get
			{
				return !this.HasDefaultConstructor || this.ConstructorInaccessible;
			}
		}

		// Token: 0x17000F7E RID: 3966
		// (get) Token: 0x06003E6F RID: 15983 RVA: 0x001A3D95 File Offset: 0x001A2995
		internal bool IsAbstract
		{
			get
			{
				return (this._flags & TypeFlags.Abstract) > TypeFlags.None;
			}
		}

		// Token: 0x17000F7F RID: 3967
		// (get) Token: 0x06003E70 RID: 15984 RVA: 0x001A3DA2 File Offset: 0x001A29A2
		internal bool IsOptionalValue
		{
			get
			{
				return (this._flags & TypeFlags.OptionalValue) > TypeFlags.None;
			}
		}

		// Token: 0x17000F80 RID: 3968
		// (get) Token: 0x06003E71 RID: 15985 RVA: 0x001A3DB3 File Offset: 0x001A29B3
		internal bool UseReflection
		{
			get
			{
				return (this._flags & TypeFlags.UseReflection) > TypeFlags.None;
			}
		}

		// Token: 0x17000F81 RID: 3969
		// (get) Token: 0x06003E72 RID: 15986 RVA: 0x001A3DC4 File Offset: 0x001A29C4
		internal bool IsVoid
		{
			get
			{
				return this._kind == TypeKind.Void;
			}
		}

		// Token: 0x17000F82 RID: 3970
		// (get) Token: 0x06003E73 RID: 15987 RVA: 0x001A3DCF File Offset: 0x001A29CF
		internal bool IsClass
		{
			get
			{
				return this._kind == TypeKind.Class;
			}
		}

		// Token: 0x17000F83 RID: 3971
		// (get) Token: 0x06003E74 RID: 15988 RVA: 0x001A3DDA File Offset: 0x001A29DA
		internal bool IsStructLike
		{
			get
			{
				return this._kind == TypeKind.Struct || this._kind == TypeKind.Class;
			}
		}

		// Token: 0x17000F84 RID: 3972
		// (get) Token: 0x06003E75 RID: 15989 RVA: 0x001A3DF0 File Offset: 0x001A29F0
		internal bool IsArrayLike
		{
			get
			{
				return this._kind == TypeKind.Array || this._kind == TypeKind.Collection || this._kind == TypeKind.Enumerable;
			}
		}

		// Token: 0x17000F85 RID: 3973
		// (get) Token: 0x06003E76 RID: 15990 RVA: 0x001A3E0F File Offset: 0x001A2A0F
		internal bool IsCollection
		{
			get
			{
				return this._kind == TypeKind.Collection;
			}
		}

		// Token: 0x17000F86 RID: 3974
		// (get) Token: 0x06003E77 RID: 15991 RVA: 0x001A3E1A File Offset: 0x001A2A1A
		internal bool IsEnumerable
		{
			get
			{
				return this._kind == TypeKind.Enumerable;
			}
		}

		// Token: 0x17000F87 RID: 3975
		// (get) Token: 0x06003E78 RID: 15992 RVA: 0x001A3E25 File Offset: 0x001A2A25
		internal bool IsArray
		{
			get
			{
				return this._kind == TypeKind.Array;
			}
		}

		// Token: 0x17000F88 RID: 3976
		// (get) Token: 0x06003E79 RID: 15993 RVA: 0x001A3E30 File Offset: 0x001A2A30
		internal bool IsPrimitive
		{
			get
			{
				return this._kind == TypeKind.Primitive;
			}
		}

		// Token: 0x17000F89 RID: 3977
		// (get) Token: 0x06003E7A RID: 15994 RVA: 0x001A3E3B File Offset: 0x001A2A3B
		internal bool IsEnum
		{
			get
			{
				return this._kind == TypeKind.Enum;
			}
		}

		// Token: 0x17000F8A RID: 3978
		// (get) Token: 0x06003E7B RID: 15995 RVA: 0x001A3E46 File Offset: 0x001A2A46
		internal bool IsNullable
		{
			get
			{
				return !this.IsValueType;
			}
		}

		// Token: 0x17000F8B RID: 3979
		// (get) Token: 0x06003E7C RID: 15996 RVA: 0x001A3E51 File Offset: 0x001A2A51
		internal bool IsRoot
		{
			get
			{
				return this._kind == TypeKind.Root;
			}
		}

		// Token: 0x17000F8C RID: 3980
		// (get) Token: 0x06003E7D RID: 15997 RVA: 0x001A3E5C File Offset: 0x001A2A5C
		internal bool ConstructorInaccessible
		{
			get
			{
				return (this._flags & TypeFlags.CtorInaccessible) > TypeFlags.None;
			}
		}

		// Token: 0x17000F8D RID: 3981
		// (get) Token: 0x06003E7E RID: 15998 RVA: 0x001A3E6D File Offset: 0x001A2A6D
		// (set) Token: 0x06003E7F RID: 15999 RVA: 0x001A3E75 File Offset: 0x001A2A75
		internal Exception Exception
		{
			get
			{
				return this._exception;
			}
			set
			{
				this._exception = value;
			}
		}

		// Token: 0x06003E80 RID: 16000 RVA: 0x001A3E80 File Offset: 0x001A2A80
		internal TypeDesc GetNullableTypeDesc(Type type)
		{
			if (this.IsOptionalValue)
			{
				return this;
			}
			if (this._nullableTypeDesc == null)
			{
				this._nullableTypeDesc = new TypeDesc("NullableOf" + this._name, "System.Nullable`1[" + this._fullName + "]", null, TypeKind.Struct, this, this._flags | TypeFlags.OptionalValue, this._formatterName);
				this._nullableTypeDesc._type = type;
			}
			return this._nullableTypeDesc;
		}

		// Token: 0x06003E81 RID: 16001 RVA: 0x001A3EF8 File Offset: 0x001A2AF8
		internal void CheckSupported()
		{
			if (!this.IsUnsupported)
			{
				if (this._baseTypeDesc != null)
				{
					this._baseTypeDesc.CheckSupported();
				}
				if (this._arrayElementTypeDesc != null)
				{
					this._arrayElementTypeDesc.CheckSupported();
				}
				return;
			}
			if (this.Exception != null)
			{
				throw this.Exception;
			}
			throw new NotSupportedException(SR.Format(SR.XmlSerializerUnsupportedType, this.FullName));
		}

		// Token: 0x06003E82 RID: 16002 RVA: 0x001A3F58 File Offset: 0x001A2B58
		internal void CheckNeedConstructor()
		{
			if (!this.IsValueType && !this.IsAbstract && !this.HasDefaultConstructor)
			{
				this._flags |= TypeFlags.Unsupported;
				this._exception = new InvalidOperationException(SR.Format(SR.XmlConstructorInaccessible, this.FullName));
			}
		}

		// Token: 0x17000F8E RID: 3982
		// (get) Token: 0x06003E83 RID: 16003 RVA: 0x001A3FAA File Offset: 0x001A2BAA
		// (set) Token: 0x06003E84 RID: 16004 RVA: 0x001A3FB2 File Offset: 0x001A2BB2
		internal TypeDesc ArrayElementTypeDesc
		{
			get
			{
				return this._arrayElementTypeDesc;
			}
			set
			{
				this._arrayElementTypeDesc = value;
			}
		}

		// Token: 0x17000F8F RID: 3983
		// (get) Token: 0x06003E85 RID: 16005 RVA: 0x001A3FBB File Offset: 0x001A2BBB
		internal int Weight
		{
			get
			{
				return this._weight;
			}
		}

		// Token: 0x06003E86 RID: 16006 RVA: 0x001A3FC4 File Offset: 0x001A2BC4
		internal TypeDesc CreateArrayTypeDesc()
		{
			if (this._arrayTypeDesc == null)
			{
				this._arrayTypeDesc = new TypeDesc(null, this._name + "[]", this._fullName + "[]", TypeKind.Array, null, TypeFlags.Reference | (this._flags & TypeFlags.UseReflection), this);
			}
			return this._arrayTypeDesc;
		}

		// Token: 0x17000F90 RID: 3984
		// (get) Token: 0x06003E87 RID: 16007 RVA: 0x001A401C File Offset: 0x001A2C1C
		// (set) Token: 0x06003E88 RID: 16008 RVA: 0x001A4024 File Offset: 0x001A2C24
		internal TypeDesc BaseTypeDesc
		{
			get
			{
				return this._baseTypeDesc;
			}
			set
			{
				this._baseTypeDesc = value;
				this._weight = ((this._baseTypeDesc == null) ? 0 : (this._baseTypeDesc.Weight + 1));
			}
		}

		// Token: 0x06003E89 RID: 16009 RVA: 0x001A404C File Offset: 0x001A2C4C
		internal bool IsDerivedFrom(TypeDesc baseTypeDesc)
		{
			for (TypeDesc typeDesc = this; typeDesc != null; typeDesc = typeDesc.BaseTypeDesc)
			{
				if (typeDesc == baseTypeDesc)
				{
					return true;
				}
			}
			return baseTypeDesc.IsRoot;
		}

		// Token: 0x06003E8A RID: 16010 RVA: 0x001A4074 File Offset: 0x001A2C74
		internal static TypeDesc FindCommonBaseTypeDesc(TypeDesc[] typeDescs)
		{
			if (typeDescs.Length == 0)
			{
				return null;
			}
			TypeDesc typeDesc = null;
			int num = int.MaxValue;
			for (int i = 0; i < typeDescs.Length; i++)
			{
				int weight = typeDescs[i].Weight;
				if (weight < num)
				{
					num = weight;
					typeDesc = typeDescs[i];
				}
			}
			while (typeDesc != null)
			{
				int num2 = 0;
				while (num2 < typeDescs.Length && typeDescs[num2].IsDerivedFrom(typeDesc))
				{
					num2++;
				}
				if (num2 == typeDescs.Length)
				{
					break;
				}
				typeDesc = typeDesc.BaseTypeDesc;
			}
			return typeDesc;
		}

		// Token: 0x04002221 RID: 8737
		private readonly string _name;

		// Token: 0x04002222 RID: 8738
		private readonly string _fullName;

		// Token: 0x04002223 RID: 8739
		private string _cSharpName;

		// Token: 0x04002224 RID: 8740
		private TypeDesc _arrayElementTypeDesc;

		// Token: 0x04002225 RID: 8741
		private TypeDesc _arrayTypeDesc;

		// Token: 0x04002226 RID: 8742
		private TypeDesc _nullableTypeDesc;

		// Token: 0x04002227 RID: 8743
		private readonly TypeKind _kind;

		// Token: 0x04002228 RID: 8744
		private readonly XmlSchemaType _dataType;

		// Token: 0x04002229 RID: 8745
		private Type _type;

		// Token: 0x0400222A RID: 8746
		private TypeDesc _baseTypeDesc;

		// Token: 0x0400222B RID: 8747
		private TypeFlags _flags;

		// Token: 0x0400222C RID: 8748
		private readonly string _formatterName;

		// Token: 0x0400222D RID: 8749
		private readonly bool _isXsdType;

		// Token: 0x0400222E RID: 8750
		private bool _isMixed;

		// Token: 0x0400222F RID: 8751
		private int _weight;

		// Token: 0x04002230 RID: 8752
		private Exception _exception;
	}
}
