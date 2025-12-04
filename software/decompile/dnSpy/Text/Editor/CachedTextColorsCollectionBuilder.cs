using System;
using System.Collections.Generic;
using dnSpy.Contracts.Text;
using Microsoft.VisualStudio.Text.Classification;

namespace dnSpy.Text.Editor
{
	// Token: 0x02000140 RID: 320
	internal readonly struct CachedTextColorsCollectionBuilder
	{
		// Token: 0x06000A92 RID: 2706 RVA: 0x000317A8 File Offset: 0x0002F9A8
		public CachedTextColorsCollectionBuilder(ReplEditor owner, int totalLength)
		{
			this.owner = owner;
			this.cachedTextColorsCollection = new CachedTextColorsCollection();
			this.totalLength = totalLength;
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x000317C4 File Offset: 0x0002F9C4
		public CachedTextColorsCollection Create(string command, List<SpanAndClassificationType> colorInfos)
		{
			if (this.owner.PrimaryPrompt.Length > this.totalLength)
			{
				this.cachedTextColorsCollection.Append(this.owner.ReplPrompt1ClassificationType, this.owner.PrimaryPrompt.Substring(0, this.totalLength));
			}
			else
			{
				this.cachedTextColorsCollection.Append(this.owner.ReplPrompt1ClassificationType, this.owner.PrimaryPrompt);
			}
			int cmdOffs = 0;
			foreach (SpanAndClassificationType cinfo in colorInfos)
			{
				if (cmdOffs < cinfo.Offset)
				{
					this.Append(this.owner.TextClassificationType, command, cmdOffs, cinfo.Offset - cmdOffs);
				}
				this.Append(cinfo.ClassificationType, command, cinfo.Offset, cinfo.Length);
				cmdOffs = cinfo.Offset + cinfo.Length;
			}
			if (cmdOffs < command.Length)
			{
				this.Append(this.owner.TextClassificationType, command, cmdOffs, command.Length - cmdOffs);
			}
			return this.cachedTextColorsCollection;
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x000318F4 File Offset: 0x0002FAF4
		private void Append(IClassificationType classificationType, string s, int offset, int length)
		{
			object color = classificationType;
			if (color == this.owner.TextClassificationType)
			{
				color = BoxedTextColor.Text;
			}
			int so = offset;
			int end = offset + length;
			while (so < end)
			{
				int nlOffs = s.IndexOfAny(LineConstants.newLineChars, so, end - so);
				if (nlOffs < 0)
				{
					this.cachedTextColorsCollection.Append(color, s, so, end - so);
					return;
				}
				int nlLen = (s[nlOffs] == '\r' && nlOffs + 1 < end && s[nlOffs + 1] == '\n') ? 2 : 1;
				this.cachedTextColorsCollection.Append(color, s, so, nlOffs - so + nlLen);
				so = nlOffs + nlLen;
				if (this.cachedTextColorsCollection.TextLength < this.totalLength)
				{
					this.cachedTextColorsCollection.Append(this.owner.ReplPrompt2ClassificationType, this.owner.SecondaryPrompt);
				}
			}
		}

		// Token: 0x04000387 RID: 903
		private readonly ReplEditor owner;

		// Token: 0x04000388 RID: 904
		private readonly CachedTextColorsCollection cachedTextColorsCollection;

		// Token: 0x04000389 RID: 905
		private readonly int totalLength;
	}
}
