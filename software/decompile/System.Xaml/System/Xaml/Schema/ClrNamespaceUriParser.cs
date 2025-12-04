using System;
using System.Xaml.MS.Impl;

namespace System.Xaml.Schema
{
	// Token: 0x02000074 RID: 116
	internal static class ClrNamespaceUriParser
	{
		// Token: 0x06000579 RID: 1401 RVA: 0x0002E0D5 File Offset: 0x0002CED5
		public static string GetUri(string clrNs, string assemblyName)
		{
			return string.Format(TypeConverterHelper.InvariantEnglishUS, "clr-namespace:{0};assembly={1}", clrNs, assemblyName);
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x0002E0E8 File Offset: 0x0002CEE8
		public static bool TryParseUri(string uriInput, out string clrNs, out string assemblyName)
		{
			clrNs = null;
			assemblyName = null;
			int num = KS.IndexOf(uriInput, ":");
			if (num == -1)
			{
				return false;
			}
			if (!KS.Eq(uriInput.Substring(0, num), "clr-namespace"))
			{
				return false;
			}
			int num2 = num + 1;
			int num3 = KS.IndexOf(uriInput, ";");
			if (num3 == -1)
			{
				clrNs = uriInput.Substring(num2);
				assemblyName = null;
				return true;
			}
			int length = num3 - num2;
			clrNs = uriInput.Substring(num2, length);
			int num4 = num3 + 1;
			int num5 = KS.IndexOf(uriInput, "=");
			if (num5 == -1)
			{
				return false;
			}
			if (!KS.Eq(uriInput.Substring(num4, num5 - num4), "assembly"))
			{
				return false;
			}
			assemblyName = uriInput.Substring(num5 + 1);
			return true;
		}
	}
}
