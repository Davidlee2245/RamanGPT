using System;
using System.IO;

namespace dnSpy.Text.AvalonEdit
{
	// Token: 0x020001CD RID: 461
	[Serializable]
	internal sealed class StringTextSource : ITextSource
	{
		// Token: 0x06000F53 RID: 3923 RVA: 0x0004539C File Offset: 0x0004359C
		public StringTextSource(string text)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			this.text = text;
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000F54 RID: 3924 RVA: 0x000453BA File Offset: 0x000435BA
		public int TextLength
		{
			get
			{
				return this.text.Length;
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x06000F55 RID: 3925 RVA: 0x000453C7 File Offset: 0x000435C7
		public string Text
		{
			get
			{
				return this.text;
			}
		}

		// Token: 0x06000F56 RID: 3926 RVA: 0x000453CF File Offset: 0x000435CF
		public ITextSource CreateSnapshot()
		{
			return this;
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x000453D2 File Offset: 0x000435D2
		public void WriteTextTo(TextWriter writer)
		{
			writer.Write(this.text);
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x000453E0 File Offset: 0x000435E0
		public void WriteTextTo(TextWriter writer, int offset, int length)
		{
			writer.Write(this.text.Substring(offset, length));
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x000453F5 File Offset: 0x000435F5
		public char GetCharAt(int offset)
		{
			return this.text[offset];
		}

		// Token: 0x06000F5A RID: 3930 RVA: 0x00045403 File Offset: 0x00043603
		public string GetText(int offset, int length)
		{
			return this.text.Substring(offset, length);
		}

		// Token: 0x06000F5B RID: 3931 RVA: 0x00045412 File Offset: 0x00043612
		public int IndexOfAny(char[] anyOf, int startIndex, int count)
		{
			return this.text.IndexOfAny(anyOf, startIndex, count);
		}

		// Token: 0x06000F5C RID: 3932 RVA: 0x00045422 File Offset: 0x00043622
		public void CopyTo(int sourceIndex, char[] destination, int destinationIndex, int count)
		{
			this.text.CopyTo(sourceIndex, destination, destinationIndex, count);
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x00045434 File Offset: 0x00043634
		public char[] ToCharArray(int startIndex, int length)
		{
			char[] array = new char[length];
			this.CopyTo(startIndex, array, 0, length);
			return array;
		}

		// Token: 0x040006A0 RID: 1696
		public static readonly StringTextSource Empty = new StringTextSource(string.Empty);

		// Token: 0x040006A1 RID: 1697
		private readonly string text;
	}
}
