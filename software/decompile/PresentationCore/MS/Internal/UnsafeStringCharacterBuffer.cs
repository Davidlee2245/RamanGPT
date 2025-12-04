using System;
using System.Runtime.InteropServices;
using System.Text;
using MS.Internal.PresentationCore;

namespace MS.Internal
{
	// Token: 0x020000AE RID: 174
	internal sealed class UnsafeStringCharacterBuffer : CharacterBuffer
	{
		// Token: 0x060001FD RID: 509 RVA: 0x00087D3B File Offset: 0x0008633B
		public unsafe UnsafeStringCharacterBuffer(char* characterString, int length)
		{
			if (characterString == null)
			{
				throw new ArgumentNullException("characterString");
			}
			if (length <= 0)
			{
				throw new ArgumentOutOfRangeException("length", SR.Get("ParameterValueMustBeGreaterThanZero"));
			}
			this._unsafeString = characterString;
			this._length = length;
		}

		// Token: 0x1700002F RID: 47
		public unsafe override char this[int characterOffset]
		{
			get
			{
				if (characterOffset >= this._length || characterOffset < 0)
				{
					throw new ArgumentOutOfRangeException("characterOffset", SR.Get("ParameterMustBeBetween", new object[]
					{
						0,
						this._length
					}));
				}
				return this._unsafeString[characterOffset];
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000200 RID: 512 RVA: 0x00087DD4 File Offset: 0x000863D4
		public override int Count
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00087DDC File Offset: 0x000863DC
		public unsafe override char* GetCharacterPointer()
		{
			return this._unsafeString;
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00087DE4 File Offset: 0x000863E4
		public unsafe override IntPtr PinAndGetCharacterPointer(int offset, out GCHandle gcHandle)
		{
			gcHandle = default(GCHandle);
			return new IntPtr((void*)(this._unsafeString + offset));
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00087B63 File Offset: 0x00086163
		public override void UnpinCharacterPointer(GCHandle gcHandle)
		{
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00087E00 File Offset: 0x00086400
		public override void AppendToStringBuilder(StringBuilder stringBuilder, int characterOffset, int characterLength)
		{
			if (characterOffset >= this._length || characterOffset < 0)
			{
				throw new ArgumentOutOfRangeException("characterOffset", SR.Get("ParameterMustBeBetween", new object[]
				{
					0,
					this._length
				}));
			}
			if (characterLength < 0 || characterOffset + characterLength > this._length)
			{
				throw new ArgumentOutOfRangeException("characterLength", SR.Get("ParameterMustBeBetween", new object[]
				{
					0,
					this._length - characterOffset
				}));
			}
			stringBuilder.Append(new string(this._unsafeString, characterOffset, characterLength));
		}

		// Token: 0x04000433 RID: 1075
		private unsafe char* _unsafeString;

		// Token: 0x04000434 RID: 1076
		private int _length;
	}
}
