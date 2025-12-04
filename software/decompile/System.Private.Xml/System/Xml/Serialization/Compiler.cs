using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x020005A1 RID: 1441
	internal class Compiler
	{
		// Token: 0x06003BA5 RID: 15269 RVA: 0x00196298 File Offset: 0x00194E98
		internal void AddImport(Type type, Hashtable types)
		{
			if (type == null)
			{
				return;
			}
			if (TypeScope.IsKnownType(type))
			{
				return;
			}
			if (types[type] != null)
			{
				return;
			}
			types[type] = type;
			Type baseType = type.BaseType;
			if (baseType != null)
			{
				this.AddImport(baseType, types);
			}
			Type declaringType = type.DeclaringType;
			if (declaringType != null)
			{
				this.AddImport(declaringType, types);
			}
			foreach (Type type2 in type.GetInterfaces())
			{
				this.AddImport(type2, types);
			}
			ConstructorInfo[] constructors = type.GetConstructors();
			for (int j = 0; j < constructors.Length; j++)
			{
				ParameterInfo[] parameters = constructors[j].GetParameters();
				for (int k = 0; k < parameters.Length; k++)
				{
					this.AddImport(parameters[k].ParameterType, types);
				}
			}
			if (type.IsGenericType)
			{
				Type[] genericArguments = type.GetGenericArguments();
				for (int l = 0; l < genericArguments.Length; l++)
				{
					this.AddImport(genericArguments[l], types);
				}
			}
			Module module = type.Module;
			Assembly assembly = module.Assembly;
			if (DynamicAssemblies.IsTypeDynamic(type))
			{
				DynamicAssemblies.Add(assembly);
				return;
			}
			object[] customAttributes = type.GetCustomAttributes(typeof(TypeForwardedFromAttribute), false);
			if (customAttributes.Length != 0)
			{
				TypeForwardedFromAttribute typeForwardedFromAttribute = customAttributes[0] as TypeForwardedFromAttribute;
				Assembly assembly2 = Assembly.Load(new AssemblyName(typeForwardedFromAttribute.AssemblyFullName));
			}
		}

		// Token: 0x06003BA6 RID: 15270 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal void AddImport(Assembly assembly)
		{
		}

		// Token: 0x06003BA7 RID: 15271 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal void Close()
		{
		}

		// Token: 0x17000EB8 RID: 3768
		// (get) Token: 0x06003BA8 RID: 15272 RVA: 0x001963F1 File Offset: 0x00194FF1
		internal TextWriter Source
		{
			get
			{
				return this._writer;
			}
		}

		// Token: 0x06003BA9 RID: 15273 RVA: 0x001963FC File Offset: 0x00194FFC
		internal static string GetTempAssemblyName(AssemblyName parent, string ns)
		{
			return parent.Name + ".XmlSerializers" + ((ns == null || ns.Length == 0) ? "" : ("." + ns.GetHashCode().ToString()));
		}

		// Token: 0x040020EA RID: 8426
		private readonly StringWriter _writer = new StringWriter(CultureInfo.InvariantCulture);
	}
}
