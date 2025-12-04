using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;
using dnlib.Threading;

namespace dnlib.DotNet
{
	// Token: 0x02000155 RID: 341
	public abstract class TypeSpec : ITypeDefOrRef, ICodedToken, IMDTokenProvider, IHasCustomAttribute, IMemberRefParent, IFullName, IType, IOwnerModule, IGenericParameterProvider, IIsTypeOrMethod, IContainsGenericParameter, ITokenOperand, IMemberRef, IHasCustomDebugInformation
	{
		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x0600126C RID: 4716 RVA: 0x00030FDB File Offset: 0x0002F1DB
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.TypeSpec, this.rid);
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x0600126D RID: 4717 RVA: 0x00030FEA File Offset: 0x0002F1EA
		// (set) Token: 0x0600126E RID: 4718 RVA: 0x00030FF2 File Offset: 0x0002F1F2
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

		// Token: 0x17000634 RID: 1588
		// (get) Token: 0x0600126F RID: 4719 RVA: 0x00030FFB File Offset: 0x0002F1FB
		public int TypeDefOrRefTag
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06001270 RID: 4720 RVA: 0x00030FFE File Offset: 0x0002F1FE
		public int HasCustomAttributeTag
		{
			get
			{
				return 13;
			}
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06001271 RID: 4721 RVA: 0x00031002 File Offset: 0x0002F202
		public int MemberRefParentTag
		{
			get
			{
				return 4;
			}
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06001272 RID: 4722 RVA: 0x00031008 File Offset: 0x0002F208
		int IGenericParameterProvider.NumberOfGenericParameters
		{
			get
			{
				TypeSig typeSig = this.TypeSig;
				if (typeSig != null)
				{
					return ((IGenericParameterProvider)typeSig).NumberOfGenericParameters;
				}
				return 0;
			}
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06001273 RID: 4723 RVA: 0x00031028 File Offset: 0x0002F228
		// (set) Token: 0x06001274 RID: 4724 RVA: 0x0003104C File Offset: 0x0002F24C
		UTF8String IFullName.Name
		{
			get
			{
				ITypeDefOrRef scopeType = this.ScopeType;
				if (scopeType != null)
				{
					return scopeType.Name;
				}
				return UTF8String.Empty;
			}
			set
			{
				ITypeDefOrRef scopeType = this.ScopeType;
				if (scopeType != null)
				{
					scopeType.Name = value;
				}
			}
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x06001275 RID: 4725 RVA: 0x0003106C File Offset: 0x0002F26C
		ITypeDefOrRef IMemberRef.DeclaringType
		{
			get
			{
				TypeSig typeSig = this.TypeSig.RemovePinnedAndModifiers();
				GenericInstSig genericInstSig = typeSig as GenericInstSig;
				if (genericInstSig != null)
				{
					typeSig = genericInstSig.GenericType;
				}
				TypeDefOrRefSig typeDefOrRefSig = typeSig as TypeDefOrRefSig;
				if (typeDefOrRefSig == null)
				{
					return null;
				}
				if (typeDefOrRefSig.IsTypeDef || typeDefOrRefSig.IsTypeRef)
				{
					return typeDefOrRefSig.TypeDefOrRef.DeclaringType;
				}
				return null;
			}
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06001276 RID: 4726 RVA: 0x000310BF File Offset: 0x0002F2BF
		bool IIsTypeOrMethod.IsType
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06001277 RID: 4727 RVA: 0x000310C2 File Offset: 0x0002F2C2
		bool IIsTypeOrMethod.IsMethod
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06001278 RID: 4728 RVA: 0x000310C5 File Offset: 0x0002F2C5
		bool IMemberRef.IsField
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06001279 RID: 4729 RVA: 0x000310C8 File Offset: 0x0002F2C8
		bool IMemberRef.IsTypeSpec
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x0600127A RID: 4730 RVA: 0x000310CB File Offset: 0x0002F2CB
		bool IMemberRef.IsTypeRef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x0600127B RID: 4731 RVA: 0x000310CE File Offset: 0x0002F2CE
		bool IMemberRef.IsTypeDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x0600127C RID: 4732 RVA: 0x000310D1 File Offset: 0x0002F2D1
		bool IMemberRef.IsMethodSpec
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x0600127D RID: 4733 RVA: 0x000310D4 File Offset: 0x0002F2D4
		bool IMemberRef.IsMethodDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x0600127E RID: 4734 RVA: 0x000310D7 File Offset: 0x0002F2D7
		bool IMemberRef.IsMemberRef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x0600127F RID: 4735 RVA: 0x000310DA File Offset: 0x0002F2DA
		bool IMemberRef.IsFieldDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06001280 RID: 4736 RVA: 0x000310DD File Offset: 0x0002F2DD
		bool IMemberRef.IsPropertyDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06001281 RID: 4737 RVA: 0x000310E0 File Offset: 0x0002F2E0
		bool IMemberRef.IsEventDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06001282 RID: 4738 RVA: 0x000310E3 File Offset: 0x0002F2E3
		bool IMemberRef.IsGenericParam
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06001283 RID: 4739 RVA: 0x000310E8 File Offset: 0x0002F2E8
		public bool IsValueType
		{
			get
			{
				TypeSig typeSig = this.TypeSig;
				return typeSig != null && typeSig.IsValueType;
			}
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x06001284 RID: 4740 RVA: 0x00031108 File Offset: 0x0002F308
		public bool IsPrimitive
		{
			get
			{
				TypeSig typeSig = this.TypeSig;
				return typeSig != null && typeSig.IsPrimitive;
			}
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x06001285 RID: 4741 RVA: 0x00031127 File Offset: 0x0002F327
		public string TypeName
		{
			get
			{
				return FullNameFactory.Name(this, false, null);
			}
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06001286 RID: 4742 RVA: 0x00031131 File Offset: 0x0002F331
		public string ReflectionName
		{
			get
			{
				return FullNameFactory.Name(this, true, null);
			}
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06001287 RID: 4743 RVA: 0x0003113B File Offset: 0x0002F33B
		string IType.Namespace
		{
			get
			{
				return FullNameFactory.Namespace(this, false, null);
			}
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06001288 RID: 4744 RVA: 0x00031145 File Offset: 0x0002F345
		public string ReflectionNamespace
		{
			get
			{
				return FullNameFactory.Namespace(this, true, null);
			}
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06001289 RID: 4745 RVA: 0x0003114F File Offset: 0x0002F34F
		public string FullName
		{
			get
			{
				return FullNameFactory.FullName(this, false, null, null);
			}
		}

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x0600128A RID: 4746 RVA: 0x0003115A File Offset: 0x0002F35A
		public string ReflectionFullName
		{
			get
			{
				return FullNameFactory.FullName(this, true, null, null);
			}
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x0600128B RID: 4747 RVA: 0x00031165 File Offset: 0x0002F365
		public string AssemblyQualifiedName
		{
			get
			{
				return FullNameFactory.AssemblyQualifiedName(this, null, null);
			}
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x0600128C RID: 4748 RVA: 0x0003116F File Offset: 0x0002F36F
		public IAssembly DefinitionAssembly
		{
			get
			{
				return FullNameFactory.DefinitionAssembly(this);
			}
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x0600128D RID: 4749 RVA: 0x00031177 File Offset: 0x0002F377
		public IScope Scope
		{
			get
			{
				return FullNameFactory.Scope(this);
			}
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x0600128E RID: 4750 RVA: 0x0003117F File Offset: 0x0002F37F
		public ITypeDefOrRef ScopeType
		{
			get
			{
				return FullNameFactory.ScopeType(this);
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x0600128F RID: 4751 RVA: 0x00031187 File Offset: 0x0002F387
		public bool ContainsGenericParameter
		{
			get
			{
				return TypeHelper.ContainsGenericParameter(this);
			}
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06001290 RID: 4752 RVA: 0x0003118F File Offset: 0x0002F38F
		public ModuleDef Module
		{
			get
			{
				return FullNameFactory.OwnerModule(this);
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06001291 RID: 4753 RVA: 0x00031197 File Offset: 0x0002F397
		// (set) Token: 0x06001292 RID: 4754 RVA: 0x000311B0 File Offset: 0x0002F3B0
		public TypeSig TypeSig
		{
			get
			{
				if (!this.typeSigAndExtraData_isInitialized)
				{
					this.InitializeTypeSigAndExtraData();
				}
				return this.typeSig;
			}
			set
			{
				this.theLock.EnterWriteLock();
				try
				{
					this.typeSig = value;
					if (!this.typeSigAndExtraData_isInitialized)
					{
						this.GetTypeSigAndExtraData_NoLock(out this.extraData);
					}
					this.typeSigAndExtraData_isInitialized = true;
				}
				finally
				{
					this.theLock.ExitWriteLock();
				}
			}
		}

		// Token: 0x17000656 RID: 1622
		// (get) Token: 0x06001293 RID: 4755 RVA: 0x0003120C File Offset: 0x0002F40C
		// (set) Token: 0x06001294 RID: 4756 RVA: 0x00031222 File Offset: 0x0002F422
		public byte[] ExtraData
		{
			get
			{
				if (!this.typeSigAndExtraData_isInitialized)
				{
					this.InitializeTypeSigAndExtraData();
				}
				return this.extraData;
			}
			set
			{
				if (!this.typeSigAndExtraData_isInitialized)
				{
					this.InitializeTypeSigAndExtraData();
				}
				this.extraData = value;
			}
		}

		// Token: 0x06001295 RID: 4757 RVA: 0x0003123C File Offset: 0x0002F43C
		private void InitializeTypeSigAndExtraData()
		{
			this.theLock.EnterWriteLock();
			try
			{
				if (!this.typeSigAndExtraData_isInitialized)
				{
					this.typeSig = this.GetTypeSigAndExtraData_NoLock(out this.extraData);
					this.typeSigAndExtraData_isInitialized = true;
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x06001296 RID: 4758 RVA: 0x00031298 File Offset: 0x0002F498
		protected virtual TypeSig GetTypeSigAndExtraData_NoLock(out byte[] extraData)
		{
			extraData = null;
			return null;
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06001297 RID: 4759 RVA: 0x0003129E File Offset: 0x0002F49E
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

		// Token: 0x06001298 RID: 4760 RVA: 0x000312B4 File Offset: 0x0002F4B4
		protected virtual void InitializeCustomAttributes()
		{
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, new CustomAttributeCollection(), null);
		}

		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06001299 RID: 4761 RVA: 0x000312C8 File Offset: 0x0002F4C8
		public bool HasCustomAttributes
		{
			get
			{
				return this.CustomAttributes.Count > 0;
			}
		}

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x0600129A RID: 4762 RVA: 0x000312D8 File Offset: 0x0002F4D8
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 13;
			}
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x0600129B RID: 4763 RVA: 0x000312DC File Offset: 0x0002F4DC
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x0600129C RID: 4764 RVA: 0x000312EC File Offset: 0x0002F4EC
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

		// Token: 0x0600129D RID: 4765 RVA: 0x00031302 File Offset: 0x0002F502
		protected virtual void InitializeCustomDebugInfos()
		{
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, new List<PdbCustomDebugInfo>(), null);
		}

		// Token: 0x0600129E RID: 4766 RVA: 0x00031316 File Offset: 0x0002F516
		public override string ToString()
		{
			return this.FullName;
		}

		// Token: 0x04000572 RID: 1394
		protected uint rid;

		// Token: 0x04000573 RID: 1395
		private readonly Lock theLock = Lock.Create();

		// Token: 0x04000574 RID: 1396
		protected TypeSig typeSig;

		// Token: 0x04000575 RID: 1397
		protected byte[] extraData;

		// Token: 0x04000576 RID: 1398
		protected bool typeSigAndExtraData_isInitialized;

		// Token: 0x04000577 RID: 1399
		protected CustomAttributeCollection customAttributes;

		// Token: 0x04000578 RID: 1400
		protected IList<PdbCustomDebugInfo> customDebugInfos;
	}
}
