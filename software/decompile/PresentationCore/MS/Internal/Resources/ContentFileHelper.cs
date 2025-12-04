using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows.Navigation;
using System.Windows.Resources;

namespace MS.Internal.Resources
{
	// Token: 0x020001B2 RID: 434
	internal static class ContentFileHelper
	{
		// Token: 0x06001455 RID: 5205 RVA: 0x000BD3EF File Offset: 0x000BB9EF
		internal static bool IsContentFile(string partName)
		{
			if (ContentFileHelper._contentFiles == null)
			{
				ContentFileHelper._contentFiles = ContentFileHelper.GetContentFiles(BaseUriHelper.ResourceAssembly);
			}
			return ContentFileHelper._contentFiles != null && ContentFileHelper._contentFiles.Count > 0 && ContentFileHelper._contentFiles.ContainsKey(partName);
		}

		// Token: 0x06001456 RID: 5206 RVA: 0x000BD42C File Offset: 0x000BBA2C
		internal static Dictionary<string, string> GetContentFiles(Assembly asm)
		{
			Dictionary<string, string> dictionary = null;
			if (asm == null)
			{
				asm = BaseUriHelper.ResourceAssembly;
				if (asm == null)
				{
					return new Dictionary<string, string>();
				}
			}
			Attribute[] customAttributes = Attribute.GetCustomAttributes(asm, typeof(AssemblyAssociatedContentFileAttribute));
			if (customAttributes != null && customAttributes.Length != 0)
			{
				dictionary = new Dictionary<string, string>(customAttributes.Length, StringComparer.OrdinalIgnoreCase);
				foreach (AssemblyAssociatedContentFileAttribute assemblyAssociatedContentFileAttribute in customAttributes)
				{
					dictionary.Add(assemblyAssociatedContentFileAttribute.RelativeContentFilePath, null);
				}
			}
			return dictionary;
		}

		// Token: 0x04000DC3 RID: 3523
		private static Dictionary<string, string> _contentFiles;
	}
}
