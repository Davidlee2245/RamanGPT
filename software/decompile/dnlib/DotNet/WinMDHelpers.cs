using System;
using System.Collections.Generic;

namespace dnlib.DotNet
{
	// Token: 0x02000161 RID: 353
	internal static class WinMDHelpers
	{
		// Token: 0x06001326 RID: 4902 RVA: 0x00032220 File Offset: 0x00030420
		static WinMDHelpers()
		{
			foreach (WinMDHelpers.ProjectedClass projectedClass in WinMDHelpers.ProjectedClasses)
			{
				WinMDHelpers.winMDToCLR.Add(projectedClass.WinMDClass, projectedClass);
			}
		}

		// Token: 0x06001327 RID: 4903 RVA: 0x000329C4 File Offset: 0x00030BC4
		private static AssemblyRef ToCLR(ModuleDef module, ref UTF8String ns, ref UTF8String name)
		{
			WinMDHelpers.ProjectedClass projectedClass;
			if (!WinMDHelpers.winMDToCLR.TryGetValue(new WinMDHelpers.ClassName(ns, name, false), out projectedClass))
			{
				return null;
			}
			ns = projectedClass.ClrClass.Namespace;
			name = projectedClass.ClrClass.Name;
			return WinMDHelpers.CreateAssembly(module, projectedClass.ContractAssembly);
		}

		// Token: 0x06001328 RID: 4904 RVA: 0x00032A14 File Offset: 0x00030C14
		private static AssemblyRef CreateAssembly(ModuleDef module, ClrAssembly clrAsm)
		{
			AssemblyRef assemblyRef = (module != null) ? module.CorLibTypes.AssemblyRef : null;
			AssemblyRefUser assemblyRefUser = new AssemblyRefUser(WinMDHelpers.GetName(clrAsm), WinMDHelpers.contractAsmVersion, new PublicKeyToken(WinMDHelpers.GetPublicKeyToken(clrAsm)), UTF8String.Empty);
			if (assemblyRef != null && assemblyRef.Name == WinMDHelpers.mscorlibName && WinMDHelpers.IsValidMscorlibVersion(assemblyRef.Version))
			{
				assemblyRefUser.Version = assemblyRef.Version;
			}
			ModuleDefMD moduleDefMD = module as ModuleDefMD;
			if (moduleDefMD != null)
			{
				Version version = null;
				foreach (AssemblyRef assemblyRef2 in moduleDefMD.GetAssemblyRefs())
				{
					if (!assemblyRef2.IsContentTypeWindowsRuntime && !(assemblyRef2.Name != assemblyRefUser.Name) && !(assemblyRef2.Culture != assemblyRefUser.Culture) && PublicKeyBase.TokenEquals(assemblyRef2.PublicKeyOrToken, assemblyRefUser.PublicKeyOrToken) && WinMDHelpers.IsValidMscorlibVersion(assemblyRef2.Version) && (version == null || assemblyRef2.Version > version))
					{
						version = assemblyRef2.Version;
					}
				}
				if (version != null)
				{
					assemblyRefUser.Version = version;
				}
			}
			return assemblyRefUser;
		}

		// Token: 0x06001329 RID: 4905 RVA: 0x00032B48 File Offset: 0x00030D48
		private static bool IsValidMscorlibVersion(Version version)
		{
			return version != null && version.Major <= 5;
		}

		// Token: 0x0600132A RID: 4906 RVA: 0x00032B5C File Offset: 0x00030D5C
		private static UTF8String GetName(ClrAssembly clrAsm)
		{
			UTF8String result;
			switch (clrAsm)
			{
			case ClrAssembly.Mscorlib:
				result = WinMDHelpers.clrAsmName_Mscorlib;
				break;
			case ClrAssembly.SystemNumericsVectors:
				result = WinMDHelpers.clrAsmName_SystemNumericsVectors;
				break;
			case ClrAssembly.SystemObjectModel:
				result = WinMDHelpers.clrAsmName_SystemObjectModel;
				break;
			case ClrAssembly.SystemRuntime:
				result = WinMDHelpers.clrAsmName_SystemRuntime;
				break;
			case ClrAssembly.SystemRuntimeInteropServicesWindowsRuntime:
				result = WinMDHelpers.clrAsmName_SystemRuntimeInteropServicesWindowsRuntime;
				break;
			case ClrAssembly.SystemRuntimeWindowsRuntime:
				result = WinMDHelpers.clrAsmName_SystemRuntimeWindowsRuntime;
				break;
			case ClrAssembly.SystemRuntimeWindowsRuntimeUIXaml:
				result = WinMDHelpers.clrAsmName_SystemRuntimeWindowsRuntimeUIXaml;
				break;
			default:
				throw new InvalidOperationException();
			}
			return result;
		}

		// Token: 0x0600132B RID: 4907 RVA: 0x00032BCC File Offset: 0x00030DCC
		private static byte[] GetPublicKeyToken(ClrAssembly clrAsm)
		{
			byte[] result;
			switch (clrAsm)
			{
			case ClrAssembly.Mscorlib:
				result = WinMDHelpers.neutralPublicKey;
				break;
			case ClrAssembly.SystemNumericsVectors:
				result = WinMDHelpers.contractPublicKeyToken;
				break;
			case ClrAssembly.SystemObjectModel:
				result = WinMDHelpers.contractPublicKeyToken;
				break;
			case ClrAssembly.SystemRuntime:
				result = WinMDHelpers.contractPublicKeyToken;
				break;
			case ClrAssembly.SystemRuntimeInteropServicesWindowsRuntime:
				result = WinMDHelpers.contractPublicKeyToken;
				break;
			case ClrAssembly.SystemRuntimeWindowsRuntime:
				result = WinMDHelpers.neutralPublicKey;
				break;
			case ClrAssembly.SystemRuntimeWindowsRuntimeUIXaml:
				result = WinMDHelpers.neutralPublicKey;
				break;
			default:
				throw new InvalidOperationException();
			}
			return result;
		}

		// Token: 0x0600132C RID: 4908 RVA: 0x00032C3C File Offset: 0x00030E3C
		public static TypeRef ToCLR(ModuleDef module, TypeDef td)
		{
			bool flag;
			return WinMDHelpers.ToCLR(module, td, out flag);
		}

		// Token: 0x0600132D RID: 4909 RVA: 0x00032C54 File Offset: 0x00030E54
		public static TypeRef ToCLR(ModuleDef module, TypeDef td, out bool isClrValueType)
		{
			isClrValueType = false;
			if (td == null || !td.IsWindowsRuntime)
			{
				return null;
			}
			IAssembly definitionAssembly = td.DefinitionAssembly;
			if (definitionAssembly == null || !definitionAssembly.IsContentTypeWindowsRuntime)
			{
				return null;
			}
			WinMDHelpers.ProjectedClass projectedClass;
			if (!WinMDHelpers.winMDToCLR.TryGetValue(new WinMDHelpers.ClassName(td.Namespace, td.Name, false), out projectedClass))
			{
				return null;
			}
			isClrValueType = projectedClass.ClrClass.IsValueType;
			return new TypeRefUser(module, projectedClass.ClrClass.Namespace, projectedClass.ClrClass.Name, WinMDHelpers.CreateAssembly(module, projectedClass.ContractAssembly));
		}

		// Token: 0x0600132E RID: 4910 RVA: 0x00032CDC File Offset: 0x00030EDC
		public static TypeRef ToCLR(ModuleDef module, TypeRef tr)
		{
			bool flag;
			return WinMDHelpers.ToCLR(module, tr, out flag);
		}

		// Token: 0x0600132F RID: 4911 RVA: 0x00032CF4 File Offset: 0x00030EF4
		public static TypeRef ToCLR(ModuleDef module, TypeRef tr, out bool isClrValueType)
		{
			isClrValueType = false;
			if (tr == null)
			{
				return null;
			}
			IAssembly definitionAssembly = tr.DefinitionAssembly;
			if (definitionAssembly == null || !definitionAssembly.IsContentTypeWindowsRuntime)
			{
				return null;
			}
			if (tr.DeclaringType != null)
			{
				return null;
			}
			WinMDHelpers.ProjectedClass projectedClass;
			if (!WinMDHelpers.winMDToCLR.TryGetValue(new WinMDHelpers.ClassName(tr.Namespace, tr.Name, false), out projectedClass))
			{
				return null;
			}
			isClrValueType = projectedClass.ClrClass.IsValueType;
			return new TypeRefUser(module, projectedClass.ClrClass.Namespace, projectedClass.ClrClass.Name, WinMDHelpers.CreateAssembly(module, projectedClass.ContractAssembly));
		}

		// Token: 0x06001330 RID: 4912 RVA: 0x00032D80 File Offset: 0x00030F80
		public static ExportedType ToCLR(ModuleDef module, ExportedType et)
		{
			if (et == null)
			{
				return null;
			}
			IAssembly definitionAssembly = et.DefinitionAssembly;
			if (definitionAssembly == null || !definitionAssembly.IsContentTypeWindowsRuntime)
			{
				return null;
			}
			if (et.DeclaringType != null)
			{
				return null;
			}
			WinMDHelpers.ProjectedClass projectedClass;
			if (!WinMDHelpers.winMDToCLR.TryGetValue(new WinMDHelpers.ClassName(et.TypeNamespace, et.TypeName, false), out projectedClass))
			{
				return null;
			}
			return new ExportedTypeUser(module, 0U, projectedClass.ClrClass.Namespace, projectedClass.ClrClass.Name, et.Attributes, WinMDHelpers.CreateAssembly(module, projectedClass.ContractAssembly));
		}

		// Token: 0x06001331 RID: 4913 RVA: 0x00032E04 File Offset: 0x00031004
		public static TypeSig ToCLR(ModuleDef module, TypeSig ts)
		{
			if (ts == null)
			{
				return null;
			}
			ElementType elementType = ts.ElementType;
			if (elementType != ElementType.Class && elementType != ElementType.ValueType)
			{
				return null;
			}
			ITypeDefOrRef typeDefOrRef = ((ClassOrValueTypeSig)ts).TypeDefOrRef;
			TypeDef typeDef = typeDefOrRef as TypeDef;
			bool flag;
			TypeRef typeRef;
			if (typeDef != null)
			{
				typeRef = WinMDHelpers.ToCLR(module, typeDef, out flag);
				if (typeRef == null)
				{
					return null;
				}
			}
			else
			{
				TypeRef tr;
				if ((tr = (typeDefOrRef as TypeRef)) == null)
				{
					return null;
				}
				typeRef = WinMDHelpers.ToCLR(module, tr, out flag);
				if (typeRef == null)
				{
					return null;
				}
			}
			if (!flag)
			{
				return new ClassSig(typeRef);
			}
			return new ValueTypeSig(typeRef);
		}

		// Token: 0x06001332 RID: 4914 RVA: 0x00032E80 File Offset: 0x00031080
		public static MemberRef ToCLR(ModuleDef module, MemberRef mr)
		{
			if (mr == null)
			{
				return null;
			}
			if (mr.Name != WinMDHelpers.CloseName)
			{
				return null;
			}
			MethodSig methodSig = mr.MethodSig;
			if (methodSig == null)
			{
				return null;
			}
			IMemberRefParent @class = mr.Class;
			TypeRef typeRef = @class as TypeRef;
			IMemberRefParent class2;
			if (typeRef != null)
			{
				TypeRef typeRef2 = WinMDHelpers.ToCLR(module, typeRef);
				if (typeRef2 == null || !WinMDHelpers.IsIDisposable(typeRef2))
				{
					return null;
				}
				class2 = typeRef2;
			}
			else
			{
				TypeSpec typeSpec;
				if ((typeSpec = (@class as TypeSpec)) == null)
				{
					return null;
				}
				GenericInstSig genericInstSig = typeSpec.TypeSig as GenericInstSig;
				if (genericInstSig == null || !(genericInstSig.GenericType is ClassSig))
				{
					return null;
				}
				typeRef = genericInstSig.GenericType.TypeRef;
				if (typeRef == null)
				{
					return null;
				}
				bool flag;
				TypeRef typeRef3 = WinMDHelpers.ToCLR(module, typeRef, out flag);
				if (typeRef3 == null || !WinMDHelpers.IsIDisposable(typeRef3))
				{
					return null;
				}
				class2 = new TypeSpecUser(new GenericInstSig(flag ? new ValueTypeSig(typeRef3) : new ClassSig(typeRef3), genericInstSig.GenericArguments));
			}
			return new MemberRefUser(mr.Module, WinMDHelpers.DisposeName, methodSig, class2);
		}

		// Token: 0x06001333 RID: 4915 RVA: 0x00032F7C File Offset: 0x0003117C
		private static bool IsIDisposable(TypeRef tr)
		{
			return tr.Name == WinMDHelpers.IDisposableName && tr.Namespace == WinMDHelpers.IDisposableNamespace;
		}

		// Token: 0x06001334 RID: 4916 RVA: 0x00032FA4 File Offset: 0x000311A4
		public static MemberRef ToCLR(ModuleDef module, MethodDef md)
		{
			if (md == null)
			{
				return null;
			}
			if (md.Name != WinMDHelpers.CloseName)
			{
				return null;
			}
			TypeDef declaringType = md.DeclaringType;
			if (declaringType == null)
			{
				return null;
			}
			TypeRef typeRef = WinMDHelpers.ToCLR(module, declaringType);
			if (typeRef == null || !WinMDHelpers.IsIDisposable(typeRef))
			{
				return null;
			}
			return new MemberRefUser(md.Module, WinMDHelpers.DisposeName, md.MethodSig, typeRef);
		}

		// Token: 0x040005CC RID: 1484
		private static readonly WinMDHelpers.ProjectedClass[] ProjectedClasses = new WinMDHelpers.ProjectedClass[]
		{
			new WinMDHelpers.ProjectedClass("Windows.Foundation.Metadata", "AttributeUsageAttribute", "System", "AttributeUsageAttribute", ClrAssembly.Mscorlib, ClrAssembly.SystemRuntime, false, false),
			new WinMDHelpers.ProjectedClass("Windows.Foundation.Metadata", "AttributeTargets", "System", "AttributeTargets", ClrAssembly.Mscorlib, ClrAssembly.SystemRuntime, true, true),
			new WinMDHelpers.ProjectedClass("Windows.UI", "Color", "Windows.UI", "Color", ClrAssembly.SystemRuntimeWindowsRuntime, ClrAssembly.SystemRuntimeWindowsRuntime, true, true),
			new WinMDHelpers.ProjectedClass("Windows.Foundation", "DateTime", "System", "DateTimeOffset", ClrAssembly.Mscorlib, ClrAssembly.SystemRuntime, true, true),
			new WinMDHelpers.ProjectedClass("Windows.Foundation", "EventHandler`1", "System", "EventHandler`1", ClrAssembly.Mscorlib, ClrAssembly.SystemRuntime, false, false),
			new WinMDHelpers.ProjectedClass("Windows.Foundation", "EventRegistrationToken", "System.Runtime.InteropServices.WindowsRuntime", "EventRegistrationToken", ClrAssembly.Mscorlib, ClrAssembly.SystemRuntimeInteropServicesWindowsRuntime, true, true),
			new WinMDHelpers.ProjectedClass("Windows.Foundation", "HResult", "System", "Exception", ClrAssembly.Mscorlib, ClrAssembly.SystemRuntime, true, false),
			new WinMDHelpers.ProjectedClass("Windows.Foundation", "IReference`1", "System", "Nullable`1", ClrAssembly.Mscorlib, ClrAssembly.SystemRuntime, false, true),
			new WinMDHelpers.ProjectedClass("Windows.Foundation", "Point", "Windows.Foundation", "Point", ClrAssembly.SystemRuntimeWindowsRuntime, ClrAssembly.SystemRuntimeWindowsRuntime, true, true),
			new WinMDHelpers.ProjectedClass("Windows.Foundation", "Rect", "Windows.Foundation", "Rect", ClrAssembly.SystemRuntimeWindowsRuntime, ClrAssembly.SystemRuntimeWindowsRuntime, true, true),
			new WinMDHelpers.ProjectedClass("Windows.Foundation", "Size", "Windows.Foundation", "Size", ClrAssembly.SystemRuntimeWindowsRuntime, ClrAssembly.SystemRuntimeWindowsRuntime, true, true),
			new WinMDHelpers.ProjectedClass("Windows.Foundation", "TimeSpan", "System", "TimeSpan", ClrAssembly.Mscorlib, ClrAssembly.SystemRuntime, true, true),
			new WinMDHelpers.ProjectedClass("Windows.Foundation", "Uri", "System", "Uri", ClrAssembly.SystemRuntime, ClrAssembly.SystemRuntime, false, false),
			new WinMDHelpers.ProjectedClass("Windows.Foundation", "IClosable", "System", "IDisposable", ClrAssembly.Mscorlib, ClrAssembly.SystemRuntime, false, false),
			new WinMDHelpers.ProjectedClass("Windows.Foundation.Collections", "IIterable`1", "System.Collections.Generic", "IEnumerable`1", ClrAssembly.Mscorlib, ClrAssembly.SystemRuntime, false, false),
			new WinMDHelpers.ProjectedClass("Windows.Foundation.Collections", "IVector`1", "System.Collections.Generic", "IList`1", ClrAssembly.Mscorlib, ClrAssembly.SystemRuntime, false, false),
			new WinMDHelpers.ProjectedClass("Windows.Foundation.Collections", "IVectorView`1", "System.Collections.Generic", "IReadOnlyList`1", ClrAssembly.Mscorlib, ClrAssembly.SystemRuntime, false, false),
			new WinMDHelpers.ProjectedClass("Windows.Foundation.Collections", "IMap`2", "System.Collections.Generic", "IDictionary`2", ClrAssembly.Mscorlib, ClrAssembly.SystemRuntime, false, false),
			new WinMDHelpers.ProjectedClass("Windows.Foundation.Collections", "IMapView`2", "System.Collections.Generic", "IReadOnlyDictionary`2", ClrAssembly.Mscorlib, ClrAssembly.SystemRuntime, false, false),
			new WinMDHelpers.ProjectedClass("Windows.Foundation.Collections", "IKeyValuePair`2", "System.Collections.Generic", "KeyValuePair`2", ClrAssembly.Mscorlib, ClrAssembly.SystemRuntime, false, true),
			new WinMDHelpers.ProjectedClass("Windows.UI.Xaml.Input", "ICommand", "System.Windows.Input", "ICommand", ClrAssembly.SystemObjectModel, ClrAssembly.SystemObjectModel, false, false),
			new WinMDHelpers.ProjectedClass("Windows.UI.Xaml.Interop", "IBindableIterable", "System.Collections", "IEnumerable", ClrAssembly.Mscorlib, ClrAssembly.SystemRuntime, false, false),
			new WinMDHelpers.ProjectedClass("Windows.UI.Xaml.Interop", "IBindableVector", "System.Collections", "IList", ClrAssembly.Mscorlib, ClrAssembly.SystemRuntime, false, false),
			new WinMDHelpers.ProjectedClass("Windows.UI.Xaml.Interop", "INotifyCollectionChanged", "System.Collections.Specialized", "INotifyCollectionChanged", ClrAssembly.SystemObjectModel, ClrAssembly.SystemObjectModel, false, false),
			new WinMDHelpers.ProjectedClass("Windows.UI.Xaml.Interop", "NotifyCollectionChangedEventHandler", "System.Collections.Specialized", "NotifyCollectionChangedEventHandler", ClrAssembly.SystemObjectModel, ClrAssembly.SystemObjectModel, false, false),
			new WinMDHelpers.ProjectedClass("Windows.UI.Xaml.Interop", "NotifyCollectionChangedEventArgs", "System.Collections.Specialized", "NotifyCollectionChangedEventArgs", ClrAssembly.SystemObjectModel, ClrAssembly.SystemObjectModel, false, false),
			new WinMDHelpers.ProjectedClass("Windows.UI.Xaml.Interop", "NotifyCollectionChangedAction", "System.Collections.Specialized", "NotifyCollectionChangedAction", ClrAssembly.SystemObjectModel, ClrAssembly.SystemObjectModel, true, true),
			new WinMDHelpers.ProjectedClass("Windows.UI.Xaml.Data", "INotifyPropertyChanged", "System.ComponentModel", "INotifyPropertyChanged", ClrAssembly.SystemObjectModel, ClrAssembly.SystemObjectModel, false, false),
			new WinMDHelpers.ProjectedClass("Windows.UI.Xaml.Data", "PropertyChangedEventHandler", "System.ComponentModel", "PropertyChangedEventHandler", ClrAssembly.SystemObjectModel, ClrAssembly.SystemObjectModel, false, false),
			new WinMDHelpers.ProjectedClass("Windows.UI.Xaml.Data", "PropertyChangedEventArgs", "System.ComponentModel", "PropertyChangedEventArgs", ClrAssembly.SystemObjectModel, ClrAssembly.SystemObjectModel, false, false),
			new WinMDHelpers.ProjectedClass("Windows.UI.Xaml", "CornerRadius", "Windows.UI.Xaml", "CornerRadius", ClrAssembly.SystemRuntimeWindowsRuntimeUIXaml, ClrAssembly.SystemRuntimeWindowsRuntimeUIXaml, true, true),
			new WinMDHelpers.ProjectedClass("Windows.UI.Xaml", "Duration", "Windows.UI.Xaml", "Duration", ClrAssembly.SystemRuntimeWindowsRuntimeUIXaml, ClrAssembly.SystemRuntimeWindowsRuntimeUIXaml, true, true),
			new WinMDHelpers.ProjectedClass("Windows.UI.Xaml", "DurationType", "Windows.UI.Xaml", "DurationType", ClrAssembly.SystemRuntimeWindowsRuntimeUIXaml, ClrAssembly.SystemRuntimeWindowsRuntimeUIXaml, true, true),
			new WinMDHelpers.ProjectedClass("Windows.UI.Xaml", "GridLength", "Windows.UI.Xaml", "GridLength", ClrAssembly.SystemRuntimeWindowsRuntimeUIXaml, ClrAssembly.SystemRuntimeWindowsRuntimeUIXaml, true, true),
			new WinMDHelpers.ProjectedClass("Windows.UI.Xaml", "GridUnitType", "Windows.UI.Xaml", "GridUnitType", ClrAssembly.SystemRuntimeWindowsRuntimeUIXaml, ClrAssembly.SystemRuntimeWindowsRuntimeUIXaml, true, true),
			new WinMDHelpers.ProjectedClass("Windows.UI.Xaml", "Thickness", "Windows.UI.Xaml", "Thickness", ClrAssembly.SystemRuntimeWindowsRuntimeUIXaml, ClrAssembly.SystemRuntimeWindowsRuntimeUIXaml, true, true),
			new WinMDHelpers.ProjectedClass("Windows.UI.Xaml.Interop", "TypeName", "System", "Type", ClrAssembly.Mscorlib, ClrAssembly.SystemRuntime, true, false),
			new WinMDHelpers.ProjectedClass("Windows.UI.Xaml.Controls.Primitives", "GeneratorPosition", "Windows.UI.Xaml.Controls.Primitives", "GeneratorPosition", ClrAssembly.SystemRuntimeWindowsRuntimeUIXaml, ClrAssembly.SystemRuntimeWindowsRuntimeUIXaml, true, true),
			new WinMDHelpers.ProjectedClass("Windows.UI.Xaml.Media", "Matrix", "Windows.UI.Xaml.Media", "Matrix", ClrAssembly.SystemRuntimeWindowsRuntimeUIXaml, ClrAssembly.SystemRuntimeWindowsRuntimeUIXaml, true, true),
			new WinMDHelpers.ProjectedClass("Windows.UI.Xaml.Media.Animation", "KeyTime", "Windows.UI.Xaml.Media.Animation", "KeyTime", ClrAssembly.SystemRuntimeWindowsRuntimeUIXaml, ClrAssembly.SystemRuntimeWindowsRuntimeUIXaml, true, true),
			new WinMDHelpers.ProjectedClass("Windows.UI.Xaml.Media.Animation", "RepeatBehavior", "Windows.UI.Xaml.Media.Animation", "RepeatBehavior", ClrAssembly.SystemRuntimeWindowsRuntimeUIXaml, ClrAssembly.SystemRuntimeWindowsRuntimeUIXaml, true, true),
			new WinMDHelpers.ProjectedClass("Windows.UI.Xaml.Media.Animation", "RepeatBehaviorType", "Windows.UI.Xaml.Media.Animation", "RepeatBehaviorType", ClrAssembly.SystemRuntimeWindowsRuntimeUIXaml, ClrAssembly.SystemRuntimeWindowsRuntimeUIXaml, true, true),
			new WinMDHelpers.ProjectedClass("Windows.UI.Xaml.Media.Media3D", "Matrix3D", "Windows.UI.Xaml.Media.Media3D", "Matrix3D", ClrAssembly.SystemRuntimeWindowsRuntimeUIXaml, ClrAssembly.SystemRuntimeWindowsRuntimeUIXaml, true, true),
			new WinMDHelpers.ProjectedClass("Windows.Foundation.Numerics", "Vector2", "System.Numerics", "Vector2", ClrAssembly.SystemNumericsVectors, ClrAssembly.SystemNumericsVectors, true, true),
			new WinMDHelpers.ProjectedClass("Windows.Foundation.Numerics", "Vector3", "System.Numerics", "Vector3", ClrAssembly.SystemNumericsVectors, ClrAssembly.SystemNumericsVectors, true, true),
			new WinMDHelpers.ProjectedClass("Windows.Foundation.Numerics", "Vector4", "System.Numerics", "Vector4", ClrAssembly.SystemNumericsVectors, ClrAssembly.SystemNumericsVectors, true, true),
			new WinMDHelpers.ProjectedClass("Windows.Foundation.Numerics", "Matrix3x2", "System.Numerics", "Matrix3x2", ClrAssembly.SystemNumericsVectors, ClrAssembly.SystemNumericsVectors, true, true),
			new WinMDHelpers.ProjectedClass("Windows.Foundation.Numerics", "Matrix4x4", "System.Numerics", "Matrix4x4", ClrAssembly.SystemNumericsVectors, ClrAssembly.SystemNumericsVectors, true, true),
			new WinMDHelpers.ProjectedClass("Windows.Foundation.Numerics", "Plane", "System.Numerics", "Plane", ClrAssembly.SystemNumericsVectors, ClrAssembly.SystemNumericsVectors, true, true),
			new WinMDHelpers.ProjectedClass("Windows.Foundation.Numerics", "Quaternion", "System.Numerics", "Quaternion", ClrAssembly.SystemNumericsVectors, ClrAssembly.SystemNumericsVectors, true, true)
		};

		// Token: 0x040005CD RID: 1485
		private static readonly Dictionary<WinMDHelpers.ClassName, WinMDHelpers.ProjectedClass> winMDToCLR = new Dictionary<WinMDHelpers.ClassName, WinMDHelpers.ProjectedClass>();

		// Token: 0x040005CE RID: 1486
		private static readonly Version contractAsmVersion = new Version(4, 0, 0, 0);

		// Token: 0x040005CF RID: 1487
		private static readonly UTF8String mscorlibName = new UTF8String("mscorlib");

		// Token: 0x040005D0 RID: 1488
		private static readonly UTF8String clrAsmName_Mscorlib = new UTF8String("mscorlib");

		// Token: 0x040005D1 RID: 1489
		private static readonly UTF8String clrAsmName_SystemNumericsVectors = new UTF8String("System.Numerics.Vectors");

		// Token: 0x040005D2 RID: 1490
		private static readonly UTF8String clrAsmName_SystemObjectModel = new UTF8String("System.ObjectModel");

		// Token: 0x040005D3 RID: 1491
		private static readonly UTF8String clrAsmName_SystemRuntime = new UTF8String("System.Runtime");

		// Token: 0x040005D4 RID: 1492
		private static readonly UTF8String clrAsmName_SystemRuntimeInteropServicesWindowsRuntime = new UTF8String("System.Runtime.InteropServices.WindowsRuntime");

		// Token: 0x040005D5 RID: 1493
		private static readonly UTF8String clrAsmName_SystemRuntimeWindowsRuntime = new UTF8String("System.Runtime.WindowsRuntime");

		// Token: 0x040005D6 RID: 1494
		private static readonly UTF8String clrAsmName_SystemRuntimeWindowsRuntimeUIXaml = new UTF8String("System.Runtime.WindowsRuntime.UI.Xaml");

		// Token: 0x040005D7 RID: 1495
		private static readonly byte[] contractPublicKeyToken = new byte[]
		{
			176,
			63,
			95,
			127,
			17,
			213,
			10,
			58
		};

		// Token: 0x040005D8 RID: 1496
		private static readonly byte[] neutralPublicKey = new byte[]
		{
			183,
			122,
			92,
			86,
			25,
			52,
			224,
			137
		};

		// Token: 0x040005D9 RID: 1497
		private static readonly UTF8String CloseName = new UTF8String("Close");

		// Token: 0x040005DA RID: 1498
		private static readonly UTF8String DisposeName = new UTF8String("Dispose");

		// Token: 0x040005DB RID: 1499
		private static readonly UTF8String IDisposableNamespace = new UTF8String("System");

		// Token: 0x040005DC RID: 1500
		private static readonly UTF8String IDisposableName = new UTF8String("IDisposable");

		// Token: 0x02000317 RID: 791
		private readonly struct ClassName : IEquatable<WinMDHelpers.ClassName>
		{
			// Token: 0x06002299 RID: 8857 RVA: 0x0006C03F File Offset: 0x0006A23F
			public ClassName(UTF8String ns, UTF8String name, bool isValueType = false)
			{
				this.Namespace = ns;
				this.Name = name;
				this.IsValueType = isValueType;
			}

			// Token: 0x0600229A RID: 8858 RVA: 0x0006C056 File Offset: 0x0006A256
			public ClassName(string ns, string name, bool isValueType = false)
			{
				this.Namespace = ns;
				this.Name = name;
				this.IsValueType = isValueType;
			}

			// Token: 0x0600229B RID: 8859 RVA: 0x0006C077 File Offset: 0x0006A277
			public static bool operator ==(WinMDHelpers.ClassName a, WinMDHelpers.ClassName b)
			{
				return a.Equals(b);
			}

			// Token: 0x0600229C RID: 8860 RVA: 0x0006C081 File Offset: 0x0006A281
			public static bool operator !=(WinMDHelpers.ClassName a, WinMDHelpers.ClassName b)
			{
				return !a.Equals(b);
			}

			// Token: 0x0600229D RID: 8861 RVA: 0x0006C08E File Offset: 0x0006A28E
			public bool Equals(WinMDHelpers.ClassName other)
			{
				return UTF8String.Equals(this.Namespace, other.Namespace) && UTF8String.Equals(this.Name, other.Name);
			}

			// Token: 0x0600229E RID: 8862 RVA: 0x0006C0B6 File Offset: 0x0006A2B6
			public override bool Equals(object obj)
			{
				return obj is WinMDHelpers.ClassName && this.Equals((WinMDHelpers.ClassName)obj);
			}

			// Token: 0x0600229F RID: 8863 RVA: 0x0006C0CE File Offset: 0x0006A2CE
			public override int GetHashCode()
			{
				return UTF8String.GetHashCode(this.Namespace) ^ UTF8String.GetHashCode(this.Name);
			}

			// Token: 0x060022A0 RID: 8864 RVA: 0x0006C0E7 File Offset: 0x0006A2E7
			public override string ToString()
			{
				return string.Format("{0}.{1}", this.Namespace, this.Name);
			}

			// Token: 0x04001105 RID: 4357
			public readonly UTF8String Namespace;

			// Token: 0x04001106 RID: 4358
			public readonly UTF8String Name;

			// Token: 0x04001107 RID: 4359
			public readonly bool IsValueType;
		}

		// Token: 0x02000318 RID: 792
		private sealed class ProjectedClass
		{
			// Token: 0x060022A1 RID: 8865 RVA: 0x0006C0FF File Offset: 0x0006A2FF
			public ProjectedClass(string mdns, string mdname, string clrns, string clrname, ClrAssembly clrAsm, ClrAssembly contractAsm, bool winMDValueType, bool clrValueType)
			{
				this.WinMDClass = new WinMDHelpers.ClassName(mdns, mdname, winMDValueType);
				this.ClrClass = new WinMDHelpers.ClassName(clrns, clrname, clrValueType);
				this.ClrAssembly = clrAsm;
				this.ContractAssembly = contractAsm;
			}

			// Token: 0x060022A2 RID: 8866 RVA: 0x0006C136 File Offset: 0x0006A336
			public override string ToString()
			{
				return string.Format("{0} <-> {1}, {2}", this.WinMDClass, this.ClrClass, WinMDHelpers.CreateAssembly(null, this.ContractAssembly));
			}

			// Token: 0x04001108 RID: 4360
			public readonly WinMDHelpers.ClassName WinMDClass;

			// Token: 0x04001109 RID: 4361
			public readonly WinMDHelpers.ClassName ClrClass;

			// Token: 0x0400110A RID: 4362
			public readonly ClrAssembly ClrAssembly;

			// Token: 0x0400110B RID: 4363
			public readonly ClrAssembly ContractAssembly;
		}
	}
}
