using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x02000085 RID: 133
	public abstract class FileDef : IHasCustomAttribute, ICodedToken, IMDTokenProvider, IImplementation, IFullName, IHasCustomDebugInformation, IManagedEntryPoint
	{
		// Token: 0x17000248 RID: 584
		// (get) Token: 0x0600068F RID: 1679 RVA: 0x0001024D File Offset: 0x0000E44D
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.File, this.rid);
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000690 RID: 1680 RVA: 0x0001025C File Offset: 0x0000E45C
		// (set) Token: 0x06000691 RID: 1681 RVA: 0x00010264 File Offset: 0x0000E464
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

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000692 RID: 1682 RVA: 0x0001026D File Offset: 0x0000E46D
		public int HasCustomAttributeTag
		{
			get
			{
				return 16;
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000693 RID: 1683 RVA: 0x00010271 File Offset: 0x0000E471
		public int ImplementationTag
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000694 RID: 1684 RVA: 0x00010274 File Offset: 0x0000E474
		// (set) Token: 0x06000695 RID: 1685 RVA: 0x0001027C File Offset: 0x0000E47C
		public FileAttributes Flags
		{
			get
			{
				return (FileAttributes)this.attributes;
			}
			set
			{
				this.attributes = (int)value;
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000696 RID: 1686 RVA: 0x00010285 File Offset: 0x0000E485
		// (set) Token: 0x06000697 RID: 1687 RVA: 0x0001028D File Offset: 0x0000E48D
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

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000698 RID: 1688 RVA: 0x00010296 File Offset: 0x0000E496
		// (set) Token: 0x06000699 RID: 1689 RVA: 0x0001029E File Offset: 0x0000E49E
		public byte[] HashValue
		{
			get
			{
				return this.hashValue;
			}
			set
			{
				this.hashValue = value;
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x000102A7 File Offset: 0x0000E4A7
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

		// Token: 0x0600069B RID: 1691 RVA: 0x000102BD File Offset: 0x0000E4BD
		protected virtual void InitializeCustomAttributes()
		{
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, new CustomAttributeCollection(), null);
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x000102D1 File Offset: 0x0000E4D1
		public bool HasCustomAttributes
		{
			get
			{
				return this.CustomAttributes.Count > 0;
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x0600069D RID: 1693 RVA: 0x000102E1 File Offset: 0x0000E4E1
		public int HasCustomDebugInformationTag
		{
			get
			{
				return 16;
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x0600069E RID: 1694 RVA: 0x000102E5 File Offset: 0x0000E4E5
		public bool HasCustomDebugInfos
		{
			get
			{
				return this.CustomDebugInfos.Count > 0;
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x0600069F RID: 1695 RVA: 0x000102F5 File Offset: 0x0000E4F5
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

		// Token: 0x060006A0 RID: 1696 RVA: 0x0001030B File Offset: 0x0000E50B
		protected virtual void InitializeCustomDebugInfos()
		{
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, new List<PdbCustomDebugInfo>(), null);
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x0001031F File Offset: 0x0000E51F
		private void ModifyAttributes(bool set, FileAttributes flags)
		{
			if (set)
			{
				this.attributes |= (int)flags;
				return;
			}
			this.attributes &= (int)(~(int)flags);
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060006A2 RID: 1698 RVA: 0x00010342 File Offset: 0x0000E542
		// (set) Token: 0x060006A3 RID: 1699 RVA: 0x0001034F File Offset: 0x0000E54F
		public bool ContainsMetadata
		{
			get
			{
				return (this.attributes & 1) == 0;
			}
			set
			{
				this.ModifyAttributes(!value, FileAttributes.ContainsNoMetadata);
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060006A4 RID: 1700 RVA: 0x0001035C File Offset: 0x0000E55C
		// (set) Token: 0x060006A5 RID: 1701 RVA: 0x00010369 File Offset: 0x0000E569
		public bool ContainsNoMetadata
		{
			get
			{
				return (this.attributes & 1) != 0;
			}
			set
			{
				this.ModifyAttributes(value, FileAttributes.ContainsNoMetadata);
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x060006A6 RID: 1702 RVA: 0x00010373 File Offset: 0x0000E573
		public string FullName
		{
			get
			{
				return UTF8String.ToSystemStringOrEmpty(this.name);
			}
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00010380 File Offset: 0x0000E580
		public override string ToString()
		{
			return this.FullName;
		}

		// Token: 0x0400026D RID: 621
		protected uint rid;

		// Token: 0x0400026E RID: 622
		protected int attributes;

		// Token: 0x0400026F RID: 623
		protected UTF8String name;

		// Token: 0x04000270 RID: 624
		protected byte[] hashValue;

		// Token: 0x04000271 RID: 625
		protected CustomAttributeCollection customAttributes;

		// Token: 0x04000272 RID: 626
		protected IList<PdbCustomDebugInfo> customDebugInfos;
	}
}
