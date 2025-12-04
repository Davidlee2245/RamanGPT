using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;
using dnlib.PE;
using dnlib.Threading;

namespace dnlib.DotNet
{
	// Token: 0x02000081 RID: 129
	public abstract class FieldDef : IHasConstant, ICodedToken, IMDTokenProvider, IHasCustomAttribute, IFullName, IHasFieldMarshal, IMemberForwarded, IMemberRef, IOwnerModule, IIsTypeOrMethod, IHasCustomDebugInformation, IField, ITokenOperand, IMemberDef, IDnlibDef
	{
		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x0000F4E9 File Offset: 0x0000D6E9
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.Field, this.rid);
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x0600060A RID: 1546 RVA: 0x0000F4F7 File Offset: 0x0000D6F7
		// (set) Token: 0x0600060B RID: 1547 RVA: 0x0000F4FF File Offset: 0x0000D6FF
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

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x0000F508 File Offset: 0x0000D708
		public int HasConstantTag
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x0000F50B File Offset: 0x0000D70B
		public int HasCustomAttributeTag
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x0000F50E File Offset: 0x0000D70E
		public int HasFieldMarshalTag
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x0000F511 File Offset: 0x0000D711
		public int MemberForwardedTag
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x0000F514 File Offset: 0x0000D714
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

		// Token: 0x06000611 RID: 1553 RVA: 0x0000F52A File Offset: 0x0000D72A
		protected virtual void InitializeCustomAttributes()
		{
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, new CustomAttributeCollection(), null);
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x0000F53E File Offset: 0x0000D73E
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x0000F541 File Offset: 0x0000D741
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x0000F551 File Offset: 0x0000D751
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

		// Token: 0x06000615 RID: 1557 RVA: 0x0000F567 File Offset: 0x0000D767
		protected virtual void InitializeCustomDebugInfos()
		{
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, new List<PdbCustomDebugInfo>(), null);
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x0000F57B File Offset: 0x0000D77B
		// (set) Token: 0x06000617 RID: 1559 RVA: 0x0000F584 File Offset: 0x0000D784
		public FieldAttributes Attributes
		{
			get
			{
				return (FieldAttributes)this.attributes;
			}
			set
			{
				this.attributes = (int)value;
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x0000F58D File Offset: 0x0000D78D
		// (set) Token: 0x06000619 RID: 1561 RVA: 0x0000F595 File Offset: 0x0000D795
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

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x0000F59E File Offset: 0x0000D79E
		// (set) Token: 0x0600061B RID: 1563 RVA: 0x0000F5A6 File Offset: 0x0000D7A6
		public CallingConventionSig Signature
		{
			get
			{
				return this.signature;
			}
			set
			{
				this.signature = value;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x0000F5AF File Offset: 0x0000D7AF
		// (set) Token: 0x0600061D RID: 1565 RVA: 0x0000F5C8 File Offset: 0x0000D7C8
		public uint? FieldOffset
		{
			get
			{
				if (!this.fieldOffset_isInitialized)
				{
					this.InitializeFieldOffset();
				}
				return this.fieldOffset;
			}
			set
			{
				this.theLock.EnterWriteLock();
				try
				{
					this.fieldOffset = value;
					this.fieldOffset_isInitialized = true;
				}
				finally
				{
					this.theLock.ExitWriteLock();
				}
			}
		}

		// Token: 0x0600061E RID: 1566 RVA: 0x0000F60C File Offset: 0x0000D80C
		private void InitializeFieldOffset()
		{
			this.theLock.EnterWriteLock();
			try
			{
				if (!this.fieldOffset_isInitialized)
				{
					this.fieldOffset = this.GetFieldOffset_NoLock();
					this.fieldOffset_isInitialized = true;
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x0600061F RID: 1567 RVA: 0x0000F660 File Offset: 0x0000D860
		protected virtual uint? GetFieldOffset_NoLock()
		{
			return null;
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x0000F676 File Offset: 0x0000D876
		// (set) Token: 0x06000621 RID: 1569 RVA: 0x0000F68C File Offset: 0x0000D88C
		public MarshalType MarshalType
		{
			get
			{
				if (!this.marshalType_isInitialized)
				{
					this.InitializeMarshalType();
				}
				return this.marshalType;
			}
			set
			{
				this.theLock.EnterWriteLock();
				try
				{
					this.marshalType = value;
					this.marshalType_isInitialized = true;
				}
				finally
				{
					this.theLock.ExitWriteLock();
				}
			}
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x0000F6D0 File Offset: 0x0000D8D0
		private void InitializeMarshalType()
		{
			this.theLock.EnterWriteLock();
			try
			{
				if (!this.marshalType_isInitialized)
				{
					this.marshalType = this.GetMarshalType_NoLock();
					this.marshalType_isInitialized = true;
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x0000F724 File Offset: 0x0000D924
		protected virtual MarshalType GetMarshalType_NoLock()
		{
			return null;
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x0000F727 File Offset: 0x0000D927
		protected void ResetMarshalType()
		{
			this.marshalType_isInitialized = false;
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x0000F730 File Offset: 0x0000D930
		// (set) Token: 0x06000626 RID: 1574 RVA: 0x0000F748 File Offset: 0x0000D948
		public RVA RVA
		{
			get
			{
				if (!this.rva_isInitialized)
				{
					this.InitializeRVA();
				}
				return this.rva;
			}
			set
			{
				this.theLock.EnterWriteLock();
				try
				{
					this.rva = value;
					this.rva_isInitialized = true;
				}
				finally
				{
					this.theLock.ExitWriteLock();
				}
			}
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x0000F78C File Offset: 0x0000D98C
		private void InitializeRVA()
		{
			this.theLock.EnterWriteLock();
			try
			{
				if (!this.rva_isInitialized)
				{
					this.rva = this.GetRVA_NoLock();
					this.rva_isInitialized = true;
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x0000F7E0 File Offset: 0x0000D9E0
		protected virtual RVA GetRVA_NoLock()
		{
			return (RVA)0U;
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x0000F7E3 File Offset: 0x0000D9E3
		protected void ResetRVA()
		{
			this.rva_isInitialized = false;
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x0600062A RID: 1578 RVA: 0x0000F7EC File Offset: 0x0000D9EC
		// (set) Token: 0x0600062B RID: 1579 RVA: 0x0000F804 File Offset: 0x0000DA04
		public byte[] InitialValue
		{
			get
			{
				if (!this.initialValue_isInitialized)
				{
					this.InitializeInitialValue();
				}
				return this.initialValue;
			}
			set
			{
				this.theLock.EnterWriteLock();
				try
				{
					this.initialValue = value;
					this.initialValue_isInitialized = true;
				}
				finally
				{
					this.theLock.ExitWriteLock();
				}
			}
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x0000F848 File Offset: 0x0000DA48
		private void InitializeInitialValue()
		{
			this.theLock.EnterWriteLock();
			try
			{
				if (!this.initialValue_isInitialized)
				{
					this.initialValue = this.GetInitialValue_NoLock();
					this.initialValue_isInitialized = true;
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x0000F89C File Offset: 0x0000DA9C
		protected virtual byte[] GetInitialValue_NoLock()
		{
			return null;
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x0000F89F File Offset: 0x0000DA9F
		protected void ResetInitialValue()
		{
			this.initialValue_isInitialized = false;
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x0000F8A8 File Offset: 0x0000DAA8
		// (set) Token: 0x06000630 RID: 1584 RVA: 0x0000F8C0 File Offset: 0x0000DAC0
		public ImplMap ImplMap
		{
			get
			{
				if (!this.implMap_isInitialized)
				{
					this.InitializeImplMap();
				}
				return this.implMap;
			}
			set
			{
				this.theLock.EnterWriteLock();
				try
				{
					this.implMap = value;
					this.implMap_isInitialized = true;
				}
				finally
				{
					this.theLock.ExitWriteLock();
				}
			}
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x0000F904 File Offset: 0x0000DB04
		private void InitializeImplMap()
		{
			this.theLock.EnterWriteLock();
			try
			{
				if (!this.implMap_isInitialized)
				{
					this.implMap = this.GetImplMap_NoLock();
					this.implMap_isInitialized = true;
				}
			}
			finally
			{
				this.theLock.ExitWriteLock();
			}
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x0000F958 File Offset: 0x0000DB58
		protected virtual ImplMap GetImplMap_NoLock()
		{
			return null;
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0000F95B File Offset: 0x0000DB5B
		// (set) Token: 0x06000634 RID: 1588 RVA: 0x0000F974 File Offset: 0x0000DB74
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

		// Token: 0x06000635 RID: 1589 RVA: 0x0000F9B8 File Offset: 0x0000DBB8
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

		// Token: 0x06000636 RID: 1590 RVA: 0x0000FA0C File Offset: 0x0000DC0C
		protected virtual Constant GetConstant_NoLock()
		{
			return null;
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x0000FA0F File Offset: 0x0000DC0F
		protected void ResetConstant()
		{
			this.constant_isInitialized = false;
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x0000FA18 File Offset: 0x0000DC18
		public bool HasCustomAttributes
		{
			get
			{
				return this.CustomAttributes.Count > 0;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x0000FA28 File Offset: 0x0000DC28
		public bool HasImplMap
		{
			get
			{
				return this.ImplMap != null;
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x0000FA36 File Offset: 0x0000DC36
		// (set) Token: 0x0600063B RID: 1595 RVA: 0x0000FA40 File Offset: 0x0000DC40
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
					typeDef.Fields.Remove(this);
				}
				if (value != null)
				{
					value.Fields.Add(this);
				}
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x0000FA78 File Offset: 0x0000DC78
		ITypeDefOrRef IMemberRef.DeclaringType
		{
			get
			{
				return this.declaringType2;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x0000FA80 File Offset: 0x0000DC80
		// (set) Token: 0x0600063E RID: 1598 RVA: 0x0000FA88 File Offset: 0x0000DC88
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

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x0000FA91 File Offset: 0x0000DC91
		// (set) Token: 0x06000640 RID: 1600 RVA: 0x0000FA9E File Offset: 0x0000DC9E
		public FieldSig FieldSig
		{
			get
			{
				return this.signature as FieldSig;
			}
			set
			{
				this.signature = value;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x0000FAA7 File Offset: 0x0000DCA7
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

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x0000FABA File Offset: 0x0000DCBA
		bool IIsTypeOrMethod.IsType
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x0000FABD File Offset: 0x0000DCBD
		bool IIsTypeOrMethod.IsMethod
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x0000FAC0 File Offset: 0x0000DCC0
		bool IMemberRef.IsField
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x0000FAC3 File Offset: 0x0000DCC3
		bool IMemberRef.IsTypeSpec
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000646 RID: 1606 RVA: 0x0000FAC6 File Offset: 0x0000DCC6
		bool IMemberRef.IsTypeRef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000647 RID: 1607 RVA: 0x0000FAC9 File Offset: 0x0000DCC9
		bool IMemberRef.IsTypeDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000648 RID: 1608 RVA: 0x0000FACC File Offset: 0x0000DCCC
		bool IMemberRef.IsMethodSpec
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000649 RID: 1609 RVA: 0x0000FACF File Offset: 0x0000DCCF
		bool IMemberRef.IsMethodDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x0600064A RID: 1610 RVA: 0x0000FAD2 File Offset: 0x0000DCD2
		bool IMemberRef.IsMemberRef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x0600064B RID: 1611 RVA: 0x0000FAD5 File Offset: 0x0000DCD5
		bool IMemberRef.IsFieldDef
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x0600064C RID: 1612 RVA: 0x0000FAD8 File Offset: 0x0000DCD8
		bool IMemberRef.IsPropertyDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x0600064D RID: 1613 RVA: 0x0000FADB File Offset: 0x0000DCDB
		bool IMemberRef.IsEventDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x0600064E RID: 1614 RVA: 0x0000FADE File Offset: 0x0000DCDE
		bool IMemberRef.IsGenericParam
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x0000FAE4 File Offset: 0x0000DCE4
		public bool HasLayoutInfo
		{
			get
			{
				return this.FieldOffset != null;
			}
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x0000FB05 File Offset: 0x0000DD05
		public bool HasConstant
		{
			get
			{
				return this.Constant != null;
			}
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000651 RID: 1617 RVA: 0x0000FB14 File Offset: 0x0000DD14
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

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x0000FB33 File Offset: 0x0000DD33
		public bool HasMarshalType
		{
			get
			{
				return this.MarshalType != null;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000653 RID: 1619 RVA: 0x0000FB41 File Offset: 0x0000DD41
		// (set) Token: 0x06000654 RID: 1620 RVA: 0x0000FB50 File Offset: 0x0000DD50
		public TypeSig FieldType
		{
			get
			{
				return this.FieldSig.GetFieldType();
			}
			set
			{
				FieldSig fieldSig = this.FieldSig;
				if (fieldSig != null)
				{
					fieldSig.Type = value;
				}
			}
		}

		// Token: 0x06000655 RID: 1621 RVA: 0x0000FB6E File Offset: 0x0000DD6E
		private void ModifyAttributes(FieldAttributes andMask, FieldAttributes orMask)
		{
			this.attributes = ((this.attributes & (int)andMask) | (int)orMask);
		}

		// Token: 0x06000656 RID: 1622 RVA: 0x0000FB80 File Offset: 0x0000DD80
		private void ModifyAttributes(bool set, FieldAttributes flags)
		{
			if (set)
			{
				this.attributes |= (int)flags;
				return;
			}
			this.attributes &= (int)(~(int)flags);
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x0000FBA3 File Offset: 0x0000DDA3
		// (set) Token: 0x06000658 RID: 1624 RVA: 0x0000FBAE File Offset: 0x0000DDAE
		public FieldAttributes Access
		{
			get
			{
				return (FieldAttributes)this.attributes & FieldAttributes.FieldAccessMask;
			}
			set
			{
				this.ModifyAttributes(~FieldAttributes.FieldAccessMask, value & FieldAttributes.FieldAccessMask);
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x0000FBBE File Offset: 0x0000DDBE
		public bool IsCompilerControlled
		{
			get
			{
				return this.IsPrivateScope;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x0000FBC6 File Offset: 0x0000DDC6
		public bool IsPrivateScope
		{
			get
			{
				return ((ushort)this.attributes & 7) == 0;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x0000FBD4 File Offset: 0x0000DDD4
		public bool IsPrivate
		{
			get
			{
				return ((ushort)this.attributes & 7) == 1;
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x0000FBE2 File Offset: 0x0000DDE2
		public bool IsFamilyAndAssembly
		{
			get
			{
				return ((ushort)this.attributes & 7) == 2;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x0000FBF0 File Offset: 0x0000DDF0
		public bool IsAssembly
		{
			get
			{
				return ((ushort)this.attributes & 7) == 3;
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x0000FBFE File Offset: 0x0000DDFE
		public bool IsFamily
		{
			get
			{
				return ((ushort)this.attributes & 7) == 4;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x0600065F RID: 1631 RVA: 0x0000FC0C File Offset: 0x0000DE0C
		public bool IsFamilyOrAssembly
		{
			get
			{
				return ((ushort)this.attributes & 7) == 5;
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x0000FC1A File Offset: 0x0000DE1A
		public bool IsPublic
		{
			get
			{
				return ((ushort)this.attributes & 7) == 6;
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000661 RID: 1633 RVA: 0x0000FC28 File Offset: 0x0000DE28
		// (set) Token: 0x06000662 RID: 1634 RVA: 0x0000FC37 File Offset: 0x0000DE37
		public bool IsStatic
		{
			get
			{
				return ((ushort)this.attributes & 16) > 0;
			}
			set
			{
				this.ModifyAttributes(value, FieldAttributes.Static);
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000663 RID: 1635 RVA: 0x0000FC42 File Offset: 0x0000DE42
		// (set) Token: 0x06000664 RID: 1636 RVA: 0x0000FC51 File Offset: 0x0000DE51
		public bool IsInitOnly
		{
			get
			{
				return ((ushort)this.attributes & 32) > 0;
			}
			set
			{
				this.ModifyAttributes(value, FieldAttributes.InitOnly);
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000665 RID: 1637 RVA: 0x0000FC5C File Offset: 0x0000DE5C
		// (set) Token: 0x06000666 RID: 1638 RVA: 0x0000FC6B File Offset: 0x0000DE6B
		public bool IsLiteral
		{
			get
			{
				return ((ushort)this.attributes & 64) > 0;
			}
			set
			{
				this.ModifyAttributes(value, FieldAttributes.Literal);
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x0000FC76 File Offset: 0x0000DE76
		// (set) Token: 0x06000668 RID: 1640 RVA: 0x0000FC88 File Offset: 0x0000DE88
		public bool IsNotSerialized
		{
			get
			{
				return ((ushort)this.attributes & 128) > 0;
			}
			set
			{
				this.ModifyAttributes(value, FieldAttributes.NotSerialized);
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x0000FC96 File Offset: 0x0000DE96
		// (set) Token: 0x0600066A RID: 1642 RVA: 0x0000FCA8 File Offset: 0x0000DEA8
		public bool IsSpecialName
		{
			get
			{
				return ((ushort)this.attributes & 512) > 0;
			}
			set
			{
				this.ModifyAttributes(value, FieldAttributes.SpecialName);
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x0000FCB6 File Offset: 0x0000DEB6
		// (set) Token: 0x0600066C RID: 1644 RVA: 0x0000FCC8 File Offset: 0x0000DEC8
		public bool IsPinvokeImpl
		{
			get
			{
				return ((ushort)this.attributes & 8192) > 0;
			}
			set
			{
				this.ModifyAttributes(value, FieldAttributes.PinvokeImpl);
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x0600066D RID: 1645 RVA: 0x0000FCD6 File Offset: 0x0000DED6
		// (set) Token: 0x0600066E RID: 1646 RVA: 0x0000FCE8 File Offset: 0x0000DEE8
		public bool IsRuntimeSpecialName
		{
			get
			{
				return ((ushort)this.attributes & 1024) > 0;
			}
			set
			{
				this.ModifyAttributes(value, FieldAttributes.RTSpecialName);
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x0600066F RID: 1647 RVA: 0x0000FCF6 File Offset: 0x0000DEF6
		// (set) Token: 0x06000670 RID: 1648 RVA: 0x0000FD08 File Offset: 0x0000DF08
		public bool HasFieldMarshal
		{
			get
			{
				return ((ushort)this.attributes & 4096) > 0;
			}
			set
			{
				this.ModifyAttributes(value, FieldAttributes.HasFieldMarshal);
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x0000FD16 File Offset: 0x0000DF16
		// (set) Token: 0x06000672 RID: 1650 RVA: 0x0000FD28 File Offset: 0x0000DF28
		public bool HasDefault
		{
			get
			{
				return ((ushort)this.attributes & 32768) > 0;
			}
			set
			{
				this.ModifyAttributes(value, FieldAttributes.HasDefault);
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000673 RID: 1651 RVA: 0x0000FD36 File Offset: 0x0000DF36
		// (set) Token: 0x06000674 RID: 1652 RVA: 0x0000FD48 File Offset: 0x0000DF48
		public bool HasFieldRVA
		{
			get
			{
				return ((ushort)this.attributes & 256) > 0;
			}
			set
			{
				this.ModifyAttributes(value, FieldAttributes.HasFieldRVA);
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000675 RID: 1653 RVA: 0x0000FD56 File Offset: 0x0000DF56
		public string FullName
		{
			get
			{
				TypeDef typeDef = this.declaringType2;
				return FullNameFactory.FieldFullName((typeDef != null) ? typeDef.FullName : null, this.name, this.FieldSig, null, null);
			}
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x0000FD84 File Offset: 0x0000DF84
		public uint GetFieldSize()
		{
			uint result;
			if (!this.GetFieldSize(out result))
			{
				return 0U;
			}
			return result;
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x0000FD9E File Offset: 0x0000DF9E
		public bool GetFieldSize(out uint size)
		{
			return this.GetFieldSize(this.declaringType2, this.FieldSig, out size);
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x0000FDB3 File Offset: 0x0000DFB3
		protected bool GetFieldSize(TypeDef declaringType, FieldSig fieldSig, out uint size)
		{
			return this.GetFieldSize(declaringType, fieldSig, this.GetPointerSize(declaringType), out size);
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x0000FDC5 File Offset: 0x0000DFC5
		protected bool GetFieldSize(TypeDef declaringType, FieldSig fieldSig, int ptrSize, out uint size)
		{
			size = 0U;
			return fieldSig != null && this.GetClassSize(declaringType, fieldSig.Type, ptrSize, out size);
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x0000FDE0 File Offset: 0x0000DFE0
		private bool GetClassSize(TypeDef declaringType, TypeSig ts, int ptrSize, out uint size)
		{
			size = 0U;
			ts = ts.RemovePinnedAndModifiers();
			if (ts == null)
			{
				return false;
			}
			int primitiveSize = ts.ElementType.GetPrimitiveSize(ptrSize);
			if (primitiveSize >= 0)
			{
				size = (uint)primitiveSize;
				return true;
			}
			TypeDefOrRefSig typeDefOrRefSig = ts as TypeDefOrRefSig;
			if (typeDefOrRefSig == null)
			{
				return false;
			}
			TypeDef typeDef = typeDefOrRefSig.TypeDef;
			if (typeDef != null)
			{
				return TypeDef.GetClassSize(typeDef, out size);
			}
			TypeRef typeRef = typeDefOrRefSig.TypeRef;
			return typeRef != null && TypeDef.GetClassSize(typeRef.Resolve(), out size);
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x0000FE50 File Offset: 0x0000E050
		private int GetPointerSize(TypeDef declaringType)
		{
			if (declaringType == null)
			{
				return 4;
			}
			ModuleDef module = declaringType.Module;
			if (module == null)
			{
				return 4;
			}
			return module.GetPointerSize();
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x0000FE74 File Offset: 0x0000E074
		public override string ToString()
		{
			return this.FullName;
		}

		// Token: 0x04000253 RID: 595
		protected uint rid;

		// Token: 0x04000254 RID: 596
		private readonly Lock theLock = Lock.Create();

		// Token: 0x04000255 RID: 597
		protected CustomAttributeCollection customAttributes;

		// Token: 0x04000256 RID: 598
		protected IList<PdbCustomDebugInfo> customDebugInfos;

		// Token: 0x04000257 RID: 599
		protected int attributes;

		// Token: 0x04000258 RID: 600
		protected UTF8String name;

		// Token: 0x04000259 RID: 601
		protected CallingConventionSig signature;

		// Token: 0x0400025A RID: 602
		protected uint? fieldOffset;

		// Token: 0x0400025B RID: 603
		protected bool fieldOffset_isInitialized;

		// Token: 0x0400025C RID: 604
		protected MarshalType marshalType;

		// Token: 0x0400025D RID: 605
		protected bool marshalType_isInitialized;

		// Token: 0x0400025E RID: 606
		protected RVA rva;

		// Token: 0x0400025F RID: 607
		protected bool rva_isInitialized;

		// Token: 0x04000260 RID: 608
		protected byte[] initialValue;

		// Token: 0x04000261 RID: 609
		protected bool initialValue_isInitialized;

		// Token: 0x04000262 RID: 610
		protected ImplMap implMap;

		// Token: 0x04000263 RID: 611
		protected bool implMap_isInitialized;

		// Token: 0x04000264 RID: 612
		protected Constant constant;

		// Token: 0x04000265 RID: 613
		protected bool constant_isInitialized;

		// Token: 0x04000266 RID: 614
		protected TypeDef declaringType2;
	}
}
