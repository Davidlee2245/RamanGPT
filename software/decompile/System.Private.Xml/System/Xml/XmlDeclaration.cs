using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace System.Xml
{
	// Token: 0x02000251 RID: 593
	[NullableContext(1)]
	[Nullable(0)]
	public class XmlDeclaration : XmlLinkedNode
	{
		// Token: 0x06001920 RID: 6432 RVA: 0x000E89C4 File Offset: 0x000E75C4
		protected internal XmlDeclaration(string version, [Nullable(2)] string encoding, [Nullable(2)] string standalone, XmlDocument doc) : base(doc)
		{
			if (!this.IsValidXmlVersion(version))
			{
				throw new ArgumentException(SR.Xdom_Version);
			}
			if (standalone != null && standalone.Length > 0 && standalone != "yes" && standalone != "no")
			{
				throw new ArgumentException(SR.Format(SR.Xdom_standalone, standalone));
			}
			this.Encoding = encoding;
			this.Standalone = standalone;
			this.Version = version;
		}

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x06001921 RID: 6433 RVA: 0x000E8A39 File Offset: 0x000E7639
		// (set) Token: 0x06001922 RID: 6434 RVA: 0x000E8A41 File Offset: 0x000E7641
		public string Version
		{
			get
			{
				return this._version;
			}
			[MemberNotNull("_version")]
			internal set
			{
				this._version = value;
			}
		}

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x06001923 RID: 6435 RVA: 0x000E8A4A File Offset: 0x000E764A
		// (set) Token: 0x06001924 RID: 6436 RVA: 0x000E8A52 File Offset: 0x000E7652
		public string Encoding
		{
			get
			{
				return this._encoding;
			}
			[MemberNotNull("_encoding")]
			[param: AllowNull]
			set
			{
				this._encoding = ((value == null) ? string.Empty : value);
			}
		}

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x06001925 RID: 6437 RVA: 0x000E8A65 File Offset: 0x000E7665
		// (set) Token: 0x06001926 RID: 6438 RVA: 0x000E8A70 File Offset: 0x000E7670
		public string Standalone
		{
			get
			{
				return this._standalone;
			}
			[MemberNotNull("_standalone")]
			[param: AllowNull]
			set
			{
				if (value == null)
				{
					this._standalone = string.Empty;
					return;
				}
				if (value.Length == 0 || value == "yes" || value == "no")
				{
					this._standalone = value;
					return;
				}
				throw new ArgumentException(SR.Format(SR.Xdom_standalone, value));
			}
		}

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x06001927 RID: 6439 RVA: 0x000E7877 File Offset: 0x000E6477
		// (set) Token: 0x06001928 RID: 6440 RVA: 0x000E787F File Offset: 0x000E647F
		[Nullable(2)]
		public override string Value
		{
			[NullableContext(2)]
			get
			{
				return this.InnerText;
			}
			[NullableContext(2)]
			set
			{
				this.InnerText = value;
			}
		}

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x06001929 RID: 6441 RVA: 0x000E8AC8 File Offset: 0x000E76C8
		// (set) Token: 0x0600192A RID: 6442 RVA: 0x000E8B68 File Offset: 0x000E7768
		public override string InnerText
		{
			get
			{
				StringBuilder stringBuilder = StringBuilderCache.Acquire(16);
				stringBuilder.Append("version=\"");
				stringBuilder.Append(this.Version);
				stringBuilder.Append('"');
				if (this.Encoding.Length > 0)
				{
					stringBuilder.Append(" encoding=\"");
					stringBuilder.Append(this.Encoding);
					stringBuilder.Append('"');
				}
				if (this.Standalone.Length > 0)
				{
					stringBuilder.Append(" standalone=\"");
					stringBuilder.Append(this.Standalone);
					stringBuilder.Append('"');
				}
				return StringBuilderCache.GetStringAndRelease(stringBuilder);
			}
			set
			{
				string text = null;
				string text2 = null;
				string text3 = null;
				string encoding = this.Encoding;
				string standalone = this.Standalone;
				string version = this.Version;
				XmlLoader.ParseXmlDeclarationValue(value, out text, out text2, out text3);
				try
				{
					if (text != null && !this.IsValidXmlVersion(text))
					{
						throw new ArgumentException(SR.Xdom_Version);
					}
					this.Version = text;
					if (text2 != null)
					{
						this.Encoding = text2;
					}
					if (text3 != null)
					{
						this.Standalone = text3;
					}
				}
				catch
				{
					this.Encoding = encoding;
					this.Standalone = standalone;
					this.Version = version;
					throw;
				}
			}
		}

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x0600192B RID: 6443 RVA: 0x000E8BFC File Offset: 0x000E77FC
		public override string Name
		{
			get
			{
				return "xml";
			}
		}

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x0600192C RID: 6444 RVA: 0x000E8C03 File Offset: 0x000E7803
		public override string LocalName
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x0600192D RID: 6445 RVA: 0x000E8C0B File Offset: 0x000E780B
		public override XmlNodeType NodeType
		{
			get
			{
				return XmlNodeType.XmlDeclaration;
			}
		}

		// Token: 0x0600192E RID: 6446 RVA: 0x000E8C0F File Offset: 0x000E780F
		public override XmlNode CloneNode(bool deep)
		{
			return this.OwnerDocument.CreateXmlDeclaration(this.Version, this.Encoding, this.Standalone);
		}

		// Token: 0x0600192F RID: 6447 RVA: 0x000E8C2E File Offset: 0x000E782E
		public override void WriteTo(XmlWriter w)
		{
			w.WriteProcessingInstruction(this.Name, this.InnerText);
		}

		// Token: 0x06001930 RID: 6448 RVA: 0x00070D8A File Offset: 0x0006F98A
		public override void WriteContentTo(XmlWriter w)
		{
		}

		// Token: 0x06001931 RID: 6449 RVA: 0x000E8C42 File Offset: 0x000E7842
		private bool IsValidXmlVersion(string ver)
		{
			return ver.Length >= 3 && ver[0] == '1' && ver[1] == '.' && XmlCharType.IsOnlyDigits(ver, 2, ver.Length - 2);
		}

		// Token: 0x04000D43 RID: 3395
		private string _version;

		// Token: 0x04000D44 RID: 3396
		private string _encoding;

		// Token: 0x04000D45 RID: 3397
		private string _standalone;
	}
}
