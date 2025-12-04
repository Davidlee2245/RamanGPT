using System;
using System.Collections.Generic;
using dnlib.DotNet.Emit;
using dnlib.DotNet.Pdb.Symbols;
using dnlib.IO;

namespace dnlib.DotNet.Pdb.Managed
{
	// Token: 0x0200021F RID: 543
	internal sealed class DbiFunction : SymbolMethod
	{
		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x06001AC6 RID: 6854 RVA: 0x0005510E File Offset: 0x0005330E
		public override int Token
		{
			get
			{
				return this.token;
			}
		}

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x06001AC7 RID: 6855 RVA: 0x00055116 File Offset: 0x00053316
		// (set) Token: 0x06001AC8 RID: 6856 RVA: 0x0005511E File Offset: 0x0005331E
		public string Name { get; private set; }

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x06001AC9 RID: 6857 RVA: 0x00055127 File Offset: 0x00053327
		// (set) Token: 0x06001ACA RID: 6858 RVA: 0x0005512F File Offset: 0x0005332F
		public PdbAddress Address { get; private set; }

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x06001ACB RID: 6859 RVA: 0x00055138 File Offset: 0x00053338
		// (set) Token: 0x06001ACC RID: 6860 RVA: 0x00055140 File Offset: 0x00053340
		public DbiScope Root { get; private set; }

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x06001ACD RID: 6861 RVA: 0x00055149 File Offset: 0x00053349
		// (set) Token: 0x06001ACE RID: 6862 RVA: 0x00055151 File Offset: 0x00053351
		public List<SymbolSequencePoint> Lines
		{
			get
			{
				return this.lines;
			}
			set
			{
				this.lines = value;
			}
		}

		// Token: 0x06001ACF RID: 6863 RVA: 0x0005515C File Offset: 0x0005335C
		public void Read(ref DataReader reader, uint recEnd)
		{
			reader.Position += 4U;
			uint scopeEnd = reader.ReadUInt32();
			reader.Position += 4U;
			uint length = reader.ReadUInt32();
			reader.Position += 8U;
			this.token = reader.ReadInt32();
			this.Address = PdbAddress.ReadAddress(ref reader);
			reader.Position += 3U;
			this.Name = PdbReader.ReadCString(ref reader);
			reader.Position = recEnd;
			this.Root = new DbiScope(this, null, "", this.Address.Offset, length);
			this.Root.Read(default(RecursionCounter), ref reader, scopeEnd);
			this.FixOffsets(default(RecursionCounter), this.Root);
		}

		// Token: 0x06001AD0 RID: 6864 RVA: 0x00055224 File Offset: 0x00053424
		private void FixOffsets(RecursionCounter counter, DbiScope scope)
		{
			if (!counter.Increment())
			{
				return;
			}
			scope.startOffset -= (int)this.Address.Offset;
			scope.endOffset -= (int)this.Address.Offset;
			IList<SymbolScope> children = scope.Children;
			int count = children.Count;
			for (int i = 0; i < count; i++)
			{
				this.FixOffsets(counter, (DbiScope)children[i]);
			}
			counter.Decrement();
		}

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x06001AD1 RID: 6865 RVA: 0x0005529F File Offset: 0x0005349F
		public override SymbolScope RootScope
		{
			get
			{
				return this.Root;
			}
		}

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x06001AD2 RID: 6866 RVA: 0x000552A8 File Offset: 0x000534A8
		public override IList<SymbolSequencePoint> SequencePoints
		{
			get
			{
				List<SymbolSequencePoint> list = this.lines;
				if (list == null)
				{
					return Array2.Empty<SymbolSequencePoint>();
				}
				return list;
			}
		}

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x06001AD3 RID: 6867 RVA: 0x000552C8 File Offset: 0x000534C8
		public int AsyncKickoffMethod
		{
			get
			{
				byte[] symAttribute = this.Root.GetSymAttribute("asyncMethodInfo");
				if (symAttribute == null || symAttribute.Length < 4)
				{
					return 0;
				}
				return BitConverter.ToInt32(symAttribute, 0);
			}
		}

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x06001AD4 RID: 6868 RVA: 0x000552F8 File Offset: 0x000534F8
		public uint? AsyncCatchHandlerILOffset
		{
			get
			{
				byte[] symAttribute = this.Root.GetSymAttribute("asyncMethodInfo");
				if (symAttribute == null || symAttribute.Length < 8)
				{
					return null;
				}
				uint num = BitConverter.ToUInt32(symAttribute, 4);
				if (num != 4294967295U)
				{
					return new uint?(num);
				}
				return null;
			}
		}

		// Token: 0x1700086D RID: 2157
		// (get) Token: 0x06001AD5 RID: 6869 RVA: 0x00055345 File Offset: 0x00053545
		public IList<SymbolAsyncStepInfo> AsyncStepInfos
		{
			get
			{
				if (this.asyncStepInfos == null)
				{
					this.asyncStepInfos = this.CreateSymbolAsyncStepInfos();
				}
				return this.asyncStepInfos;
			}
		}

		// Token: 0x06001AD6 RID: 6870 RVA: 0x00055368 File Offset: 0x00053568
		private SymbolAsyncStepInfo[] CreateSymbolAsyncStepInfos()
		{
			byte[] symAttribute = this.Root.GetSymAttribute("asyncMethodInfo");
			if (symAttribute == null || symAttribute.Length < 12)
			{
				return Array2.Empty<SymbolAsyncStepInfo>();
			}
			int num = 8;
			int num2 = BitConverter.ToInt32(symAttribute, num);
			num += 4;
			if ((long)num + (long)num2 * 12L > (long)symAttribute.Length)
			{
				return Array2.Empty<SymbolAsyncStepInfo>();
			}
			if (num2 == 0)
			{
				return Array2.Empty<SymbolAsyncStepInfo>();
			}
			SymbolAsyncStepInfo[] array = new SymbolAsyncStepInfo[num2];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new SymbolAsyncStepInfo(BitConverter.ToUInt32(symAttribute, num), BitConverter.ToUInt32(symAttribute, num + 8), BitConverter.ToUInt32(symAttribute, num + 4));
				num += 12;
			}
			return array;
		}

		// Token: 0x06001AD7 RID: 6871 RVA: 0x00055407 File Offset: 0x00053607
		public override void GetCustomDebugInfos(MethodDef method, CilBody body, IList<PdbCustomDebugInfo> result)
		{
			this.reader.GetCustomDebugInfos(this, method, body, result);
		}

		// Token: 0x040009C6 RID: 2502
		internal int token;

		// Token: 0x040009C7 RID: 2503
		internal PdbReader reader;

		// Token: 0x040009CB RID: 2507
		private List<SymbolSequencePoint> lines;

		// Token: 0x040009CC RID: 2508
		private const string asyncMethodInfoAttributeName = "asyncMethodInfo";

		// Token: 0x040009CD RID: 2509
		private volatile SymbolAsyncStepInfo[] asyncStepInfos;
	}
}
