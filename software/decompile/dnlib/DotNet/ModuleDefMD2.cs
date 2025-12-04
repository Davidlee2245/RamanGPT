using System;
using System.Collections.Generic;
using System.Threading;
using dnlib.DotNet.MD;
using dnlib.DotNet.Pdb;
using dnlib.PE;

namespace dnlib.DotNet
{
	// Token: 0x020000F4 RID: 244
	public class ModuleDefMD2 : ModuleDef, IMDTokenProviderMD, IMDTokenProvider
	{
		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06000BED RID: 3053 RVA: 0x0001D794 File Offset: 0x0001B994
		public uint OrigRid
		{
			get
			{
				return this.origRid;
			}
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x0001D79C File Offset: 0x0001B99C
		protected override void InitializeCustomAttributes()
		{
			RidList list = this.readerModule.Metadata.GetCustomAttributeRidList(Table.Module, this.origRid);
			CustomAttributeCollection value = new CustomAttributeCollection(list.Count, list, (object list2, int index) => this.readerModule.ReadCustomAttribute(list[index]));
			Interlocked.CompareExchange<CustomAttributeCollection>(ref this.customAttributes, value, null);
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x0001D80C File Offset: 0x0001BA0C
		protected override void InitializeCustomDebugInfos()
		{
			List<PdbCustomDebugInfo> list = new List<PdbCustomDebugInfo>();
			this.readerModule.InitializeCustomDebugInfos(new MDToken(base.MDToken.Table, this.origRid), default(GenericParamContext), list);
			Interlocked.CompareExchange<IList<PdbCustomDebugInfo>>(ref this.customDebugInfos, list, null);
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x0001D85B File Offset: 0x0001BA5B
		protected override RVA GetNativeEntryPoint_NoLock()
		{
			return this.readerModule.GetNativeEntryPoint();
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x0001D868 File Offset: 0x0001BA68
		protected override IManagedEntryPoint GetManagedEntryPoint_NoLock()
		{
			return this.readerModule.GetManagedEntryPoint();
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x0001D878 File Offset: 0x0001BA78
		internal ModuleDefMD2(ModuleDefMD readerModule, uint rid)
		{
			if (rid == 1U && readerModule == null)
			{
				readerModule = (ModuleDefMD)this;
			}
			this.origRid = rid;
			this.rid = rid;
			this.readerModule = readerModule;
			if (rid != 1U)
			{
				base.Kind = ModuleKind.Windows;
				base.Characteristics = (Characteristics.ExecutableImage | Characteristics.Bit32Machine);
				base.DllCharacteristics = (DllCharacteristics.DynamicBase | DllCharacteristics.NxCompat | DllCharacteristics.NoSeh | DllCharacteristics.TerminalServerAware);
				base.RuntimeVersion = "v2.0.50727";
				base.Machine = Machine.I386;
				this.cor20HeaderFlags = 1;
				base.Cor20HeaderRuntimeVersion = new uint?(131077U);
				base.TablesHeaderVersion = new ushort?((ushort)512);
				this.corLibTypes = new CorLibTypes(this);
				this.location = string.Empty;
				this.InitializeFromRawRow();
			}
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x0001D92C File Offset: 0x0001BB2C
		protected void InitializeFromRawRow()
		{
			RawModuleRow rawModuleRow;
			this.readerModule.TablesStream.TryReadModuleRow(this.origRid, out rawModuleRow);
			this.generation = rawModuleRow.Generation;
			this.mvid = this.readerModule.GuidStream.Read(rawModuleRow.Mvid);
			this.encId = this.readerModule.GuidStream.Read(rawModuleRow.EncId);
			this.encBaseId = this.readerModule.GuidStream.Read(rawModuleRow.EncBaseId);
			this.name = this.readerModule.StringsStream.ReadNoNull(rawModuleRow.Name);
			if (this.origRid == 1U)
			{
				this.assembly = this.readerModule.ResolveAssembly(this.origRid);
			}
		}

		// Token: 0x040003A2 RID: 930
		private readonly ModuleDefMD readerModule;

		// Token: 0x040003A3 RID: 931
		private readonly uint origRid;
	}
}
