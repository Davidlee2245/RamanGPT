using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using dnlib.IO;
using dnlib.PE;

namespace dnlib.DotNet
{
	// Token: 0x0200015D RID: 349
	[DebuggerDisplay("RVA = {RVA}, Count = {VTables.Count}")]
	public sealed class VTableFixups : IEnumerable<VTable>, IEnumerable
	{
		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x06001310 RID: 4880 RVA: 0x00031F39 File Offset: 0x00030139
		// (set) Token: 0x06001311 RID: 4881 RVA: 0x00031F41 File Offset: 0x00030141
		public RVA RVA
		{
			get
			{
				return this.rva;
			}
			set
			{
				this.rva = value;
			}
		}

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x06001312 RID: 4882 RVA: 0x00031F4A File Offset: 0x0003014A
		public IList<VTable> VTables
		{
			get
			{
				return this.vtables;
			}
		}

		// Token: 0x06001313 RID: 4883 RVA: 0x00031F52 File Offset: 0x00030152
		public VTableFixups()
		{
			this.vtables = new List<VTable>();
		}

		// Token: 0x06001314 RID: 4884 RVA: 0x00031F65 File Offset: 0x00030165
		public VTableFixups(ModuleDefMD module)
		{
			this.Initialize(module);
		}

		// Token: 0x06001315 RID: 4885 RVA: 0x00031F74 File Offset: 0x00030174
		private void Initialize(ModuleDefMD module)
		{
			ImageDataDirectory vtableFixups = module.Metadata.ImageCor20Header.VTableFixups;
			if (vtableFixups.VirtualAddress == (RVA)0U || vtableFixups.Size == 0U)
			{
				this.vtables = new List<VTable>();
				return;
			}
			this.rva = vtableFixups.VirtualAddress;
			this.vtables = new List<VTable>((int)(vtableFixups.Size / 8U));
			IPEImage peimage = module.Metadata.PEImage;
			DataReader dataReader = peimage.CreateReader();
			dataReader.Position = (uint)peimage.ToFileOffset(vtableFixups.VirtualAddress);
			ulong num = (ulong)dataReader.Position + (ulong)vtableFixups.Size;
			while ((ulong)dataReader.Position + 8UL <= num && dataReader.CanRead(8U))
			{
				RVA rva = (RVA)dataReader.ReadUInt32();
				int numSlots = (int)dataReader.ReadUInt16();
				VTableFlags flags = (VTableFlags)dataReader.ReadUInt16();
				VTable vtable = new VTable(rva, flags, numSlots);
				this.vtables.Add(vtable);
				uint position = dataReader.Position;
				dataReader.Position = (uint)peimage.ToFileOffset(rva);
				uint num2 = vtable.Is64Bit ? 8U : 4U;
				while (numSlots-- > 0 && dataReader.CanRead(num2))
				{
					vtable.Methods.Add(module.ResolveToken(dataReader.ReadUInt32()) as IMethod);
					if (num2 == 8U)
					{
						dataReader.ReadUInt32();
					}
				}
				dataReader.Position = position;
			}
		}

		// Token: 0x06001316 RID: 4886 RVA: 0x000320CB File Offset: 0x000302CB
		public IEnumerator<VTable> GetEnumerator()
		{
			return this.vtables.GetEnumerator();
		}

		// Token: 0x06001317 RID: 4887 RVA: 0x000320D8 File Offset: 0x000302D8
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x040005B9 RID: 1465
		private RVA rva;

		// Token: 0x040005BA RID: 1466
		private IList<VTable> vtables;
	}
}
