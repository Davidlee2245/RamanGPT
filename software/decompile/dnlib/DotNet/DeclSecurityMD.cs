using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x02000076 RID: 118
	internal sealed class DeclSecurityMD : DeclSecurity, IMDTokenProviderMD, IMDTokenProvider
	{
		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x0000E20A File Offset: 0x0000C40A
		public uint OrigRid
		{
			get
			{
				return this.origRid;
			}
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x0000E214 File Offset: 0x0000C414
		protected override void InitializeSecurityAttributes()
		{
			GenericParamContext gpContext = default(GenericParamContext);
			IList<SecurityAttribute> value = DeclSecurityReader.Read(this.readerModule, this.permissionSet, gpContext);
			Interlocked.CompareExchange<IList<SecurityAttribute>>(ref this.securityAttributes, value, null);
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x0000E24C File Offset: 0x0000C44C
		protected override void InitializeCustomAttributes()
		{
			RidList list = this.readerModule.Metadata.GetCustomAttributeRidList(Table.DeclSecurity, this.origRid);
			CustomAttributeCollection value = new CustomAttributeCollection(list.Count, list, (object list2, int index) => this.readerModule.ReadCustomAttribute(list[index]));
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, value, null);
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x0000E2BC File Offset: 0x0000C4BC
		protected override void InitializeCustomDebugInfos()
		{
			List<PdbCustomDebugInfo> list = new List<PdbCustomDebugInfo>();
			GenericParamContext gpContext = default(GenericParamContext);
			this.readerModule.InitializeCustomDebugInfos(new MDToken(base.MDToken.Table, this.origRid), gpContext, list);
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, list, null);
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x0000E30C File Offset: 0x0000C50C
		public DeclSecurityMD(ModuleDefMD readerModule, uint rid)
		{
			this.origRid = rid;
			this.rid = rid;
			this.readerModule = readerModule;
			RawDeclSecurityRow rawDeclSecurityRow;
			readerModule.TablesStream.TryReadDeclSecurityRow(this.origRid, out rawDeclSecurityRow);
			this.permissionSet = rawDeclSecurityRow.PermissionSet;
			this.action = (SecurityAction)rawDeclSecurityRow.Action;
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x0000E360 File Offset: 0x0000C560
		public override byte[] GetBlob()
		{
			return this.readerModule.BlobStream.Read(this.permissionSet);
		}

		// Token: 0x040001F3 RID: 499
		private readonly ModuleDefMD readerModule;

		// Token: 0x040001F4 RID: 500
		private readonly uint origRid;

		// Token: 0x040001F5 RID: 501
		private readonly uint permissionSet;
	}
}
