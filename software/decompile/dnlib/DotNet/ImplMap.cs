using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using dnlib.DotNet.MD;

namespace dnlib.DotNet
{
	// Token: 0x020000BD RID: 189
	[DebuggerDisplay("{Module} {Name}")]
	public abstract class ImplMap : IMDTokenProvider
	{
		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06000844 RID: 2116 RVA: 0x00015A4A File Offset: 0x00013C4A
		public MDToken MDToken
		{
			get
			{
				return new MDToken(Table.ImplMap, this.rid);
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06000845 RID: 2117 RVA: 0x00015A59 File Offset: 0x00013C59
		// (set) Token: 0x06000846 RID: 2118 RVA: 0x00015A61 File Offset: 0x00013C61
		public uint Rid
		{
			get
			{
				return this.rid;
			}
			set
			{
				this.rid = value;
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06000847 RID: 2119 RVA: 0x00015A6A File Offset: 0x00013C6A
		// (set) Token: 0x06000848 RID: 2120 RVA: 0x00015A73 File Offset: 0x00013C73
		public PInvokeAttributes Attributes
		{
			get
			{
				return (PInvokeAttributes)this.attributes;
			}
			set
			{
				this.attributes = (int)value;
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06000849 RID: 2121 RVA: 0x00015A7C File Offset: 0x00013C7C
		// (set) Token: 0x0600084A RID: 2122 RVA: 0x00015A84 File Offset: 0x00013C84
		public UTF8String Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x0600084B RID: 2123 RVA: 0x00015A8D File Offset: 0x00013C8D
		// (set) Token: 0x0600084C RID: 2124 RVA: 0x00015A95 File Offset: 0x00013C95
		public ModuleRef Module
		{
			get
			{
				return this.module;
			}
			set
			{
				this.module = value;
			}
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x00015A9E File Offset: 0x00013C9E
		private void ModifyAttributes(PInvokeAttributes andMask, PInvokeAttributes orMask)
		{
			this.attributes = ((this.attributes & (int)andMask) | (int)orMask);
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x00015AB0 File Offset: 0x00013CB0
		private void ModifyAttributes(bool set, PInvokeAttributes flags)
		{
			if (set)
			{
				this.attributes |= (int)flags;
				return;
			}
			this.attributes &= (int)(~(int)flags);
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x0600084F RID: 2127 RVA: 0x00015AD3 File Offset: 0x00013CD3
		// (set) Token: 0x06000850 RID: 2128 RVA: 0x00015AE1 File Offset: 0x00013CE1
		public bool IsNoMangle
		{
			get
			{
				return ((ushort)this.attributes & 1) > 0;
			}
			set
			{
				this.ModifyAttributes(value, PInvokeAttributes.NoMangle);
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000851 RID: 2129 RVA: 0x00015AEB File Offset: 0x00013CEB
		// (set) Token: 0x06000852 RID: 2130 RVA: 0x00015AF6 File Offset: 0x00013CF6
		public PInvokeAttributes CharSet
		{
			get
			{
				return (PInvokeAttributes)this.attributes & PInvokeAttributes.CharSetMask;
			}
			set
			{
				this.ModifyAttributes(~PInvokeAttributes.CharSetMask, value & PInvokeAttributes.CharSetMask);
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000853 RID: 2131 RVA: 0x00015B06 File Offset: 0x00013D06
		public bool IsCharSetNotSpec
		{
			get
			{
				return ((ushort)this.attributes & 6) == 0;
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000854 RID: 2132 RVA: 0x00015B14 File Offset: 0x00013D14
		public bool IsCharSetAnsi
		{
			get
			{
				return ((ushort)this.attributes & 6) == 2;
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000855 RID: 2133 RVA: 0x00015B22 File Offset: 0x00013D22
		public bool IsCharSetUnicode
		{
			get
			{
				return ((ushort)this.attributes & 6) == 4;
			}
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000856 RID: 2134 RVA: 0x00015B30 File Offset: 0x00013D30
		public bool IsCharSetAuto
		{
			get
			{
				return ((ushort)this.attributes & 6) == 6;
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06000857 RID: 2135 RVA: 0x00015B3E File Offset: 0x00013D3E
		// (set) Token: 0x06000858 RID: 2136 RVA: 0x00015B4A File Offset: 0x00013D4A
		public PInvokeAttributes BestFit
		{
			get
			{
				return (PInvokeAttributes)this.attributes & PInvokeAttributes.BestFitMask;
			}
			set
			{
				this.ModifyAttributes(~(PInvokeAttributes.BestFitEnabled | PInvokeAttributes.BestFitDisabled), value & PInvokeAttributes.BestFitMask);
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x06000859 RID: 2137 RVA: 0x00015B5B File Offset: 0x00013D5B
		public bool IsBestFitUseAssem
		{
			get
			{
				return ((ushort)this.attributes & 48) == 0;
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x0600085A RID: 2138 RVA: 0x00015B6A File Offset: 0x00013D6A
		public bool IsBestFitEnabled
		{
			get
			{
				return ((ushort)this.attributes & 48) == 16;
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x0600085B RID: 2139 RVA: 0x00015B7A File Offset: 0x00013D7A
		public bool IsBestFitDisabled
		{
			get
			{
				return ((ushort)this.attributes & 48) == 32;
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x0600085C RID: 2140 RVA: 0x00015B8A File Offset: 0x00013D8A
		// (set) Token: 0x0600085D RID: 2141 RVA: 0x00015B99 File Offset: 0x00013D99
		public PInvokeAttributes ThrowOnUnmappableChar
		{
			get
			{
				return (PInvokeAttributes)this.attributes & PInvokeAttributes.ThrowOnUnmappableCharMask;
			}
			set
			{
				this.ModifyAttributes(~(PInvokeAttributes.ThrowOnUnmappableCharEnabled | PInvokeAttributes.ThrowOnUnmappableCharDisabled), value & PInvokeAttributes.ThrowOnUnmappableCharMask);
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x0600085E RID: 2142 RVA: 0x00015BAD File Offset: 0x00013DAD
		public bool IsThrowOnUnmappableCharUseAssem
		{
			get
			{
				return ((ushort)this.attributes & 12288) == 0;
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x0600085F RID: 2143 RVA: 0x00015BBF File Offset: 0x00013DBF
		public bool IsThrowOnUnmappableCharEnabled
		{
			get
			{
				return ((ushort)this.attributes & 12288) == 4096;
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000860 RID: 2144 RVA: 0x00015BD5 File Offset: 0x00013DD5
		public bool IsThrowOnUnmappableCharDisabled
		{
			get
			{
				return ((ushort)this.attributes & 12288) == 8192;
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000861 RID: 2145 RVA: 0x00015BEB File Offset: 0x00013DEB
		// (set) Token: 0x06000862 RID: 2146 RVA: 0x00015BFA File Offset: 0x00013DFA
		public bool SupportsLastError
		{
			get
			{
				return ((ushort)this.attributes & 64) > 0;
			}
			set
			{
				this.ModifyAttributes(value, PInvokeAttributes.SupportsLastError);
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000863 RID: 2147 RVA: 0x00015C05 File Offset: 0x00013E05
		// (set) Token: 0x06000864 RID: 2148 RVA: 0x00015C14 File Offset: 0x00013E14
		public PInvokeAttributes CallConv
		{
			get
			{
				return (PInvokeAttributes)this.attributes & PInvokeAttributes.CallConvMask;
			}
			set
			{
				this.ModifyAttributes(~PInvokeAttributes.CallConvMask, value & PInvokeAttributes.CallConvMask);
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000865 RID: 2149 RVA: 0x00015C28 File Offset: 0x00013E28
		public bool IsCallConvWinapi
		{
			get
			{
				return ((ushort)this.attributes & 1792) == 256;
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06000866 RID: 2150 RVA: 0x00015C3E File Offset: 0x00013E3E
		public bool IsCallConvCdecl
		{
			get
			{
				return ((ushort)this.attributes & 1792) == 512;
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06000867 RID: 2151 RVA: 0x00015C54 File Offset: 0x00013E54
		public bool IsCallConvStdcall
		{
			get
			{
				return ((ushort)this.attributes & 1792) == 768;
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x06000868 RID: 2152 RVA: 0x00015C6A File Offset: 0x00013E6A
		public bool IsCallConvThiscall
		{
			get
			{
				return ((ushort)this.attributes & 1792) == 1024;
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x06000869 RID: 2153 RVA: 0x00015C80 File Offset: 0x00013E80
		public bool IsCallConvFastcall
		{
			get
			{
				return ((ushort)this.attributes & 1792) == 1280;
			}
		}

		// Token: 0x0600086A RID: 2154 RVA: 0x00015C96 File Offset: 0x00013E96
		public bool IsPinvokeMethod(string dllName, string funcName)
		{
			return this.IsPinvokeMethod(dllName, funcName, ImplMap.IsWindows());
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x00015CA8 File Offset: 0x00013EA8
		public bool IsPinvokeMethod(string dllName, string funcName, bool treatAsWindows)
		{
			if (this.name != funcName)
			{
				return false;
			}
			ModuleRef moduleRef = this.module;
			return moduleRef != null && ImplMap.GetDllName(dllName, treatAsWindows).Equals(ImplMap.GetDllName(moduleRef.Name, treatAsWindows), StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x00015CEF File Offset: 0x00013EEF
		private static string GetDllName(string dllName, bool treatAsWindows)
		{
			if (treatAsWindows)
			{
				dllName = dllName.TrimEnd(ImplMap.trimChars);
			}
			if (dllName.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
			{
				return dllName.Substring(0, dllName.Length - 4);
			}
			return dllName;
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x00015D20 File Offset: 0x00013F20
		private static bool IsWindows()
		{
			return RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
		}

		// Token: 0x040002B2 RID: 690
		protected uint rid;

		// Token: 0x040002B3 RID: 691
		protected int attributes;

		// Token: 0x040002B4 RID: 692
		protected UTF8String name;

		// Token: 0x040002B5 RID: 693
		protected ModuleRef module;

		// Token: 0x040002B6 RID: 694
		private static readonly char[] trimChars = new char[]
		{
			' '
		};
	}
}
