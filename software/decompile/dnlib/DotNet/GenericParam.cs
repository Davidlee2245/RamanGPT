using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;
using dnlib.Utils;

namespace dnlib.DotNet
{
	// Token: 0x0200008D RID: 141
	[DebuggerDisplay("{Name.String}")]
	public abstract class GenericParam : IHasCustomAttribute, ICodedToken, IMDTokenProvider, IHasCustomDebugInformation, IMemberDef, IDnlibDef, IFullName, IMemberRef, IOwnerModule, IIsTypeOrMethod, IListListener<GenericParamConstraint>
	{
		// Token: 0x17000259 RID: 601
		// (get) Token: 0x06000755 RID: 1877 RVA: 0x0001503F File Offset: 0x0001323F
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.GenericParam, this.rid);
			}
		}

		// Token: 0x1700025A RID: 602
		// (get) Token: 0x06000756 RID: 1878 RVA: 0x0001504E File Offset: 0x0001324E
		// (set) Token: 0x06000757 RID: 1879 RVA: 0x00015056 File Offset: 0x00013256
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

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000758 RID: 1880 RVA: 0x0001505F File Offset: 0x0001325F
		public int HasCustomAttributeTag
		{
			get
			{
				return 19;
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000759 RID: 1881 RVA: 0x00015063 File Offset: 0x00013263
		// (set) Token: 0x0600075A RID: 1882 RVA: 0x0001506B File Offset: 0x0001326B
		public ITypeOrMethodDef Owner
		{
			get
			{
				return this.owner;
			}
			internal set
			{
				this.owner = value;
			}
		}

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x00015074 File Offset: 0x00013274
		public TypeDef DeclaringType
		{
			get
			{
				return this.owner as TypeDef;
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x0600075C RID: 1884 RVA: 0x00015081 File Offset: 0x00013281
		ITypeDefOrRef IMemberRef.DeclaringType
		{
			get
			{
				return this.owner as TypeDef;
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x0600075D RID: 1885 RVA: 0x0001508E File Offset: 0x0001328E
		public MethodDef DeclaringMethod
		{
			get
			{
				return this.owner as MethodDef;
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x0600075E RID: 1886 RVA: 0x0001509B File Offset: 0x0001329B
		// (set) Token: 0x0600075F RID: 1887 RVA: 0x000150A3 File Offset: 0x000132A3
		public ushort Number
		{
			get
			{
				return this.number;
			}
			set
			{
				this.number = value;
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000760 RID: 1888 RVA: 0x000150AC File Offset: 0x000132AC
		// (set) Token: 0x06000761 RID: 1889 RVA: 0x000150B5 File Offset: 0x000132B5
		public GenericParamAttributes Flags
		{
			get
			{
				return (GenericParamAttributes)this.attributes;
			}
			set
			{
				this.attributes = (int)value;
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000762 RID: 1890 RVA: 0x000150BE File Offset: 0x000132BE
		// (set) Token: 0x06000763 RID: 1891 RVA: 0x000150C6 File Offset: 0x000132C6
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

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000764 RID: 1892 RVA: 0x000150CF File Offset: 0x000132CF
		// (set) Token: 0x06000765 RID: 1893 RVA: 0x000150D7 File Offset: 0x000132D7
		public ITypeDefOrRef Kind
		{
			get
			{
				return this.kind;
			}
			set
			{
				this.kind = value;
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x000150E0 File Offset: 0x000132E0
		public IList<GenericParamConstraint> GenericParamConstraints
		{
			get
			{
				if (this.genericParamConstraints == null)
				{
					this.InitializeGenericParamConstraints();
				}
				return this.genericParamConstraints;
			}
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x000150F6 File Offset: 0x000132F6
		protected virtual void InitializeGenericParamConstraints()
		{
			Interlocked.CompareExchange<LazyList<GenericParamConstraint>>(ref this.genericParamConstraints, new LazyList<GenericParamConstraint>(this), null);
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000768 RID: 1896 RVA: 0x0001510B File Offset: 0x0001330B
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

		// Token: 0x06000769 RID: 1897 RVA: 0x00015121 File Offset: 0x00013321
		protected virtual void InitializeCustomAttributes()
		{
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, new CustomAttributeCollection(), null);
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x00015135 File Offset: 0x00013335
		public bool HasCustomAttributes
		{
			get
			{
				return this.CustomAttributes.Count > 0;
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x0600076B RID: 1899 RVA: 0x00015145 File Offset: 0x00013345
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 19;
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x0600076C RID: 1900 RVA: 0x00015149 File Offset: 0x00013349
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x0600076D RID: 1901 RVA: 0x00015159 File Offset: 0x00013359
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

		// Token: 0x0600076E RID: 1902 RVA: 0x0001516F File Offset: 0x0001336F
		protected virtual void InitializeCustomDebugInfos()
		{
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, new List<PdbCustomDebugInfo>(), null);
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x0600076F RID: 1903 RVA: 0x00015183 File Offset: 0x00013383
		public bool HasGenericParamConstraints
		{
			get
			{
				return this.GenericParamConstraints.Count > 0;
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000770 RID: 1904 RVA: 0x00015193 File Offset: 0x00013393
		public ModuleDef Module
		{
			get
			{
				ITypeOrMethodDef typeOrMethodDef = this.owner;
				if (typeOrMethodDef == null)
				{
					return null;
				}
				return typeOrMethodDef.Module;
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000771 RID: 1905 RVA: 0x000151A6 File Offset: 0x000133A6
		public string FullName
		{
			get
			{
				return UTF8String.ToSystemStringOrEmpty(this.name);
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000772 RID: 1906 RVA: 0x000151B3 File Offset: 0x000133B3
		bool IIsTypeOrMethod.IsType
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000773 RID: 1907 RVA: 0x000151B6 File Offset: 0x000133B6
		bool IIsTypeOrMethod.IsMethod
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000774 RID: 1908 RVA: 0x000151B9 File Offset: 0x000133B9
		bool IMemberRef.IsField
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000775 RID: 1909 RVA: 0x000151BC File Offset: 0x000133BC
		bool IMemberRef.IsTypeSpec
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000271 RID: 625
		// (get) Token: 0x06000776 RID: 1910 RVA: 0x000151BF File Offset: 0x000133BF
		bool IMemberRef.IsTypeRef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000777 RID: 1911 RVA: 0x000151C2 File Offset: 0x000133C2
		bool IMemberRef.IsTypeDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000778 RID: 1912 RVA: 0x000151C5 File Offset: 0x000133C5
		bool IMemberRef.IsMethodSpec
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000779 RID: 1913 RVA: 0x000151C8 File Offset: 0x000133C8
		bool IMemberRef.IsMethodDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x0600077A RID: 1914 RVA: 0x000151CB File Offset: 0x000133CB
		bool IMemberRef.IsMemberRef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x0600077B RID: 1915 RVA: 0x000151CE File Offset: 0x000133CE
		bool IMemberRef.IsFieldDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x0600077C RID: 1916 RVA: 0x000151D1 File Offset: 0x000133D1
		bool IMemberRef.IsPropertyDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x0600077D RID: 1917 RVA: 0x000151D4 File Offset: 0x000133D4
		bool IMemberRef.IsEventDef
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x0600077E RID: 1918 RVA: 0x000151D7 File Offset: 0x000133D7
		bool IMemberRef.IsGenericParam
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x000151DA File Offset: 0x000133DA
		private void ModifyAttributes(GenericParamAttributes andMask, GenericParamAttributes orMask)
		{
			this.attributes = ((this.attributes & (int)andMask) | (int)orMask);
		}

		// Token: 0x06000780 RID: 1920 RVA: 0x000151EC File Offset: 0x000133EC
		private void ModifyAttributes(bool set, GenericParamAttributes flags)
		{
			if (set)
			{
				this.attributes |= (int)flags;
				return;
			}
			this.attributes &= (int)(~(int)flags);
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000781 RID: 1921 RVA: 0x0001520F File Offset: 0x0001340F
		// (set) Token: 0x06000782 RID: 1922 RVA: 0x0001521A File Offset: 0x0001341A
		public GenericParamAttributes Variance
		{
			get
			{
				return (GenericParamAttributes)this.attributes & GenericParamAttributes.VarianceMask;
			}
			set
			{
				this.ModifyAttributes(~GenericParamAttributes.VarianceMask, value & GenericParamAttributes.VarianceMask);
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000783 RID: 1923 RVA: 0x0001522A File Offset: 0x0001342A
		public bool IsNonVariant
		{
			get
			{
				return this.Variance == GenericParamAttributes.NonVariant;
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000784 RID: 1924 RVA: 0x00015235 File Offset: 0x00013435
		public bool IsCovariant
		{
			get
			{
				return this.Variance == GenericParamAttributes.Covariant;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000785 RID: 1925 RVA: 0x00015240 File Offset: 0x00013440
		public bool IsContravariant
		{
			get
			{
				return this.Variance == GenericParamAttributes.Contravariant;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000786 RID: 1926 RVA: 0x0001524B File Offset: 0x0001344B
		// (set) Token: 0x06000787 RID: 1927 RVA: 0x00015257 File Offset: 0x00013457
		public GenericParamAttributes SpecialConstraint
		{
			get
			{
				return (GenericParamAttributes)this.attributes & GenericParamAttributes.SpecialConstraintMask;
			}
			set
			{
				this.ModifyAttributes(~GenericParamAttributes.SpecialConstraintMask, value & GenericParamAttributes.SpecialConstraintMask);
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000788 RID: 1928 RVA: 0x00015268 File Offset: 0x00013468
		public bool HasNoSpecialConstraint
		{
			get
			{
				return ((ushort)this.attributes & 28) == 0;
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000789 RID: 1929 RVA: 0x00015277 File Offset: 0x00013477
		// (set) Token: 0x0600078A RID: 1930 RVA: 0x00015285 File Offset: 0x00013485
		public bool HasReferenceTypeConstraint
		{
			get
			{
				return ((ushort)this.attributes & 4) > 0;
			}
			set
			{
				this.ModifyAttributes(value, GenericParamAttributes.ReferenceTypeConstraint);
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x0600078B RID: 1931 RVA: 0x0001528F File Offset: 0x0001348F
		// (set) Token: 0x0600078C RID: 1932 RVA: 0x0001529D File Offset: 0x0001349D
		public bool HasNotNullableValueTypeConstraint
		{
			get
			{
				return ((ushort)this.attributes & 8) > 0;
			}
			set
			{
				this.ModifyAttributes(value, GenericParamAttributes.NotNullableValueTypeConstraint);
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x0600078D RID: 1933 RVA: 0x000152A7 File Offset: 0x000134A7
		// (set) Token: 0x0600078E RID: 1934 RVA: 0x000152B6 File Offset: 0x000134B6
		public bool HasDefaultConstructorConstraint
		{
			get
			{
				return ((ushort)this.attributes & 16) > 0;
			}
			set
			{
				this.ModifyAttributes(value, GenericParamAttributes.DefaultConstructorConstraint);
			}
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x000152C1 File Offset: 0x000134C1
		void IListListener<GenericParamConstraint>.OnLazyAdd(int index, ref GenericParamConstraint value)
		{
			this.OnLazyAdd2(index, ref value);
		}

		// Token: 0x06000790 RID: 1936 RVA: 0x000152CB File Offset: 0x000134CB
		internal virtual void OnLazyAdd2(int index, ref GenericParamConstraint value)
		{
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x000152CD File Offset: 0x000134CD
		void IListListener<GenericParamConstraint>.OnAdd(int index, GenericParamConstraint value)
		{
			if (value.Owner != null)
			{
				throw new InvalidOperationException("Generic param constraint is already owned by another generic param. Set Owner to null first.");
			}
			value.Owner = this;
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x000152E9 File Offset: 0x000134E9
		void IListListener<GenericParamConstraint>.OnRemove(int index, GenericParamConstraint value)
		{
			value.Owner = null;
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x000152F2 File Offset: 0x000134F2
		void IListListener<GenericParamConstraint>.OnResize(int index)
		{
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x000152F4 File Offset: 0x000134F4
		void IListListener<GenericParamConstraint>.OnClear()
		{
			foreach (GenericParamConstraint genericParamConstraint in this.genericParamConstraints.GetEnumerable_NoLock())
			{
				genericParamConstraint.Owner = null;
			}
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x00015344 File Offset: 0x00013544
		public override string ToString()
		{
			ITypeOrMethodDef typeOrMethodDef = this.owner;
			if (typeOrMethodDef is TypeDef)
			{
				return string.Format("!{0}", this.number);
			}
			if (typeOrMethodDef is MethodDef)
			{
				return string.Format("!!{0}", this.number);
			}
			return string.Format("??{0}", this.number);
		}

		// Token: 0x04000286 RID: 646
		protected uint rid;

		// Token: 0x04000287 RID: 647
		protected ITypeOrMethodDef owner;

		// Token: 0x04000288 RID: 648
		protected ushort number;

		// Token: 0x04000289 RID: 649
		protected int attributes;

		// Token: 0x0400028A RID: 650
		protected UTF8String name;

		// Token: 0x0400028B RID: 651
		protected ITypeDefOrRef kind;

		// Token: 0x0400028C RID: 652
		protected LazyList<GenericParamConstraint> genericParamConstraints;

		// Token: 0x0400028D RID: 653
		protected CustomAttributeCollection customAttributes;

		// Token: 0x0400028E RID: 654
		protected IList<PdbCustomDebugInfo> customDebugInfos;
	}
}
