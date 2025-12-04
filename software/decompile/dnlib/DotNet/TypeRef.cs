using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;
using dnlib.Threading;

namespace dnlib.DotNet
{
	// Token: 0x02000139 RID: 313
	public abstract class TypeRef : ITypeDefOrRef, ICodedToken, IMDTokenProvider, IHasCustomAttribute, IMemberRefParent, IFullName, IType, IOwnerModule, IGenericParameterProvider, IIsTypeOrMethod, IContainsGenericParameter, ITokenOperand, IMemberRef, IHasCustomDebugInformation, IResolutionScope
	{
		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06001190 RID: 4496 RVA: 0x000303DD File Offset: 0x0002E5DD
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.TypeRef, this.rid);
			}
		}

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06001191 RID: 4497 RVA: 0x000303EB File Offset: 0x0002E5EB
		// (set) Token: 0x06001192 RID: 4498 RVA: 0x000303F3 File Offset: 0x0002E5F3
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

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06001193 RID: 4499 RVA: 0x000303FC File Offset: 0x0002E5FC
		public int TypeDefOrRefTag
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06001194 RID: 4500 RVA: 0x000303FF File Offset: 0x0002E5FF
		public int HasCustomAttributeTag
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x06001195 RID: 4501 RVA: 0x00030402 File Offset: 0x0002E602
		public int MemberRefParentTag
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x06001196 RID: 4502 RVA: 0x00030405 File Offset: 0x0002E605
		public int ResolutionScopeTag
		{
			get
			{
				return 3;
			}
		}

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06001197 RID: 4503 RVA: 0x00030408 File Offset: 0x0002E608
		int IGenericParameterProvider.NumberOfGenericParameters
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06001198 RID: 4504 RVA: 0x0003040B File Offset: 0x0002E60B
		string IType.TypeName
		{
			get
			{
				return FullNameFactory.Name(this, false, null);
			}
		}

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06001199 RID: 4505 RVA: 0x00030415 File Offset: 0x0002E615
		public string ReflectionName
		{
			get
			{
				return FullNameFactory.Name(this, true, null);
			}
		}

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x0600119A RID: 4506 RVA: 0x0003041F File Offset: 0x0002E61F
		string IType.Namespace
		{
			get
			{
				return FullNameFactory.Namespace(this, false, null);
			}
		}

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x0600119B RID: 4507 RVA: 0x00030429 File Offset: 0x0002E629
		public string ReflectionNamespace
		{
			get
			{
				return FullNameFactory.Namespace(this, true, null);
			}
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x0600119C RID: 4508 RVA: 0x00030433 File Offset: 0x0002E633
		public string FullName
		{
			get
			{
				return FullNameFactory.FullName(this, false, null, null);
			}
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x0600119D RID: 4509 RVA: 0x0003043E File Offset: 0x0002E63E
		public string ReflectionFullName
		{
			get
			{
				return FullNameFactory.FullName(this, true, null, null);
			}
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x0600119E RID: 4510 RVA: 0x00030449 File Offset: 0x0002E649
		public string AssemblyQualifiedName
		{
			get
			{
				return FullNameFactory.AssemblyQualifiedName(this, null, null);
			}
		}

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x0600119F RID: 4511 RVA: 0x00030453 File Offset: 0x0002E653
		public IAssembly DefinitionAssembly
		{
			get
			{
				return FullNameFactory.DefinitionAssembly(this);
			}
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x060011A0 RID: 4512 RVA: 0x0003045B File Offset: 0x0002E65B
		public IScope Scope
		{
			get
			{
				return FullNameFactory.Scope(this);
			}
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x060011A1 RID: 4513 RVA: 0x00030463 File Offset: 0x0002E663
		public ITypeDefOrRef ScopeType
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x060011A2 RID: 4514 RVA: 0x00030466 File Offset: 0x0002E666
		public bool ContainsGenericParameter
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x060011A3 RID: 4515 RVA: 0x00030469 File Offset: 0x0002E669
		public ModuleDef Module
		{
			get
			{
				return this.module;
			}
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x060011A4 RID: 4516 RVA: 0x00030471 File Offset: 0x0002E671
		// (set) Token: 0x060011A5 RID: 4517 RVA: 0x00030488 File Offset: 0x0002E688
		public IResolutionScope ResolutionScope
		{
			get
			{
				if (!this.resolutionScope_isInitialized)
				{
					this.InitializeResolutionScope();
				}
				return this.resolutionScope;
			}
			set
			{
				this.theLock.EnterWriteLock();
				try
				{
					this.resolutionScope = value;
					this.resolutionScope_isInitialized = true;
				}
				finally
				{
					this.theLock.ExitWriteLock();
				}
			}
		}

		// Token: 0x060011A6 RID: 4518 RVA: 0x000304CC File Offset: 0x0002E6CC
		private void InitializeResolutionScope()
		{
			this.theLock.EnterWriteLock();
			try
			{
				if (!this.resolutionScope_isInitialized)
				{
					this.resolutionScope = this.GetResolutionScope_NoLock();
					this.resolutionScope_isInitialized = true;
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x060011A7 RID: 4519 RVA: 0x00030520 File Offset: 0x0002E720
		protected virtual IResolutionScope GetResolutionScope_NoLock()
		{
			return null;
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x060011A8 RID: 4520 RVA: 0x00030523 File Offset: 0x0002E723
		// (set) Token: 0x060011A9 RID: 4521 RVA: 0x0003052B File Offset: 0x0002E72B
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

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x060011AA RID: 4522 RVA: 0x00030534 File Offset: 0x0002E734
		// (set) Token: 0x060011AB RID: 4523 RVA: 0x0003053C File Offset: 0x0002E73C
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

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x060011AC RID: 4524 RVA: 0x00030545 File Offset: 0x0002E745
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

		// Token: 0x060011AD RID: 4525 RVA: 0x0003055B File Offset: 0x0002E75B
		protected virtual void InitializeCustomAttributes()
		{
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, new CustomAttributeCollection(), null);
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x060011AE RID: 4526 RVA: 0x0003056F File Offset: 0x0002E76F
		public bool HasCustomAttributes
		{
			get
			{
				return this.CustomAttributes.Count > 0;
			}
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x060011AF RID: 4527 RVA: 0x0003057F File Offset: 0x0002E77F
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x060011B0 RID: 4528 RVA: 0x00030582 File Offset: 0x0002E782
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x060011B1 RID: 4529 RVA: 0x00030592 File Offset: 0x0002E792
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

		// Token: 0x060011B2 RID: 4530 RVA: 0x000305A8 File Offset: 0x0002E7A8
		protected virtual void InitializeCustomDebugInfos()
		{
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, new List<PdbCustomDebugInfo>(), null);
		}

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x060011B3 RID: 4531 RVA: 0x000305BC File Offset: 0x0002E7BC
		public bool IsNested
		{
			get
			{
				return this.DeclaringType != null;
			}
		}

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x060011B4 RID: 4532 RVA: 0x000305CC File Offset: 0x0002E7CC
		public bool IsValueType
		{
			get
			{
				TypeDef typeDef = this.Resolve();
				return typeDef != null && typeDef.IsValueType;
			}
		}

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x060011B5 RID: 4533 RVA: 0x000305EB File Offset: 0x0002E7EB
		public bool IsPrimitive
		{
			get
			{
				return this.IsPrimitive();
			}
		}

		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x060011B6 RID: 4534 RVA: 0x000305F3 File Offset: 0x0002E7F3
		public TypeRef DeclaringType
		{
			get
			{
				return this.ResolutionScope as TypeRef;
			}
		}

		// Token: 0x170005C7 RID: 1479
		// (get) Token: 0x060011B7 RID: 4535 RVA: 0x00030600 File Offset: 0x0002E800
		ITypeDefOrRef IMemberRef.DeclaringType
		{
			get
			{
				return this.DeclaringType;
			}
		}

		// Token: 0x170005C8 RID: 1480
		// (get) Token: 0x060011B8 RID: 4536 RVA: 0x00030608 File Offset: 0x0002E808
		bool IIsTypeOrMethod.IsType
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x060011B9 RID: 4537 RVA: 0x0003060B File Offset: 0x0002E80B
		bool IIsTypeOrMethod.IsMethod
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x060011BA RID: 4538 RVA: 0x0003060E File Offset: 0x0002E80E
		bool IMemberRef.IsField
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x060011BB RID: 4539 RVA: 0x00030611 File Offset: 0x0002E811
		bool IMemberRef.IsTypeSpec
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x060011BC RID: 4540 RVA: 0x00030614 File Offset: 0x0002E814
		bool IMemberRef.IsTypeRef
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x060011BD RID: 4541 RVA: 0x00030617 File Offset: 0x0002E817
		bool IMemberRef.IsTypeDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x060011BE RID: 4542 RVA: 0x0003061A File Offset: 0x0002E81A
		bool IMemberRef.IsMethodSpec
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x060011BF RID: 4543 RVA: 0x0003061D File Offset: 0x0002E81D
		bool IMemberRef.IsMethodDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x060011C0 RID: 4544 RVA: 0x00030620 File Offset: 0x0002E820
		bool IMemberRef.IsMemberRef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x060011C1 RID: 4545 RVA: 0x00030623 File Offset: 0x0002E823
		bool IMemberRef.IsFieldDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x060011C2 RID: 4546 RVA: 0x00030626 File Offset: 0x0002E826
		bool IMemberRef.IsPropertyDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x060011C3 RID: 4547 RVA: 0x00030629 File Offset: 0x0002E829
		bool IMemberRef.IsEventDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x060011C4 RID: 4548 RVA: 0x0003062C File Offset: 0x0002E82C
		bool IMemberRef.IsGenericParam
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060011C5 RID: 4549 RVA: 0x0003062F File Offset: 0x0002E82F
		public TypeDef Resolve()
		{
			return this.Resolve(null);
		}

		// Token: 0x060011C6 RID: 4550 RVA: 0x00030638 File Offset: 0x0002E838
		public TypeDef Resolve(ModuleDef sourceModule)
		{
			if (this.module == null)
			{
				return null;
			}
			return this.module.Context.Resolver.Resolve(this, sourceModule ?? this.module);
		}

		// Token: 0x060011C7 RID: 4551 RVA: 0x00030665 File Offset: 0x0002E865
		public TypeDef ResolveThrow()
		{
			return this.ResolveThrow(null);
		}

		// Token: 0x060011C8 RID: 4552 RVA: 0x00030670 File Offset: 0x0002E870
		public TypeDef ResolveThrow(ModuleDef sourceModule)
		{
			TypeDef typeDef = this.Resolve(sourceModule);
			if (typeDef != null)
			{
				return typeDef;
			}
			throw new TypeResolveException(string.Format("Could not resolve type: {0} ({1})", this, this.DefinitionAssembly));
		}

		// Token: 0x060011C9 RID: 4553 RVA: 0x000306A0 File Offset: 0x0002E8A0
		internal static TypeRef GetNonNestedTypeRef(TypeRef typeRef)
		{
			if (typeRef == null)
			{
				return null;
			}
			for (int i = 0; i < 1000; i++)
			{
				TypeRef typeRef2 = typeRef.ResolutionScope as TypeRef;
				if (typeRef2 == null)
				{
					return typeRef;
				}
				typeRef = typeRef2;
			}
			return null;
		}

		// Token: 0x060011CA RID: 4554 RVA: 0x000306D7 File Offset: 0x0002E8D7
		public override string ToString()
		{
			return this.FullName;
		}

		// Token: 0x04000556 RID: 1366
		protected uint rid;

		// Token: 0x04000557 RID: 1367
		protected ModuleDef module;

		// Token: 0x04000558 RID: 1368
		private readonly Lock theLock = Lock.Create();

		// Token: 0x04000559 RID: 1369
		protected IResolutionScope resolutionScope;

		// Token: 0x0400055A RID: 1370
		protected bool resolutionScope_isInitialized;

		// Token: 0x0400055B RID: 1371
		protected UTF8String name;

		// Token: 0x0400055C RID: 1372
		protected UTF8String @namespace;

		// Token: 0x0400055D RID: 1373
		protected CustomAttributeCollection customAttributes;

		// Token: 0x0400055E RID: 1374
		protected IList<PdbCustomDebugInfo> customDebugInfos;
	}
}
