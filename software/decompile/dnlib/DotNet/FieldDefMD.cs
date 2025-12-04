using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;
using dnlib.PE;

namespace dnlib.DotNet
{
	// Token: 0x02000083 RID: 131
	internal sealed class FieldDefMD : FieldDef, IMDTokenProviderMD, IMDTokenProvider
	{
		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x0000FEC9 File Offset: 0x0000E0C9
		public uint OrigRid
		{
			get
			{
				return this.origRid;
			}
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x0000FED4 File Offset: 0x0000E0D4
		protected override void InitializeCustomAttributes()
		{
			RidList list = this.readerModule.Metadata.GetCustomAttributeRidList(Table.Field, this.origRid);
			CustomAttributeCollection value = new CustomAttributeCollection(list.Count, list, (object list2, int index) => this.readerModule.ReadCustomAttribute(list[index]));
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, value, null);
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x0000FF44 File Offset: 0x0000E144
		protected override void InitializeCustomDebugInfos()
		{
			List<PdbCustomDebugInfo> list = new List<PdbCustomDebugInfo>();
			this.readerModule.InitializeCustomDebugInfos(new MDToken(base.MDToken.Table, this.origRid), new GenericParamContext(this.declaringType2), list);
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, list, null);
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x0000FF98 File Offset: 0x0000E198
		protected override uint? GetFieldOffset_NoLock()
		{
			RawFieldLayoutRow rawFieldLayoutRow;
			if (this.readerModule.TablesStream.TryReadFieldLayoutRow(this.readerModule.Metadata.GetFieldLayoutRid(this.origRid), out rawFieldLayoutRow))
			{
				return new uint?(rawFieldLayoutRow.OffSet);
			}
			return null;
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x0000FFE4 File Offset: 0x0000E1E4
		protected override MarshalType GetMarshalType_NoLock()
		{
			return this.readerModule.ReadMarshalType(Table.Field, this.origRid, new GenericParamContext(this.declaringType2));
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x00010004 File Offset: 0x0000E204
		protected override RVA GetRVA_NoLock()
		{
			RVA result;
			this.GetFieldRVA_NoLock(out result);
			return result;
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x0001001C File Offset: 0x0000E21C
		protected override byte[] GetInitialValue_NoLock()
		{
			RVA rva;
			if (!this.GetFieldRVA_NoLock(out rva))
			{
				return null;
			}
			return this.ReadInitialValue_NoLock(rva);
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x0001003C File Offset: 0x0000E23C
		protected override ImplMap GetImplMap_NoLock()
		{
			return this.readerModule.ResolveImplMap(this.readerModule.Metadata.GetImplMapRid(Table.Field, this.origRid));
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x00010060 File Offset: 0x0000E260
		protected override Constant GetConstant_NoLock()
		{
			return this.readerModule.ResolveConstant(this.readerModule.Metadata.GetConstantRid(Table.Field, this.origRid));
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x00010084 File Offset: 0x0000E284
		public FieldDefMD(ModuleDefMD readerModule, uint rid)
		{
			this.origRid = rid;
			this.rid = rid;
			this.readerModule = readerModule;
			RawFieldRow rawFieldRow;
			readerModule.TablesStream.TryReadFieldRow(this.origRid, out rawFieldRow);
			this.name = readerModule.StringsStream.ReadNoNull(rawFieldRow.Name);
			this.attributes = (int)rawFieldRow.Flags;
			this.origAttributes = (FieldAttributes)this.attributes;
			this.declaringType2 = readerModule.GetOwnerType(this);
			this.signature = readerModule.ReadSignature(rawFieldRow.Signature, new GenericParamContext(this.declaringType2));
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x0001011C File Offset: 0x0000E31C
		internal FieldDefMD InitializeAll()
		{
			MemberMDInitializer.Initialize<CustomAttribute>(base.CustomAttributes);
			MemberMDInitializer.Initialize(base.Attributes);
			MemberMDInitializer.Initialize(base.Name);
			MemberMDInitializer.Initialize(base.Signature);
			MemberMDInitializer.Initialize(base.FieldOffset);
			MemberMDInitializer.Initialize(base.MarshalType);
			MemberMDInitializer.Initialize(base.RVA);
			MemberMDInitializer.Initialize<byte>(base.InitialValue);
			MemberMDInitializer.Initialize(base.ImplMap);
			MemberMDInitializer.Initialize(base.Constant);
			MemberMDInitializer.Initialize(base.DeclaringType);
			return this;
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x000101B4 File Offset: 0x0000E3B4
		private bool GetFieldRVA_NoLock(out RVA rva)
		{
			if ((this.origAttributes & FieldAttributes.HasFieldRVA) == FieldAttributes.PrivateScope)
			{
				rva = (RVA)0U;
				return false;
			}
			RawFieldRVARow rawFieldRVARow;
			if (!this.readerModule.TablesStream.TryReadFieldRVARow(this.readerModule.Metadata.GetFieldRVARid(this.origRid), out rawFieldRVARow))
			{
				rva = (RVA)0U;
				return false;
			}
			rva = (RVA)rawFieldRVARow.RVA;
			return true;
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x0001020C File Offset: 0x0000E40C
		private byte[] ReadInitialValue_NoLock(RVA rva)
		{
			uint num;
			if (!base.GetFieldSize(this.declaringType2, this.signature as FieldSig, out num))
			{
				return null;
			}
			if (num >= 2147483647U)
			{
				return null;
			}
			return this.readerModule.ReadDataAt(rva, (int)num);
		}

		// Token: 0x04000267 RID: 615
		private readonly ModuleDefMD readerModule;

		// Token: 0x04000268 RID: 616
		private readonly uint origRid;

		// Token: 0x04000269 RID: 617
		private readonly FieldAttributes origAttributes;
	}
}
