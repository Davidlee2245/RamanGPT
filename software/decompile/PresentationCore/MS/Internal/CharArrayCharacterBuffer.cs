using System;
using System.Runtime.InteropServices;
using System.Text;

namespace MS.Internal
{
	// Token: 0x020000AC RID: 172
	internal sealed class CharArrayCharacterBuffer : CharacterBuffer
	{
		// Token: 0x060001ED RID: 493 RVA: 0x00087BF2 File Offset: 0x000861F2
		public CharArrayCharacterBuffer(char[] characterArray)
		{
			if (characterArray == null)
			{
				throw new ArgumentNullException("characterArray");
			}
			this._characterArray = characterArray;
		}

		// Token: 0x1700002B RID: 43
		public override char this[int characterOffset]
		{
			get
			{
				return this._characterArray[characterOffset];
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x00087C19 File Offset: 0x00086219
		public override int Count
		{
			get
			{
				return this._characterArray.Length;
			}
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00087C23 File Offset: 0x00086223
		public unsafe override char* GetCharacterPointer()
		{
			return null;
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00087C28 File Offset: 0x00086228
		public unsafe override IntPtr PinAndGetCharacterPointer(int offset, out GCHandle gcHandle)
		{
			gcHandle = GCHandle.Alloc(this._characterArray, GCHandleType.Pinned);
			return new IntPtr((void*)((byte*)gcHandle.AddrOfPinnedObject().ToPointer() + (IntPtr)offset * 2));
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00087C5F File Offset: 0x0008625F
		public override void UnpinCharacterPointer(GCHandle gcHandle)
		{
			gcHandle.Free();
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00087C68 File Offset: 0x00086268
		public override void AppendToStringBuilder(StringBuilder stringBuilder, int characterOffset, int characterLength)
		{
			if (characterLength < 0 || characterOffset + characterLength > this._characterArray.Length)
			{
				characterLength = this._characterArray.Length - characterOffset;
			}
			stringBuilder.Append(this._characterArray, characterOffset, characterLength);
		}

		// Token: 0x04000431 RID: 1073
		private char[] _characterArray;
	}
}
