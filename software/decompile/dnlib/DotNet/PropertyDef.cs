using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;
using dnlib.Threading;

namespace dnlib.DotNet
{
	// Token: 0x02000105 RID: 261
	public abstract class PropertyDef : IHasConstant, ICodedToken, IMDTokenProvider, IHasCustomAttribute, IFullName, IHasSemantic, IMemberRef, IOwnerModule, IIsTypeOrMethod, IHasCustomDebugInformation, IMemberDef, IDnlibDef
	{
		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06000DA9 RID: 3497 RVA: 0x00022A85 File Offset: 0x00020C85
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.Property, this.rid);
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06000DAA RID: 3498 RVA: 0x00022A94 File Offset: 0x00020C94
		// (set) Token: 0x06000DAB RID: 3499 RVA: 0x00022A9C File Offset: 0x00020C9C
		public uint Rid
		{
			get
			{
				return this.rid;
			}
			set
			{
				this.rid = value;
			}
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06000DAC RID: 3500 RVA: 0x00022AA5 File Offset: 0x00020CA5
		public int HasConstantTag
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06000DAD RID: 3501 RVA: 0x00022AA8 File Offset: 0x00020CA8
		public int HasCustomAttributeTag
		{
			get
			{
				return 9;
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06000DAE RID: 3502 RVA: 0x00022AAC File Offset: 0x00020CAC
		public int HasSemanticTag
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06000DAF RID: 3503 RVA: 0x00022AAF File Offset: 0x00020CAF
		// (set) Token: 0x06000DB0 RID: 3504 RVA: 0x00022AB8 File Offset: 0x00020CB8
		public PropertyAttributes Attributes
		{
			get
			{
				return (PropertyAttributes)this.attributes;
			}
			set
			{
				this.attributes = (int)value;
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06000DB1 RID: 3505 RVA: 0x00022AC1 File Offset: 0x00020CC1
		// (set) Token: 0x06000DB2 RID: 3506 RVA: 0x00022AC9 File Offset: 0x00020CC9
		public UTF8String Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06000DB3 RID: 3507 RVA: 0x00022AD2 File Offset: 0x00020CD2
		// (set) Token: 0x06000DB4 RID: 3508 RVA: 0x00022ADA File Offset: 0x00020CDA
		public CallingConventionSig Type
		{
			get
			{
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06000DB5 RID: 3509 RVA: 0x00022AE3 File Offset: 0x00020CE3
		// (set) Token: 0x06000DB6 RID: 3510 RVA: 0x00022AFC File Offset: 0x00020CFC
		public Constant Constant
		{
			get
			{
				if (!this.constant_isInitialized)
				{
					this.InitializeConstant();
				}
				return this.constant;
			}
			set
			{
				this.theLock.EnterWriteLock();
				try
				{
					this.constant = value;
					this.constant_isInitialized = true;
				}
				finally
				{
					this.theLock.ExitWriteLock();
				}
			}
		}

		// Token: 0x06000DB7 RID: 3511 RVA: 0x00022B40 File Offset: 0x00020D40
		private void InitializeConstant()
		{
			this.theLock.EnterWriteLock();
			try
			{
				if (!this.constant_isInitialized)
				{
					this.constant = this.GetConstant_NoLock();
					this.constant_isInitialized = true;
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x06000DB8 RID: 3512 RVA: 0x00022B94 File Offset: 0x00020D94
		protected virtual Constant GetConstant_NoLock()
		{
			return null;
		}

		// Token: 0x06000DB9 RID: 3513 RVA: 0x00022B97 File Offset: 0x00020D97
		protected void ResetConstant()
		{
			this.constant_isInitialized = false;
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06000DBA RID: 3514 RVA: 0x00022BA0 File Offset: 0x00020DA0
		public CustomAttributeCollection CustomAttributes
		{
			get
			{
				if (this.customAttributes == null)
				{
					this.InitializeCustomAttributes();
				}
				return this.customAttributes;
			}
		}

		// Token: 0x06000DBB RID: 3515 RVA: 0x00022BB6 File Offset: 0x00020DB6
		protected virtual void InitializeCustomAttributes()
		{
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, new CustomAttributeCollection(), null);
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06000DBC RID: 3516 RVA: 0x00022BCA File Offset: 0x00020DCA
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 9;
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06000DBD RID: 3517 RVA: 0x00022BCE File Offset: 0x00020DCE
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06000DBE RID: 3518 RVA: 0x00022BDE File Offset: 0x00020DDE
		public IList<PdbCustomDebugInfo> CustomDebugInfos
		{
			get
			{
				if (this.customDebugInfos == null)
				{
					this.InitializeCustomDebugInfos();
				}
				return this.customDebugInfos;
			}
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x00022BF4 File Offset: 0x00020DF4
		protected virtual void InitializeCustomDebugInfos()
		{
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, new List<PdbCustomDebugInfo>(), null);
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06000DC0 RID: 3520 RVA: 0x00022C08 File Offset: 0x00020E08
		// (set) Token: 0x06000DC1 RID: 3521 RVA: 0x00022C34 File Offset: 0x00020E34
		public MethodDef GetMethod
		{
			get
			{
				if (this.otherMethods == null)
				{
					this.InitializePropertyMethods();
				}
				if (this.getMethods.Count != 0)
				{
					return this.getMethods[0];
				}
				return null;
			}
			set
			{
				if (this.otherMethods == null)
				{
					this.InitializePropertyMethods();
				}
				if (value == null)
				{
					this.getMethods.Clear();
					return;
				}
				if (this.getMethods.Count == 0)
				{
					this.getMethods.Add(value);
					return;
				}
				this.getMethods[0] = value;
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06000DC2 RID: 3522 RVA: 0x00022C85 File Offset: 0x00020E85
		// (set) Token: 0x06000DC3 RID: 3523 RVA: 0x00022CB0 File Offset: 0x00020EB0
		public MethodDef SetMethod
		{
			get
			{
				if (this.otherMethods == null)
				{
					this.InitializePropertyMethods();
				}
				if (this.setMethods.Count != 0)
				{
					return this.setMethods[0];
				}
				return null;
			}
			set
			{
				if (this.otherMethods == null)
				{
					this.InitializePropertyMethods();
				}
				if (value == null)
				{
					this.setMethods.Clear();
					return;
				}
				if (this.setMethods.Count == 0)
				{
					this.setMethods.Add(value);
					return;
				}
				this.setMethods[0] = value;
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06000DC4 RID: 3524 RVA: 0x00022D01 File Offset: 0x00020F01
		public IList<MethodDef> GetMethods
		{
			get
			{
				if (this.otherMethods == null)
				{
					this.InitializePropertyMethods();
				}
				return this.getMethods;
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06000DC5 RID: 3525 RVA: 0x00022D17 File Offset: 0x00020F17
		public IList<MethodDef> SetMethods
		{
			get
			{
				if (this.otherMethods == null)
				{
					this.InitializePropertyMethods();
				}
				return this.setMethods;
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06000DC6 RID: 3526 RVA: 0x00022D2D File Offset: 0x00020F2D
		public IList<MethodDef> OtherMethods
		{
			get
			{
				if (this.otherMethods == null)
				{
					this.InitializePropertyMethods();
				}
				return this.otherMethods;
			}
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x00022D44 File Offset: 0x00020F44
		private void InitializePropertyMethods()
		{
			this.theLock.EnterWriteLock();
			try
			{
				if (this.otherMethods == null)
				{
					this.InitializePropertyMethods_NoLock();
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x00022D88 File Offset: 0x00020F88
		protected virtual void InitializePropertyMethods_NoLock()
		{
			this.getMethods = new List<MethodDef>();
			this.setMethods = new List<MethodDef>();
			this.otherMethods = new List<MethodDef>();
		}

		// Token: 0x06000DC9 RID: 3529 RVA: 0x00022DAB File Offset: 0x00020FAB
		protected void ResetMethods()
		{
			this.otherMethods = null;
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06000DCA RID: 3530 RVA: 0x00022DB4 File Offset: 0x00020FB4
		public bool IsEmpty
		{
			get
			{
				return this.GetMethods.Count == 0 && this.setMethods.Count == 0 && this.otherMethods.Count == 0;
			}
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06000DCB RID: 3531 RVA: 0x00022DE0 File Offset: 0x00020FE0
		public bool HasCustomAttributes
		{
			get
			{
				return this.CustomAttributes.Count > 0;
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06000DCC RID: 3532 RVA: 0x00022DF0 File Offset: 0x00020FF0
		public bool HasOtherMethods
		{
			get
			{
				return this.OtherMethods.Count > 0;
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06000DCD RID: 3533 RVA: 0x00022E00 File Offset: 0x00021000
		public bool HasConstant
		{
			get
			{
				return this.Constant != null;
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06000DCE RID: 3534 RVA: 0x00022E10 File Offset: 0x00021010
		public ElementType ElementType
		{
			get
			{
				Constant constant = this.Constant;
				if (constant != null)
				{
					return constant.Type;
				}
				return ElementType.End;
			}
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06000DCF RID: 3535 RVA: 0x00022E2F File Offset: 0x0002102F
		// (set) Token: 0x06000DD0 RID: 3536 RVA: 0x00022E3C File Offset: 0x0002103C
		public PropertySig PropertySig
		{
			get
			{
				return this.type as PropertySig;
			}
			set
			{
				this.type = value;
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06000DD1 RID: 3537 RVA: 0x00022E45 File Offset: 0x00021045
		// (set) Token: 0x06000DD2 RID: 3538 RVA: 0x00022E50 File Offset: 0x00021050
		public TypeDef DeclaringType
		{
			get
			{
				return this.declaringType2;
			}
			set
			{
				TypeDef typeDef = this.DeclaringType2;
				if (typeDef == value)
				{
					return;
				}
				if (typeDef != null)
				{
					typeDef.Properties.Remove(this);
				}
				if (value != null)
				{
					value.Properties.Add(this);
				}
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x00022E88 File Offset: 0x00021088
		ITypeDefOrRef IMemberRef.DeclaringType
		{
			get
			{
				return this.declaringType2;
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06000DD4 RID: 3540 RVA: 0x00022E90 File Offset: 0x00021090
		// (set) Token: 0x06000DD5 RID: 3541 RVA: 0x00022E98 File Offset: 0x00021098
		public TypeDef DeclaringType2
		{
			get
			{
				return this.declaringType2;
			}
			set
			{
				this.declaringType2 = value;
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06000DD6 RID: 3542 RVA: 0x00022EA1 File Offset: 0x000210A1
		public ModuleDef Module
		{
			get
			{
				TypeDef typeDef = this.declaringType2;
				if (typeDef == null)
				{
					return null;
				}
				return typeDef.Module;
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06000DD7 RID: 3543 RVA: 0x00022EB4 File Offset: 0x000210B4
		public string FullName
		{
			get
			{
				TypeDef typeDef = this.declaringType2;
				return FullNameFactory.PropertyFullName((typeDef != null) ? typeDef.FullName : null, this.name, this.type, null, null);
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x00022EDB File Offset: 0x000210DB
		bool IIsTypeOrMethod.IsType
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x00022EDE File Offset: 0x000210DE
		bool IIsTypeOrMethod.IsMethod
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06000DDA RID: 3546 RVA: 0x00022EE1 File Offset: 0x000210E1
		bool IMemberRef.IsField
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06000DDB RID: 3547 RVA: 0x00022EE4 File Offset: 0x000210E4
		bool IMemberRef.IsTypeSpec
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06000DDC RID: 3548 RVA: 0x00022EE7 File Offset: 0x000210E7
		bool IMemberRef.IsTypeRef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06000DDD RID: 3549 RVA: 0x00022EEA File Offset: 0x000210EA
		bool IMemberRef.IsTypeDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06000DDE RID: 3550 RVA: 0x00022EED File Offset: 0x000210ED
		bool IMemberRef.IsMethodSpec
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06000DDF RID: 3551 RVA: 0x00022EF0 File Offset: 0x000210F0
		bool IMemberRef.IsMethodDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06000DE0 RID: 3552 RVA: 0x00022EF3 File Offset: 0x000210F3
		bool IMemberRef.IsMemberRef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06000DE1 RID: 3553 RVA: 0x00022EF6 File Offset: 0x000210F6
		bool IMemberRef.IsFieldDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06000DE2 RID: 3554 RVA: 0x00022EF9 File Offset: 0x000210F9
		bool IMemberRef.IsPropertyDef
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x00022EFC File Offset: 0x000210FC
		bool IMemberRef.IsEventDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06000DE4 RID: 3556 RVA: 0x00022EFF File Offset: 0x000210FF
		bool IMemberRef.IsGenericParam
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000DE5 RID: 3557 RVA: 0x00022F02 File Offset: 0x00021102
		private void ModifyAttributes(bool set, PropertyAttributes flags)
		{
			if (set)
			{
				this.attributes |= (int)flags;
				return;
			}
			this.attributes &= (int)(~(int)flags);
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06000DE6 RID: 3558 RVA: 0x00022F25 File Offset: 0x00021125
		// (set) Token: 0x06000DE7 RID: 3559 RVA: 0x00022F37 File Offset: 0x00021137
		public bool IsSpecialName
		{
			get
			{
				return ((ushort)this.attributes & 512) > 0;
			}
			set
			{
				this.ModifyAttributes(value, PropertyAttributes.SpecialName);
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x00022F45 File Offset: 0x00021145
		// (set) Token: 0x06000DE9 RID: 3561 RVA: 0x00022F57 File Offset: 0x00021157
		public bool IsRuntimeSpecialName
		{
			get
			{
				return ((ushort)this.attributes & 1024) > 0;
			}
			set
			{
				this.ModifyAttributes(value, PropertyAttributes.RTSpecialName);
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06000DEA RID: 3562 RVA: 0x00022F65 File Offset: 0x00021165
		// (set) Token: 0x06000DEB RID: 3563 RVA: 0x00022F77 File Offset: 0x00021177
		public bool HasDefault
		{
			get
			{
				return ((ushort)this.attributes & 4096) > 0;
			}
			set
			{
				this.ModifyAttributes(value, PropertyAttributes.HasDefault);
			}
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x00022F85 File Offset: 0x00021185
		public override string ToString()
		{
			return this.FullName;
		}

		// Token: 0x04000449 RID: 1097
		protected uint rid;

		// Token: 0x0400044A RID: 1098
		private readonly Lock theLock = Lock.Create();

		// Token: 0x0400044B RID: 1099
		protected int attributes;

		// Token: 0x0400044C RID: 1100
		protected UTF8String name;

		// Token: 0x0400044D RID: 1101
		protected CallingConventionSig type;

		// Token: 0x0400044E RID: 1102
		protected Constant constant;

		// Token: 0x0400044F RID: 1103
		protected bool constant_isInitialized;

		// Token: 0x04000450 RID: 1104
		protected CustomAttributeCollection customAttributes;

		// Token: 0x04000451 RID: 1105
		protected IList<PdbCustomDebugInfo> customDebugInfos;

		// Token: 0x04000452 RID: 1106
		protected IList<MethodDef> getMethods;

		// Token: 0x04000453 RID: 1107
		protected IList<MethodDef> setMethods;

		// Token: 0x04000454 RID: 1108
		protected IList<MethodDef> otherMethods;

		// Token: 0x04000455 RID: 1109
		protected TypeDef declaringType2;
	}
}
