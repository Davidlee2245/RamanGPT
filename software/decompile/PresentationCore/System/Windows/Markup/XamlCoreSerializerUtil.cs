using System;
using MS.Internal.PresentationCore;

namespace System.Windows.Markup
{
	// Token: 0x0200046A RID: 1130
	internal static class XamlCoreSerializerUtil
	{
		// Token: 0x06002FC9 RID: 12233 RVA: 0x0012BA07 File Offset: 0x0012A007
		static XamlCoreSerializerUtil()
		{
			XamlCoreSerializerUtil.ThrowIfIAddChildInternal("not IAddChildInternal");
		}

		// Token: 0x06002FCA RID: 12234 RVA: 0x0012BA13 File Offset: 0x0012A013
		internal static void ThrowIfIAddChildInternal(object o)
		{
			if (o is IAddChildInternal)
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06002FCB RID: 12235 RVA: 0x0012BA24 File Offset: 0x0012A024
		internal static void ThrowIfNonWhiteSpaceInAddText(string s)
		{
			if (s != null)
			{
				for (int i = 0; i < s.Length; i++)
				{
					if (!char.IsWhiteSpace(s[i]))
					{
						throw new ArgumentException(SR.Get("NonWhiteSpaceInAddText", new object[]
						{
							s
						}));
					}
				}
			}
		}
	}
}
