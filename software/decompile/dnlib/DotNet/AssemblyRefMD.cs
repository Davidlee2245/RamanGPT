using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;

namespace dnlib.DotNet
{
	// Token: 0x02000056 RID: 86
	internal sealed class AssemblyRefMD : AssemblyRef, IMDTokenProviderMD, IMDTokenProvider
	{
		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x0000A47C File Offset: 0x0000867C
		public uint OrigRid
		{
			get
			{
				return this.origRid;
			}
		}

		// Token: 0x060003CA RID: 970 RVA: 0x0000A484 File Offset: 0x00008684
		protected override void InitializeCustomAttributes()
		{
			RidList list = this.readerModule.Metadata.GetCustomAttributeRidList(Table.AssemblyRef, this.origRid);
			CustomAttributeCollection value = new CustomAttributeCollection(list.Count, list, (object list2, int index) => this.readerModule.ReadCustomAttribute(list[index]));
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, value, null);
		}

		// Token: 0x060003CB RID: 971 RVA: 0x0000A4F4 File Offset: 0x000086F4
		protected override void InitializeCustomDebugInfos()
		{
			List<PdbCustomDebugInfo> list = new List<PdbCustomDebugInfo>();
			this.readerModule.InitializeCustomDebugInfos(new MDToken(base.MDToken.Table, this.origRid), default(GenericParamContext), list);
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, list, null);
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0000A544 File Offset: 0x00008744
		public AssemblyRefMD(ModuleDefMD readerModule, uint rid)
		{
			this.origRid = rid;
			this.rid = rid;
			this.readerModule = readerModule;
			RawAssemblyRefRow rawAssemblyRefRow;
			readerModule.TablesStream.TryReadAssemblyRefRow(this.origRid, out rawAssemblyRefRow);
			this.version = new Version((int)rawAssemblyRefRow.MajorVersion, (int)rawAssemblyRefRow.MinorVersion, (int)rawAssemblyRefRow.BuildNumber, (int)rawAssemblyRefRow.RevisionNumber);
			this.attributes = (int)rawAssemblyRefRow.Flags;
			byte[] data = readerModule.BlobStream.Read(rawAssemblyRefRow.PublicKeyOrToken);
			if (((long)this.attributes & 1L) != 0L)
			{
				this.publicKeyOrToken = new PublicKey(data);
			}
			else
			{
				this.publicKeyOrToken = new PublicKeyToken(data);
			}
			this.name = readerModule.StringsStream.ReadNoNull(rawAssemblyRefRow.Name);
			this.culture = readerModule.StringsStream.ReadNoNull(rawAssemblyRefRow.Locale);
			this.hashValue = readerModule.BlobStream.Read(rawAssemblyRefRow.HashValue);
		}

		// Token: 0x0400018A RID: 394
		private readonly ModuleDefMD readerModule;

		// Token: 0x0400018B RID: 395
		private readonly uint origRid;
	}
}
