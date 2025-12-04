using System;
using System.Reflection;

namespace System.Xml.Serialization
{
	// Token: 0x020005C4 RID: 1476
	internal class FieldModel
	{
		// Token: 0x06003CB4 RID: 15540 RVA: 0x00198EF6 File Offset: 0x00197AF6
		internal FieldModel(string name, Type fieldType, TypeDesc fieldTypeDesc, bool checkSpecified, bool checkShouldPersist) : this(name, fieldType, fieldTypeDesc, checkSpecified, checkShouldPersist, false)
		{
		}

		// Token: 0x06003CB5 RID: 15541 RVA: 0x00198F06 File Offset: 0x00197B06
		internal FieldModel(string name, Type fieldType, TypeDesc fieldTypeDesc, bool checkSpecified, bool checkShouldPersist, bool readOnly)
		{
			this._fieldTypeDesc = fieldTypeDesc;
			this._name = name;
			this._fieldType = fieldType;
			this._checkSpecified = (checkSpecified ? SpecifiedAccessor.ReadWrite : SpecifiedAccessor.None);
			this._checkShouldPersist = checkShouldPersist;
			this._readOnly = readOnly;
		}

		// Token: 0x06003CB6 RID: 15542 RVA: 0x00198F44 File Offset: 0x00197B44
		internal FieldModel(MemberInfo memberInfo, Type fieldType, TypeDesc fieldTypeDesc)
		{
			this._name = memberInfo.Name;
			this._fieldType = fieldType;
			this._fieldTypeDesc = fieldTypeDesc;
			this._memberInfo = memberInfo;
			this._checkShouldPersistMethodInfo = memberInfo.DeclaringType.GetMethod("ShouldSerialize" + memberInfo.Name, Array.Empty<Type>());
			this._checkShouldPersist = (this._checkShouldPersistMethodInfo != null);
			FieldInfo field = memberInfo.DeclaringType.GetField(memberInfo.Name + "Specified");
			if (field != null)
			{
				if (field.FieldType != typeof(bool))
				{
					throw new InvalidOperationException(SR.Format(SR.XmlInvalidSpecifiedType, field.Name, field.FieldType.FullName, typeof(bool).FullName));
				}
				this._checkSpecified = (field.IsInitOnly ? SpecifiedAccessor.ReadOnly : SpecifiedAccessor.ReadWrite);
				this._checkSpecifiedMemberInfo = field;
			}
			else
			{
				PropertyInfo property = memberInfo.DeclaringType.GetProperty(memberInfo.Name + "Specified");
				if (property != null)
				{
					if (StructModel.CheckPropertyRead(property))
					{
						this._checkSpecified = (property.CanWrite ? SpecifiedAccessor.ReadWrite : SpecifiedAccessor.ReadOnly);
						this._checkSpecifiedMemberInfo = property;
					}
					if (this._checkSpecified != SpecifiedAccessor.None && property.PropertyType != typeof(bool))
					{
						throw new InvalidOperationException(SR.Format(SR.XmlInvalidSpecifiedType, property.Name, property.PropertyType.FullName, typeof(bool).FullName));
					}
				}
			}
			if (memberInfo is PropertyInfo)
			{
				this._readOnly = !((PropertyInfo)memberInfo).CanWrite;
				this._isProperty = true;
				return;
			}
			if (memberInfo is FieldInfo)
			{
				this._readOnly = ((FieldInfo)memberInfo).IsInitOnly;
			}
		}

		// Token: 0x17000F29 RID: 3881
		// (get) Token: 0x06003CB7 RID: 15543 RVA: 0x0019910C File Offset: 0x00197D0C
		internal string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000F2A RID: 3882
		// (get) Token: 0x06003CB8 RID: 15544 RVA: 0x00199114 File Offset: 0x00197D14
		internal Type FieldType
		{
			get
			{
				return this._fieldType;
			}
		}

		// Token: 0x17000F2B RID: 3883
		// (get) Token: 0x06003CB9 RID: 15545 RVA: 0x0019911C File Offset: 0x00197D1C
		internal TypeDesc FieldTypeDesc
		{
			get
			{
				return this._fieldTypeDesc;
			}
		}

		// Token: 0x17000F2C RID: 3884
		// (get) Token: 0x06003CBA RID: 15546 RVA: 0x00199124 File Offset: 0x00197D24
		internal bool CheckShouldPersist
		{
			get
			{
				return this._checkShouldPersist;
			}
		}

		// Token: 0x17000F2D RID: 3885
		// (get) Token: 0x06003CBB RID: 15547 RVA: 0x0019912C File Offset: 0x00197D2C
		internal SpecifiedAccessor CheckSpecified
		{
			get
			{
				return this._checkSpecified;
			}
		}

		// Token: 0x17000F2E RID: 3886
		// (get) Token: 0x06003CBC RID: 15548 RVA: 0x00199134 File Offset: 0x00197D34
		internal MemberInfo MemberInfo
		{
			get
			{
				return this._memberInfo;
			}
		}

		// Token: 0x17000F2F RID: 3887
		// (get) Token: 0x06003CBD RID: 15549 RVA: 0x0019913C File Offset: 0x00197D3C
		internal MemberInfo CheckSpecifiedMemberInfo
		{
			get
			{
				return this._checkSpecifiedMemberInfo;
			}
		}

		// Token: 0x17000F30 RID: 3888
		// (get) Token: 0x06003CBE RID: 15550 RVA: 0x00199144 File Offset: 0x00197D44
		internal MethodInfo CheckShouldPersistMethodInfo
		{
			get
			{
				return this._checkShouldPersistMethodInfo;
			}
		}

		// Token: 0x17000F31 RID: 3889
		// (get) Token: 0x06003CBF RID: 15551 RVA: 0x0019914C File Offset: 0x00197D4C
		internal bool ReadOnly
		{
			get
			{
				return this._readOnly;
			}
		}

		// Token: 0x17000F32 RID: 3890
		// (get) Token: 0x06003CC0 RID: 15552 RVA: 0x00199154 File Offset: 0x00197D54
		internal bool IsProperty
		{
			get
			{
				return this._isProperty;
			}
		}

		// Token: 0x0400215B RID: 8539
		private readonly SpecifiedAccessor _checkSpecified;

		// Token: 0x0400215C RID: 8540
		private readonly MemberInfo _memberInfo;

		// Token: 0x0400215D RID: 8541
		private readonly MemberInfo _checkSpecifiedMemberInfo;

		// Token: 0x0400215E RID: 8542
		private readonly MethodInfo _checkShouldPersistMethodInfo;

		// Token: 0x0400215F RID: 8543
		private readonly bool _checkShouldPersist;

		// Token: 0x04002160 RID: 8544
		private readonly bool _readOnly;

		// Token: 0x04002161 RID: 8545
		private readonly bool _isProperty;

		// Token: 0x04002162 RID: 8546
		private readonly Type _fieldType;

		// Token: 0x04002163 RID: 8547
		private readonly string _name;

		// Token: 0x04002164 RID: 8548
		private readonly TypeDesc _fieldTypeDesc;
	}
}
