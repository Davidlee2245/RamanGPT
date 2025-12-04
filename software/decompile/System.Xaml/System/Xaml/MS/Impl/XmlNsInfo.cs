using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Markup;
using System.Xaml.Schema;

namespace System.Xaml.MS.Impl
{
	// Token: 0x02000068 RID: 104
	internal class XmlNsInfo
	{
		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x0002AC55 File Offset: 0x00029A55
		internal Assembly Assembly
		{
			get
			{
				return (Assembly)this._assembly.Target;
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x0002AC67 File Offset: 0x00029A67
		internal IList<XmlNsInfo.XmlNsDefinition> NsDefs
		{
			get
			{
				if (this._nsDefs == null)
				{
					this._nsDefs = this.LoadNsDefs();
				}
				return this._nsDefs;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x0002AC83 File Offset: 0x00029A83
		internal ConcurrentDictionary<string, IList<string>> ClrToXmlNs
		{
			get
			{
				if (this._clrToXmlNs == null)
				{
					this._clrToXmlNs = this.LoadClrToXmlNs();
				}
				return this._clrToXmlNs;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060004DC RID: 1244 RVA: 0x0002AC9F File Offset: 0x00029A9F
		internal ICollection<AssemblyName> InternalsVisibleTo
		{
			get
			{
				if (this._internalsVisibleTo == null)
				{
					this._internalsVisibleTo = this.LoadInternalsVisibleTo();
				}
				return this._internalsVisibleTo;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x0002ACBB File Offset: 0x00029ABB
		internal Dictionary<string, string> OldToNewNs
		{
			get
			{
				if (this._oldToNewNs == null)
				{
					this._oldToNewNs = this.LoadOldToNewNs();
				}
				return this._oldToNewNs;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060004DE RID: 1246 RVA: 0x0002ACD7 File Offset: 0x00029AD7
		internal Dictionary<string, string> Prefixes
		{
			get
			{
				if (this._prefixes == null)
				{
					this._prefixes = this.LoadPrefixes();
				}
				return this._prefixes;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060004DF RID: 1247 RVA: 0x0002ACF3 File Offset: 0x00029AF3
		internal string RootNamespace
		{
			get
			{
				if (this._rootNamespace == null)
				{
					this._rootNamespace = (this.LoadRootNamespace() ?? string.Empty);
				}
				return this._rootNamespace;
			}
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x0002AD18 File Offset: 0x00029B18
		internal XmlNsInfo(Assembly assembly, bool fullyQualifyAssemblyName)
		{
			this._assembly = new WeakReference(assembly);
			this._fullyQualifyAssemblyName = fullyQualifyAssemblyName;
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x0002AD33 File Offset: 0x00029B33
		private void EnsureReflectionOnlyAttributeData()
		{
			if (this._attributeData == null)
			{
				this._attributeData = this.Assembly.GetCustomAttributesData();
			}
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x0002AD4E File Offset: 0x00029B4E
		internal static string GetPreferredPrefix(string prefix1, string prefix2)
		{
			if (prefix1.Length < prefix2.Length)
			{
				return prefix1;
			}
			if (prefix2.Length < prefix1.Length)
			{
				return prefix2;
			}
			if (StringComparer.Ordinal.Compare(prefix1, prefix2) < 0)
			{
				return prefix1;
			}
			return prefix2;
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0002AD84 File Offset: 0x00029B84
		private IList<XmlNsInfo.XmlNsDefinition> LoadNsDefs()
		{
			IList<XmlNsInfo.XmlNsDefinition> result = new List<XmlNsInfo.XmlNsDefinition>();
			Assembly assembly = this.Assembly;
			if (assembly == null)
			{
				return result;
			}
			if (assembly.ReflectionOnly)
			{
				this.EnsureReflectionOnlyAttributeData();
				using (IEnumerator<CustomAttributeData> enumerator = this._attributeData.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						CustomAttributeData customAttributeData = enumerator.Current;
						if (LooseTypeExtensions.AssemblyQualifiedNameEquals(customAttributeData.Constructor.DeclaringType, typeof(XmlnsDefinitionAttribute)))
						{
							string xmlns = customAttributeData.ConstructorArguments[0].Value as string;
							string clrns = customAttributeData.ConstructorArguments[1].Value as string;
							this.LoadNsDefHelper(result, xmlns, clrns, assembly);
						}
					}
					return result;
				}
			}
			foreach (XmlnsDefinitionAttribute xmlnsDefinitionAttribute in Attribute.GetCustomAttributes(assembly, typeof(XmlnsDefinitionAttribute)))
			{
				string xmlNamespace = xmlnsDefinitionAttribute.XmlNamespace;
				string clrNamespace = xmlnsDefinitionAttribute.ClrNamespace;
				this.LoadNsDefHelper(result, xmlNamespace, clrNamespace, assembly);
			}
			return result;
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x0002AEA0 File Offset: 0x00029CA0
		private void LoadNsDefHelper(IList<XmlNsInfo.XmlNsDefinition> result, string xmlns, string clrns, Assembly assembly)
		{
			if (string.IsNullOrEmpty(xmlns) || clrns == null)
			{
				throw new XamlSchemaException(SR.Get("BadXmlnsDefinition", new object[]
				{
					assembly.FullName
				}));
			}
			result.Add(new XmlNsInfo.XmlNsDefinition
			{
				ClrNamespace = clrns,
				XmlNamespace = xmlns
			});
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x0002AEF4 File Offset: 0x00029CF4
		private ConcurrentDictionary<string, IList<string>> LoadClrToXmlNs()
		{
			ConcurrentDictionary<string, IList<string>> concurrentDictionary = XamlSchemaContext.CreateDictionary<string, IList<string>>();
			Assembly assembly = this.Assembly;
			if (assembly == null)
			{
				return concurrentDictionary;
			}
			foreach (XmlNsInfo.XmlNsDefinition xmlNsDefinition in this.NsDefs)
			{
				IList<string> list;
				if (!concurrentDictionary.TryGetValue(xmlNsDefinition.ClrNamespace, out list))
				{
					list = new List<string>();
					concurrentDictionary.TryAdd(xmlNsDefinition.ClrNamespace, list);
				}
				list.Add(xmlNsDefinition.XmlNamespace);
			}
			string assemblyName = this._fullyQualifyAssemblyName ? assembly.FullName : XamlSchemaContext.GetAssemblyShortName(assembly);
			foreach (KeyValuePair<string, IList<string>> keyValuePair in concurrentDictionary)
			{
				List<string> list2 = (List<string>)keyValuePair.Value;
				XmlNsInfo.NamespaceComparer @object = new XmlNsInfo.NamespaceComparer(this, assembly);
				list2.Sort(new Comparison<string>(@object.CompareNamespacesByPreference));
				string uri = ClrNamespaceUriParser.GetUri(keyValuePair.Key, assemblyName);
				list2.Add(uri);
			}
			this.MakeListsImmutable(concurrentDictionary);
			return concurrentDictionary;
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x0002B01C File Offset: 0x00029E1C
		private ICollection<AssemblyName> LoadInternalsVisibleTo()
		{
			List<AssemblyName> result = new List<AssemblyName>();
			Assembly assembly = this.Assembly;
			if (assembly == null)
			{
				return result;
			}
			if (assembly.ReflectionOnly)
			{
				this.EnsureReflectionOnlyAttributeData();
				using (IEnumerator<CustomAttributeData> enumerator = this._attributeData.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						CustomAttributeData customAttributeData = enumerator.Current;
						if (LooseTypeExtensions.AssemblyQualifiedNameEquals(customAttributeData.Constructor.DeclaringType, typeof(InternalsVisibleToAttribute)))
						{
							string assemblyName = customAttributeData.ConstructorArguments[0].Value as string;
							this.LoadInternalsVisibleToHelper(result, assemblyName, assembly);
						}
					}
					return result;
				}
			}
			foreach (InternalsVisibleToAttribute internalsVisibleToAttribute in Attribute.GetCustomAttributes(assembly, typeof(InternalsVisibleToAttribute)))
			{
				this.LoadInternalsVisibleToHelper(result, internalsVisibleToAttribute.AssemblyName, assembly);
			}
			return result;
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x0002B10C File Offset: 0x00029F0C
		private void LoadInternalsVisibleToHelper(List<AssemblyName> result, string assemblyName, Assembly assembly)
		{
			if (assemblyName == null)
			{
				throw new XamlSchemaException(SR.Get("BadInternalsVisibleTo1", new object[]
				{
					assembly.FullName
				}));
			}
			try
			{
				result.Add(new AssemblyName(assemblyName));
			}
			catch (ArgumentException innerException)
			{
				throw new XamlSchemaException(SR.Get("BadInternalsVisibleTo2", new object[]
				{
					assemblyName,
					assembly.FullName
				}), innerException);
			}
			catch (FileLoadException innerException2)
			{
				throw new XamlSchemaException(SR.Get("BadInternalsVisibleTo2", new object[]
				{
					assemblyName,
					assembly.FullName
				}), innerException2);
			}
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x0002B1B0 File Offset: 0x00029FB0
		private Dictionary<string, string> LoadOldToNewNs()
		{
			Dictionary<string, string> result = new Dictionary<string, string>(StringComparer.Ordinal);
			Assembly assembly = this.Assembly;
			if (assembly == null)
			{
				return result;
			}
			if (assembly.ReflectionOnly)
			{
				this.EnsureReflectionOnlyAttributeData();
				using (IEnumerator<CustomAttributeData> enumerator = this._attributeData.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						CustomAttributeData customAttributeData = enumerator.Current;
						if (LooseTypeExtensions.AssemblyQualifiedNameEquals(customAttributeData.Constructor.DeclaringType, typeof(XmlnsCompatibleWithAttribute)))
						{
							string oldns = customAttributeData.ConstructorArguments[0].Value as string;
							string newns = customAttributeData.ConstructorArguments[1].Value as string;
							this.LoadOldToNewNsHelper(result, oldns, newns, assembly);
						}
					}
					return result;
				}
			}
			foreach (XmlnsCompatibleWithAttribute xmlnsCompatibleWithAttribute in Attribute.GetCustomAttributes(assembly, typeof(XmlnsCompatibleWithAttribute)))
			{
				this.LoadOldToNewNsHelper(result, xmlnsCompatibleWithAttribute.OldNamespace, xmlnsCompatibleWithAttribute.NewNamespace, assembly);
			}
			return result;
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x0002B2CC File Offset: 0x0002A0CC
		private void LoadOldToNewNsHelper(Dictionary<string, string> result, string oldns, string newns, Assembly assembly)
		{
			if (string.IsNullOrEmpty(newns) || string.IsNullOrEmpty(oldns))
			{
				throw new XamlSchemaException(SR.Get("BadXmlnsCompat", new object[]
				{
					assembly.FullName
				}));
			}
			if (result.ContainsKey(oldns))
			{
				throw new XamlSchemaException(SR.Get("DuplicateXmlnsCompat", new object[]
				{
					assembly.FullName,
					oldns
				}));
			}
			result.Add(oldns, newns);
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x0002B340 File Offset: 0x0002A140
		private Dictionary<string, string> LoadPrefixes()
		{
			Dictionary<string, string> result = new Dictionary<string, string>(StringComparer.Ordinal);
			Assembly assembly = this.Assembly;
			if (assembly == null)
			{
				return result;
			}
			if (assembly.ReflectionOnly)
			{
				this.EnsureReflectionOnlyAttributeData();
				using (IEnumerator<CustomAttributeData> enumerator = this._attributeData.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						CustomAttributeData customAttributeData = enumerator.Current;
						if (LooseTypeExtensions.AssemblyQualifiedNameEquals(customAttributeData.Constructor.DeclaringType, typeof(XmlnsPrefixAttribute)))
						{
							string xmlns = customAttributeData.ConstructorArguments[0].Value as string;
							string prefix = customAttributeData.ConstructorArguments[1].Value as string;
							this.LoadPrefixesHelper(result, xmlns, prefix, assembly);
						}
					}
					return result;
				}
			}
			foreach (XmlnsPrefixAttribute xmlnsPrefixAttribute in Attribute.GetCustomAttributes(assembly, typeof(XmlnsPrefixAttribute)))
			{
				this.LoadPrefixesHelper(result, xmlnsPrefixAttribute.XmlNamespace, xmlnsPrefixAttribute.Prefix, assembly);
			}
			return result;
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0002B45C File Offset: 0x0002A25C
		private void LoadPrefixesHelper(Dictionary<string, string> result, string xmlns, string prefix, Assembly assembly)
		{
			if (string.IsNullOrEmpty(prefix) || string.IsNullOrEmpty(xmlns))
			{
				throw new XamlSchemaException(SR.Get("BadXmlnsPrefix", new object[]
				{
					assembly.FullName
				}));
			}
			string prefix2;
			if (!result.TryGetValue(xmlns, out prefix2) || XmlNsInfo.GetPreferredPrefix(prefix2, prefix) == prefix)
			{
				result[xmlns] = prefix;
			}
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0002B4BC File Offset: 0x0002A2BC
		private string LoadRootNamespace()
		{
			Assembly assembly = this.Assembly;
			if (assembly == null)
			{
				return null;
			}
			if (assembly.ReflectionOnly)
			{
				this.EnsureReflectionOnlyAttributeData();
				foreach (CustomAttributeData customAttributeData in this._attributeData)
				{
					if (LooseTypeExtensions.AssemblyQualifiedNameEquals(customAttributeData.Constructor.DeclaringType, typeof(RootNamespaceAttribute)))
					{
						return customAttributeData.ConstructorArguments[0].Value as string;
					}
				}
				return null;
			}
			RootNamespaceAttribute rootNamespaceAttribute = (RootNamespaceAttribute)Attribute.GetCustomAttribute(assembly, typeof(RootNamespaceAttribute));
			if (rootNamespaceAttribute != null)
			{
				return rootNamespaceAttribute.Namespace;
			}
			return null;
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0002B584 File Offset: 0x0002A384
		private void MakeListsImmutable(IDictionary<string, IList<string>> dict)
		{
			string[] array = new string[dict.Count];
			dict.Keys.CopyTo(array, 0);
			foreach (string key in array)
			{
				dict[key] = new ReadOnlyCollection<string>(dict[key]);
			}
		}

		// Token: 0x040002EF RID: 751
		private IList<XmlNsInfo.XmlNsDefinition> _nsDefs;

		// Token: 0x040002F0 RID: 752
		private ConcurrentDictionary<string, IList<string>> _clrToXmlNs;

		// Token: 0x040002F1 RID: 753
		private ICollection<AssemblyName> _internalsVisibleTo;

		// Token: 0x040002F2 RID: 754
		private Dictionary<string, string> _oldToNewNs;

		// Token: 0x040002F3 RID: 755
		private Dictionary<string, string> _prefixes;

		// Token: 0x040002F4 RID: 756
		private string _rootNamespace;

		// Token: 0x040002F5 RID: 757
		private WeakReference _assembly;

		// Token: 0x040002F6 RID: 758
		private IList<CustomAttributeData> _attributeData;

		// Token: 0x040002F7 RID: 759
		private bool _fullyQualifyAssemblyName;

		// Token: 0x0200012C RID: 300
		private class NamespaceComparer
		{
			// Token: 0x06000D10 RID: 3344 RVA: 0x00044800 File Offset: 0x00043600
			public NamespaceComparer(XmlNsInfo nsInfo, Assembly assembly)
			{
				this._nsInfo = nsInfo;
				this._subsumeCount = new Dictionary<string, int>(nsInfo.OldToNewNs.Count);
				Dictionary<string, object> dictionary = new Dictionary<string, object>();
				using (Dictionary<string, string>.ValueCollection.Enumerator enumerator = nsInfo.OldToNewNs.Values.GetEnumerator())
				{
					IL_90:
					while (enumerator.MoveNext())
					{
						string text = enumerator.Current;
						dictionary.Clear();
						string text2 = text;
						while (!dictionary.ContainsKey(text2))
						{
							dictionary.Add(text2, null);
							this.IncrementSubsumeCount(text2);
							text2 = this.GetNewNs(text2);
							if (text2 == null)
							{
								goto IL_90;
							}
						}
						throw new XamlSchemaException(SR.Get("XmlnsCompatCycle", new object[]
						{
							assembly.FullName,
							text2
						}));
					}
				}
			}

			// Token: 0x06000D11 RID: 3345 RVA: 0x000448C8 File Offset: 0x000436C8
			public int CompareNamespacesByPreference(string ns1, string ns2)
			{
				if (KS.Eq(ns1, ns2))
				{
					return 0;
				}
				for (string newNs = this.GetNewNs(ns1); newNs != null; newNs = this.GetNewNs(newNs))
				{
					if (newNs == ns2)
					{
						return 1;
					}
				}
				for (string newNs = this.GetNewNs(ns2); newNs != null; newNs = this.GetNewNs(newNs))
				{
					if (newNs == ns1)
					{
						return -1;
					}
				}
				if (this.GetNewNs(ns1) == null)
				{
					if (this.GetNewNs(ns2) != null)
					{
						return -1;
					}
				}
				else if (this.GetNewNs(ns2) == null)
				{
					return 1;
				}
				int num = 0;
				int num2 = 0;
				this._subsumeCount.TryGetValue(ns1, out num);
				this._subsumeCount.TryGetValue(ns2, out num2);
				if (num > num2)
				{
					return -1;
				}
				if (num2 > num)
				{
					return 1;
				}
				string text;
				this._nsInfo.Prefixes.TryGetValue(ns1, out text);
				string text2;
				this._nsInfo.Prefixes.TryGetValue(ns2, out text2);
				if (string.IsNullOrEmpty(text))
				{
					if (!string.IsNullOrEmpty(text2))
					{
						return 1;
					}
				}
				else
				{
					if (string.IsNullOrEmpty(text2))
					{
						return -1;
					}
					if (text.Length < text2.Length)
					{
						return -1;
					}
					if (text2.Length < text.Length)
					{
						return 1;
					}
				}
				return StringComparer.Ordinal.Compare(ns1, ns2);
			}

			// Token: 0x06000D12 RID: 3346 RVA: 0x000449E4 File Offset: 0x000437E4
			private string GetNewNs(string oldNs)
			{
				string result;
				this._nsInfo.OldToNewNs.TryGetValue(oldNs, out result);
				return result;
			}

			// Token: 0x06000D13 RID: 3347 RVA: 0x00044A08 File Offset: 0x00043808
			private void IncrementSubsumeCount(string ns)
			{
				int num;
				this._subsumeCount.TryGetValue(ns, out num);
				num++;
				this._subsumeCount[ns] = num;
			}

			// Token: 0x04000593 RID: 1427
			private XmlNsInfo _nsInfo;

			// Token: 0x04000594 RID: 1428
			private IDictionary<string, int> _subsumeCount;
		}

		// Token: 0x0200012D RID: 301
		internal class XmlNsDefinition
		{
			// Token: 0x17000395 RID: 917
			// (get) Token: 0x06000D14 RID: 3348 RVA: 0x00044A35 File Offset: 0x00043835
			// (set) Token: 0x06000D15 RID: 3349 RVA: 0x00044A3D File Offset: 0x0004383D
			public string ClrNamespace { get; set; }

			// Token: 0x17000396 RID: 918
			// (get) Token: 0x06000D16 RID: 3350 RVA: 0x00044A46 File Offset: 0x00043846
			// (set) Token: 0x06000D17 RID: 3351 RVA: 0x00044A4E File Offset: 0x0004384E
			public string XmlNamespace { get; set; }
		}
	}
}
