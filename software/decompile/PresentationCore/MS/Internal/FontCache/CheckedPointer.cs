using System;
using System.IO;
using System.Runtime.InteropServices;
using MS.Internal.PresentationCore;

namespace MS.Internal.FontCache
{
	// Token: 0x020000CA RID: 202
	[FriendAccessAllowed]
	internal struct CheckedPointer
	{
		// Token: 0x0600044A RID: 1098 RVA: 0x0008FE73 File Offset: 0x0008E473
		internal unsafe CheckedPointer(void* pointer, int size)
		{
			this._pointer = pointer;
			this._size = size;
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x0008FE84 File Offset: 0x0008E484
		internal unsafe CheckedPointer(UnmanagedMemoryStream stream)
		{
			this._pointer = (void*)stream.PositionPointer;
			long length = stream.Length;
			if (length < 0L || length > 2147483647L)
			{
				throw new ArgumentOutOfRangeException();
			}
			this._size = (int)length;
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x0008FEC0 File Offset: 0x0008E4C0
		internal bool IsNull
		{
			get
			{
				return this._pointer == null;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x0008FECC File Offset: 0x0008E4CC
		internal int Size
		{
			get
			{
				return this._size;
			}
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x0008FED4 File Offset: 0x0008E4D4
		internal byte[] ToArray()
		{
			byte[] array = new byte[this._size];
			if (this._pointer == null)
			{
				throw new ArgumentOutOfRangeException();
			}
			Marshal.Copy((IntPtr)this._pointer, array, 0, this.Size);
			return array;
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x0008FF18 File Offset: 0x0008E518
		internal unsafe void CopyTo(CheckedPointer dest)
		{
			if (this._pointer == null)
			{
				throw new ArgumentOutOfRangeException();
			}
			byte* pointer = (byte*)this._pointer;
			byte* ptr = (byte*)dest.Probe(0, this._size);
			for (int i = 0; i < this._size; i++)
			{
				ptr[i] = pointer[i];
			}
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x0008FF64 File Offset: 0x0008E564
		internal unsafe int OffsetOf(void* pointer)
		{
			long num = (long)((byte*)pointer - (byte*)this._pointer);
			if (num < 0L || num > (long)this._size || this._pointer == null || pointer == null)
			{
				throw new ArgumentOutOfRangeException();
			}
			return (int)num;
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x0008FFA3 File Offset: 0x0008E5A3
		internal int OffsetOf(CheckedPointer pointer)
		{
			return this.OffsetOf(pointer._pointer);
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0008FFB1 File Offset: 0x0008E5B1
		public unsafe static CheckedPointer operator +(CheckedPointer rhs, int offset)
		{
			if (offset < 0 || offset > rhs._size || rhs._pointer == null)
			{
				throw new ArgumentOutOfRangeException();
			}
			rhs._pointer = (void*)((byte*)rhs._pointer + offset);
			rhs._size -= offset;
			return rhs;
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x0008FFEC File Offset: 0x0008E5EC
		internal unsafe void* Probe(int offset, int length)
		{
			if (this._pointer == null || offset < 0 || offset > this._size || offset + length > this._size || offset + length < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			return (void*)((byte*)this._pointer + offset);
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00090024 File Offset: 0x0008E624
		internal unsafe CheckedPointer CheckedProbe(int offset, int length)
		{
			if (this._pointer == null || offset < 0 || offset > this._size || offset + length > this._size || offset + length < 0)
			{
				throw new ArgumentOutOfRangeException();
			}
			return new CheckedPointer((void*)((byte*)this._pointer + offset), length);
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00090062 File Offset: 0x0008E662
		internal void SetSize(int newSize)
		{
			this._size = newSize;
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x0009006B File Offset: 0x0008E66B
		internal bool PointerEquals(CheckedPointer pointer)
		{
			return this._pointer == pointer._pointer;
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x0009007B File Offset: 0x0008E67B
		internal unsafe void WriteBool(bool value)
		{
			*(byte*)this.Probe(0, 1) = (value ? 1 : 0);
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00090087 File Offset: 0x0008E687
		internal unsafe bool ReadBool()
		{
			return *(byte*)this.Probe(0, 1) != 0;
		}

		// Token: 0x040004CA RID: 1226
		private unsafe void* _pointer;

		// Token: 0x040004CB RID: 1227
		private int _size;
	}
}
