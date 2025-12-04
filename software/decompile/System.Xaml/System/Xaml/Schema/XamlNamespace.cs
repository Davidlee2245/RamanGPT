using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Reflection;
using System.Xaml.MS.Impl;
using MS.Internal.Xaml.Parser;

namespace System.Xaml.Schema
{
	// Token: 0x0200007F RID: 127
	internal class XamlNamespace
	{
		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x00030E0F File Offset: 0x0002FC0F
		// (set) Token: 0x06000665 RID: 1637 RVA: 0x00030E17 File Offset: 0x0002FC17
		public bool IsClrNamespace { get; private set; }

		// Token: 0x06000666 RID: 1638 RVA: 0x00030E20 File Offset: 0x0002FC20
		public XamlNamespace(XamlSchemaContext schemaContext)
		{
			this.SchemaContext = schemaContext;
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x00030E2F File Offset: 0x0002FC2F
		public XamlNamespace(XamlSchemaContext schemaContext, string clrNs, string assemblyName)
		{
			this.SchemaContext = schemaContext;
			this._assemblyNamespaces = this.GetClrNamespacePair(clrNs, assemblyName);
			if (this._assemblyNamespaces != null)
			{
				this.Initialize();
			}
			this.IsClrNamespace = true;
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x00030E61 File Offset: 0x0002FC61
		private void Initialize()
		{
			this._typeCache = XamlSchemaContext.CreateDictionary<string, XamlType>();
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x00030E6E File Offset: 0x0002FC6E
		public bool IsResolved
		{
			get
			{
				return this._assemblyNamespaces != null;
			}
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x00030E79 File Offset: 0x0002FC79
		public ICollection<XamlType> GetAllXamlTypes()
		{
			if (this._allPublicTypes == null)
			{
				this._allPublicTypes = this.LookupAllTypes();
			}
			return this._allPublicTypes;
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x00030E98 File Offset: 0x0002FC98
		public XamlType GetXamlType(string typeName, params XamlType[] typeArgs)
		{
			if (!this.IsResolved)
			{
				return null;
			}
			string typeExtensionName = this.GetTypeExtensionName(typeName);
			if (typeArgs == null || typeArgs.Length == 0)
			{
				return this.TryGetXamlType(typeName) ?? this.TryGetXamlType(typeExtensionName);
			}
			Type[] typeArgs2 = this.ConvertArrayOfXamlTypesToTypes(typeArgs);
			return this.TryGetXamlType(typeName, typeArgs2) ?? this.TryGetXamlType(typeExtensionName, typeArgs2);
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x00030EF0 File Offset: 0x0002FCF0
		private XamlType TryGetXamlType(string typeName)
		{
			XamlType xamlType;
			if (this._typeCache.TryGetValue(typeName, out xamlType))
			{
				return xamlType;
			}
			Type type = this.TryGetType(typeName);
			if (type == null)
			{
				return null;
			}
			xamlType = this.SchemaContext.GetXamlType(type);
			if (xamlType != null)
			{
				xamlType = XamlSchemaContext.TryAdd<string, XamlType>(this._typeCache, typeName, xamlType);
			}
			return xamlType;
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x00030F48 File Offset: 0x0002FD48
		private XamlType TryGetXamlType(string typeName, Type[] typeArgs)
		{
			string text;
			typeName = GenericTypeNameScanner.StripSubscript(typeName, out text);
			typeName = XamlNamespace.MangleGenericTypeName(typeName, typeArgs.Length);
			Type type = null;
			XamlType xamlType = this.TryGetXamlType(typeName);
			if (xamlType != null)
			{
				type = xamlType.UnderlyingType;
			}
			if (type == null)
			{
				return null;
			}
			Type type2 = type.MakeGenericType(typeArgs);
			if (!string.IsNullOrEmpty(text))
			{
				type2 = XamlNamespace.MakeArrayType(type2, text);
				if (type2 == null)
				{
					return null;
				}
			}
			return this.SchemaContext.GetXamlType(type2);
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x00030FC0 File Offset: 0x0002FDC0
		private static Type MakeArrayType(Type elementType, string subscript)
		{
			Type type = elementType;
			int num = 0;
			for (;;)
			{
				int num2 = GenericTypeNameScanner.ParseSubscriptSegment(subscript, ref num);
				if (num2 == 0)
				{
					break;
				}
				type = ((num2 == 1) ? type.MakeArrayType() : type.MakeArrayType(num2));
				if (num >= subscript.Length)
				{
					return type;
				}
			}
			return null;
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x00030FFD File Offset: 0x0002FDFD
		private static string MangleGenericTypeName(string typeName, int paramNum)
		{
			if (paramNum != 0)
			{
				return typeName + "`" + paramNum.ToString();
			}
			return null;
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x00031018 File Offset: 0x0002FE18
		private Type[] ConvertArrayOfXamlTypesToTypes(XamlType[] typeArgs)
		{
			Type[] array = new Type[typeArgs.Length];
			for (int i = 0; i < typeArgs.Length; i++)
			{
				array[i] = typeArgs[i].UnderlyingType;
			}
			return array;
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000671 RID: 1649 RVA: 0x00031048 File Offset: 0x0002FE48
		internal int RevisionNumber
		{
			get
			{
				if (this._assemblyNamespaces == null)
				{
					return 0;
				}
				return this._assemblyNamespaces.Count;
			}
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x0003105F File Offset: 0x0002FE5F
		internal static Type GetTypeFromFullTypeName(string fullName)
		{
			return Type.GetType(fullName);
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x00031068 File Offset: 0x0002FE68
		private Type TryGetType(string typeName)
		{
			Type type = this.SearchAssembliesForShortName(typeName);
			if (type == null && this.IsClrNamespace)
			{
				type = XamlLanguage.LookupClrNamespaceType(this._assemblyNamespaces[0], typeName);
			}
			if (type == null)
			{
				return null;
			}
			Type type2 = type;
			while (type2.IsNested)
			{
				if (type2.IsNestedPrivate)
				{
					return null;
				}
				type2 = type2.DeclaringType;
			}
			return type;
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x000310CC File Offset: 0x0002FECC
		private ICollection<XamlType> LookupAllTypes()
		{
			List<XamlType> list = new List<XamlType>();
			if (this.IsResolved)
			{
				foreach (AssemblyNamespacePair assemblyNamespacePair in this._assemblyNamespaces)
				{
					Assembly assembly = assemblyNamespacePair.Assembly;
					if (!(assembly == null))
					{
						string clrNamespace = assemblyNamespacePair.ClrNamespace;
						foreach (Type type in assembly.GetTypes())
						{
							if (KS.Eq(type.Namespace, clrNamespace))
							{
								XamlType xamlType = this.SchemaContext.GetXamlType(type);
								list.Add(xamlType);
							}
						}
					}
				}
			}
			return list.AsReadOnly();
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x00031190 File Offset: 0x0002FF90
		private List<AssemblyNamespacePair> GetClrNamespacePair(string clrNs, string assemblyName)
		{
			Assembly assembly = this.SchemaContext.OnAssemblyResolve(assemblyName);
			if (assembly == null)
			{
				return null;
			}
			return new List<AssemblyNamespacePair>
			{
				new AssemblyNamespacePair(assembly, clrNs)
			};
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x000311C8 File Offset: 0x0002FFC8
		private Type SearchAssembliesForShortName(string shortName)
		{
			foreach (AssemblyNamespacePair assemblyNamespacePair in this._assemblyNamespaces)
			{
				Assembly assembly = assemblyNamespacePair.Assembly;
				if (!(assembly == null))
				{
					string name = assemblyNamespacePair.ClrNamespace + "." + shortName;
					Type type = assembly.GetType(name);
					if (type != null)
					{
						return type;
					}
				}
			}
			return null;
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x00031254 File Offset: 0x00030054
		internal void AddAssemblyNamespacePair(AssemblyNamespacePair pair)
		{
			List<AssemblyNamespacePair> list;
			if (this._assemblyNamespaces == null)
			{
				list = new List<AssemblyNamespacePair>();
				this.Initialize();
			}
			else
			{
				list = new List<AssemblyNamespacePair>(this._assemblyNamespaces);
			}
			list.Add(pair);
			this._assemblyNamespaces = list;
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x00031291 File Offset: 0x00030091
		private string GetTypeExtensionName(string typeName)
		{
			return typeName + "Extension";
		}

		// Token: 0x0400037B RID: 891
		public readonly XamlSchemaContext SchemaContext;

		// Token: 0x0400037C RID: 892
		private List<AssemblyNamespacePair> _assemblyNamespaces;

		// Token: 0x0400037D RID: 893
		private ConcurrentDictionary<string, XamlType> _typeCache;

		// Token: 0x0400037E RID: 894
		private ICollection<XamlType> _allPublicTypes;
	}
}
