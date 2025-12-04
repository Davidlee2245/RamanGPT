using System;
using System.Diagnostics.CodeAnalysis;

namespace System.Xml.Xsl.XsltOld
{
	// Token: 0x02000483 RID: 1155
	internal sealed class PrefixQName
	{
		// Token: 0x06002EFF RID: 12031 RVA: 0x00161FF9 File Offset: 0x00160BF9
		[MemberNotNull("Prefix")]
		internal void ClearPrefix()
		{
			this.Prefix = string.Empty;
		}

		// Token: 0x06002F00 RID: 12032 RVA: 0x00162006 File Offset: 0x00160C06
		[MemberNotNull("Prefix")]
		[MemberNotNull("Name")]
		internal void SetQName(string qname)
		{
			PrefixQName.ParseQualifiedName(qname, out this.Prefix, out this.Name);
		}

		// Token: 0x06002F01 RID: 12033 RVA: 0x0016201C File Offset: 0x00160C1C
		public static void ParseQualifiedName(string qname, out string prefix, out string local)
		{
			prefix = string.Empty;
			local = string.Empty;
			int num = ValidateNames.ParseNCName(qname);
			if (num == 0)
			{
				throw XsltException.Create(SR.Xslt_InvalidQName, new string[]
				{
					qname
				});
			}
			local = qname.Substring(0, num);
			if (num < qname.Length)
			{
				if (qname[num] == ':')
				{
					int startIndex;
					num = (startIndex = num + 1);
					prefix = local;
					int num2 = ValidateNames.ParseNCName(qname, num);
					num += num2;
					if (num2 == 0)
					{
						throw XsltException.Create(SR.Xslt_InvalidQName, new string[]
						{
							qname
						});
					}
					local = qname.Substring(startIndex, num2);
				}
				if (num < qname.Length)
				{
					throw XsltException.Create(SR.Xslt_InvalidQName, new string[]
					{
						qname
					});
				}
			}
		}

		// Token: 0x06002F02 RID: 12034 RVA: 0x001620CC File Offset: 0x00160CCC
		public static bool ValidatePrefix(string prefix)
		{
			if (prefix.Length == 0)
			{
				return false;
			}
			int num = ValidateNames.ParseNCName(prefix, 0);
			return num == prefix.Length;
		}

		// Token: 0x04001A2B RID: 6699
		public string Prefix;

		// Token: 0x04001A2C RID: 6700
		public string Name;

		// Token: 0x04001A2D RID: 6701
		public string Namespace;
	}
}
