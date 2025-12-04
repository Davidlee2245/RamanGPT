using System;
using dnSpy.Contracts.Hex;

namespace dnSpy.Hex
{
	// Token: 0x02000318 RID: 792
	internal sealed class HexProcessSimpleBufferStream : HexSimpleBufferStream
	{
		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x06001BD6 RID: 7126 RVA: 0x0006E5EC File Offset: 0x0006C7EC
		public override bool IsVolatile
		{
			get
			{
				return this.isVolatile;
			}
		}

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x06001BD7 RID: 7127 RVA: 0x0006E5F4 File Offset: 0x0006C7F4
		public override bool IsReadOnly
		{
			get
			{
				return this.isReadOnly;
			}
		}

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x06001BD8 RID: 7128 RVA: 0x0006E5FC File Offset: 0x0006C7FC
		public override HexSpan Span { get; }

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x06001BD9 RID: 7129 RVA: 0x0006E604 File Offset: 0x0006C804
		public override string Name { get; }

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x06001BDA RID: 7130 RVA: 0x0006E60C File Offset: 0x0006C80C
		public override ulong PageSize { get; }

		// Token: 0x06001BDB RID: 7131 RVA: 0x0006E614 File Offset: 0x0006C814
		public HexProcessSimpleBufferStream(IntPtr hProcess, string name, bool isReadOnly, bool isVolatile)
		{
			this.hProcess = hProcess;
			this.Span = HexProcessSimpleBufferStream.GetDefaultSpan(hProcess);
			this.Name = (name ?? HexProcessSimpleBufferStream.GetDefaultName(hProcess));
			this.PageSize = HexProcessSimpleBufferStream.GetDefaultPageSize(hProcess);
			this.isReadOnly = isReadOnly;
			this.isVolatile = isVolatile;
			this.endAddress = HexProcessSimpleBufferStream.GetEndAddress(hProcess);
		}

		// Token: 0x06001BDC RID: 7132 RVA: 0x0006E674 File Offset: 0x0006C874
		public override HexSpanInfo GetSpanInfo(HexPosition position)
		{
			if (position >= HexPosition.MaxEndPosition)
			{
				throw new ArgumentOutOfRangeException("position");
			}
			if (position >= this.endAddress)
			{
				return new HexSpanInfo(HexSpan.FromBounds(this.endAddress, HexPosition.MaxEndPosition), HexSpanInfoFlags.None);
			}
			int res;
			ulong baseAddress;
			ulong regionSize;
			uint state;
			uint protect;
			if (IntPtr.Size == 4)
			{
				NativeMethods.MEMORY_BASIC_INFORMATION32 info;
				res = NativeMethods.VirtualQueryEx32(this.hProcess, new IntPtr(position.ToUInt64()), out info, 28U);
				baseAddress = (ulong)info.BaseAddress;
				regionSize = (ulong)info.RegionSize;
				state = info.State;
				protect = info.Protect;
			}
			else
			{
				NativeMethods.MEMORY_BASIC_INFORMATION64 info2;
				res = NativeMethods.VirtualQueryEx64(this.hProcess, new IntPtr(position.ToUInt64()), out info2, 48UL);
				baseAddress = info2.BaseAddress;
				regionSize = info2.RegionSize;
				state = info2.State;
				protect = info2.Protect;
			}
			if (res == 0)
			{
				return new HexSpanInfo(HexSpan.FromBounds(HexPosition.Zero, this.endAddress), HexSpanInfoFlags.None);
			}
			HexSpanInfoFlags flags = HexSpanInfoFlags.None;
			if (state == 4096U && (protect & 255U) != 1U && (protect & 256U) == 0U)
			{
				flags |= HexSpanInfoFlags.HasData;
			}
			return new HexSpanInfo(new HexSpan(baseAddress, regionSize), flags);
		}

		// Token: 0x06001BDD RID: 7133 RVA: 0x0006E79C File Offset: 0x0006C99C
		private static HexPosition GetEndAddress(IntPtr hProcess)
		{
			NativeMethods.SYSTEM_INFO info;
			NativeMethods.GetSystemInfo(out info);
			ulong mask = (IntPtr.Size == 4) ? ((ulong)-1) : ulong.MaxValue;
			return new HexPosition((ulong)(info.lpMaximumApplicationAddress.ToInt64() & (long)mask)) + 1;
		}

		// Token: 0x06001BDE RID: 7134 RVA: 0x0006E7E0 File Offset: 0x0006C9E0
		private static string GetDefaultName(IntPtr hProcess)
		{
			uint pid = NativeMethods.GetProcessId(hProcess);
			return string.Format("<MEMORY: pid {0}>", pid);
		}

		// Token: 0x06001BDF RID: 7135 RVA: 0x0006E804 File Offset: 0x0006CA04
		private static HexSpan GetDefaultSpan(IntPtr hProcess)
		{
			int bitness = HexProcessSimpleBufferStream.GetBitness(hProcess);
			if (bitness == 32)
			{
				return HexSpan.FromBounds(0, 4294967296UL);
			}
			if (bitness != 64)
			{
				return HexSpan.FromBounds(0, HexPosition.MaxEndPosition);
			}
			if (IntPtr.Size != 8)
			{
				return HexSpan.FromBounds(0, new HexPosition(4294967296UL));
			}
			NativeMethods.SYSTEM_INFO info;
			NativeMethods.GetSystemInfo(out info);
			ulong lastAddr = (ulong)info.lpMaximumApplicationAddress.ToInt64();
			if ((lastAddr & 1048575UL) == 983039UL)
			{
				lastAddr += 65536UL;
			}
			return HexSpan.FromBounds(0, new HexPosition(lastAddr) + 1);
		}

		// Token: 0x06001BE0 RID: 7136 RVA: 0x0006E8B8 File Offset: 0x0006CAB8
		private static ulong GetDefaultPageSize(IntPtr hProcess)
		{
			return (ulong)((long)Environment.SystemPageSize);
		}

		// Token: 0x06001BE1 RID: 7137 RVA: 0x0006E8C0 File Offset: 0x0006CAC0
		private static int GetBitness(IntPtr hProcess)
		{
			if (!Environment.Is64BitOperatingSystem)
			{
				return IntPtr.Size * 8;
			}
			bool isWow64Process;
			if (!NativeMethods.IsWow64Process(hProcess, out isWow64Process))
			{
				return IntPtr.Size * 8;
			}
			if (isWow64Process)
			{
				return 32;
			}
			return 64;
		}

		// Token: 0x06001BE2 RID: 7138 RVA: 0x0006E8F8 File Offset: 0x0006CAF8
		public unsafe override HexPosition Read(HexPosition position, byte[] destination, long destinationIndex, long length)
		{
			if (position >= this.Span.End)
			{
				return 0;
			}
			int bytesToRead = (int)Math.Min(length, 2147483647L);
			IntPtr sizeRead;
			bool flag;
			fixed (byte* ptr = &destination[(int)(checked((IntPtr)destinationIndex))])
			{
				void* p = (void*)ptr;
				flag = NativeMethods.ReadProcessMemory(this.hProcess, new IntPtr(position.ToUInt64()), new IntPtr(p), new IntPtr(bytesToRead), out sizeRead);
			}
			return (!flag) ? 0L : sizeRead.ToInt64();
		}

		// Token: 0x06001BE3 RID: 7139 RVA: 0x0006E97C File Offset: 0x0006CB7C
		public unsafe override HexPosition Write(HexPosition position, byte[] source, long sourceIndex, long length)
		{
			if (this.isReadOnly)
			{
				return 0;
			}
			if (position >= this.Span.End)
			{
				return 0;
			}
			int bytesToWrite = (int)Math.Min(length, 2147483647L);
			uint oldProtect;
			bool restoreOldProtect = NativeMethods.VirtualProtectEx(this.hProcess, new IntPtr(position.ToUInt64()), new IntPtr(bytesToWrite), 64U, out oldProtect);
			IntPtr sizeWritten;
			bool flag;
			fixed (byte* ptr = &source[(int)(checked((IntPtr)sourceIndex))])
			{
				void* p = (void*)ptr;
				flag = NativeMethods.WriteProcessMemory(this.hProcess, new IntPtr(position.ToUInt64()), new IntPtr(p), new IntPtr(bytesToWrite), out sizeWritten);
			}
			if (restoreOldProtect)
			{
				NativeMethods.VirtualProtectEx(this.hProcess, new IntPtr(position.ToUInt64()), new IntPtr(bytesToWrite), oldProtect, out oldProtect);
			}
			return (!flag) ? 0 : ((int)sizeWritten.ToInt64());
		}

		// Token: 0x06001BE4 RID: 7140 RVA: 0x0006EA59 File Offset: 0x0006CC59
		protected override void DisposeCore()
		{
			this.hProcess = IntPtr.Zero;
		}

		// Token: 0x04000A68 RID: 2664
		private IntPtr hProcess;

		// Token: 0x04000A69 RID: 2665
		private readonly bool isReadOnly;

		// Token: 0x04000A6A RID: 2666
		private readonly bool isVolatile;

		// Token: 0x04000A6B RID: 2667
		private readonly HexPosition endAddress;
	}
}
