using System;
using System.Reflection;
using MS.Internal.WindowsBase;

namespace MS.Internal
{
	// Token: 0x02000038 RID: 56
	[FriendAccessAllowed]
	internal static class AssemblyHelper
	{
		// Token: 0x06000325 RID: 805 RVA: 0x0002F534 File Offset: 0x0002DB34
		static AssemblyHelper()
		{
			string[] names = Enum.GetNames(typeof(UncommonAssembly));
			int num = names.Length;
			AssemblyHelper._records = new AssemblyHelper.AssemblyRecord[num];
			for (int i = 0; i < num; i++)
			{
				AssemblyHelper._records[i].Name = names[i].Replace('_', '.') + ",";
			}
			AppDomain currentDomain = AppDomain.CurrentDomain;
			currentDomain.AssemblyLoad += AssemblyHelper.OnAssemblyLoad;
			Assembly[] assemblies = currentDomain.GetAssemblies();
			for (int j = assemblies.Length - 1; j >= 0; j--)
			{
				AssemblyHelper.OnLoaded(assemblies[j]);
			}
		}

		// Token: 0x06000326 RID: 806 RVA: 0x0002F5CC File Offset: 0x0002DBCC
		[FriendAccessAllowed]
		internal static bool IsLoaded(UncommonAssembly assemblyEnum)
		{
			return AssemblyHelper._records[(int)assemblyEnum].IsLoaded;
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0002F5DE File Offset: 0x0002DBDE
		internal static SystemDrawingExtensionMethods ExtensionsForSystemDrawing(bool force = false)
		{
			if (AssemblyHelper._systemDrawingExtensionMethods == null && (force || AssemblyHelper.IsLoaded(UncommonAssembly.System_Drawing_Common)))
			{
				AssemblyHelper._systemDrawingExtensionMethods = (SystemDrawingExtensionMethods)AssemblyHelper.LoadExtensionFor("SystemDrawing");
			}
			return AssemblyHelper._systemDrawingExtensionMethods;
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0002F60B File Offset: 0x0002DC0B
		internal static SystemXmlExtensionMethods ExtensionsForSystemXml(bool force = false)
		{
			if (AssemblyHelper._systemXmlExtensionMethods == null && (force || AssemblyHelper.IsLoaded(UncommonAssembly.System_Private_Xml)))
			{
				AssemblyHelper._systemXmlExtensionMethods = (SystemXmlExtensionMethods)AssemblyHelper.LoadExtensionFor("SystemXml");
			}
			return AssemblyHelper._systemXmlExtensionMethods;
		}

		// Token: 0x06000329 RID: 809 RVA: 0x0002F638 File Offset: 0x0002DC38
		internal static SystemXmlLinqExtensionMethods ExtensionsForSystemXmlLinq(bool force = false)
		{
			if (AssemblyHelper._systemXmlLinqExtensionMethods == null && (force || AssemblyHelper.IsLoaded(UncommonAssembly.System_Private_Xml_Linq)))
			{
				AssemblyHelper._systemXmlLinqExtensionMethods = (SystemXmlLinqExtensionMethods)AssemblyHelper.LoadExtensionFor("SystemXmlLinq");
			}
			return AssemblyHelper._systemXmlLinqExtensionMethods;
		}

		// Token: 0x0600032A RID: 810 RVA: 0x0002F665 File Offset: 0x0002DC65
		internal static SystemDataExtensionMethods ExtensionsForSystemData(bool force = false)
		{
			if (AssemblyHelper._systemDataExtensionMethods == null && (force || AssemblyHelper.IsLoaded(UncommonAssembly.System_Data_Common)))
			{
				AssemblyHelper._systemDataExtensionMethods = (SystemDataExtensionMethods)AssemblyHelper.LoadExtensionFor("SystemData");
			}
			return AssemblyHelper._systemDataExtensionMethods;
		}

		// Token: 0x0600032B RID: 811 RVA: 0x0002F692 File Offset: 0x0002DC92
		internal static SystemCoreExtensionMethods ExtensionsForSystemCore(bool force = false)
		{
			if (AssemblyHelper._systemCoreExtensionMethods == null && (force || AssemblyHelper.IsLoaded(UncommonAssembly.System_Linq_Expressions)))
			{
				AssemblyHelper._systemCoreExtensionMethods = (SystemCoreExtensionMethods)AssemblyHelper.LoadExtensionFor("SystemCore");
			}
			return AssemblyHelper._systemCoreExtensionMethods;
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0002F6C0 File Offset: 0x0002DCC0
		private static object LoadExtensionFor(string name)
		{
			string str = Assembly.GetExecutingAssembly().FullName.Replace("WindowsBase", "PresentationFramework-" + name).Replace("31bf3856ad364e35", "b77a5c561934e089");
			string str2 = "MS.Internal." + name + "Extension";
			object result = null;
			Type type = Type.GetType(str2 + ", " + str, false);
			if (type != null)
			{
				result = Activator.CreateInstance(type);
			}
			return result;
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0002F731 File Offset: 0x0002DD31
		private static void OnAssemblyLoad(object sender, AssemblyLoadEventArgs args)
		{
			AssemblyHelper.OnLoaded(args.LoadedAssembly);
		}

		// Token: 0x0600032E RID: 814 RVA: 0x0002F740 File Offset: 0x0002DD40
		private static void OnLoaded(Assembly assembly)
		{
			if (assembly.ReflectionOnly)
			{
				return;
			}
			for (int i = AssemblyHelper._records.Length - 1; i >= 0; i--)
			{
				if (!AssemblyHelper._records[i].IsLoaded && assembly.FullName.StartsWith(AssemblyHelper._records[i].Name, StringComparison.OrdinalIgnoreCase))
				{
					AssemblyHelper._records[i].IsLoaded = true;
				}
			}
		}

		// Token: 0x04000854 RID: 2132
		private static SystemDrawingExtensionMethods _systemDrawingExtensionMethods;

		// Token: 0x04000855 RID: 2133
		private static SystemXmlExtensionMethods _systemXmlExtensionMethods;

		// Token: 0x04000856 RID: 2134
		private static SystemXmlLinqExtensionMethods _systemXmlLinqExtensionMethods;

		// Token: 0x04000857 RID: 2135
		private static SystemDataExtensionMethods _systemDataExtensionMethods;

		// Token: 0x04000858 RID: 2136
		private static SystemCoreExtensionMethods _systemCoreExtensionMethods;

		// Token: 0x04000859 RID: 2137
		private static AssemblyHelper.AssemblyRecord[] _records;

		// Token: 0x020002CD RID: 717
		private struct AssemblyRecord
		{
			// Token: 0x17000376 RID: 886
			// (get) Token: 0x0600152B RID: 5419 RVA: 0x0005FC8E File Offset: 0x0005E28E
			// (set) Token: 0x0600152C RID: 5420 RVA: 0x0005FC96 File Offset: 0x0005E296
			public string Name { readonly get; set; }

			// Token: 0x17000377 RID: 887
			// (get) Token: 0x0600152D RID: 5421 RVA: 0x0005FC9F File Offset: 0x0005E29F
			// (set) Token: 0x0600152E RID: 5422 RVA: 0x0005FCA7 File Offset: 0x0005E2A7
			public bool IsLoaded { readonly get; set; }
		}
	}
}
