using System;
using System.Buffers;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Text
{
	// Token: 0x0200002E RID: 46
	[Obsolete("Types with embedded references are not supported in this version of your compiler.", true)]
	[DefaultMember("Item")]
	internal ref struct ValueStringBuilder
	{
		// Token: 0x06000137 RID: 311 RVA: 0x0000EDDC File Offset: 0x0000DFDC
		public ValueStringBuilder(Span<char> initialBuffer)
		{
			this._arrayToReturnToPool = null;
			this._chars = initialBuffer;
			this._pos = 0;
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0000EDF3 File Offset: 0x0000DFF3
		public ValueStringBuilder(int initialCapacity)
		{
			this._arrayToReturnToPool = ArrayPool<char>.Shared.Rent(initialCapacity);
			this._chars = this._arrayToReturnToPool;
			this._pos = 0;
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000139 RID: 313 RVA: 0x0000EE1E File Offset: 0x0000E01E
		public int Length
		{
			get
			{
				return this._pos;
			}
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0000EE26 File Offset: 0x0000E026
		public void EnsureCapacity(int capacity)
		{
			if (capacity > this._chars.Length)
			{
				this.Grow(capacity - this._pos);
			}
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0000EE44 File Offset: 0x0000E044
		public override string ToString()
		{
			string result = this._chars.Slice(0, this._pos).ToString();
			this.Dispose();
			return result;
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0000EE79 File Offset: 0x0000E079
		public ReadOnlySpan<char> AsSpan()
		{
			return this._chars.Slice(0, this._pos);
		}

		// Token: 0x0600013D RID: 317 RVA: 0x0000EE92 File Offset: 0x0000E092
		public ReadOnlySpan<char> AsSpan(int start)
		{
			return this._chars.Slice(start, this._pos - start);
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0000EEB0 File Offset: 0x0000E0B0
		public bool TryCopyTo(Span<char> destination, out int charsWritten)
		{
			if (this._chars.Slice(0, this._pos).TryCopyTo(destination))
			{
				charsWritten = this._pos;
				this.Dispose();
				return true;
			}
			charsWritten = 0;
			this.Dispose();
			return false;
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0000EEF4 File Offset: 0x0000E0F4
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe void Append(char c)
		{
			int pos = this._pos;
			if (pos < this._chars.Length)
			{
				*this._chars[pos] = c;
				this._pos = pos + 1;
				return;
			}
			this.GrowAndAppend(c);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000EF38 File Offset: 0x0000E138
		public void Append(ReadOnlySpan<char> value)
		{
			int pos = this._pos;
			if (pos > this._chars.Length - value.Length)
			{
				this.Grow(value.Length);
			}
			value.CopyTo(this._chars.Slice(this._pos));
			this._pos += value.Length;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0000EF9C File Offset: 0x0000E19C
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Span<char> AppendSpan(int length)
		{
			int pos = this._pos;
			if (pos > this._chars.Length - length)
			{
				this.Grow(length);
			}
			this._pos = pos + length;
			return this._chars.Slice(pos, length);
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0000EFDD File Offset: 0x0000E1DD
		[MethodImpl(MethodImplOptions.NoInlining)]
		private void GrowAndAppend(char c)
		{
			this.Grow(1);
			this.Append(c);
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0000EFF0 File Offset: 0x0000E1F0
		[MethodImpl(MethodImplOptions.NoInlining)]
		private void Grow(int additionalCapacityBeyondPos)
		{
			char[] array = ArrayPool<char>.Shared.Rent(Math.Max(this._pos + additionalCapacityBeyondPos, this._chars.Length * 2));
			this._chars.Slice(0, this._pos).CopyTo(array);
			char[] arrayToReturnToPool = this._arrayToReturnToPool;
			this._chars = (this._arrayToReturnToPool = array);
			if (arrayToReturnToPool != null)
			{
				ArrayPool<char>.Shared.Return(arrayToReturnToPool, false);
			}
		}

		// Token: 0x06000144 RID: 324 RVA: 0x0000F070 File Offset: 0x0000E270
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Dispose()
		{
			char[] arrayToReturnToPool = this._arrayToReturnToPool;
			this = default(ValueStringBuilder);
			if (arrayToReturnToPool != null)
			{
				ArrayPool<char>.Shared.Return(arrayToReturnToPool, false);
			}
		}

		// Token: 0x04000104 RID: 260
		private char[] _arrayToReturnToPool;

		// Token: 0x04000105 RID: 261
		private Span<char> _chars;

		// Token: 0x04000106 RID: 262
		private int _pos;
	}
}
