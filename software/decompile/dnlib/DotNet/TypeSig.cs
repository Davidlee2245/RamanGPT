using System;
using dnlib.DotNet.MD;

namespace dnlib.DotNet
{
	// Token: 0x0200013C RID: 316
	public abstract class TypeSig : IType, IFullName, IOwnerModule, ICodedToken, IMDTokenProvider, IGenericParameterProvider, IIsTypeOrMethod, IContainsGenericParameter
	{
		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x060011D4 RID: 4564
		public abstract TypeSig Next { get; }

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x060011D5 RID: 4565
		public abstract ElementType ElementType { get; }

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x060011D6 RID: 4566 RVA: 0x00030891 File Offset: 0x0002EA91
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.TypeSpec, this.rid);
			}
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x060011D7 RID: 4567 RVA: 0x000308A0 File Offset: 0x0002EAA0
		// (set) Token: 0x060011D8 RID: 4568 RVA: 0x000308A8 File Offset: 0x0002EAA8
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

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x060011D9 RID: 4569 RVA: 0x000308B1 File Offset: 0x0002EAB1
		bool IIsTypeOrMethod.IsMethod
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x060011DA RID: 4570 RVA: 0x000308B4 File Offset: 0x0002EAB4
		bool IIsTypeOrMethod.IsType
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x060011DB RID: 4571 RVA: 0x000308B8 File Offset: 0x0002EAB8
		int IGenericParameterProvider.NumberOfGenericParameters
		{
			get
			{
				GenericInstSig genericInstSig = this.RemovePinnedAndModifiers() as GenericInstSig;
				if (genericInstSig != null)
				{
					return genericInstSig.GenericArguments.Count;
				}
				return 0;
			}
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x060011DC RID: 4572 RVA: 0x000308E4 File Offset: 0x0002EAE4
		public bool IsValueType
		{
			get
			{
				TypeSig typeSig = this.RemovePinnedAndModifiers();
				if (typeSig == null)
				{
					return false;
				}
				if (typeSig.ElementType == ElementType.GenericInst)
				{
					typeSig = ((GenericInstSig)typeSig).GenericType;
					if (typeSig == null)
					{
						return false;
					}
				}
				return typeSig.ElementType.IsValueType();
			}
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x060011DD RID: 4573 RVA: 0x00030923 File Offset: 0x0002EB23
		public bool IsPrimitive
		{
			get
			{
				return this.ElementType.IsPrimitive();
			}
		}

		// Token: 0x170005DF RID: 1503
		// (get) Token: 0x060011DE RID: 4574 RVA: 0x00030930 File Offset: 0x0002EB30
		public string TypeName
		{
			get
			{
				return FullNameFactory.Name(this, false, null);
			}
		}

		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x060011DF RID: 4575 RVA: 0x0003093A File Offset: 0x0002EB3A
		// (set) Token: 0x060011E0 RID: 4576 RVA: 0x00030949 File Offset: 0x0002EB49
		UTF8String IFullName.Name
		{
			get
			{
				return new UTF8String(FullNameFactory.Name(this, false, null));
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170005E1 RID: 1505
		// (get) Token: 0x060011E1 RID: 4577 RVA: 0x00030950 File Offset: 0x0002EB50
		public string ReflectionName
		{
			get
			{
				return FullNameFactory.Name(this, true, null);
			}
		}

		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x060011E2 RID: 4578 RVA: 0x0003095A File Offset: 0x0002EB5A
		public string Namespace
		{
			get
			{
				return FullNameFactory.Namespace(this, false, null);
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x060011E3 RID: 4579 RVA: 0x00030964 File Offset: 0x0002EB64
		public string ReflectionNamespace
		{
			get
			{
				return FullNameFactory.Namespace(this, true, null);
			}
		}

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x060011E4 RID: 4580 RVA: 0x0003096E File Offset: 0x0002EB6E
		public string FullName
		{
			get
			{
				return FullNameFactory.FullName(this, false, null, null, null, null);
			}
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x060011E5 RID: 4581 RVA: 0x0003097B File Offset: 0x0002EB7B
		public string ReflectionFullName
		{
			get
			{
				return FullNameFactory.FullName(this, true, null, null, null, null);
			}
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x060011E6 RID: 4582 RVA: 0x00030988 File Offset: 0x0002EB88
		public string AssemblyQualifiedName
		{
			get
			{
				return FullNameFactory.AssemblyQualifiedName(this, null, null);
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x060011E7 RID: 4583 RVA: 0x00030992 File Offset: 0x0002EB92
		public IAssembly DefinitionAssembly
		{
			get
			{
				return FullNameFactory.DefinitionAssembly(this);
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x060011E8 RID: 4584 RVA: 0x0003099A File Offset: 0x0002EB9A
		public IScope Scope
		{
			get
			{
				return FullNameFactory.Scope(this);
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x060011E9 RID: 4585 RVA: 0x000309A2 File Offset: 0x0002EBA2
		public ITypeDefOrRef ScopeType
		{
			get
			{
				return FullNameFactory.ScopeType(this);
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x060011EA RID: 4586 RVA: 0x000309AA File Offset: 0x0002EBAA
		public ModuleDef Module
		{
			get
			{
				return FullNameFactory.OwnerModule(this);
			}
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x060011EB RID: 4587 RVA: 0x000309B2 File Offset: 0x0002EBB2
		public bool IsTypeDefOrRef
		{
			get
			{
				return this is TypeDefOrRefSig;
			}
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x060011EC RID: 4588 RVA: 0x000309BD File Offset: 0x0002EBBD
		public bool IsCorLibType
		{
			get
			{
				return this is CorLibTypeSig;
			}
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x060011ED RID: 4589 RVA: 0x000309C8 File Offset: 0x0002EBC8
		public bool IsClassSig
		{
			get
			{
				return this is ClassSig;
			}
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x060011EE RID: 4590 RVA: 0x000309D3 File Offset: 0x0002EBD3
		public bool IsValueTypeSig
		{
			get
			{
				return this is ValueTypeSig;
			}
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x060011EF RID: 4591 RVA: 0x000309DE File Offset: 0x0002EBDE
		public bool IsGenericParameter
		{
			get
			{
				return this is GenericSig;
			}
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x060011F0 RID: 4592 RVA: 0x000309E9 File Offset: 0x0002EBE9
		public bool IsGenericTypeParameter
		{
			get
			{
				return this is GenericVar;
			}
		}

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x060011F1 RID: 4593 RVA: 0x000309F4 File Offset: 0x0002EBF4
		public bool IsGenericMethodParameter
		{
			get
			{
				return this is GenericMVar;
			}
		}

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x060011F2 RID: 4594 RVA: 0x000309FF File Offset: 0x0002EBFF
		public bool IsSentinel
		{
			get
			{
				return this is SentinelSig;
			}
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x060011F3 RID: 4595 RVA: 0x00030A0A File Offset: 0x0002EC0A
		public bool IsFunctionPointer
		{
			get
			{
				return this is FnPtrSig;
			}
		}

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x060011F4 RID: 4596 RVA: 0x00030A15 File Offset: 0x0002EC15
		public bool IsGenericInstanceType
		{
			get
			{
				return this is GenericInstSig;
			}
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x060011F5 RID: 4597 RVA: 0x00030A20 File Offset: 0x0002EC20
		public bool IsPointer
		{
			get
			{
				return this is PtrSig;
			}
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x060011F6 RID: 4598 RVA: 0x00030A2B File Offset: 0x0002EC2B
		public bool IsByRef
		{
			get
			{
				return this is ByRefSig;
			}
		}

		// Token: 0x170005F7 RID: 1527
		// (get) Token: 0x060011F7 RID: 4599 RVA: 0x00030A36 File Offset: 0x0002EC36
		public bool IsSingleOrMultiDimensionalArray
		{
			get
			{
				return this is ArraySigBase;
			}
		}

		// Token: 0x170005F8 RID: 1528
		// (get) Token: 0x060011F8 RID: 4600 RVA: 0x00030A41 File Offset: 0x0002EC41
		public bool IsArray
		{
			get
			{
				return this is ArraySig;
			}
		}

		// Token: 0x170005F9 RID: 1529
		// (get) Token: 0x060011F9 RID: 4601 RVA: 0x00030A4C File Offset: 0x0002EC4C
		public bool IsSZArray
		{
			get
			{
				return this is SZArraySig;
			}
		}

		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x060011FA RID: 4602 RVA: 0x00030A57 File Offset: 0x0002EC57
		public bool IsModifier
		{
			get
			{
				return this is ModifierSig;
			}
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x060011FB RID: 4603 RVA: 0x00030A62 File Offset: 0x0002EC62
		public bool IsRequiredModifier
		{
			get
			{
				return this is CModReqdSig;
			}
		}

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x060011FC RID: 4604 RVA: 0x00030A6D File Offset: 0x0002EC6D
		public bool IsOptionalModifier
		{
			get
			{
				return this is CModOptSig;
			}
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x060011FD RID: 4605 RVA: 0x00030A78 File Offset: 0x0002EC78
		public bool IsPinned
		{
			get
			{
				return this is PinnedSig;
			}
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x060011FE RID: 4606 RVA: 0x00030A83 File Offset: 0x0002EC83
		public bool IsValueArray
		{
			get
			{
				return this is ValueArraySig;
			}
		}

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x060011FF RID: 4607 RVA: 0x00030A8E File Offset: 0x0002EC8E
		public bool IsModuleSig
		{
			get
			{
				return this is ModuleSig;
			}
		}

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x06001200 RID: 4608 RVA: 0x00030A99 File Offset: 0x0002EC99
		public bool ContainsGenericParameter
		{
			get
			{
				return TypeHelper.ContainsGenericParameter(this);
			}
		}

		// Token: 0x06001201 RID: 4609 RVA: 0x00030AA1 File Offset: 0x0002ECA1
		public override string ToString()
		{
			return this.FullName;
		}

		// Token: 0x04000562 RID: 1378
		private uint rid;
	}
}
