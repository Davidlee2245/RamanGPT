using System;
using System.Diagnostics;

namespace System.Xml.Xsl
{
	// Token: 0x020003EF RID: 1007
	[DebuggerDisplay("{Uri} [{StartLine},{StartPos} -- {EndLine},{EndPos}]")]
	internal class SourceLineInfo : ISourceLineInfo
	{
		// Token: 0x06002972 RID: 10610 RVA: 0x00141717 File Offset: 0x00140317
		public SourceLineInfo(string uriString, int startLine, int startPos, int endLine, int endPos) : this(uriString, new Location(startLine, startPos), new Location(endLine, endPos))
		{
		}

		// Token: 0x06002973 RID: 10611 RVA: 0x00141730 File Offset: 0x00140330
		public SourceLineInfo(string uriString, Location start, Location end)
		{
			this.uriString = uriString;
			this.start = start;
			this.end = end;
		}

		// Token: 0x17000C08 RID: 3080
		// (get) Token: 0x06002974 RID: 10612 RVA: 0x0014174D File Offset: 0x0014034D
		public string Uri
		{
			get
			{
				return this.uriString;
			}
		}

		// Token: 0x17000C09 RID: 3081
		// (get) Token: 0x06002975 RID: 10613 RVA: 0x00141755 File Offset: 0x00140355
		public int StartLine
		{
			get
			{
				return this.start.Line;
			}
		}

		// Token: 0x17000C0A RID: 3082
		// (get) Token: 0x06002976 RID: 10614 RVA: 0x00141762 File Offset: 0x00140362
		public Location End
		{
			get
			{
				return this.end;
			}
		}

		// Token: 0x17000C0B RID: 3083
		// (get) Token: 0x06002977 RID: 10615 RVA: 0x0014176A File Offset: 0x0014036A
		public Location Start
		{
			get
			{
				return this.start;
			}
		}

		// Token: 0x17000C0C RID: 3084
		// (get) Token: 0x06002978 RID: 10616 RVA: 0x00141772 File Offset: 0x00140372
		public bool IsNoSource
		{
			get
			{
				return this.StartLine == 16707566;
			}
		}

		// Token: 0x06002979 RID: 10617 RVA: 0x00141784 File Offset: 0x00140384
		[Conditional("DEBUG")]
		public static void Validate(ISourceLineInfo lineInfo)
		{
			if (lineInfo.Start.Line != 0)
			{
				int line = lineInfo.Start.Line;
			}
		}

		// Token: 0x0600297A RID: 10618 RVA: 0x001417B8 File Offset: 0x001403B8
		public static string GetFileName(string uriString)
		{
			Uri uri;
			if (uriString.Length != 0 && System.Uri.TryCreate(uriString, UriKind.Absolute, out uri) && uri.IsFile)
			{
				return uri.LocalPath;
			}
			return uriString;
		}

		// Token: 0x040016AC RID: 5804
		protected string uriString;

		// Token: 0x040016AD RID: 5805
		protected Location start;

		// Token: 0x040016AE RID: 5806
		protected Location end;

		// Token: 0x040016AF RID: 5807
		protected const int NoSourceMagicNumber = 16707566;

		// Token: 0x040016B0 RID: 5808
		public static SourceLineInfo NoSource = new SourceLineInfo(string.Empty, 16707566, 0, 16707566, 0);
	}
}
