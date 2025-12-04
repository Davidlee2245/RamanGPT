using System;
using System.Globalization;
using System.Text;

namespace System.Xml
{
	// Token: 0x0200010E RID: 270
	internal class CharEntityEncoderFallbackBuffer : EncoderFallbackBuffer
	{
		// Token: 0x06000CA2 RID: 3234 RVA: 0x0009F6FE File Offset: 0x0009E2FE
		internal CharEntityEncoderFallbackBuffer(CharEntityEncoderFallback parent)
		{
			this._parent = parent;
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x0009F720 File Offset: 0x0009E320
		public override bool Fallback(char charUnknown, int index)
		{
			if (this._charEntityIndex >= 0)
			{
				new EncoderExceptionFallback().CreateFallbackBuffer().Fallback(charUnknown, index);
			}
			if (this._parent.CanReplaceAt(index))
			{
				this._charEntity = string.Format(CultureInfo.InvariantCulture, "&#x{0:X};", new object[]
				{
					(int)charUnknown
				});
				this._charEntityIndex = 0;
				return true;
			}
			EncoderFallbackBuffer encoderFallbackBuffer = new EncoderExceptionFallback().CreateFallbackBuffer();
			encoderFallbackBuffer.Fallback(charUnknown, index);
			return false;
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x0009F798 File Offset: 0x0009E398
		public override bool Fallback(char charUnknownHigh, char charUnknownLow, int index)
		{
			if (!char.IsSurrogatePair(charUnknownHigh, charUnknownLow))
			{
				throw XmlConvert.CreateInvalidSurrogatePairException(charUnknownHigh, charUnknownLow);
			}
			if (this._charEntityIndex >= 0)
			{
				new EncoderExceptionFallback().CreateFallbackBuffer().Fallback(charUnknownHigh, charUnknownLow, index);
			}
			if (this._parent.CanReplaceAt(index))
			{
				this._charEntity = string.Format(CultureInfo.InvariantCulture, "&#x{0:X};", new object[]
				{
					this.SurrogateCharToUtf32(charUnknownHigh, charUnknownLow)
				});
				this._charEntityIndex = 0;
				return true;
			}
			EncoderFallbackBuffer encoderFallbackBuffer = new EncoderExceptionFallback().CreateFallbackBuffer();
			encoderFallbackBuffer.Fallback(charUnknownHigh, charUnknownLow, index);
			return false;
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x0009F82C File Offset: 0x0009E42C
		public override char GetNextChar()
		{
			if (this._charEntityIndex == this._charEntity.Length)
			{
				this._charEntityIndex = -1;
			}
			if (this._charEntityIndex == -1)
			{
				return '\0';
			}
			string charEntity = this._charEntity;
			int charEntityIndex = this._charEntityIndex;
			this._charEntityIndex = charEntityIndex + 1;
			return charEntity[charEntityIndex];
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x0009F87C File Offset: 0x0009E47C
		public override bool MovePrevious()
		{
			if (this._charEntityIndex == -1)
			{
				return false;
			}
			if (this._charEntityIndex > 0)
			{
				this._charEntityIndex--;
				return true;
			}
			return false;
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06000CA7 RID: 3239 RVA: 0x0009F8A3 File Offset: 0x0009E4A3
		public override int Remaining
		{
			get
			{
				if (this._charEntityIndex == -1)
				{
					return 0;
				}
				return this._charEntity.Length - this._charEntityIndex;
			}
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x0009F8C2 File Offset: 0x0009E4C2
		public override void Reset()
		{
			this._charEntityIndex = -1;
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x0009F8CB File Offset: 0x0009E4CB
		private int SurrogateCharToUtf32(char highSurrogate, char lowSurrogate)
		{
			return XmlCharType.CombineSurrogateChar((int)lowSurrogate, (int)highSurrogate);
		}

		// Token: 0x0400051F RID: 1311
		private readonly CharEntityEncoderFallback _parent;

		// Token: 0x04000520 RID: 1312
		private string _charEntity = string.Empty;

		// Token: 0x04000521 RID: 1313
		private int _charEntityIndex = -1;
	}
}
