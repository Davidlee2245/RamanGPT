using System;
using System.Runtime.InteropServices;
using System.Text;

namespace MS.Internal
{
	// Token: 0x020000AD RID: 173
	internal sealed class StringCharacterBuffer : CharacterBuffer
	{
		// Token: 0x060001F5 RID: 501 RVA: 0x00087C96 File Offset: 0x00086296
		public StringCharacterBuffer(string characterString)
		{
			if (characterString == null)
			{
				throw new ArgumentNullException("characterString");
			}
			this._string = characterString;
		}

		// Token: 0x1700002D RID: 45
		public override char this[int characterOffset]
		{
			get
			{
				return this._string[characterOffset];
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x00087CC1 File Offset: 0x000862C1
		public override int Count
		{
			get
			{
				return this._string.Length;
			}
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00087C23 File Offset: 0x00086223
		public unsafe override char* GetCharacterPointer()
		{
			return null;
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00087CD0 File Offset: 0x000862D0
		public unsafe override IntPtr PinAndGetCharacterPointer(int offset, out GCHandle gcHandle)
		{
			gcHandle = GCHandle.Alloc(this._string, GCHandleType.Pinned);
			return new IntPtr((void*)((byte*)gcHandle.AddrOfPinnedObject().ToPointer() + (IntPtr)offset * 2));
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00087C5F File Offset: 0x0008625F
		public override void UnpinCharacterPointer(GCHandle gcHandle)
		{
			gcHandle.Free();
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00087D07 File Offset: 0x00086307
		public override void AppendToStringBuilder(StringBuilder stringBuilder, int characterOffset, int characterLength)
		{
			if (characterLength < 0 || characterOffset + characterLength > this._string.Length)
			{
				characterLength = this._string.Length - characterOffset;
			}
			stringBuilder.Append(this._string, characterOffset, characterLength);
		}

		// Token: 0x04000432 RID: 1074
		private string _string;
	}
}
