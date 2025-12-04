using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace System
{
	// Token: 0x02000069 RID: 105
	internal static class Marvin
	{
		// Token: 0x06000348 RID: 840 RVA: 0x0007A8BC File Offset: 0x000794BC
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static int ComputeHash32(ReadOnlySpan<byte> data, ulong seed)
		{
			long num = Marvin.ComputeHash(data, seed);
			return (int)(num >> 32) ^ (int)num;
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0007A8DC File Offset: 0x000794DC
		public unsafe static long ComputeHash(ReadOnlySpan<byte> data, ulong seed)
		{
			uint num = (uint)seed;
			uint num2 = (uint)(seed >> 32);
			if (data.Length >= 4)
			{
				ReadOnlySpan<uint> readOnlySpan = MemoryMarshal.Cast<byte, uint>(data);
				for (int i = 0; i < readOnlySpan.Length; i++)
				{
					num += *readOnlySpan[i];
					Marvin.Block(ref num, ref num2);
				}
				int start = data.Length & -4;
				data = data.Slice(start);
			}
			switch (data.Length)
			{
			case 0:
				num += 128U;
				break;
			case 1:
				num += (32768U | (uint)(*data[0]));
				break;
			case 2:
				num += (8388608U | (uint)(*MemoryMarshal.Cast<byte, ushort>(data)[0]));
				break;
			case 3:
				num += (uint)(int.MinValue | (int)(*data[2]) << 16 | (int)(*MemoryMarshal.Cast<byte, ushort>(data)[0]));
				break;
			}
			Marvin.Block(ref num, ref num2);
			Marvin.Block(ref num, ref num2);
			return (long)((ulong)num2 << 32 | (ulong)num);
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0007A9E4 File Offset: 0x000795E4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static void Block(ref uint rp0, ref uint rp1)
		{
			uint num = rp0;
			uint num2 = rp1;
			num2 ^= num;
			num = Marvin._rotl(num, 20);
			num += num2;
			num2 = Marvin._rotl(num2, 9);
			num2 ^= num;
			num = Marvin._rotl(num, 27);
			num += num2;
			num2 = Marvin._rotl(num2, 19);
			rp0 = num;
			rp1 = num2;
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0007AA31 File Offset: 0x00079631
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		private static uint _rotl(uint value, int shift)
		{
			return value << shift | value >> 32 - shift;
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x0600034C RID: 844 RVA: 0x0007AA43 File Offset: 0x00079643
		public static ulong DefaultSeed { get; } = Marvin.GenerateSeed();

		// Token: 0x0600034D RID: 845 RVA: 0x0007AA4C File Offset: 0x0007964C
		private static ulong GenerateSeed()
		{
			ulong result;
			using (RandomNumberGenerator randomNumberGenerator = RandomNumberGenerator.Create())
			{
				byte[] array = new byte[8];
				randomNumberGenerator.GetBytes(array);
				result = BitConverter.ToUInt64(array, 0);
			}
			return result;
		}
	}
}
