using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.Emit;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;
using dnlib.Threading;
using dnlib.Utils;

namespace dnlib.DotNet
{
	// Token: 0x02000130 RID: 304
	public abstract class TypeDef : ITypeDefOrRef, ICodedToken, IMDTokenProvider, IHasCustomAttribute, IMemberRefParent, IFullName, IType, IOwnerModule, IGenericParameterProvider, IIsTypeOrMethod, IContainsGenericParameter, ITokenOperand, IMemberRef, IHasDeclSecurity, ITypeOrMethodDef, IHasCustomDebugInformation, IListListener<FieldDef>, IListListener<MethodDef>, IListListener<TypeDef>, IListListener<EventDef>, IListListener<PropertyDef>, IListListener<GenericParam>, IMemberRefResolver, IMemberDef, IDnlibDef
	{
		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x06001015 RID: 4117 RVA: 0x0002C144 File Offset: 0x0002A344
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.TypeDef, this.rid);
			}
		}

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06001016 RID: 4118 RVA: 0x0002C152 File Offset: 0x0002A352
		// (set) Token: 0x06001017 RID: 4119 RVA: 0x0002C15A File Offset: 0x0002A35A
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

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x06001018 RID: 4120 RVA: 0x0002C163 File Offset: 0x0002A363
		public int TypeDefOrRefTag
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x06001019 RID: 4121 RVA: 0x0002C166 File Offset: 0x0002A366
		public int HasCustomAttributeTag
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x0600101A RID: 4122 RVA: 0x0002C169 File Offset: 0x0002A369
		public int HasDeclSecurityTag
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x0600101B RID: 4123 RVA: 0x0002C16C File Offset: 0x0002A36C
		public int MemberRefParentTag
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x0600101C RID: 4124 RVA: 0x0002C16F File Offset: 0x0002A36F
		public int TypeOrMethodDefTag
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x0600101D RID: 4125 RVA: 0x0002C172 File Offset: 0x0002A372
		int IGenericParameterProvider.NumberOfGenericParameters
		{
			get
			{
				return this.GenericParameters.Count;
			}
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x0600101E RID: 4126 RVA: 0x0002C17F File Offset: 0x0002A37F
		string IType.TypeName
		{
			get
			{
				return FullNameFactory.Name(this, false, null);
			}
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x0600101F RID: 4127 RVA: 0x0002C189 File Offset: 0x0002A389
		public string ReflectionName
		{
			get
			{
				return FullNameFactory.Name(this, true, null);
			}
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06001020 RID: 4128 RVA: 0x0002C193 File Offset: 0x0002A393
		string IType.Namespace
		{
			get
			{
				return FullNameFactory.Namespace(this, false, null);
			}
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x06001021 RID: 4129 RVA: 0x0002C19D File Offset: 0x0002A39D
		public string ReflectionNamespace
		{
			get
			{
				return FullNameFactory.Namespace(this, true, null);
			}
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x06001022 RID: 4130 RVA: 0x0002C1A7 File Offset: 0x0002A3A7
		public string FullName
		{
			get
			{
				return FullNameFactory.FullName(this, false, null, null);
			}
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x06001023 RID: 4131 RVA: 0x0002C1B2 File Offset: 0x0002A3B2
		public string ReflectionFullName
		{
			get
			{
				return FullNameFactory.FullName(this, true, null, null);
			}
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x06001024 RID: 4132 RVA: 0x0002C1BD File Offset: 0x0002A3BD
		public string AssemblyQualifiedName
		{
			get
			{
				return FullNameFactory.AssemblyQualifiedName(this, null, null);
			}
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x06001025 RID: 4133 RVA: 0x0002C1C7 File Offset: 0x0002A3C7
		public IAssembly DefinitionAssembly
		{
			get
			{
				return FullNameFactory.DefinitionAssembly(this);
			}
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x06001026 RID: 4134 RVA: 0x0002C1CF File Offset: 0x0002A3CF
		public IScope Scope
		{
			get
			{
				return this.Module;
			}
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06001027 RID: 4135 RVA: 0x0002C1D7 File Offset: 0x0002A3D7
		public ITypeDefOrRef ScopeType
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x06001028 RID: 4136 RVA: 0x0002C1DA File Offset: 0x0002A3DA
		public bool ContainsGenericParameter
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x06001029 RID: 4137 RVA: 0x0002C1DD File Offset: 0x0002A3DD
		public ModuleDef Module
		{
			get
			{
				return FullNameFactory.OwnerModule(this);
			}
		}

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x0600102A RID: 4138 RVA: 0x0002C1E5 File Offset: 0x0002A3E5
		// (set) Token: 0x0600102B RID: 4139 RVA: 0x0002C1FC File Offset: 0x0002A3FC
		internal ModuleDef Module2
		{
			get
			{
				if (!this.module2_isInitialized)
				{
					this.InitializeModule2();
				}
				return this.module2;
			}
			set
			{
				this.theLock.EnterWriteLock();
				try
				{
					this.module2 = value;
					this.module2_isInitialized = true;
				}
				finally
				{
					this.theLock.ExitWriteLock();
				}
			}
		}

		// Token: 0x0600102C RID: 4140 RVA: 0x0002C240 File Offset: 0x0002A440
		private void InitializeModule2()
		{
			this.theLock.EnterWriteLock();
			try
			{
				if (!this.module2_isInitialized)
				{
					this.module2 = this.GetModule2_NoLock();
					this.module2_isInitialized = true;
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x0600102D RID: 4141 RVA: 0x0002C294 File Offset: 0x0002A494
		protected virtual ModuleDef GetModule2_NoLock()
		{
			return null;
		}

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x0600102E RID: 4142 RVA: 0x0002C297 File Offset: 0x0002A497
		bool IIsTypeOrMethod.IsType
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000552 RID: 1362
		// (get) Token: 0x0600102F RID: 4143 RVA: 0x0002C29A File Offset: 0x0002A49A
		bool IIsTypeOrMethod.IsMethod
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000553 RID: 1363
		// (get) Token: 0x06001030 RID: 4144 RVA: 0x0002C29D File Offset: 0x0002A49D
		bool IMemberRef.IsField
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000554 RID: 1364
		// (get) Token: 0x06001031 RID: 4145 RVA: 0x0002C2A0 File Offset: 0x0002A4A0
		bool IMemberRef.IsTypeSpec
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x06001032 RID: 4146 RVA: 0x0002C2A3 File Offset: 0x0002A4A3
		bool IMemberRef.IsTypeRef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x06001033 RID: 4147 RVA: 0x0002C2A6 File Offset: 0x0002A4A6
		bool IMemberRef.IsTypeDef
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x06001034 RID: 4148 RVA: 0x0002C2A9 File Offset: 0x0002A4A9
		bool IMemberRef.IsMethodSpec
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x06001035 RID: 4149 RVA: 0x0002C2AC File Offset: 0x0002A4AC
		bool IMemberRef.IsMethodDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06001036 RID: 4150 RVA: 0x0002C2AF File Offset: 0x0002A4AF
		bool IMemberRef.IsMemberRef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06001037 RID: 4151 RVA: 0x0002C2B2 File Offset: 0x0002A4B2
		bool IMemberRef.IsFieldDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06001038 RID: 4152 RVA: 0x0002C2B5 File Offset: 0x0002A4B5
		bool IMemberRef.IsPropertyDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06001039 RID: 4153 RVA: 0x0002C2B8 File Offset: 0x0002A4B8
		bool IMemberRef.IsEventDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x0600103A RID: 4154 RVA: 0x0002C2BB File Offset: 0x0002A4BB
		bool IMemberRef.IsGenericParam
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x0600103B RID: 4155 RVA: 0x0002C2BE File Offset: 0x0002A4BE
		// (set) Token: 0x0600103C RID: 4156 RVA: 0x0002C2C6 File Offset: 0x0002A4C6
		public TypeAttributes Attributes
		{
			get
			{
				return (TypeAttributes)this.attributes;
			}
			set
			{
				this.attributes = (int)value;
			}
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x0600103D RID: 4157 RVA: 0x0002C2CF File Offset: 0x0002A4CF
		// (set) Token: 0x0600103E RID: 4158 RVA: 0x0002C2D7 File Offset: 0x0002A4D7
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

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x0600103F RID: 4159 RVA: 0x0002C2E0 File Offset: 0x0002A4E0
		// (set) Token: 0x06001040 RID: 4160 RVA: 0x0002C2E8 File Offset: 0x0002A4E8
		public UTF8String Namespace
		{
			get
			{
				return this.@namespace;
			}
			set
			{
				this.@namespace = value;
			}
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x06001041 RID: 4161 RVA: 0x0002C2F1 File Offset: 0x0002A4F1
		// (set) Token: 0x06001042 RID: 4162 RVA: 0x0002C308 File Offset: 0x0002A508
		public ITypeDefOrRef BaseType
		{
			get
			{
				if (!this.baseType_isInitialized)
				{
					this.InitializeBaseType();
				}
				return this.baseType;
			}
			set
			{
				this.theLock.EnterWriteLock();
				try
				{
					this.baseType = value;
					this.baseType_isInitialized = true;
				}
				finally
				{
					this.theLock.ExitWriteLock();
				}
			}
		}

		// Token: 0x06001043 RID: 4163 RVA: 0x0002C34C File Offset: 0x0002A54C
		private void InitializeBaseType()
		{
			this.theLock.EnterWriteLock();
			try
			{
				if (!this.baseType_isInitialized)
				{
					this.baseType = this.GetBaseType_NoLock();
					this.baseType_isInitialized = true;
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x06001044 RID: 4164 RVA: 0x0002C3A0 File Offset: 0x0002A5A0
		protected virtual ITypeDefOrRef GetBaseType_NoLock()
		{
			return null;
		}

		// Token: 0x06001045 RID: 4165 RVA: 0x0002C3A3 File Offset: 0x0002A5A3
		protected void ResetBaseType()
		{
			this.baseType_isInitialized = false;
		}

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x06001046 RID: 4166 RVA: 0x0002C3AC File Offset: 0x0002A5AC
		public IList<FieldDef> Fields
		{
			get
			{
				if (this.fields == null)
				{
					this.InitializeFields();
				}
				return this.fields;
			}
		}

		// Token: 0x06001047 RID: 4167 RVA: 0x0002C3C2 File Offset: 0x0002A5C2
		protected virtual void InitializeFields()
		{
			Interlocked.CompareExchange<LazyList<FieldDef>>(ref this.fields, new LazyList<FieldDef>(this), null);
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06001048 RID: 4168 RVA: 0x0002C3D7 File Offset: 0x0002A5D7
		public IList<MethodDef> Methods
		{
			get
			{
				if (this.methods == null)
				{
					this.InitializeMethods();
				}
				return this.methods;
			}
		}

		// Token: 0x06001049 RID: 4169 RVA: 0x0002C3ED File Offset: 0x0002A5ED
		protected virtual void InitializeMethods()
		{
			Interlocked.CompareExchange<LazyList<MethodDef>>(ref this.methods, new LazyList<MethodDef>(this), null);
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x0600104A RID: 4170 RVA: 0x0002C402 File Offset: 0x0002A602
		public IList<GenericParam> GenericParameters
		{
			get
			{
				if (this.genericParameters == null)
				{
					this.InitializeGenericParameters();
				}
				return this.genericParameters;
			}
		}

		// Token: 0x0600104B RID: 4171 RVA: 0x0002C418 File Offset: 0x0002A618
		protected virtual void InitializeGenericParameters()
		{
			Interlocked.CompareExchange<LazyList<GenericParam>>(ref this.genericParameters, new LazyList<GenericParam>(this), null);
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x0600104C RID: 4172 RVA: 0x0002C42D File Offset: 0x0002A62D
		public IList<InterfaceImpl> Interfaces
		{
			get
			{
				if (this.interfaces == null)
				{
					this.InitializeInterfaces();
				}
				return this.interfaces;
			}
		}

		// Token: 0x0600104D RID: 4173 RVA: 0x0002C443 File Offset: 0x0002A643
		protected virtual void InitializeInterfaces()
		{
			Interlocked.CompareExchange<IList<InterfaceImpl>>(ref this.interfaces, new List<InterfaceImpl>(), null);
		}

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x0600104E RID: 4174 RVA: 0x0002C457 File Offset: 0x0002A657
		public IList<DeclSecurity> DeclSecurities
		{
			get
			{
				if (this.declSecurities == null)
				{
					this.InitializeDeclSecurities();
				}
				return this.declSecurities;
			}
		}

		// Token: 0x0600104F RID: 4175 RVA: 0x0002C46D File Offset: 0x0002A66D
		protected virtual void InitializeDeclSecurities()
		{
			Interlocked.CompareExchange<IList<DeclSecurity>>(ref this.declSecurities, new List<DeclSecurity>(), null);
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x06001050 RID: 4176 RVA: 0x0002C481 File Offset: 0x0002A681
		// (set) Token: 0x06001051 RID: 4177 RVA: 0x0002C498 File Offset: 0x0002A698
		public ClassLayout ClassLayout
		{
			get
			{
				if (!this.classLayout_isInitialized)
				{
					this.InitializeClassLayout();
				}
				return this.classLayout;
			}
			set
			{
				this.theLock.EnterWriteLock();
				try
				{
					this.classLayout = value;
					this.classLayout_isInitialized = true;
				}
				finally
				{
					this.theLock.ExitWriteLock();
				}
			}
		}

		// Token: 0x06001052 RID: 4178 RVA: 0x0002C4DC File Offset: 0x0002A6DC
		private void InitializeClassLayout()
		{
			this.theLock.EnterWriteLock();
			try
			{
				if (!this.classLayout_isInitialized)
				{
					this.classLayout = this.GetClassLayout_NoLock();
					this.classLayout_isInitialized = true;
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x06001053 RID: 4179 RVA: 0x0002C530 File Offset: 0x0002A730
		private ClassLayout GetOrCreateClassLayout()
		{
			ClassLayout classLayout = this.ClassLayout;
			if (classLayout != null)
			{
				return classLayout;
			}
			Interlocked.CompareExchange<ClassLayout>(ref this.classLayout, new ClassLayoutUser(0, 0U), null);
			return this.classLayout;
		}

		// Token: 0x06001054 RID: 4180 RVA: 0x0002C563 File Offset: 0x0002A763
		protected virtual ClassLayout GetClassLayout_NoLock()
		{
			return null;
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06001055 RID: 4181 RVA: 0x0002C566 File Offset: 0x0002A766
		public bool HasDeclSecurities
		{
			get
			{
				return this.DeclSecurities.Count > 0;
			}
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x06001056 RID: 4182 RVA: 0x0002C576 File Offset: 0x0002A776
		// (set) Token: 0x06001057 RID: 4183 RVA: 0x0002C58C File Offset: 0x0002A78C
		public TypeDef DeclaringType
		{
			get
			{
				if (!this.declaringType2_isInitialized)
				{
					this.InitializeDeclaringType2();
				}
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
					typeDef.NestedTypes.Remove(this);
				}
				if (value != null)
				{
					value.NestedTypes.Add(this);
				}
				this.Module2 = null;
			}
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x06001058 RID: 4184 RVA: 0x0002C5CB File Offset: 0x0002A7CB
		ITypeDefOrRef IMemberRef.DeclaringType
		{
			get
			{
				return this.DeclaringType;
			}
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06001059 RID: 4185 RVA: 0x0002C5D3 File Offset: 0x0002A7D3
		// (set) Token: 0x0600105A RID: 4186 RVA: 0x0002C5EC File Offset: 0x0002A7EC
		public TypeDef DeclaringType2
		{
			get
			{
				if (!this.declaringType2_isInitialized)
				{
					this.InitializeDeclaringType2();
				}
				return this.declaringType2;
			}
			set
			{
				this.theLock.EnterWriteLock();
				try
				{
					this.declaringType2 = value;
					this.declaringType2_isInitialized = true;
				}
				finally
				{
					this.theLock.ExitWriteLock();
				}
			}
		}

		// Token: 0x0600105B RID: 4187 RVA: 0x0002C630 File Offset: 0x0002A830
		private void InitializeDeclaringType2()
		{
			this.theLock.EnterWriteLock();
			try
			{
				if (!this.declaringType2_isInitialized)
				{
					this.declaringType2 = this.GetDeclaringType2_NoLock();
					this.declaringType2_isInitialized = true;
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x0600105C RID: 4188 RVA: 0x0002C684 File Offset: 0x0002A884
		protected virtual TypeDef GetDeclaringType2_NoLock()
		{
			return null;
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x0600105D RID: 4189 RVA: 0x0002C687 File Offset: 0x0002A887
		public IList<TypeDef> NestedTypes
		{
			get
			{
				if (this.nestedTypes == null)
				{
					this.InitializeNestedTypes();
				}
				return this.nestedTypes;
			}
		}

		// Token: 0x0600105E RID: 4190 RVA: 0x0002C69D File Offset: 0x0002A89D
		protected virtual void InitializeNestedTypes()
		{
			Interlocked.CompareExchange<LazyList<TypeDef>>(ref this.nestedTypes, new LazyList<TypeDef>(this), null);
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x0600105F RID: 4191 RVA: 0x0002C6B2 File Offset: 0x0002A8B2
		public IList<EventDef> Events
		{
			get
			{
				if (this.events == null)
				{
					this.InitializeEvents();
				}
				return this.events;
			}
		}

		// Token: 0x06001060 RID: 4192 RVA: 0x0002C6C8 File Offset: 0x0002A8C8
		protected virtual void InitializeEvents()
		{
			Interlocked.CompareExchange<LazyList<EventDef>>(ref this.events, new LazyList<EventDef>(this), null);
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06001061 RID: 4193 RVA: 0x0002C6DD File Offset: 0x0002A8DD
		public IList<PropertyDef> Properties
		{
			get
			{
				if (this.properties == null)
				{
					this.InitializeProperties();
				}
				return this.properties;
			}
		}

		// Token: 0x06001062 RID: 4194 RVA: 0x0002C6F3 File Offset: 0x0002A8F3
		protected virtual void InitializeProperties()
		{
			Interlocked.CompareExchange<LazyList<PropertyDef>>(ref this.properties, new LazyList<PropertyDef>(this), null);
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x06001063 RID: 4195 RVA: 0x0002C708 File Offset: 0x0002A908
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

		// Token: 0x06001064 RID: 4196 RVA: 0x0002C71E File Offset: 0x0002A91E
		protected virtual void InitializeCustomAttributes()
		{
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, new CustomAttributeCollection(), null);
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06001065 RID: 4197 RVA: 0x0002C732 File Offset: 0x0002A932
		public bool HasCustomAttributes
		{
			get
			{
				return this.CustomAttributes.Count > 0;
			}
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06001066 RID: 4198 RVA: 0x0002C742 File Offset: 0x0002A942
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06001067 RID: 4199 RVA: 0x0002C745 File Offset: 0x0002A945
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06001068 RID: 4200 RVA: 0x0002C755 File Offset: 0x0002A955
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

		// Token: 0x06001069 RID: 4201 RVA: 0x0002C76B File Offset: 0x0002A96B
		protected virtual void InitializeCustomDebugInfos()
		{
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, new List<PdbCustomDebugInfo>(), null);
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x0600106A RID: 4202 RVA: 0x0002C77F File Offset: 0x0002A97F
		public bool HasFields
		{
			get
			{
				return this.Fields.Count > 0;
			}
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x0600106B RID: 4203 RVA: 0x0002C78F File Offset: 0x0002A98F
		public bool HasMethods
		{
			get
			{
				return this.Methods.Count > 0;
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x0600106C RID: 4204 RVA: 0x0002C79F File Offset: 0x0002A99F
		public bool HasGenericParameters
		{
			get
			{
				return this.GenericParameters.Count > 0;
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x0600106D RID: 4205 RVA: 0x0002C7AF File Offset: 0x0002A9AF
		public bool HasEvents
		{
			get
			{
				return this.Events.Count > 0;
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x0600106E RID: 4206 RVA: 0x0002C7BF File Offset: 0x0002A9BF
		public bool HasProperties
		{
			get
			{
				return this.Properties.Count > 0;
			}
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x0600106F RID: 4207 RVA: 0x0002C7CF File Offset: 0x0002A9CF
		public bool HasNestedTypes
		{
			get
			{
				return this.NestedTypes.Count > 0;
			}
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06001070 RID: 4208 RVA: 0x0002C7DF File Offset: 0x0002A9DF
		public bool HasInterfaces
		{
			get
			{
				return this.Interfaces.Count > 0;
			}
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06001071 RID: 4209 RVA: 0x0002C7EF File Offset: 0x0002A9EF
		public bool HasClassLayout
		{
			get
			{
				return this.ClassLayout != null;
			}
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06001072 RID: 4210 RVA: 0x0002C800 File Offset: 0x0002AA00
		// (set) Token: 0x06001073 RID: 4211 RVA: 0x0002C823 File Offset: 0x0002AA23
		public ushort PackingSize
		{
			get
			{
				ClassLayout classLayout = this.ClassLayout;
				if (classLayout != null)
				{
					return classLayout.PackingSize;
				}
				return ushort.MaxValue;
			}
			set
			{
				this.GetOrCreateClassLayout().PackingSize = value;
			}
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06001074 RID: 4212 RVA: 0x0002C834 File Offset: 0x0002AA34
		// (set) Token: 0x06001075 RID: 4213 RVA: 0x0002C853 File Offset: 0x0002AA53
		public uint ClassSize
		{
			get
			{
				ClassLayout classLayout = this.ClassLayout;
				if (classLayout != null)
				{
					return classLayout.ClassSize;
				}
				return uint.MaxValue;
			}
			set
			{
				this.GetOrCreateClassLayout().ClassSize = value;
			}
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06001076 RID: 4214 RVA: 0x0002C864 File Offset: 0x0002AA64
		public bool IsValueType
		{
			get
			{
				if ((this.Attributes & TypeAttributes.ClassSemanticsMask) != TypeAttributes.NotPublic)
				{
					return false;
				}
				ITypeDefOrRef typeDefOrRef = this.BaseType;
				if (typeDefOrRef == null)
				{
					return false;
				}
				if (!typeDefOrRef.DefinitionAssembly.IsCorLib())
				{
					return false;
				}
				TypeRef typeRef = typeDefOrRef as TypeRef;
				UTF8String left;
				UTF8String left2;
				if (typeRef != null)
				{
					left = typeRef.Name;
					left2 = typeRef.Namespace;
				}
				else
				{
					TypeDef typeDef = typeDefOrRef as TypeDef;
					if (typeDef == null)
					{
						return false;
					}
					left = typeDef.Name;
					left2 = typeDef.Namespace;
				}
				return !(left2 != TypeDef.systemString) && (!(left != TypeDef.valueTypeString) || !(left != TypeDef.enumString)) && (!this.DefinitionAssembly.IsCorLib() || !(this.Name == TypeDef.enumString) || !(this.Namespace == TypeDef.systemString));
			}
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06001077 RID: 4215 RVA: 0x0002C934 File Offset: 0x0002AB34
		public bool IsEnum
		{
			get
			{
				if ((this.Attributes & TypeAttributes.ClassSemanticsMask) != TypeAttributes.NotPublic)
				{
					return false;
				}
				ITypeDefOrRef typeDefOrRef = this.BaseType;
				if (typeDefOrRef == null)
				{
					return false;
				}
				if (!typeDefOrRef.DefinitionAssembly.IsCorLib())
				{
					return false;
				}
				TypeRef typeRef = typeDefOrRef as TypeRef;
				if (typeRef != null)
				{
					return typeRef.Namespace == TypeDef.systemString && typeRef.Name == TypeDef.enumString;
				}
				TypeDef typeDef = typeDefOrRef as TypeDef;
				return typeDef != null && typeDef.Namespace == TypeDef.systemString && typeDef.Name == TypeDef.enumString;
			}
		}

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06001078 RID: 4216 RVA: 0x0002C9C8 File Offset: 0x0002ABC8
		public bool IsDelegate
		{
			get
			{
				if ((this.Attributes & (TypeAttributes.ClassSemanticsMask | TypeAttributes.Abstract)) != TypeAttributes.NotPublic)
				{
					return false;
				}
				ITypeDefOrRef typeDefOrRef = this.BaseType;
				if (typeDefOrRef == null)
				{
					return false;
				}
				if (!typeDefOrRef.DefinitionAssembly.IsCorLib())
				{
					return false;
				}
				TypeRef typeRef = typeDefOrRef as TypeRef;
				if (typeRef != null)
				{
					return typeRef.Namespace == TypeDef.systemString && typeRef.Name == TypeDef.multicastDelegateString;
				}
				TypeDef typeDef = typeDefOrRef as TypeDef;
				return typeDef != null && typeDef.Namespace == TypeDef.systemString && typeDef.Name == TypeDef.multicastDelegateString;
			}
		}

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06001079 RID: 4217 RVA: 0x0002CA5F File Offset: 0x0002AC5F
		public bool IsNested
		{
			get
			{
				return this.DeclaringType != null;
			}
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x0600107A RID: 4218 RVA: 0x0002CA6D File Offset: 0x0002AC6D
		public bool IsPrimitive
		{
			get
			{
				return this.IsPrimitive();
			}
		}

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x0600107B RID: 4219 RVA: 0x0002CA75 File Offset: 0x0002AC75
		public bool IsEquivalent
		{
			get
			{
				return TIAHelper.IsTypeDefEquivalent(this);
			}
		}

		// Token: 0x0600107C RID: 4220 RVA: 0x0002CA7D File Offset: 0x0002AC7D
		private void ModifyAttributes(TypeAttributes andMask, TypeAttributes orMask)
		{
			this.attributes = ((this.attributes & (int)andMask) | (int)orMask);
		}

		// Token: 0x0600107D RID: 4221 RVA: 0x0002CA8F File Offset: 0x0002AC8F
		private void ModifyAttributes(bool set, TypeAttributes flags)
		{
			if (set)
			{
				this.attributes |= (int)flags;
				return;
			}
			this.attributes &= (int)(~(int)flags);
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x0600107E RID: 4222 RVA: 0x0002CAB2 File Offset: 0x0002ACB2
		// (set) Token: 0x0600107F RID: 4223 RVA: 0x0002CABC File Offset: 0x0002ACBC
		public TypeAttributes Visibility
		{
			get
			{
				return (TypeAttributes)(this.attributes & 7);
			}
			set
			{
				this.ModifyAttributes(~TypeAttributes.VisibilityMask, value & TypeAttributes.VisibilityMask);
			}
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06001080 RID: 4224 RVA: 0x0002CAC9 File Offset: 0x0002ACC9
		public bool IsNotPublic
		{
			get
			{
				return (this.attributes & 7) == 0;
			}
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06001081 RID: 4225 RVA: 0x0002CAD6 File Offset: 0x0002ACD6
		public bool IsPublic
		{
			get
			{
				return (this.attributes & 7) == 1;
			}
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06001082 RID: 4226 RVA: 0x0002CAE3 File Offset: 0x0002ACE3
		public bool IsNestedPublic
		{
			get
			{
				return (this.attributes & 7) == 2;
			}
		}

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06001083 RID: 4227 RVA: 0x0002CAF0 File Offset: 0x0002ACF0
		public bool IsNestedPrivate
		{
			get
			{
				return (this.attributes & 7) == 3;
			}
		}

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06001084 RID: 4228 RVA: 0x0002CAFD File Offset: 0x0002ACFD
		public bool IsNestedFamily
		{
			get
			{
				return (this.attributes & 7) == 4;
			}
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06001085 RID: 4229 RVA: 0x0002CB0A File Offset: 0x0002AD0A
		public bool IsNestedAssembly
		{
			get
			{
				return (this.attributes & 7) == 5;
			}
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x06001086 RID: 4230 RVA: 0x0002CB17 File Offset: 0x0002AD17
		public bool IsNestedFamilyAndAssembly
		{
			get
			{
				return (this.attributes & 7) == 6;
			}
		}

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06001087 RID: 4231 RVA: 0x0002CB24 File Offset: 0x0002AD24
		public bool IsNestedFamilyOrAssembly
		{
			get
			{
				return (this.attributes & 7) == 7;
			}
		}

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06001088 RID: 4232 RVA: 0x0002CB31 File Offset: 0x0002AD31
		// (set) Token: 0x06001089 RID: 4233 RVA: 0x0002CB3C File Offset: 0x0002AD3C
		public TypeAttributes Layout
		{
			get
			{
				return (TypeAttributes)(this.attributes & 24);
			}
			set
			{
				this.ModifyAttributes(~TypeAttributes.LayoutMask, value & TypeAttributes.LayoutMask);
			}
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x0600108A RID: 4234 RVA: 0x0002CB4A File Offset: 0x0002AD4A
		public bool IsAutoLayout
		{
			get
			{
				return (this.attributes & 24) == 0;
			}
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x0600108B RID: 4235 RVA: 0x0002CB58 File Offset: 0x0002AD58
		public bool IsSequentialLayout
		{
			get
			{
				return (this.attributes & 24) == 8;
			}
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x0600108C RID: 4236 RVA: 0x0002CB66 File Offset: 0x0002AD66
		public bool IsExplicitLayout
		{
			get
			{
				return (this.attributes & 24) == 16;
			}
		}

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x0600108D RID: 4237 RVA: 0x0002CB75 File Offset: 0x0002AD75
		// (set) Token: 0x0600108E RID: 4238 RVA: 0x0002CB83 File Offset: 0x0002AD83
		public bool IsInterface
		{
			get
			{
				return (this.attributes & 32) != 0;
			}
			set
			{
				this.ModifyAttributes(value, TypeAttributes.ClassSemanticsMask);
			}
		}

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x0600108F RID: 4239 RVA: 0x0002CB8E File Offset: 0x0002AD8E
		// (set) Token: 0x06001090 RID: 4240 RVA: 0x0002CB9C File Offset: 0x0002AD9C
		public bool IsClass
		{
			get
			{
				return (this.attributes & 32) == 0;
			}
			set
			{
				this.ModifyAttributes(!value, TypeAttributes.ClassSemanticsMask);
			}
		}

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06001091 RID: 4241 RVA: 0x0002CBAA File Offset: 0x0002ADAA
		// (set) Token: 0x06001092 RID: 4242 RVA: 0x0002CBBB File Offset: 0x0002ADBB
		public bool IsAbstract
		{
			get
			{
				return (this.attributes & 128) != 0;
			}
			set
			{
				this.ModifyAttributes(value, TypeAttributes.Abstract);
			}
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06001093 RID: 4243 RVA: 0x0002CBC9 File Offset: 0x0002ADC9
		// (set) Token: 0x06001094 RID: 4244 RVA: 0x0002CBDA File Offset: 0x0002ADDA
		public bool IsSealed
		{
			get
			{
				return (this.attributes & 256) != 0;
			}
			set
			{
				this.ModifyAttributes(value, TypeAttributes.Sealed);
			}
		}

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06001095 RID: 4245 RVA: 0x0002CBE8 File Offset: 0x0002ADE8
		// (set) Token: 0x06001096 RID: 4246 RVA: 0x0002CBF9 File Offset: 0x0002ADF9
		public bool IsSpecialName
		{
			get
			{
				return (this.attributes & 1024) != 0;
			}
			set
			{
				this.ModifyAttributes(value, TypeAttributes.SpecialName);
			}
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06001097 RID: 4247 RVA: 0x0002CC07 File Offset: 0x0002AE07
		// (set) Token: 0x06001098 RID: 4248 RVA: 0x0002CC18 File Offset: 0x0002AE18
		public bool IsImport
		{
			get
			{
				return (this.attributes & 4096) != 0;
			}
			set
			{
				this.ModifyAttributes(value, TypeAttributes.Import);
			}
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06001099 RID: 4249 RVA: 0x0002CC26 File Offset: 0x0002AE26
		// (set) Token: 0x0600109A RID: 4250 RVA: 0x0002CC37 File Offset: 0x0002AE37
		public bool IsSerializable
		{
			get
			{
				return (this.attributes & 8192) != 0;
			}
			set
			{
				this.ModifyAttributes(value, TypeAttributes.Serializable);
			}
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x0600109B RID: 4251 RVA: 0x0002CC45 File Offset: 0x0002AE45
		// (set) Token: 0x0600109C RID: 4252 RVA: 0x0002CC56 File Offset: 0x0002AE56
		public bool IsWindowsRuntime
		{
			get
			{
				return (this.attributes & 16384) != 0;
			}
			set
			{
				this.ModifyAttributes(value, TypeAttributes.WindowsRuntime);
			}
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x0600109D RID: 4253 RVA: 0x0002CC64 File Offset: 0x0002AE64
		// (set) Token: 0x0600109E RID: 4254 RVA: 0x0002CC72 File Offset: 0x0002AE72
		public TypeAttributes StringFormat
		{
			get
			{
				return (TypeAttributes)(this.attributes & 196608);
			}
			set
			{
				this.ModifyAttributes(~TypeAttributes.StringFormatMask, value & TypeAttributes.StringFormatMask);
			}
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x0600109F RID: 4255 RVA: 0x0002CC86 File Offset: 0x0002AE86
		public bool IsAnsiClass
		{
			get
			{
				return (this.attributes & 196608) == 0;
			}
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x060010A0 RID: 4256 RVA: 0x0002CC97 File Offset: 0x0002AE97
		public bool IsUnicodeClass
		{
			get
			{
				return (this.attributes & 196608) == 65536;
			}
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x060010A1 RID: 4257 RVA: 0x0002CCAC File Offset: 0x0002AEAC
		public bool IsAutoClass
		{
			get
			{
				return (this.attributes & 196608) == 131072;
			}
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x060010A2 RID: 4258 RVA: 0x0002CCC1 File Offset: 0x0002AEC1
		public bool IsCustomFormatClass
		{
			get
			{
				return (this.attributes & 196608) == 196608;
			}
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x060010A3 RID: 4259 RVA: 0x0002CCD6 File Offset: 0x0002AED6
		// (set) Token: 0x060010A4 RID: 4260 RVA: 0x0002CCE7 File Offset: 0x0002AEE7
		public bool IsBeforeFieldInit
		{
			get
			{
				return (this.attributes & 1048576) != 0;
			}
			set
			{
				this.ModifyAttributes(value, TypeAttributes.BeforeFieldInit);
			}
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x060010A5 RID: 4261 RVA: 0x0002CCF5 File Offset: 0x0002AEF5
		// (set) Token: 0x060010A6 RID: 4262 RVA: 0x0002CD06 File Offset: 0x0002AF06
		public bool IsForwarder
		{
			get
			{
				return (this.attributes & 2097152) != 0;
			}
			set
			{
				this.ModifyAttributes(value, TypeAttributes.Forwarder);
			}
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x060010A7 RID: 4263 RVA: 0x0002CD14 File Offset: 0x0002AF14
		// (set) Token: 0x060010A8 RID: 4264 RVA: 0x0002CD25 File Offset: 0x0002AF25
		public bool IsRuntimeSpecialName
		{
			get
			{
				return (this.attributes & 2048) != 0;
			}
			set
			{
				this.ModifyAttributes(value, TypeAttributes.RTSpecialName);
			}
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x060010A9 RID: 4265 RVA: 0x0002CD33 File Offset: 0x0002AF33
		// (set) Token: 0x060010AA RID: 4266 RVA: 0x0002CD44 File Offset: 0x0002AF44
		public bool HasSecurity
		{
			get
			{
				return (this.attributes & 262144) != 0;
			}
			set
			{
				this.ModifyAttributes(value, TypeAttributes.HasSecurity);
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x060010AB RID: 4267 RVA: 0x0002CD54 File Offset: 0x0002AF54
		public bool IsGlobalModuleType
		{
			get
			{
				ModuleDef module = this.Module;
				return module != null && module.GlobalType == this;
			}
		}

		// Token: 0x060010AC RID: 4268 RVA: 0x0002CD76 File Offset: 0x0002AF76
		public IEnumerable<TypeDef> GetTypes()
		{
			return AllTypesHelper.Types(this.NestedTypes);
		}

		// Token: 0x060010AD RID: 4269 RVA: 0x0002CD84 File Offset: 0x0002AF84
		public TypeSig GetEnumUnderlyingType()
		{
			IList<FieldDef> list = this.Fields;
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				FieldDef fieldDef = list[i];
				if (!fieldDef.IsLiteral && !fieldDef.IsStatic)
				{
					FieldSig fieldSig = fieldDef.FieldSig;
					if (fieldSig != null)
					{
						return fieldSig.Type;
					}
				}
			}
			return null;
		}

		// Token: 0x060010AE RID: 4270 RVA: 0x0002CDD8 File Offset: 0x0002AFD8
		public IMemberForwarded Resolve(MemberRef memberRef)
		{
			return this.Resolve(memberRef, (SigComparerOptions)0U);
		}

		// Token: 0x060010AF RID: 4271 RVA: 0x0002CDE4 File Offset: 0x0002AFE4
		public IMemberForwarded Resolve(MemberRef memberRef, SigComparerOptions options)
		{
			if (memberRef == null)
			{
				return null;
			}
			MethodSig methodSig = memberRef.MethodSig;
			if (methodSig != null)
			{
				return this.FindMethodCheckBaseType(memberRef.Name, methodSig, options, memberRef.Module);
			}
			FieldSig fieldSig = memberRef.FieldSig;
			if (fieldSig != null)
			{
				return this.FindFieldCheckBaseType(memberRef.Name, fieldSig, options, memberRef.Module);
			}
			return null;
		}

		// Token: 0x060010B0 RID: 4272 RVA: 0x0002CE35 File Offset: 0x0002B035
		public MethodDef FindMethod(UTF8String name, MethodSig sig)
		{
			return this.FindMethod(name, sig, (SigComparerOptions)0U, null);
		}

		// Token: 0x060010B1 RID: 4273 RVA: 0x0002CE41 File Offset: 0x0002B041
		public MethodDef FindMethod(UTF8String name, MethodSig sig, SigComparerOptions options)
		{
			return this.FindMethod(name, sig, options, null);
		}

		// Token: 0x060010B2 RID: 4274 RVA: 0x0002CE50 File Offset: 0x0002B050
		public MethodDef FindMethod(UTF8String name, MethodSig sig, SigComparerOptions options, ModuleDef sourceModule)
		{
			if (UTF8String.IsNull(name) || sig == null)
			{
				return null;
			}
			SigComparer sigComparer = new SigComparer(options, sourceModule);
			bool flag = (options & SigComparerOptions.PrivateScopeMethodIsComparable) > (SigComparerOptions)0U;
			IList<MethodDef> list = this.Methods;
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				MethodDef methodDef = list[i];
				if ((flag || !methodDef.IsPrivateScope || sourceModule == this.Module) && UTF8String.Equals(methodDef.Name, name) && sigComparer.Equals(methodDef.MethodSig, sig))
				{
					return methodDef;
				}
			}
			return null;
		}

		// Token: 0x060010B3 RID: 4275 RVA: 0x0002CEE4 File Offset: 0x0002B0E4
		public MethodDef FindMethod(UTF8String name)
		{
			IList<MethodDef> list = this.Methods;
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				MethodDef methodDef = list[i];
				if (UTF8String.Equals(methodDef.Name, name))
				{
					return methodDef;
				}
			}
			return null;
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x0002CF24 File Offset: 0x0002B124
		public IEnumerable<MethodDef> FindMethods(UTF8String name)
		{
			IList<MethodDef> methods = this.Methods;
			int count = methods.Count;
			int num;
			for (int i = 0; i < count; i = num + 1)
			{
				MethodDef methodDef = methods[i];
				if (UTF8String.Equals(methodDef.Name, name))
				{
					yield return methodDef;
				}
				num = i;
			}
			yield break;
		}

		// Token: 0x060010B5 RID: 4277 RVA: 0x0002CF3C File Offset: 0x0002B13C
		public MethodDef FindStaticConstructor()
		{
			IList<MethodDef> list = this.Methods;
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				MethodDef methodDef = list[i];
				if (methodDef.IsStaticConstructor)
				{
					return methodDef;
				}
			}
			return null;
		}

		// Token: 0x060010B6 RID: 4278 RVA: 0x0002CF78 File Offset: 0x0002B178
		public MethodDef FindOrCreateStaticConstructor()
		{
			MethodDef methodDef = this.FindStaticConstructor();
			if (methodDef != null)
			{
				return methodDef;
			}
			MethodImplAttributes implFlags = MethodImplAttributes.IL;
			MethodAttributes flags = MethodAttributes.Private | MethodAttributes.Static | MethodAttributes.HideBySig | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName;
			ModuleDef module = this.Module;
			methodDef = module.UpdateRowId<MethodDefUser>(new MethodDefUser(MethodDef.StaticConstructorName, MethodSig.CreateStatic(module.CorLibTypes.Void), implFlags, flags));
			methodDef.Body = new CilBody
			{
				InitLocals = true,
				MaxStack = 8,
				Instructions = 
				{
					OpCodes.Ret.ToInstruction()
				}
			};
			this.Methods.Add(methodDef);
			return methodDef;
		}

		// Token: 0x060010B7 RID: 4279 RVA: 0x0002D005 File Offset: 0x0002B205
		public IEnumerable<MethodDef> FindInstanceConstructors()
		{
			IList<MethodDef> methods = this.Methods;
			int count = methods.Count;
			int num;
			for (int i = 0; i < count; i = num + 1)
			{
				MethodDef methodDef = methods[i];
				if (methodDef.IsInstanceConstructor)
				{
					yield return methodDef;
				}
				num = i;
			}
			yield break;
		}

		// Token: 0x060010B8 RID: 4280 RVA: 0x0002D015 File Offset: 0x0002B215
		public IEnumerable<MethodDef> FindConstructors()
		{
			IList<MethodDef> methods = this.Methods;
			int count = methods.Count;
			int num;
			for (int i = 0; i < count; i = num + 1)
			{
				MethodDef methodDef = methods[i];
				if (methodDef.IsConstructor)
				{
					yield return methodDef;
				}
				num = i;
			}
			yield break;
		}

		// Token: 0x060010B9 RID: 4281 RVA: 0x0002D028 File Offset: 0x0002B228
		public MethodDef FindDefaultConstructor()
		{
			IList<MethodDef> list = this.Methods;
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				MethodDef methodDef = list[i];
				if (methodDef.IsInstanceConstructor)
				{
					MethodSig methodSig = methodDef.MethodSig;
					if (methodSig != null && methodSig.Params.Count == 0)
					{
						return methodDef;
					}
				}
			}
			return null;
		}

		// Token: 0x060010BA RID: 4282 RVA: 0x0002D07C File Offset: 0x0002B27C
		public FieldDef FindField(UTF8String name, FieldSig sig)
		{
			return this.FindField(name, sig, (SigComparerOptions)0U, null);
		}

		// Token: 0x060010BB RID: 4283 RVA: 0x0002D088 File Offset: 0x0002B288
		public FieldDef FindField(UTF8String name, FieldSig sig, SigComparerOptions options)
		{
			return this.FindField(name, sig, options, null);
		}

		// Token: 0x060010BC RID: 4284 RVA: 0x0002D094 File Offset: 0x0002B294
		public FieldDef FindField(UTF8String name, FieldSig sig, SigComparerOptions options, ModuleDef sourceModule)
		{
			if (UTF8String.IsNull(name) || sig == null)
			{
				return null;
			}
			SigComparer sigComparer = new SigComparer(options, sourceModule);
			bool flag = (options & SigComparerOptions.PrivateScopeFieldIsComparable) > (SigComparerOptions)0U;
			IList<FieldDef> list = this.Fields;
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				FieldDef fieldDef = list[i];
				if ((flag || !fieldDef.IsPrivateScope || sourceModule == this.Module) && UTF8String.Equals(fieldDef.Name, name) && sigComparer.Equals(fieldDef.FieldSig, sig))
				{
					return fieldDef;
				}
			}
			return null;
		}

		// Token: 0x060010BD RID: 4285 RVA: 0x0002D128 File Offset: 0x0002B328
		public FieldDef FindField(UTF8String name)
		{
			IList<FieldDef> list = this.Fields;
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				FieldDef fieldDef = list[i];
				if (UTF8String.Equals(fieldDef.Name, name))
				{
					return fieldDef;
				}
			}
			return null;
		}

		// Token: 0x060010BE RID: 4286 RVA: 0x0002D168 File Offset: 0x0002B368
		public IEnumerable<FieldDef> FindFields(UTF8String name)
		{
			IList<FieldDef> fields = this.Fields;
			int count = fields.Count;
			int num;
			for (int i = 0; i < count; i = num + 1)
			{
				FieldDef fieldDef = fields[i];
				if (UTF8String.Equals(fieldDef.Name, name))
				{
					yield return fieldDef;
				}
				num = i;
			}
			yield break;
		}

		// Token: 0x060010BF RID: 4287 RVA: 0x0002D17F File Offset: 0x0002B37F
		public EventDef FindEvent(UTF8String name, IType type)
		{
			return this.FindEvent(name, type, (SigComparerOptions)0U, null);
		}

		// Token: 0x060010C0 RID: 4288 RVA: 0x0002D18B File Offset: 0x0002B38B
		public EventDef FindEvent(UTF8String name, IType type, SigComparerOptions options)
		{
			return this.FindEvent(name, type, options, null);
		}

		// Token: 0x060010C1 RID: 4289 RVA: 0x0002D198 File Offset: 0x0002B398
		public EventDef FindEvent(UTF8String name, IType type, SigComparerOptions options, ModuleDef sourceModule)
		{
			if (UTF8String.IsNull(name) || type == null)
			{
				return null;
			}
			SigComparer sigComparer = new SigComparer(options, sourceModule);
			IList<EventDef> list = this.Events;
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				EventDef eventDef = list[i];
				if (UTF8String.Equals(eventDef.Name, name) && sigComparer.Equals(eventDef.EventType, type))
				{
					return eventDef;
				}
			}
			return null;
		}

		// Token: 0x060010C2 RID: 4290 RVA: 0x0002D204 File Offset: 0x0002B404
		public EventDef FindEvent(UTF8String name)
		{
			IList<EventDef> list = this.Events;
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				EventDef eventDef = list[i];
				if (UTF8String.Equals(eventDef.Name, name))
				{
					return eventDef;
				}
			}
			return null;
		}

		// Token: 0x060010C3 RID: 4291 RVA: 0x0002D244 File Offset: 0x0002B444
		public IEnumerable<EventDef> FindEvents(UTF8String name)
		{
			IList<EventDef> events = this.Events;
			int count = events.Count;
			int num;
			for (int i = 0; i < count; i = num + 1)
			{
				EventDef eventDef = events[i];
				if (UTF8String.Equals(eventDef.Name, name))
				{
					yield return eventDef;
				}
				num = i;
			}
			yield break;
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x0002D25B File Offset: 0x0002B45B
		public PropertyDef FindProperty(UTF8String name, CallingConventionSig propSig)
		{
			return this.FindProperty(name, propSig, (SigComparerOptions)0U, null);
		}

		// Token: 0x060010C5 RID: 4293 RVA: 0x0002D267 File Offset: 0x0002B467
		public PropertyDef FindProperty(UTF8String name, CallingConventionSig propSig, SigComparerOptions options)
		{
			return this.FindProperty(name, propSig, options, null);
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x0002D274 File Offset: 0x0002B474
		public PropertyDef FindProperty(UTF8String name, CallingConventionSig propSig, SigComparerOptions options, ModuleDef sourceModule)
		{
			if (UTF8String.IsNull(name) || propSig == null)
			{
				return null;
			}
			SigComparer sigComparer = new SigComparer(options, sourceModule);
			IList<PropertyDef> list = this.Properties;
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				PropertyDef propertyDef = list[i];
				if (UTF8String.Equals(propertyDef.Name, name) && sigComparer.Equals(propertyDef.Type, propSig))
				{
					return propertyDef;
				}
			}
			return null;
		}

		// Token: 0x060010C7 RID: 4295 RVA: 0x0002D2E0 File Offset: 0x0002B4E0
		public PropertyDef FindProperty(UTF8String name)
		{
			IList<PropertyDef> list = this.Properties;
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				PropertyDef propertyDef = list[i];
				if (UTF8String.Equals(propertyDef.Name, name))
				{
					return propertyDef;
				}
			}
			return null;
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x0002D320 File Offset: 0x0002B520
		public IEnumerable<PropertyDef> FindProperties(UTF8String name)
		{
			IList<PropertyDef> properties = this.Properties;
			int count = properties.Count;
			int num;
			for (int i = 0; i < count; i = num + 1)
			{
				PropertyDef propertyDef = properties[i];
				if (UTF8String.Equals(propertyDef.Name, name))
				{
					yield return propertyDef;
				}
				num = i;
			}
			yield break;
		}

		// Token: 0x060010C9 RID: 4297 RVA: 0x0002D337 File Offset: 0x0002B537
		public MethodDef FindMethodCheckBaseType(UTF8String name, MethodSig sig)
		{
			return this.FindMethodCheckBaseType(name, sig, (SigComparerOptions)0U, null);
		}

		// Token: 0x060010CA RID: 4298 RVA: 0x0002D343 File Offset: 0x0002B543
		public MethodDef FindMethodCheckBaseType(UTF8String name, MethodSig sig, SigComparerOptions options)
		{
			return this.FindMethodCheckBaseType(name, sig, options, null);
		}

		// Token: 0x060010CB RID: 4299 RVA: 0x0002D350 File Offset: 0x0002B550
		public MethodDef FindMethodCheckBaseType(UTF8String name, MethodSig sig, SigComparerOptions options, ModuleDef sourceModule)
		{
			for (TypeDef typeDef = this; typeDef != null; typeDef = typeDef.BaseType.ResolveTypeDef())
			{
				MethodDef methodDef = typeDef.FindMethod(name, sig, options, sourceModule);
				if (methodDef != null)
				{
					return methodDef;
				}
			}
			return null;
		}

		// Token: 0x060010CC RID: 4300 RVA: 0x0002D384 File Offset: 0x0002B584
		public MethodDef FindMethodCheckBaseType(UTF8String name)
		{
			for (TypeDef typeDef = this; typeDef != null; typeDef = typeDef.BaseType.ResolveTypeDef())
			{
				MethodDef methodDef = typeDef.FindMethod(name);
				if (methodDef != null)
				{
					return methodDef;
				}
			}
			return null;
		}

		// Token: 0x060010CD RID: 4301 RVA: 0x0002D3B2 File Offset: 0x0002B5B2
		public FieldDef FindFieldCheckBaseType(UTF8String name, FieldSig sig)
		{
			return this.FindFieldCheckBaseType(name, sig, (SigComparerOptions)0U, null);
		}

		// Token: 0x060010CE RID: 4302 RVA: 0x0002D3BE File Offset: 0x0002B5BE
		public FieldDef FindFieldCheckBaseType(UTF8String name, FieldSig sig, SigComparerOptions options)
		{
			return this.FindFieldCheckBaseType(name, sig, options, null);
		}

		// Token: 0x060010CF RID: 4303 RVA: 0x0002D3CC File Offset: 0x0002B5CC
		public FieldDef FindFieldCheckBaseType(UTF8String name, FieldSig sig, SigComparerOptions options, ModuleDef sourceModule)
		{
			for (TypeDef typeDef = this; typeDef != null; typeDef = typeDef.BaseType.ResolveTypeDef())
			{
				FieldDef fieldDef = typeDef.FindField(name, sig, options, sourceModule);
				if (fieldDef != null)
				{
					return fieldDef;
				}
			}
			return null;
		}

		// Token: 0x060010D0 RID: 4304 RVA: 0x0002D400 File Offset: 0x0002B600
		public FieldDef FindFieldCheckBaseType(UTF8String name)
		{
			for (TypeDef typeDef = this; typeDef != null; typeDef = typeDef.BaseType.ResolveTypeDef())
			{
				FieldDef fieldDef = typeDef.FindField(name);
				if (fieldDef != null)
				{
					return fieldDef;
				}
			}
			return null;
		}

		// Token: 0x060010D1 RID: 4305 RVA: 0x0002D430 File Offset: 0x0002B630
		public EventDef FindEventCheckBaseType(UTF8String name, ITypeDefOrRef eventType)
		{
			for (TypeDef typeDef = this; typeDef != null; typeDef = typeDef.BaseType.ResolveTypeDef())
			{
				EventDef eventDef = typeDef.FindEvent(name, eventType);
				if (eventDef != null)
				{
					return eventDef;
				}
			}
			return null;
		}

		// Token: 0x060010D2 RID: 4306 RVA: 0x0002D460 File Offset: 0x0002B660
		public EventDef FindEventCheckBaseType(UTF8String name)
		{
			for (TypeDef typeDef = this; typeDef != null; typeDef = typeDef.BaseType.ResolveTypeDef())
			{
				EventDef eventDef = typeDef.FindEvent(name);
				if (eventDef != null)
				{
					return eventDef;
				}
			}
			return null;
		}

		// Token: 0x060010D3 RID: 4307 RVA: 0x0002D48E File Offset: 0x0002B68E
		public PropertyDef FindPropertyCheckBaseType(UTF8String name, PropertySig sig)
		{
			return this.FindPropertyCheckBaseType(name, sig, (SigComparerOptions)0U, null);
		}

		// Token: 0x060010D4 RID: 4308 RVA: 0x0002D49A File Offset: 0x0002B69A
		public PropertyDef FindPropertyCheckBaseType(UTF8String name, PropertySig sig, SigComparerOptions options)
		{
			return this.FindPropertyCheckBaseType(name, sig, options, null);
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x0002D4A8 File Offset: 0x0002B6A8
		public PropertyDef FindPropertyCheckBaseType(UTF8String name, PropertySig sig, SigComparerOptions options, ModuleDef sourceModule)
		{
			for (TypeDef typeDef = this; typeDef != null; typeDef = typeDef.BaseType.ResolveTypeDef())
			{
				PropertyDef propertyDef = typeDef.FindProperty(name, sig, options, sourceModule);
				if (propertyDef != null)
				{
					return propertyDef;
				}
			}
			return null;
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x0002D4DC File Offset: 0x0002B6DC
		public PropertyDef FindPropertyCheckBaseType(UTF8String name)
		{
			for (TypeDef typeDef = this; typeDef != null; typeDef = typeDef.BaseType.ResolveTypeDef())
			{
				PropertyDef propertyDef = typeDef.FindProperty(name);
				if (propertyDef != null)
				{
					return propertyDef;
				}
			}
			return null;
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x0002D50A File Offset: 0x0002B70A
		public void Remove(MethodDef method)
		{
			this.Remove(method, false);
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x0002D514 File Offset: 0x0002B714
		public void Remove(MethodDef method, bool removeEmptyPropertiesEvents)
		{
			if (method == null)
			{
				return;
			}
			IList<PropertyDef> list = this.Properties;
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				PropertyDef propertyDef = list[i];
				propertyDef.GetMethods.Remove(method);
				propertyDef.SetMethods.Remove(method);
				propertyDef.OtherMethods.Remove(method);
			}
			IList<EventDef> list2 = this.Events;
			count = list2.Count;
			for (int j = 0; j < count; j++)
			{
				EventDef eventDef = list2[j];
				if (eventDef.AddMethod == method)
				{
					eventDef.AddMethod = null;
				}
				if (eventDef.RemoveMethod == method)
				{
					eventDef.RemoveMethod = null;
				}
				if (eventDef.InvokeMethod == method)
				{
					eventDef.InvokeMethod = null;
				}
				eventDef.OtherMethods.Remove(method);
			}
			if (removeEmptyPropertiesEvents)
			{
				this.RemoveEmptyProperties();
				this.RemoveEmptyEvents();
			}
			this.Methods.Remove(method);
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x0002D5F4 File Offset: 0x0002B7F4
		private void RemoveEmptyProperties()
		{
			IList<PropertyDef> list = this.Properties;
			for (int i = list.Count - 1; i >= 0; i--)
			{
				if (list[i].IsEmpty)
				{
					list.RemoveAt(i);
				}
			}
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x0002D630 File Offset: 0x0002B830
		private void RemoveEmptyEvents()
		{
			IList<EventDef> list = this.Events;
			for (int i = list.Count - 1; i >= 0; i--)
			{
				if (list[i].IsEmpty)
				{
					list.RemoveAt(i);
				}
			}
		}

		// Token: 0x060010DB RID: 4315 RVA: 0x0002D66C File Offset: 0x0002B86C
		void IListListener<FieldDef>.OnLazyAdd(int index, ref FieldDef value)
		{
			this.OnLazyAdd2(index, ref value);
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x0002D676 File Offset: 0x0002B876
		internal virtual void OnLazyAdd2(int index, ref FieldDef value)
		{
		}

		// Token: 0x060010DD RID: 4317 RVA: 0x0002D678 File Offset: 0x0002B878
		void IListListener<FieldDef>.OnAdd(int index, FieldDef value)
		{
			if (value.DeclaringType != null)
			{
				throw new InvalidOperationException("Field is already owned by another type. Set DeclaringType to null first.");
			}
			value.DeclaringType2 = this;
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x0002D694 File Offset: 0x0002B894
		void IListListener<FieldDef>.OnRemove(int index, FieldDef value)
		{
			value.DeclaringType2 = null;
		}

		// Token: 0x060010DF RID: 4319 RVA: 0x0002D69D File Offset: 0x0002B89D
		void IListListener<FieldDef>.OnResize(int index)
		{
		}

		// Token: 0x060010E0 RID: 4320 RVA: 0x0002D6A0 File Offset: 0x0002B8A0
		void IListListener<FieldDef>.OnClear()
		{
			foreach (FieldDef fieldDef in this.fields.GetEnumerable_NoLock())
			{
				fieldDef.DeclaringType2 = null;
			}
		}

		// Token: 0x060010E1 RID: 4321 RVA: 0x0002D6F0 File Offset: 0x0002B8F0
		void IListListener<MethodDef>.OnLazyAdd(int index, ref MethodDef value)
		{
			this.OnLazyAdd2(index, ref value);
		}

		// Token: 0x060010E2 RID: 4322 RVA: 0x0002D6FA File Offset: 0x0002B8FA
		internal virtual void OnLazyAdd2(int index, ref MethodDef value)
		{
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x0002D6FC File Offset: 0x0002B8FC
		void IListListener<MethodDef>.OnAdd(int index, MethodDef value)
		{
			if (value.DeclaringType != null)
			{
				throw new InvalidOperationException("Method is already owned by another type. Set DeclaringType to null first.");
			}
			value.DeclaringType2 = this;
			value.Parameters.UpdateThisParameterType(this);
		}

		// Token: 0x060010E4 RID: 4324 RVA: 0x0002D724 File Offset: 0x0002B924
		void IListListener<MethodDef>.OnRemove(int index, MethodDef value)
		{
			value.DeclaringType2 = null;
			value.Parameters.UpdateThisParameterType(null);
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x0002D739 File Offset: 0x0002B939
		void IListListener<MethodDef>.OnResize(int index)
		{
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x0002D73C File Offset: 0x0002B93C
		void IListListener<MethodDef>.OnClear()
		{
			foreach (MethodDef methodDef in this.methods.GetEnumerable_NoLock())
			{
				methodDef.DeclaringType2 = null;
				methodDef.Parameters.UpdateThisParameterType(null);
			}
		}

		// Token: 0x060010E7 RID: 4327 RVA: 0x0002D798 File Offset: 0x0002B998
		void IListListener<TypeDef>.OnLazyAdd(int index, ref TypeDef value)
		{
		}

		// Token: 0x060010E8 RID: 4328 RVA: 0x0002D79A File Offset: 0x0002B99A
		void IListListener<TypeDef>.OnAdd(int index, TypeDef value)
		{
			if (value.DeclaringType != null)
			{
				throw new InvalidOperationException("Nested type is already owned by another type. Set DeclaringType to null first.");
			}
			if (value.Module != null)
			{
				throw new InvalidOperationException("Type is already owned by another module. Remove it from that module's type list.");
			}
			value.DeclaringType2 = this;
		}

		// Token: 0x060010E9 RID: 4329 RVA: 0x0002D7C9 File Offset: 0x0002B9C9
		void IListListener<TypeDef>.OnRemove(int index, TypeDef value)
		{
			value.DeclaringType2 = null;
			value.Module2 = null;
		}

		// Token: 0x060010EA RID: 4330 RVA: 0x0002D7D9 File Offset: 0x0002B9D9
		void IListListener<TypeDef>.OnResize(int index)
		{
		}

		// Token: 0x060010EB RID: 4331 RVA: 0x0002D7DC File Offset: 0x0002B9DC
		void IListListener<TypeDef>.OnClear()
		{
			foreach (TypeDef typeDef in this.nestedTypes.GetEnumerable_NoLock())
			{
				typeDef.DeclaringType2 = null;
			}
		}

		// Token: 0x060010EC RID: 4332 RVA: 0x0002D82C File Offset: 0x0002BA2C
		void IListListener<EventDef>.OnLazyAdd(int index, ref EventDef value)
		{
			this.OnLazyAdd2(index, ref value);
		}

		// Token: 0x060010ED RID: 4333 RVA: 0x0002D836 File Offset: 0x0002BA36
		internal virtual void OnLazyAdd2(int index, ref EventDef value)
		{
		}

		// Token: 0x060010EE RID: 4334 RVA: 0x0002D838 File Offset: 0x0002BA38
		void IListListener<EventDef>.OnAdd(int index, EventDef value)
		{
			if (value.DeclaringType != null)
			{
				throw new InvalidOperationException("Event is already owned by another type. Set DeclaringType to null first.");
			}
			value.DeclaringType2 = this;
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x0002D854 File Offset: 0x0002BA54
		void IListListener<EventDef>.OnRemove(int index, EventDef value)
		{
			value.DeclaringType2 = null;
		}

		// Token: 0x060010F0 RID: 4336 RVA: 0x0002D85D File Offset: 0x0002BA5D
		void IListListener<EventDef>.OnResize(int index)
		{
		}

		// Token: 0x060010F1 RID: 4337 RVA: 0x0002D860 File Offset: 0x0002BA60
		void IListListener<EventDef>.OnClear()
		{
			foreach (EventDef eventDef in this.events.GetEnumerable_NoLock())
			{
				eventDef.DeclaringType2 = null;
			}
		}

		// Token: 0x060010F2 RID: 4338 RVA: 0x0002D8B0 File Offset: 0x0002BAB0
		void IListListener<PropertyDef>.OnLazyAdd(int index, ref PropertyDef value)
		{
			this.OnLazyAdd2(index, ref value);
		}

		// Token: 0x060010F3 RID: 4339 RVA: 0x0002D8BA File Offset: 0x0002BABA
		internal virtual void OnLazyAdd2(int index, ref PropertyDef value)
		{
		}

		// Token: 0x060010F4 RID: 4340 RVA: 0x0002D8BC File Offset: 0x0002BABC
		void IListListener<PropertyDef>.OnAdd(int index, PropertyDef value)
		{
			if (value.DeclaringType != null)
			{
				throw new InvalidOperationException("Property is already owned by another type. Set DeclaringType to null first.");
			}
			value.DeclaringType2 = this;
		}

		// Token: 0x060010F5 RID: 4341 RVA: 0x0002D8D8 File Offset: 0x0002BAD8
		void IListListener<PropertyDef>.OnRemove(int index, PropertyDef value)
		{
			value.DeclaringType2 = null;
		}

		// Token: 0x060010F6 RID: 4342 RVA: 0x0002D8E1 File Offset: 0x0002BAE1
		void IListListener<PropertyDef>.OnResize(int index)
		{
		}

		// Token: 0x060010F7 RID: 4343 RVA: 0x0002D8E4 File Offset: 0x0002BAE4
		void IListListener<PropertyDef>.OnClear()
		{
			foreach (PropertyDef propertyDef in this.properties.GetEnumerable_NoLock())
			{
				propertyDef.DeclaringType2 = null;
			}
		}

		// Token: 0x060010F8 RID: 4344 RVA: 0x0002D934 File Offset: 0x0002BB34
		void IListListener<GenericParam>.OnLazyAdd(int index, ref GenericParam value)
		{
			this.OnLazyAdd2(index, ref value);
		}

		// Token: 0x060010F9 RID: 4345 RVA: 0x0002D93E File Offset: 0x0002BB3E
		internal virtual void OnLazyAdd2(int index, ref GenericParam value)
		{
		}

		// Token: 0x060010FA RID: 4346 RVA: 0x0002D940 File Offset: 0x0002BB40
		void IListListener<GenericParam>.OnAdd(int index, GenericParam value)
		{
			if (value.Owner != null)
			{
				throw new InvalidOperationException("Generic param is already owned by another type/method. Set Owner to null first.");
			}
			value.Owner = this;
		}

		// Token: 0x060010FB RID: 4347 RVA: 0x0002D95C File Offset: 0x0002BB5C
		void IListListener<GenericParam>.OnRemove(int index, GenericParam value)
		{
			value.Owner = null;
		}

		// Token: 0x060010FC RID: 4348 RVA: 0x0002D965 File Offset: 0x0002BB65
		void IListListener<GenericParam>.OnResize(int index)
		{
		}

		// Token: 0x060010FD RID: 4349 RVA: 0x0002D968 File Offset: 0x0002BB68
		void IListListener<GenericParam>.OnClear()
		{
			foreach (GenericParam genericParam in this.genericParameters.GetEnumerable_NoLock())
			{
				genericParam.Owner = null;
			}
		}

		// Token: 0x060010FE RID: 4350 RVA: 0x0002D9B8 File Offset: 0x0002BBB8
		public IList<FieldDef> GetFields(UTF8String name)
		{
			List<FieldDef> list = new List<FieldDef>();
			IList<FieldDef> list2 = this.Fields;
			int count = list2.Count;
			for (int i = 0; i < count; i++)
			{
				FieldDef fieldDef = list2[i];
				if (fieldDef.Name == name)
				{
					list.Add(fieldDef);
				}
			}
			return list;
		}

		// Token: 0x060010FF RID: 4351 RVA: 0x0002DA08 File Offset: 0x0002BC08
		public FieldDef GetField(UTF8String name)
		{
			IList<FieldDef> list = this.Fields;
			int count = list.Count;
			for (int i = 0; i < count; i++)
			{
				FieldDef fieldDef = list[i];
				if (fieldDef.Name == name)
				{
					return fieldDef;
				}
			}
			return null;
		}

		// Token: 0x06001100 RID: 4352 RVA: 0x0002DA48 File Offset: 0x0002BC48
		internal static bool GetClassSize(TypeDef td, out uint size)
		{
			size = 0U;
			if (td == null)
			{
				return false;
			}
			if (!td.IsValueType)
			{
				return false;
			}
			if (!td.IsSequentialLayout && !td.IsExplicitLayout)
			{
				if (td.Fields.Count != 1)
				{
					return false;
				}
				FieldDef fieldDef = td.Fields[0];
				return fieldDef != null && fieldDef.GetFieldSize(out size);
			}
			else
			{
				ClassLayout classLayout = td.ClassLayout;
				if (classLayout == null)
				{
					return false;
				}
				uint classSize = classLayout.ClassSize;
				if (classSize != 0U)
				{
					size = classSize;
					return true;
				}
				return false;
			}
		}

		// Token: 0x06001101 RID: 4353 RVA: 0x0002DAC0 File Offset: 0x0002BCC0
		protected MethodDef FindMethodImplMethod(IMethodDefOrRef mdr)
		{
			MethodDef methodDef = mdr as MethodDef;
			if (methodDef != null)
			{
				return methodDef;
			}
			MemberRef memberRef = mdr as MemberRef;
			if (memberRef == null)
			{
				return null;
			}
			IMemberRefParent memberRefParent = memberRef.Class;
			methodDef = (memberRefParent as MethodDef);
			if (methodDef != null)
			{
				return methodDef;
			}
			for (int i = 0; i < 10; i++)
			{
				TypeSpec typeSpec = memberRefParent as TypeSpec;
				if (typeSpec == null)
				{
					break;
				}
				GenericInstSig genericInstSig = typeSpec.TypeSig as GenericInstSig;
				if (genericInstSig == null || genericInstSig.GenericType == null)
				{
					return null;
				}
				memberRefParent = genericInstSig.GenericType.TypeDefOrRef;
			}
			TypeDef typeDef = memberRefParent as TypeDef;
			if (typeDef == null)
			{
				TypeRef typeRef = memberRefParent as TypeRef;
				if (typeRef != null && this.Module != null)
				{
					typeDef = this.Module.Find(typeRef);
				}
			}
			if (typeDef == null)
			{
				return null;
			}
			return typeDef.FindMethod(memberRef.Name, memberRef.MethodSig);
		}

		// Token: 0x06001102 RID: 4354 RVA: 0x0002DB82 File Offset: 0x0002BD82
		public override string ToString()
		{
			return this.FullName;
		}

		// Token: 0x04000527 RID: 1319
		protected uint rid;

		// Token: 0x04000528 RID: 1320
		private readonly Lock theLock = Lock.Create();

		// Token: 0x04000529 RID: 1321
		protected ModuleDef module2;

		// Token: 0x0400052A RID: 1322
		protected bool module2_isInitialized;

		// Token: 0x0400052B RID: 1323
		protected int attributes;

		// Token: 0x0400052C RID: 1324
		protected UTF8String name;

		// Token: 0x0400052D RID: 1325
		protected UTF8String @namespace;

		// Token: 0x0400052E RID: 1326
		protected ITypeDefOrRef baseType;

		// Token: 0x0400052F RID: 1327
		protected bool baseType_isInitialized;

		// Token: 0x04000530 RID: 1328
		protected LazyList<FieldDef> fields;

		// Token: 0x04000531 RID: 1329
		protected LazyList<MethodDef> methods;

		// Token: 0x04000532 RID: 1330
		protected LazyList<GenericParam> genericParameters;

		// Token: 0x04000533 RID: 1331
		protected IList<InterfaceImpl> interfaces;

		// Token: 0x04000534 RID: 1332
		protected IList<DeclSecurity> declSecurities;

		// Token: 0x04000535 RID: 1333
		protected ClassLayout classLayout;

		// Token: 0x04000536 RID: 1334
		protected bool classLayout_isInitialized;

		// Token: 0x04000537 RID: 1335
		protected TypeDef declaringType2;

		// Token: 0x04000538 RID: 1336
		protected bool declaringType2_isInitialized;

		// Token: 0x04000539 RID: 1337
		protected LazyList<TypeDef> nestedTypes;

		// Token: 0x0400053A RID: 1338
		protected LazyList<EventDef> events;

		// Token: 0x0400053B RID: 1339
		protected LazyList<PropertyDef> properties;

		// Token: 0x0400053C RID: 1340
		protected CustomAttributeCollection customAttributes;

		// Token: 0x0400053D RID: 1341
		protected IList<PdbCustomDebugInfo> customDebugInfos;

		// Token: 0x0400053E RID: 1342
		private static readonly UTF8String systemString = new UTF8String("System");

		// Token: 0x0400053F RID: 1343
		private static readonly UTF8String enumString = new UTF8String("Enum");

		// Token: 0x04000540 RID: 1344
		private static readonly UTF8String valueTypeString = new UTF8String("ValueType");

		// Token: 0x04000541 RID: 1345
		private static readonly UTF8String multicastDelegateString = new UTF8String("MulticastDelegate");
	}
}
