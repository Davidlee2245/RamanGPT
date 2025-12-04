using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x02000157 RID: 343
	internal sealed class TypeSpecMD : TypeSpec, IMDTokenProviderMD, IMDTokenProvider, IContainsGenericParameter2
	{
		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x060012A2 RID: 4770 RVA: 0x00031356 File Offset: 0x0002F556
		public uint OrigRid
		{
			get
			{
				return this.origRid;
			}
		}

		// Token: 0x060012A3 RID: 4771 RVA: 0x00031360 File Offset: 0x0002F560
		protected override TypeSig GetTypeSigAndExtraData_NoLock(out byte[] extraData)
		{
			TypeSig typeSig = this.readerModule.ReadTypeSignature(this.signatureOffset, this.gpContext, out extraData);
			if (typeSig != null)
			{
				typeSig.Rid = this.origRid;
			}
			return typeSig;
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x00031398 File Offset: 0x0002F598
		protected override void InitializeCustomAttributes()
		{
			RidList list = this.readerModule.Metadata.GetCustomAttributeRidList(Table.TypeSpec, this.origRid);
			CustomAttributeCollection value = new CustomAttributeCollection(list.Count, list, (object list2, int index) => this.readerModule.ReadCustomAttribute(list[index]));
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, value, null);
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x00031408 File Offset: 0x0002F608
		protected override void InitializeCustomDebugInfos()
		{
			List<PdbCustomDebugInfo> list = new List<PdbCustomDebugInfo>();
			this.readerModule.InitializeCustomDebugInfos(new MDToken(base.MDToken.Table, this.origRid), this.gpContext, list);
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, list, null);
		}

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x060012A6 RID: 4774 RVA: 0x00031454 File Offset: 0x0002F654
		bool IContainsGenericParameter2.ContainsGenericParameter
		{
			get
			{
				return !this.gpContext.IsEmpty && base.ContainsGenericParameter;
			}
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x0003146C File Offset: 0x0002F66C
		public TypeSpecMD(ModuleDefMD readerModule, uint rid, GenericParamContext gpContext)
		{
			this.origRid = rid;
			this.rid = rid;
			this.readerModule = readerModule;
			this.gpContext = gpContext;
			RawTypeSpecRow rawTypeSpecRow;
			readerModule.TablesStream.TryReadTypeSpecRow(this.origRid, out rawTypeSpecRow);
			this.signatureOffset = rawTypeSpecRow.Signature;
		}

		// Token: 0x04000579 RID: 1401
		private readonly ModuleDefMD readerModule;

		// Token: 0x0400057A RID: 1402
		private readonly uint origRid;

		// Token: 0x0400057B RID: 1403
		private readonly GenericParamContext gpContext;

		// Token: 0x0400057C RID: 1404
		private readonly uint signatureOffset;
	}
}
