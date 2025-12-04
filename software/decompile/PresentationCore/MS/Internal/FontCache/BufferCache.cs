using System;
using System.Threading;
using MS.Internal.Text.TextInterface;

namespace MS.Internal.FontCache
{
	// Token: 0x020002CA RID: 714
	internal static class BufferCache
	{
		// Token: 0x06001E6D RID: 7789 RVA: 0x000E44E9 File Offset: 0x000E2AE9
		internal static void Reset()
		{
			if (Interlocked.Increment(ref BufferCache._mutex) == 1L)
			{
				BufferCache._buffers = null;
			}
			Interlocked.Decrement(ref BufferCache._mutex);
		}

		// Token: 0x06001E6E RID: 7790 RVA: 0x000E450C File Offset: 0x000E2B0C
		internal static GlyphMetrics[] GetGlyphMetrics(int length)
		{
			GlyphMetrics[] array = (GlyphMetrics[])BufferCache.GetBuffer(length, 0);
			if (array == null)
			{
				array = new GlyphMetrics[length];
			}
			return array;
		}

		// Token: 0x06001E6F RID: 7791 RVA: 0x000E4531 File Offset: 0x000E2B31
		internal static void ReleaseGlyphMetrics(GlyphMetrics[] glyphMetrics)
		{
			BufferCache.ReleaseBuffer(glyphMetrics, 0);
		}

		// Token: 0x06001E70 RID: 7792 RVA: 0x000E453C File Offset: 0x000E2B3C
		internal static ushort[] GetUShorts(int length)
		{
			ushort[] array = (ushort[])BufferCache.GetBuffer(length, 2);
			if (array == null)
			{
				array = new ushort[length];
			}
			return array;
		}

		// Token: 0x06001E71 RID: 7793 RVA: 0x000E4561 File Offset: 0x000E2B61
		internal static void ReleaseUShorts(ushort[] ushorts)
		{
			BufferCache.ReleaseBuffer(ushorts, 2);
		}

		// Token: 0x06001E72 RID: 7794 RVA: 0x000E456C File Offset: 0x000E2B6C
		internal static uint[] GetUInts(int length)
		{
			uint[] array = (uint[])BufferCache.GetBuffer(length, 1);
			if (array == null)
			{
				array = new uint[length];
			}
			return array;
		}

		// Token: 0x06001E73 RID: 7795 RVA: 0x000E4591 File Offset: 0x000E2B91
		internal static void ReleaseUInts(uint[] uints)
		{
			BufferCache.ReleaseBuffer(uints, 1);
		}

		// Token: 0x06001E74 RID: 7796 RVA: 0x000E459C File Offset: 0x000E2B9C
		private static Array GetBuffer(int length, int index)
		{
			Array result = null;
			if (Interlocked.Increment(ref BufferCache._mutex) == 1L && BufferCache._buffers != null && BufferCache._buffers[index] != null && length <= BufferCache._buffers[index].Length)
			{
				result = BufferCache._buffers[index];
				BufferCache._buffers[index] = null;
			}
			Interlocked.Decrement(ref BufferCache._mutex);
			return result;
		}

		// Token: 0x06001E75 RID: 7797 RVA: 0x000E45F4 File Offset: 0x000E2BF4
		private static void ReleaseBuffer(Array buffer, int index)
		{
			if (buffer != null)
			{
				if (Interlocked.Increment(ref BufferCache._mutex) == 1L)
				{
					if (BufferCache._buffers == null)
					{
						BufferCache._buffers = new Array[3];
					}
					if (BufferCache._buffers[index] == null || (BufferCache._buffers[index].Length < buffer.Length && buffer.Length <= 1024))
					{
						BufferCache._buffers[index] = buffer;
					}
				}
				Interlocked.Decrement(ref BufferCache._mutex);
			}
		}

		// Token: 0x040014A6 RID: 5286
		private const int MaxBufferLength = 1024;

		// Token: 0x040014A7 RID: 5287
		private const int GlyphMetricsIndex = 0;

		// Token: 0x040014A8 RID: 5288
		private const int UIntsIndex = 1;

		// Token: 0x040014A9 RID: 5289
		private const int UShortsIndex = 2;

		// Token: 0x040014AA RID: 5290
		private const int BuffersLength = 3;

		// Token: 0x040014AB RID: 5291
		private static long _mutex;

		// Token: 0x040014AC RID: 5292
		private static Array[] _buffers;
	}
}
