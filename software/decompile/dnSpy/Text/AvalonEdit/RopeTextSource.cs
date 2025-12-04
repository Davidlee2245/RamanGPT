using System;
using System.IO;

namespace dnSpy.Text.AvalonEdit
{
	// Token: 0x020001D3 RID: 467
	[Serializable]
	internal sealed class RopeTextSource : ITextSource
	{
		// Token: 0x06000FA5 RID: 4005 RVA: 0x00046C98 File Offset: 0x00044E98
		public RopeTextSource(Rope<char> rope)
		{
			if (rope == null)
			{
				throw new ArgumentNullException("rope");
			}
			this.rope = rope.Clone();
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x00046CBA File Offset: 0x00044EBA
		public Rope<char> GetRope()
		{
			return this.rope.Clone();
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06000FA7 RID: 4007 RVA: 0x00046CC7 File Offset: 0x00044EC7
		public string Text
		{
			get
			{
				return this.rope.ToString();
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06000FA8 RID: 4008 RVA: 0x00046CD4 File Offset: 0x00044ED4
		public int TextLength
		{
			get
			{
				return this.rope.Length;
			}
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x00046CE1 File Offset: 0x00044EE1
		public char GetCharAt(int offset)
		{
			return this.rope[offset];
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x00046CEF File Offset: 0x00044EEF
		public string GetText(int offset, int length)
		{
			return this.rope.ToString(offset, length);
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x00046CFE File Offset: 0x00044EFE
		public ITextSource CreateSnapshot()
		{
			return this;
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x00046D01 File Offset: 0x00044F01
		public int IndexOfAny(char[] anyOf, int startIndex, int count)
		{
			return this.rope.IndexOfAny(anyOf, startIndex, count);
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x00046D11 File Offset: 0x00044F11
		public void WriteTextTo(TextWriter writer)
		{
			this.rope.WriteTo(writer, 0, this.rope.Length);
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x00046D2B File Offset: 0x00044F2B
		public void WriteTextTo(TextWriter writer, int offset, int length)
		{
			this.rope.WriteTo(writer, offset, length);
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x00046D3B File Offset: 0x00044F3B
		public void CopyTo(int sourceIndex, char[] destination, int destinationIndex, int count)
		{
			this.rope.CopyTo(sourceIndex, destination, destinationIndex, count);
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x00046D50 File Offset: 0x00044F50
		public char[] ToCharArray(int startIndex, int length)
		{
			char[] array = new char[length];
			this.CopyTo(startIndex, array, 0, length);
			return array;
		}

		// Token: 0x040006B1 RID: 1713
		private readonly Rope<char> rope;
	}
}
