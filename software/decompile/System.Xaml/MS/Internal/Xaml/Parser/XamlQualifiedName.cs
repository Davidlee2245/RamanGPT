using System;

namespace MS.Internal.Xaml.Parser
{
	// Token: 0x020000D1 RID: 209
	internal class XamlQualifiedName : XamlName
	{
		// Token: 0x0600091F RID: 2335 RVA: 0x000390C6 File Offset: 0x00037EC6
		public XamlQualifiedName(string prefix, string name) : base(prefix, name)
		{
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000920 RID: 2336 RVA: 0x000390D0 File Offset: 0x00037ED0
		public override string ScopedName
		{
			get
			{
				if (!string.IsNullOrEmpty(base.Prefix))
				{
					return base.Prefix + ":" + base.Name;
				}
				return base.Name;
			}
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x000390FC File Offset: 0x00037EFC
		internal static bool IsNameValid(string name)
		{
			if (name.Length == 0)
			{
				return false;
			}
			if (!XamlName.IsValidNameStartChar(name[0]))
			{
				return false;
			}
			for (int i = 1; i < name.Length; i++)
			{
				if (!XamlName.IsValidQualifiedNameChar(name[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x00039148 File Offset: 0x00037F48
		internal static bool IsNameValid_WithPlus(string name)
		{
			if (name.Length == 0)
			{
				return false;
			}
			if (!XamlName.IsValidNameStartChar(name[0]))
			{
				return false;
			}
			for (int i = 1; i < name.Length; i++)
			{
				if (!XamlName.IsValidQualifiedNameCharPlus(name[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x00039194 File Offset: 0x00037F94
		public static bool Parse(string longName, out string prefix, out string name)
		{
			int num = 0;
			int num2 = longName.IndexOf(':');
			prefix = string.Empty;
			name = string.Empty;
			if (num2 != -1)
			{
				prefix = longName.Substring(num, num2);
				if (string.IsNullOrEmpty(prefix) || !XamlQualifiedName.IsNameValid(prefix))
				{
					return false;
				}
				num = num2 + 1;
			}
			name = ((num == 0) ? longName : longName.Substring(num));
			return !string.IsNullOrEmpty(name) && XamlQualifiedName.IsNameValid_WithPlus(name);
		}
	}
}
