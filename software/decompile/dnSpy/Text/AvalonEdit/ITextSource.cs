using System;
using System.IO;

namespace dnSpy.Text.AvalonEdit
{
	// Token: 0x020001CC RID: 460
	internal interface ITextSource
	{
		// Token: 0x06000F49 RID: 3913
		ITextSource CreateSnapshot();

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000F4A RID: 3914
		int TextLength { get; }

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x06000F4B RID: 3915
		string Text { get; }

		// Token: 0x06000F4C RID: 3916
		char GetCharAt(int offset);

		// Token: 0x06000F4D RID: 3917
		string GetText(int offset, int length);

		// Token: 0x06000F4E RID: 3918
		void WriteTextTo(TextWriter writer);

		// Token: 0x06000F4F RID: 3919
		void WriteTextTo(TextWriter writer, int offset, int length);

		// Token: 0x06000F50 RID: 3920
		int IndexOfAny(char[] anyOf, int startIndex, int count);

		// Token: 0x06000F51 RID: 3921
		void CopyTo(int sourceIndex, char[] destination, int destinationIndex, int count);

		// Token: 0x06000F52 RID: 3922
		char[] ToCharArray(int startIndex, int length);
	}
}
