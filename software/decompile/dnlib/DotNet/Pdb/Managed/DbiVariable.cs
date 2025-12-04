using System;
using dnlib.DotNet.Pdb.Symbols;
using dnlib.IO;

namespace dnlib.DotNet.Pdb.Managed
{
	// Token: 0x02000223 RID: 547
	internal sealed class DbiVariable : SymbolVariable
	{
		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06001AFE RID: 6910 RVA: 0x00055E11 File Offset: 0x00054011
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06001AFF RID: 6911 RVA: 0x00055E19 File Offset: 0x00054019
		public override PdbLocalAttributes Attributes
		{
			get
			{
				return this.attributes;
			}
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06001B00 RID: 6912 RVA: 0x00055E21 File Offset: 0x00054021
		public override int Index
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06001B01 RID: 6913 RVA: 0x00055E29 File Offset: 0x00054029
		public override PdbCustomDebugInfo[] CustomDebugInfos
		{
			get
			{
				return Array2.Empty<PdbCustomDebugInfo>();
			}
		}

		// Token: 0x06001B02 RID: 6914 RVA: 0x00055E30 File Offset: 0x00054030
		public bool Read(ref DataReader reader)
		{
			this.index = reader.ReadInt32();
			reader.Position += 10U;
			ushort num = reader.ReadUInt16();
			this.attributes = DbiVariable.GetAttributes((uint)num);
			this.name = PdbReader.ReadCString(ref reader);
			return (num & 1) == 0;
		}

		// Token: 0x06001B03 RID: 6915 RVA: 0x00055E80 File Offset: 0x00054080
		private static PdbLocalAttributes GetAttributes(uint flags)
		{
			PdbLocalAttributes pdbLocalAttributes = PdbLocalAttributes.None;
			if ((flags & 4U) != 0U)
			{
				pdbLocalAttributes |= PdbLocalAttributes.DebuggerHidden;
			}
			return pdbLocalAttributes;
		}

		// Token: 0x040009E2 RID: 2530
		private string name;

		// Token: 0x040009E3 RID: 2531
		private PdbLocalAttributes attributes;

		// Token: 0x040009E4 RID: 2532
		private int index;
	}
}
