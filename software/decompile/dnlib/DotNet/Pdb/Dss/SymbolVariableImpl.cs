using System;
using dnlib.DotNet.Pdb.Symbols;

namespace dnlib.DotNet.Pdb.Dss
{
	// Token: 0x02000256 RID: 598
	internal sealed class SymbolVariableImpl : SymbolVariable
	{
		// Token: 0x06001D24 RID: 7460 RVA: 0x00058C9B File Offset: 0x00056E9B
		public SymbolVariableImpl(ISymUnmanagedVariable variable)
		{
			this.variable = variable;
		}

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x06001D25 RID: 7461 RVA: 0x00058CAC File Offset: 0x00056EAC
		public override int Index
		{
			get
			{
				uint result;
				this.variable.GetAddressField1(out result);
				return (int)result;
			}
		}

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x06001D26 RID: 7462 RVA: 0x00058CC8 File Offset: 0x00056EC8
		public override PdbLocalAttributes Attributes
		{
			get
			{
				uint num;
				this.variable.GetAttributes(out num);
				if ((num & 1U) != 0U)
				{
					return PdbLocalAttributes.DebuggerHidden;
				}
				return PdbLocalAttributes.None;
			}
		}

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x06001D27 RID: 7463 RVA: 0x00058CEC File Offset: 0x00056EEC
		public override string Name
		{
			get
			{
				uint num;
				this.variable.GetName(0U, out num, null);
				char[] array = new char[num];
				this.variable.GetName((uint)array.Length, out num, array);
				if (array.Length == 0)
				{
					return string.Empty;
				}
				return new string(array, 0, array.Length - 1);
			}
		}

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x06001D28 RID: 7464 RVA: 0x00058D36 File Offset: 0x00056F36
		public override PdbCustomDebugInfo[] CustomDebugInfos
		{
			get
			{
				return Array2.Empty<PdbCustomDebugInfo>();
			}
		}

		// Token: 0x04000B0D RID: 2829
		private readonly ISymUnmanagedVariable variable;
	}
}
