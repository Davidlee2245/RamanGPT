using System;
using System.ComponentModel.Composition;
using dnlib.DotNet;
using dnlib.PE;
using dnSpy.Contracts.Decompiler;
using dnSpy.Contracts.Images;

namespace dnSpy.Images
{
	// Token: 0x02000304 RID: 772
	[Export(typeof(IDotNetImageService))]
	internal sealed class DotNetImageService : IDotNetImageService
	{
		// Token: 0x06001AB3 RID: 6835 RVA: 0x00068CA4 File Offset: 0x00066EA4
		public ImageReference GetImageReference(IPEImage peImage)
		{
			return this.GetImageReference(peImage.ImageNTHeaders.FileHeader.Characteristics);
		}

		// Token: 0x06001AB4 RID: 6836 RVA: 0x00068CBC File Offset: 0x00066EBC
		public ImageReference GetNamespaceImageReference()
		{
			return DsImages.Namespace;
		}

		// Token: 0x06001AB5 RID: 6837 RVA: 0x00068CC3 File Offset: 0x00066EC3
		public ImageReference GetImageReference(ModuleDef module)
		{
			return DsImages.ModulePublic;
		}

		// Token: 0x06001AB6 RID: 6838 RVA: 0x00068CCC File Offset: 0x00066ECC
		public ImageReference GetImageReference(TypeDef type)
		{
			if (type.IsValueType)
			{
				if (type.IsEnum)
				{
					switch (type.Visibility)
					{
					case TypeAttributes.NotPublic:
					case TypeAttributes.NestedAssembly:
					case TypeAttributes.NestedFamANDAssem:
						return DsImages.EnumerationInternal;
					case TypeAttributes.Public:
					case TypeAttributes.NestedPublic:
						return DsImages.EnumerationPublic;
					case TypeAttributes.NestedPrivate:
						return DsImages.EnumerationPrivate;
					case TypeAttributes.NestedFamily:
						return DsImages.EnumerationProtected;
					case TypeAttributes.VisibilityMask:
						return DsImages.EnumerationShortcut;
					}
				}
				else
				{
					switch (type.Visibility)
					{
					case TypeAttributes.NotPublic:
					case TypeAttributes.NestedAssembly:
					case TypeAttributes.NestedFamANDAssem:
						return DsImages.StructureInternal;
					case TypeAttributes.Public:
					case TypeAttributes.NestedPublic:
						return DsImages.StructurePublic;
					case TypeAttributes.NestedPrivate:
						return DsImages.StructurePrivate;
					case TypeAttributes.NestedFamily:
						return DsImages.StructureProtected;
					case TypeAttributes.VisibilityMask:
						return DsImages.StructureShortcut;
					}
				}
			}
			else if (type.IsInterface)
			{
				switch (type.Visibility)
				{
				case TypeAttributes.NotPublic:
				case TypeAttributes.NestedAssembly:
				case TypeAttributes.NestedFamANDAssem:
					return DsImages.InterfaceInternal;
				case TypeAttributes.Public:
				case TypeAttributes.NestedPublic:
					return DsImages.InterfacePublic;
				case TypeAttributes.NestedPrivate:
					return DsImages.InterfacePrivate;
				case TypeAttributes.NestedFamily:
					return DsImages.InterfaceProtected;
				case TypeAttributes.VisibilityMask:
					return DsImages.InterfaceShortcut;
				}
			}
			else if (DotNetImageService.IsDelegate(type))
			{
				switch (type.Visibility)
				{
				case TypeAttributes.NotPublic:
				case TypeAttributes.NestedAssembly:
				case TypeAttributes.NestedFamANDAssem:
					return DsImages.DelegateInternal;
				case TypeAttributes.Public:
				case TypeAttributes.NestedPublic:
					return DsImages.DelegatePublic;
				case TypeAttributes.NestedPrivate:
					return DsImages.DelegatePrivate;
				case TypeAttributes.NestedFamily:
					return DsImages.DelegateProtected;
				case TypeAttributes.VisibilityMask:
					return DsImages.DelegateShortcut;
				}
			}
			else if (DotNetImageService.IsException(type))
			{
				switch (type.Visibility)
				{
				case TypeAttributes.NotPublic:
				case TypeAttributes.NestedAssembly:
				case TypeAttributes.NestedFamANDAssem:
					return DsImages.ExceptionInternal;
				case TypeAttributes.Public:
				case TypeAttributes.NestedPublic:
					return DsImages.ExceptionPublic;
				case TypeAttributes.NestedPrivate:
					return DsImages.ExceptionPrivate;
				case TypeAttributes.NestedFamily:
					return DsImages.ExceptionProtected;
				case TypeAttributes.VisibilityMask:
					return DsImages.ExceptionShortcut;
				}
			}
			else if (DotNetImageService.IsModule(type))
			{
				switch (type.Visibility)
				{
				case TypeAttributes.NotPublic:
				case TypeAttributes.NestedAssembly:
				case TypeAttributes.NestedFamANDAssem:
				case TypeAttributes.VisibilityMask:
					return DsImages.ModuleInternal;
				case TypeAttributes.Public:
				case TypeAttributes.NestedPublic:
					return DsImages.ModulePublic;
				case TypeAttributes.NestedPrivate:
					return DsImages.ModulePrivate;
				case TypeAttributes.NestedFamily:
					return DsImages.ModuleProtected;
				}
			}
			else if (type.GenericParameters.Count > 0)
			{
				switch (type.Visibility)
				{
				case TypeAttributes.NotPublic:
				case TypeAttributes.NestedAssembly:
				case TypeAttributes.NestedFamANDAssem:
					return DsImages.TemplateInternal;
				case TypeAttributes.Public:
				case TypeAttributes.NestedPublic:
					return DsImages.Template;
				case TypeAttributes.NestedPrivate:
					return DsImages.TemplatePrivate;
				case TypeAttributes.NestedFamily:
					return DsImages.TemplateProtected;
				case TypeAttributes.VisibilityMask:
					return DsImages.TemplateShortcut;
				}
			}
			else
			{
				switch (type.Visibility)
				{
				case TypeAttributes.NotPublic:
				case TypeAttributes.NestedAssembly:
				case TypeAttributes.NestedFamANDAssem:
					return DsImages.ClassInternal;
				case TypeAttributes.Public:
				case TypeAttributes.NestedPublic:
					return DsImages.ClassPublic;
				case TypeAttributes.NestedPrivate:
					return DsImages.ClassPrivate;
				case TypeAttributes.NestedFamily:
					return DsImages.ClassProtected;
				case TypeAttributes.VisibilityMask:
					return DsImages.ClassShortcut;
				}
			}
			return default(ImageReference);
		}

		// Token: 0x06001AB7 RID: 6839 RVA: 0x00068F97 File Offset: 0x00067197
		private static bool IsModule(TypeDef type)
		{
			return type != null && type.DeclaringType == null && type.IsSealed && type.IsDefined(DotNetImageService.stringMicrosoftVisualBasicCompilerServices, DotNetImageService.stringStandardModuleAttribute);
		}

		// Token: 0x06001AB8 RID: 6840 RVA: 0x00068FBE File Offset: 0x000671BE
		private static bool IsDelegate(TypeDef type)
		{
			return type.BaseType != null && type.BaseType.FullName == "System.MulticastDelegate" && type.BaseType.DefinitionAssembly.IsCorLib();
		}

		// Token: 0x06001AB9 RID: 6841 RVA: 0x00068FF4 File Offset: 0x000671F4
		private static bool IsException(TypeDef type)
		{
			TypeDef td = type;
			if (DotNetImageService.IsSystemException(td))
			{
				return true;
			}
			int i = 0;
			while (i < 1000 && td != null)
			{
				if (DotNetImageService.IsSystemException(td.BaseType))
				{
					return true;
				}
				ITypeDefOrRef baseType = td.BaseType;
				td = ((baseType != null) ? baseType.ScopeType.ResolveTypeDef() : null);
				i++;
			}
			return false;
		}

		// Token: 0x06001ABA RID: 6842 RVA: 0x00069048 File Offset: 0x00067248
		private static bool IsSystemException(ITypeDefOrRef type)
		{
			return type != null && type.DeclaringType == null && type.Namespace == "System" && type.Name == "Exception" && type.DefinitionAssembly.IsCorLib();
		}

		// Token: 0x06001ABB RID: 6843 RVA: 0x00069088 File Offset: 0x00067288
		public ImageReference GetImageReference(FieldDef field)
		{
			if (field.DeclaringType.IsEnum && !field.IsSpecialName)
			{
				switch (field.Access)
				{
				case FieldAttributes.PrivateScope:
					return DsImages.EnumerationItemSealed;
				case FieldAttributes.Private:
					return DsImages.EnumerationItemPrivate;
				case FieldAttributes.FamANDAssem:
				case FieldAttributes.Assembly:
					return DsImages.EnumerationItemInternal;
				case FieldAttributes.Family:
					return DsImages.EnumerationItemProtected;
				case FieldAttributes.FamORAssem:
					return DsImages.EnumerationItemShortcut;
				default:
					return DsImages.EnumerationItemPublic;
				}
			}
			else if (field.IsLiteral || (field.IsInitOnly && DotNetImageService.IsDecimalConstant(field)))
			{
				switch (field.Access)
				{
				case FieldAttributes.PrivateScope:
					return DsImages.ConstantSealed;
				case FieldAttributes.Private:
					return DsImages.ConstantPrivate;
				case FieldAttributes.FamANDAssem:
				case FieldAttributes.Assembly:
					return DsImages.ConstantInternal;
				case FieldAttributes.Family:
					return DsImages.ConstantProtected;
				case FieldAttributes.FamORAssem:
					return DsImages.ConstantShortcut;
				default:
					return DsImages.ConstantPublic;
				}
			}
			else
			{
				switch (field.Access)
				{
				case FieldAttributes.PrivateScope:
					return DsImages.FieldSealed;
				case FieldAttributes.Private:
					return DsImages.FieldPrivate;
				case FieldAttributes.FamANDAssem:
				case FieldAttributes.Assembly:
					return DsImages.FieldInternal;
				case FieldAttributes.Family:
					return DsImages.FieldProtected;
				case FieldAttributes.FamORAssem:
					return DsImages.FieldShortcut;
				default:
					return DsImages.FieldPublic;
				}
			}
		}

		// Token: 0x06001ABC RID: 6844 RVA: 0x000691A8 File Offset: 0x000673A8
		private static bool IsSystemDecimal(TypeSig ts)
		{
			return ts != null && ts.DefinitionAssembly.IsCorLib() && ts.FullName == "System.Decimal";
		}

		// Token: 0x06001ABD RID: 6845 RVA: 0x000691CC File Offset: 0x000673CC
		private static bool IsDecimalConstant(FieldDef field)
		{
			return DotNetImageService.IsSystemDecimal(field.FieldType) && field.CustomAttributes.IsDefined("System.Runtime.CompilerServices.DecimalConstantAttribute");
		}

		// Token: 0x06001ABE RID: 6846 RVA: 0x000691F0 File Offset: 0x000673F0
		public ImageReference GetImageReference(MethodDef method)
		{
			if (method.IsSpecialName && method.Name.StartsWith("op_", StringComparison.Ordinal))
			{
				switch (method.Access)
				{
				case MethodAttributes.PrivateScope:
					return DsImages.OperatorSealed;
				case MethodAttributes.Private:
					return DsImages.OperatorPrivate;
				case MethodAttributes.FamANDAssem:
				case MethodAttributes.Assembly:
					return DsImages.OperatorInternal;
				case MethodAttributes.Family:
					return DsImages.OperatorProtected;
				case MethodAttributes.FamORAssem:
					return DsImages.OperatorShortcut;
				default:
					return DsImages.OperatorPublic;
				}
			}
			else
			{
				if (method.IsStatic && method.CustomAttributes.IsDefined("System.Runtime.CompilerServices.ExtensionAttribute"))
				{
					return DsImages.ExtensionMethod;
				}
				switch (method.Access)
				{
				case MethodAttributes.PrivateScope:
					return DsImages.MethodSealed;
				case MethodAttributes.Private:
					return DsImages.MethodPrivate;
				case MethodAttributes.FamANDAssem:
				case MethodAttributes.Assembly:
					return DsImages.MethodInternal;
				case MethodAttributes.Family:
					return DsImages.MethodProtected;
				case MethodAttributes.FamORAssem:
					return DsImages.MethodShortcut;
				default:
					return DsImages.MethodPublic;
				}
			}
		}

		// Token: 0x06001ABF RID: 6847 RVA: 0x000692D4 File Offset: 0x000674D4
		public ImageReference GetImageReference(EventDef @event)
		{
			MethodDef method = @event.AddMethod ?? @event.RemoveMethod;
			if (method == null)
			{
				return DsImages.EventPublic;
			}
			switch (method.Access)
			{
			case MethodAttributes.PrivateScope:
				return DsImages.EventSealed;
			case MethodAttributes.Private:
				return DsImages.EventPrivate;
			case MethodAttributes.FamANDAssem:
			case MethodAttributes.Assembly:
				return DsImages.EventInternal;
			case MethodAttributes.Family:
				return DsImages.EventProtected;
			case MethodAttributes.FamORAssem:
				return DsImages.EventShortcut;
			default:
				return DsImages.EventPublic;
			}
		}

		// Token: 0x06001AC0 RID: 6848 RVA: 0x00069348 File Offset: 0x00067548
		public ImageReference GetImageReference(PropertyDef property)
		{
			MethodDef method = property.GetMethod ?? property.SetMethod;
			if (method == null)
			{
				return DsImages.Property;
			}
			switch (method.Access)
			{
			case MethodAttributes.PrivateScope:
				return DsImages.PropertySealed;
			case MethodAttributes.Private:
				return DsImages.PropertyPrivate;
			case MethodAttributes.FamANDAssem:
			case MethodAttributes.Assembly:
				return DsImages.PropertyInternal;
			case MethodAttributes.Family:
				return DsImages.PropertyProtected;
			case MethodAttributes.FamORAssem:
				return DsImages.PropertyShortcut;
			default:
				return DsImages.Property;
			}
		}

		// Token: 0x06001AC1 RID: 6849 RVA: 0x000693BB File Offset: 0x000675BB
		public ImageReference GetImageReferenceModuleRef()
		{
			return DsImages.Reference;
		}

		// Token: 0x06001AC2 RID: 6850 RVA: 0x000693C2 File Offset: 0x000675C2
		public ImageReference GetImageReference(AssemblyDef assembly)
		{
			ModuleDef manifestModule = assembly.ManifestModule;
			return this.GetImageReference((manifestModule != null) ? manifestModule.Characteristics : Characteristics.Dll);
		}

		// Token: 0x06001AC3 RID: 6851 RVA: 0x000693E0 File Offset: 0x000675E0
		public ImageReference GetImageReferenceAssemblyRef()
		{
			return DsImages.Reference;
		}

		// Token: 0x06001AC4 RID: 6852 RVA: 0x000693E7 File Offset: 0x000675E7
		public ImageReference GetImageReferenceGenericParameter()
		{
			return DsImages.Type;
		}

		// Token: 0x06001AC5 RID: 6853 RVA: 0x000693EE File Offset: 0x000675EE
		public ImageReference GetImageReferenceLocal()
		{
			return DsImages.LocalVariable;
		}

		// Token: 0x06001AC6 RID: 6854 RVA: 0x000693F5 File Offset: 0x000675F5
		public ImageReference GetImageReferenceParameter()
		{
			return DsImages.LocalVariable;
		}

		// Token: 0x06001AC7 RID: 6855 RVA: 0x000693FC File Offset: 0x000675FC
		public ImageReference GetImageReferenceType()
		{
			return DsImages.ClassPublic;
		}

		// Token: 0x06001AC8 RID: 6856 RVA: 0x00069403 File Offset: 0x00067603
		public ImageReference GetImageReferenceMethod()
		{
			return DsImages.MethodPublic;
		}

		// Token: 0x06001AC9 RID: 6857 RVA: 0x0006940A File Offset: 0x0006760A
		public ImageReference GetImageReferenceField()
		{
			return DsImages.FieldPublic;
		}

		// Token: 0x06001ACA RID: 6858 RVA: 0x00069411 File Offset: 0x00067611
		private ImageReference GetImageReference(Characteristics ch)
		{
			if ((ch & Characteristics.Dll) != ~(Characteristics.RelocsStripped | Characteristics.ExecutableImage | Characteristics.LineNumsStripped | Characteristics.LocalSymsStripped | Characteristics.AggressiveWsTrim | Characteristics.LargeAddressAware | Characteristics.Reserved1 | Characteristics.BytesReversedLo | Characteristics.Bit32Machine | Characteristics.DebugStripped | Characteristics.RemovableRunFromSwap | Characteristics.NetRunFromSwap | Characteristics.System | Characteristics.Dll | Characteristics.UpSystemOnly | Characteristics.BytesReversedHi))
			{
				return DsImages.Assembly;
			}
			return DsImages.AssemblyExe;
		}

		// Token: 0x04000A08 RID: 2568
		private static readonly UTF8String stringMicrosoftVisualBasicCompilerServices = new UTF8String("Microsoft.VisualBasic.CompilerServices");

		// Token: 0x04000A09 RID: 2569
		private static readonly UTF8String stringStandardModuleAttribute = new UTF8String("StandardModuleAttribute");
	}
}
