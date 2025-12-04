using System;

namespace dnSpy.Settings.Dialog
{
	// Token: 0x02000208 RID: 520
	internal static class UIHelpers
	{
		// Token: 0x06001177 RID: 4471 RVA: 0x0004CE97 File Offset: 0x0004B097
		public static string RemoveAccessKeys(string s)
		{
			if (s.IndexOf('_') < 0)
			{
				return s;
			}
			return s.Replace("__", "<<<<<<>>>>>>").Replace("_", "").Replace("<<<<<<>>>>>>", "_");
		}
	}
}
