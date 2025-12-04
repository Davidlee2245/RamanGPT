using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x020000E1 RID: 225
	internal sealed class MemberRefMD : MemberRef, IMDTokenProviderMD, IMDTokenProvider, IContainsGenericParameter2
	{
		// Token: 0x17000388 RID: 904
		// (get) Token: 0x060009F6 RID: 2550 RVA: 0x0001A6A2 File Offset: 0x000188A2
		public uint OrigRid
		{
			get
			{
				return this.origRid;
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x060009F7 RID: 2551 RVA: 0x0001A6AA File Offset: 0x000188AA
		bool IContainsGenericParameter2.ContainsGenericParameter
		{
			get
			{
				return TypeHelper.ContainsGenericParameter(this);
			}
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x0001A6B4 File Offset: 0x000188B4
		protected override void InitializeCustomAttributes()
		{
			RidList list = this.readerModule.Metadata.GetCustomAttributeRidList(Table.MemberRef, this.origRid);
			CustomAttributeCollection value = new CustomAttributeCollection(list.Count, list, (object list2, int index) => this.readerModule.ReadCustomAttribute(list[index]));
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, value, null);
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x0001A724 File Offset: 0x00018924
		protected override void InitializeCustomDebugInfos()
		{
			List<PdbCustomDebugInfo> list = new List<PdbCustomDebugInfo>();
			this.readerModule.InitializeCustomDebugInfos(new MDToken(base.MDToken.Table, this.origRid), this.gpContext, list);
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, list, null);
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x0001A770 File Offset: 0x00018970
		public MemberRefMD(ModuleDefMD readerModule, uint rid, GenericParamContext gpContext)
		{
			this.origRid = rid;
			this.rid = rid;
			this.readerModule = readerModule;
			this.gpContext = gpContext;
			this.module = readerModule;
			RawMemberRefRow rawMemberRefRow;
			readerModule.TablesStream.TryReadMemberRefRow(this.origRid, out rawMemberRefRow);
			this.name = readerModule.StringsStream.ReadNoNull(rawMemberRefRow.Name);
			this.@class = readerModule.ResolveMemberRefParent(rawMemberRefRow.Class, gpContext);
			this.signature = readerModule.ReadSignature(rawMemberRefRow.Signature, MemberRef.GetSignatureGenericParamContext(gpContext, this.@class));
		}

		// Token: 0x04000306 RID: 774
		private readonly ModuleDefMD readerModule;

		// Token: 0x04000307 RID: 775
		private readonly uint origRid;

		// Token: 0x04000308 RID: 776
		private readonly GenericParamContext gpContext;
	}
}
