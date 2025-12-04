using System;
using System.IO;

namespace System.Xml.Serialization
{
	// Token: 0x020005A5 RID: 1445
	internal class IndentedWriter
	{
		// Token: 0x06003BC4 RID: 15300 RVA: 0x00197110 File Offset: 0x00195D10
		internal IndentedWriter(TextWriter writer, bool compact)
		{
			this._writer = writer;
			this._compact = compact;
		}

		// Token: 0x17000EC3 RID: 3779
		// (get) Token: 0x06003BC5 RID: 15301 RVA: 0x00197126 File Offset: 0x00195D26
		// (set) Token: 0x06003BC6 RID: 15302 RVA: 0x0019712E File Offset: 0x00195D2E
		internal int Indent
		{
			get
			{
				return this._indentLevel;
			}
			set
			{
				this._indentLevel = value;
			}
		}

		// Token: 0x06003BC7 RID: 15303 RVA: 0x00197137 File Offset: 0x00195D37
		internal void Write(string s)
		{
			if (this._needIndent)
			{
				this.WriteIndent();
			}
			this._writer.Write(s);
		}

		// Token: 0x06003BC8 RID: 15304 RVA: 0x00197153 File Offset: 0x00195D53
		internal void Write(char c)
		{
			if (this._needIndent)
			{
				this.WriteIndent();
			}
			this._writer.Write(c);
		}

		// Token: 0x06003BC9 RID: 15305 RVA: 0x0019716F File Offset: 0x00195D6F
		internal void WriteLine(string s)
		{
			if (this._needIndent)
			{
				this.WriteIndent();
			}
			this._writer.WriteLine(s);
			this._needIndent = true;
		}

		// Token: 0x06003BCA RID: 15306 RVA: 0x00197192 File Offset: 0x00195D92
		internal void WriteLine()
		{
			this._writer.WriteLine();
			this._needIndent = true;
		}

		// Token: 0x06003BCB RID: 15307 RVA: 0x001971A8 File Offset: 0x00195DA8
		internal void WriteIndent()
		{
			this._needIndent = false;
			if (!this._compact)
			{
				for (int i = 0; i < this._indentLevel; i++)
				{
					this._writer.Write("    ");
				}
			}
		}

		// Token: 0x040020F9 RID: 8441
		private readonly TextWriter _writer;

		// Token: 0x040020FA RID: 8442
		private bool _needIndent;

		// Token: 0x040020FB RID: 8443
		private int _indentLevel;

		// Token: 0x040020FC RID: 8444
		private readonly bool _compact;
	}
}
