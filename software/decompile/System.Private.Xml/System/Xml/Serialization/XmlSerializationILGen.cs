using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using System.Xml.Extensions;

namespace System.Xml.Serialization
{
	// Token: 0x02000631 RID: 1585
	internal class XmlSerializationILGen
	{
		// Token: 0x060040C8 RID: 16584 RVA: 0x001B4488 File Offset: 0x001B3088
		internal XmlSerializationILGen(TypeScope[] scopes, string access, string className)
		{
			this._scopes = scopes;
			if (scopes.Length != 0)
			{
				this._stringTypeDesc = scopes[0].GetTypeDesc(typeof(string));
				this._qnameTypeDesc = scopes[0].GetTypeDesc(typeof(XmlQualifiedName));
			}
			this._raCodeGen = new ReflectionAwareILGen();
			this._className = className;
			this._typeAttributes = TypeAttributes.Public;
		}

		// Token: 0x17001010 RID: 4112
		// (get) Token: 0x060040C9 RID: 16585 RVA: 0x001B4526 File Offset: 0x001B3126
		// (set) Token: 0x060040CA RID: 16586 RVA: 0x001B452E File Offset: 0x001B312E
		internal int NextMethodNumber
		{
			get
			{
				return this._nextMethodNumber;
			}
			set
			{
				this._nextMethodNumber = value;
			}
		}

		// Token: 0x17001011 RID: 4113
		// (get) Token: 0x060040CB RID: 16587 RVA: 0x001B4537 File Offset: 0x001B3137
		internal ReflectionAwareILGen RaCodeGen
		{
			get
			{
				return this._raCodeGen;
			}
		}

		// Token: 0x17001012 RID: 4114
		// (get) Token: 0x060040CC RID: 16588 RVA: 0x001B453F File Offset: 0x001B313F
		internal TypeDesc StringTypeDesc
		{
			get
			{
				return this._stringTypeDesc;
			}
		}

		// Token: 0x17001013 RID: 4115
		// (get) Token: 0x060040CD RID: 16589 RVA: 0x001B4547 File Offset: 0x001B3147
		internal TypeDesc QnameTypeDesc
		{
			get
			{
				return this._qnameTypeDesc;
			}
		}

		// Token: 0x17001014 RID: 4116
		// (get) Token: 0x060040CE RID: 16590 RVA: 0x001B454F File Offset: 0x001B314F
		internal string ClassName
		{
			get
			{
				return this._className;
			}
		}

		// Token: 0x17001015 RID: 4117
		// (get) Token: 0x060040CF RID: 16591 RVA: 0x001B4557 File Offset: 0x001B3157
		internal TypeScope[] Scopes
		{
			get
			{
				return this._scopes;
			}
		}

		// Token: 0x17001016 RID: 4118
		// (get) Token: 0x060040D0 RID: 16592 RVA: 0x001B455F File Offset: 0x001B315F
		internal Dictionary<TypeMapping, string> MethodNames
		{
			get
			{
				return this._methodNames;
			}
		}

		// Token: 0x17001017 RID: 4119
		// (get) Token: 0x060040D1 RID: 16593 RVA: 0x001B4567 File Offset: 0x001B3167
		internal HashSet<TypeMapping> GeneratedMethods
		{
			get
			{
				return this._generatedMethods;
			}
		}

		// Token: 0x17001018 RID: 4120
		// (get) Token: 0x060040D2 RID: 16594 RVA: 0x001B456F File Offset: 0x001B316F
		// (set) Token: 0x060040D3 RID: 16595 RVA: 0x001B4577 File Offset: 0x001B3177
		internal ModuleBuilder ModuleBuilder
		{
			get
			{
				return this._moduleBuilder;
			}
			set
			{
				this._moduleBuilder = value;
			}
		}

		// Token: 0x17001019 RID: 4121
		// (get) Token: 0x060040D4 RID: 16596 RVA: 0x001B4580 File Offset: 0x001B3180
		internal TypeAttributes TypeAttributes
		{
			get
			{
				return this._typeAttributes;
			}
		}

		// Token: 0x060040D5 RID: 16597 RVA: 0x001B4588 File Offset: 0x001B3188
		internal static Regex NewRegex(string pattern)
		{
			Dictionary<string, Regex> obj = XmlSerializationILGen.s_regexs;
			Regex regex;
			lock (obj)
			{
				if (!XmlSerializationILGen.s_regexs.TryGetValue(pattern, out regex))
				{
					regex = new Regex(pattern);
					XmlSerializationILGen.s_regexs.Add(pattern, regex);
				}
			}
			return regex;
		}

		// Token: 0x060040D6 RID: 16598 RVA: 0x001B45E4 File Offset: 0x001B31E4
		internal MethodBuilder EnsureMethodBuilder(TypeBuilder typeBuilder, string methodName, MethodAttributes attributes, Type returnType, Type[] parameterTypes)
		{
			MethodBuilderInfo methodBuilderInfo;
			if (!this._methodBuilders.TryGetValue(methodName, out methodBuilderInfo))
			{
				MethodBuilder methodBuilder = typeBuilder.DefineMethod(methodName, attributes, returnType, parameterTypes);
				methodBuilderInfo = new MethodBuilderInfo(methodBuilder, parameterTypes);
				this._methodBuilders.Add(methodName, methodBuilderInfo);
			}
			return methodBuilderInfo.MethodBuilder;
		}

		// Token: 0x060040D7 RID: 16599 RVA: 0x001B462A File Offset: 0x001B322A
		internal MethodBuilderInfo GetMethodBuilder(string methodName)
		{
			return this._methodBuilders[methodName];
		}

		// Token: 0x060040D8 RID: 16600 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal virtual void GenerateMethod(TypeMapping mapping)
		{
		}

		// Token: 0x060040D9 RID: 16601 RVA: 0x001B4638 File Offset: 0x001B3238
		internal void GenerateReferencedMethods()
		{
			while (this._references > 0)
			{
				TypeMapping[] referencedMethods = this._referencedMethods;
				int num = this._references - 1;
				this._references = num;
				TypeMapping mapping = referencedMethods[num];
				this.GenerateMethod(mapping);
			}
		}

		// Token: 0x060040DA RID: 16602 RVA: 0x001B4670 File Offset: 0x001B3270
		internal string ReferenceMapping(TypeMapping mapping)
		{
			if (!this._generatedMethods.Contains(mapping))
			{
				this._referencedMethods = this.EnsureArrayIndex(this._referencedMethods, this._references);
				TypeMapping[] referencedMethods = this._referencedMethods;
				int references = this._references;
				this._references = references + 1;
				referencedMethods[references] = mapping;
			}
			string result;
			this._methodNames.TryGetValue(mapping, out result);
			return result;
		}

		// Token: 0x060040DB RID: 16603 RVA: 0x001B3648 File Offset: 0x001B2248
		private TypeMapping[] EnsureArrayIndex(TypeMapping[] a, int index)
		{
			if (a == null)
			{
				return new TypeMapping[32];
			}
			if (index < a.Length)
			{
				return a;
			}
			TypeMapping[] array = new TypeMapping[a.Length + 32];
			Array.Copy(a, array, index);
			return array;
		}

		// Token: 0x060040DC RID: 16604 RVA: 0x001B46CC File Offset: 0x001B32CC
		[return: NotNullIfNotNull("value")]
		internal string GetCSharpString(string value)
		{
			return ReflectionAwareILGen.GetCSharpString(value);
		}

		// Token: 0x060040DD RID: 16605 RVA: 0x001B46D4 File Offset: 0x001B32D4
		internal FieldBuilder GenerateHashtableGetBegin(string privateName, string publicName, TypeBuilder serializerContractTypeBuilder)
		{
			FieldBuilder fieldBuilder = serializerContractTypeBuilder.DefineField(privateName, typeof(Hashtable), FieldAttributes.Private);
			this.ilg = new CodeGenerator(serializerContractTypeBuilder);
			PropertyBuilder propertyBuilder = serializerContractTypeBuilder.DefineProperty(publicName, PropertyAttributes.None, CallingConventions.HasThis, typeof(Hashtable), null, null, null, null, null);
			this.ilg.BeginMethod(typeof(Hashtable), "get_" + publicName, Array.Empty<Type>(), Array.Empty<string>(), CodeGenerator.PublicOverrideMethodAttributes | MethodAttributes.SpecialName);
			propertyBuilder.SetGetMethod(this.ilg.MethodBuilder);
			this.ilg.Ldarg(0);
			this.ilg.LoadMember(fieldBuilder);
			this.ilg.Load(null);
			this.ilg.If(Cmp.EqualTo);
			ConstructorInfo constructor = typeof(Hashtable).GetConstructor(CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			LocalBuilder local = this.ilg.DeclareLocal(typeof(Hashtable), "_tmp");
			this.ilg.New(constructor);
			this.ilg.Stloc(local);
			return fieldBuilder;
		}

		// Token: 0x060040DE RID: 16606 RVA: 0x001B47E0 File Offset: 0x001B33E0
		internal void GenerateHashtableGetEnd(FieldBuilder fieldBuilder)
		{
			this.ilg.Ldarg(0);
			this.ilg.LoadMember(fieldBuilder);
			this.ilg.Load(null);
			this.ilg.If(Cmp.EqualTo);
			this.ilg.Ldarg(0);
			this.ilg.Ldloc(typeof(Hashtable), "_tmp");
			this.ilg.StoreMember(fieldBuilder);
			this.ilg.EndIf();
			this.ilg.EndIf();
			this.ilg.Ldarg(0);
			this.ilg.LoadMember(fieldBuilder);
			this.ilg.GotoMethodEnd();
			this.ilg.EndMethod();
		}

		// Token: 0x060040DF RID: 16607 RVA: 0x001B4898 File Offset: 0x001B3498
		internal FieldBuilder GeneratePublicMethods(string privateName, string publicName, string[] methods, XmlMapping[] xmlMappings, TypeBuilder serializerContractTypeBuilder)
		{
			FieldBuilder fieldBuilder = this.GenerateHashtableGetBegin(privateName, publicName, serializerContractTypeBuilder);
			if (methods != null && methods.Length != 0 && xmlMappings != null && xmlMappings.Length == methods.Length)
			{
				MethodInfo method = typeof(Hashtable).GetMethod("set_Item", new Type[]
				{
					typeof(object),
					typeof(object)
				});
				for (int i = 0; i < methods.Length; i++)
				{
					if (methods[i] != null)
					{
						this.ilg.Ldloc(typeof(Hashtable), "_tmp");
						this.ilg.Ldstr(this.GetCSharpString(xmlMappings[i].Key));
						this.ilg.Ldstr(this.GetCSharpString(methods[i]));
						this.ilg.Call(method);
					}
				}
			}
			this.GenerateHashtableGetEnd(fieldBuilder);
			return fieldBuilder;
		}

		// Token: 0x060040E0 RID: 16608 RVA: 0x001B4974 File Offset: 0x001B3574
		internal void GenerateSupportedTypes(Type[] types, TypeBuilder serializerContractTypeBuilder)
		{
			this.ilg = new CodeGenerator(serializerContractTypeBuilder);
			this.ilg.BeginMethod(typeof(bool), "CanSerialize", new Type[]
			{
				typeof(Type)
			}, new string[]
			{
				"type"
			}, CodeGenerator.PublicOverrideMethodAttributes);
			HashSet<Type> hashSet = new HashSet<Type>();
			foreach (Type type in types)
			{
				if (!(type == null) && (type.IsPublic || type.IsNestedPublic) && hashSet.Add(type) && !type.IsGenericType && !type.ContainsGenericParameters)
				{
					this.ilg.Ldarg("type");
					this.ilg.Ldc(type);
					this.ilg.If(Cmp.EqualTo);
					this.ilg.Ldc(true);
					this.ilg.GotoMethodEnd();
					this.ilg.EndIf();
				}
			}
			this.ilg.Ldc(false);
			this.ilg.GotoMethodEnd();
			this.ilg.EndMethod();
		}

		// Token: 0x060040E1 RID: 16609 RVA: 0x001B4A8C File Offset: 0x001B368C
		internal string GenerateBaseSerializer(string baseSerializer, string readerClass, string writerClass, CodeIdentifiers classes)
		{
			baseSerializer = CodeIdentifier.MakeValid(baseSerializer);
			baseSerializer = classes.AddUnique(baseSerializer, baseSerializer);
			TypeBuilder typeBuilder = CodeGenerator.CreateTypeBuilder(this._moduleBuilder, CodeIdentifier.GetCSharpName(baseSerializer), TypeAttributes.Public | TypeAttributes.Abstract | TypeAttributes.BeforeFieldInit, typeof(XmlSerializer), Array.Empty<Type>());
			ConstructorInfo constructor = this.CreatedTypes[readerClass].GetConstructor(CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			this.ilg = new CodeGenerator(typeBuilder);
			this.ilg.BeginMethod(typeof(XmlSerializationReader), "CreateReader", Array.Empty<Type>(), Array.Empty<string>(), CodeGenerator.ProtectedOverrideMethodAttributes);
			this.ilg.New(constructor);
			this.ilg.EndMethod();
			ConstructorInfo constructor2 = this.CreatedTypes[writerClass].GetConstructor(CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			this.ilg.BeginMethod(typeof(XmlSerializationWriter), "CreateWriter", Array.Empty<Type>(), Array.Empty<string>(), CodeGenerator.ProtectedOverrideMethodAttributes);
			this.ilg.New(constructor2);
			this.ilg.EndMethod();
			typeBuilder.DefineDefaultConstructor(MethodAttributes.Family | MethodAttributes.HideBySig | MethodAttributes.SpecialName | MethodAttributes.RTSpecialName);
			Type type = typeBuilder.CreateTypeInfo().AsType();
			this.CreatedTypes.Add(type.Name, type);
			return baseSerializer;
		}

		// Token: 0x060040E2 RID: 16610 RVA: 0x001B4BC4 File Offset: 0x001B37C4
		internal string GenerateTypedSerializer(string readMethod, string writeMethod, XmlMapping mapping, CodeIdentifiers classes, string baseSerializer, string readerClass, string writerClass)
		{
			string text = CodeIdentifier.MakeValid(Accessor.UnescapeName(mapping.Accessor.Mapping.TypeDesc.Name));
			text = classes.AddUnique(text + "Serializer", mapping);
			TypeBuilder typeBuilder = CodeGenerator.CreateTypeBuilder(this._moduleBuilder, CodeIdentifier.GetCSharpName(text), TypeAttributes.Public | TypeAttributes.Sealed | TypeAttributes.BeforeFieldInit, this.CreatedTypes[baseSerializer], Array.Empty<Type>());
			this.ilg = new CodeGenerator(typeBuilder);
			this.ilg.BeginMethod(typeof(bool), "CanDeserialize", new Type[]
			{
				typeof(XmlReader)
			}, new string[]
			{
				"xmlReader"
			}, CodeGenerator.PublicOverrideMethodAttributes);
			if (mapping.Accessor.Any)
			{
				this.ilg.Ldc(true);
				this.ilg.Stloc(this.ilg.ReturnLocal);
				this.ilg.Br(this.ilg.ReturnLabel);
			}
			else
			{
				MethodInfo method = typeof(XmlReader).GetMethod("IsStartElement", CodeGenerator.InstanceBindingFlags, new Type[]
				{
					typeof(string),
					typeof(string)
				});
				this.ilg.Ldarg(this.ilg.GetArg("xmlReader"));
				this.ilg.Ldstr(this.GetCSharpString(mapping.Accessor.Name));
				this.ilg.Ldstr(this.GetCSharpString(mapping.Accessor.Namespace));
				this.ilg.Call(method);
				this.ilg.Stloc(this.ilg.ReturnLocal);
				this.ilg.Br(this.ilg.ReturnLabel);
			}
			this.ilg.MarkLabel(this.ilg.ReturnLabel);
			this.ilg.Ldloc(this.ilg.ReturnLocal);
			this.ilg.EndMethod();
			if (writeMethod != null)
			{
				this.ilg = new CodeGenerator(typeBuilder);
				this.ilg.BeginMethod(typeof(void), "Serialize", new Type[]
				{
					typeof(object),
					typeof(XmlSerializationWriter)
				}, new string[]
				{
					"objectToSerialize",
					"writer"
				}, CodeGenerator.ProtectedOverrideMethodAttributes);
				MethodInfo method2 = this.CreatedTypes[writerClass].GetMethod(writeMethod, CodeGenerator.InstanceBindingFlags, new Type[]
				{
					(mapping is XmlMembersMapping) ? typeof(object[]) : typeof(object)
				});
				this.ilg.Ldarg("writer");
				this.ilg.Castclass(this.CreatedTypes[writerClass]);
				this.ilg.Ldarg("objectToSerialize");
				if (mapping is XmlMembersMapping)
				{
					this.ilg.ConvertValue(typeof(object), typeof(object[]));
				}
				this.ilg.Call(method2);
				this.ilg.EndMethod();
			}
			if (readMethod != null)
			{
				this.ilg = new CodeGenerator(typeBuilder);
				this.ilg.BeginMethod(typeof(object), "Deserialize", new Type[]
				{
					typeof(XmlSerializationReader)
				}, new string[]
				{
					"reader"
				}, CodeGenerator.ProtectedOverrideMethodAttributes);
				MethodInfo method3 = this.CreatedTypes[readerClass].GetMethod(readMethod, CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				this.ilg.Ldarg("reader");
				this.ilg.Castclass(this.CreatedTypes[readerClass]);
				this.ilg.Call(method3);
				this.ilg.EndMethod();
			}
			typeBuilder.DefineDefaultConstructor(CodeGenerator.PublicMethodAttributes);
			Type type = typeBuilder.CreateTypeInfo().AsType();
			this.CreatedTypes.Add(type.Name, type);
			return type.Name;
		}

		// Token: 0x060040E3 RID: 16611 RVA: 0x001B4FC4 File Offset: 0x001B3BC4
		private FieldBuilder GenerateTypedSerializers(Dictionary<string, string> serializers, TypeBuilder serializerContractTypeBuilder)
		{
			string privateName = "typedSerializers";
			FieldBuilder fieldBuilder = this.GenerateHashtableGetBegin(privateName, "TypedSerializers", serializerContractTypeBuilder);
			MethodInfo method = typeof(Hashtable).GetMethod("Add", CodeGenerator.InstanceBindingFlags, new Type[]
			{
				typeof(object),
				typeof(object)
			});
			foreach (string text in serializers.Keys)
			{
				ConstructorInfo constructor = this.CreatedTypes[serializers[text]].GetConstructor(CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				this.ilg.Ldloc(typeof(Hashtable), "_tmp");
				this.ilg.Ldstr(this.GetCSharpString(text));
				this.ilg.New(constructor);
				this.ilg.Call(method);
			}
			this.GenerateHashtableGetEnd(fieldBuilder);
			return fieldBuilder;
		}

		// Token: 0x060040E4 RID: 16612 RVA: 0x001B50D4 File Offset: 0x001B3CD4
		private void GenerateGetSerializer(Dictionary<string, string> serializers, XmlMapping[] xmlMappings, TypeBuilder serializerContractTypeBuilder)
		{
			this.ilg = new CodeGenerator(serializerContractTypeBuilder);
			this.ilg.BeginMethod(typeof(XmlSerializer), "GetSerializer", new Type[]
			{
				typeof(Type)
			}, new string[]
			{
				"type"
			}, CodeGenerator.PublicOverrideMethodAttributes);
			for (int i = 0; i < xmlMappings.Length; i++)
			{
				if (xmlMappings[i] is XmlTypeMapping)
				{
					Type type = xmlMappings[i].Accessor.Mapping.TypeDesc.Type;
					if (!(type == null) && (type.IsPublic || type.IsNestedPublic) && !type.IsGenericType && !type.ContainsGenericParameters)
					{
						this.ilg.Ldarg("type");
						this.ilg.Ldc(type);
						this.ilg.If(Cmp.EqualTo);
						ConstructorInfo constructor = this.CreatedTypes[serializers[xmlMappings[i].Key]].GetConstructor(CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
						this.ilg.New(constructor);
						this.ilg.Stloc(this.ilg.ReturnLocal);
						this.ilg.Br(this.ilg.ReturnLabel);
						this.ilg.EndIf();
					}
				}
			}
			this.ilg.Load(null);
			this.ilg.Stloc(this.ilg.ReturnLocal);
			this.ilg.Br(this.ilg.ReturnLabel);
			this.ilg.MarkLabel(this.ilg.ReturnLabel);
			this.ilg.Ldloc(this.ilg.ReturnLocal);
			this.ilg.EndMethod();
		}

		// Token: 0x060040E5 RID: 16613 RVA: 0x001B52A0 File Offset: 0x001B3EA0
		internal void GenerateSerializerContract(string className, XmlMapping[] xmlMappings, Type[] types, string readerType, string[] readMethods, string writerType, string[] writerMethods, Dictionary<string, string> serializers)
		{
			TypeBuilder typeBuilder = CodeGenerator.CreateTypeBuilder(this._moduleBuilder, "XmlSerializerContract", TypeAttributes.Public | TypeAttributes.BeforeFieldInit, typeof(XmlSerializerImplementation), Array.Empty<Type>());
			this.ilg = new CodeGenerator(typeBuilder);
			PropertyBuilder propertyBuilder = typeBuilder.DefineProperty("Reader", PropertyAttributes.None, typeof(XmlSerializationReader), null, null, null, null, null);
			this.ilg.BeginMethod(typeof(XmlSerializationReader), "get_Reader", Array.Empty<Type>(), Array.Empty<string>(), CodeGenerator.PublicOverrideMethodAttributes | MethodAttributes.SpecialName);
			propertyBuilder.SetGetMethod(this.ilg.MethodBuilder);
			ConstructorInfo constructor = this.CreatedTypes[readerType].GetConstructor(CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			this.ilg.New(constructor);
			this.ilg.EndMethod();
			this.ilg = new CodeGenerator(typeBuilder);
			propertyBuilder = typeBuilder.DefineProperty("Writer", PropertyAttributes.None, typeof(XmlSerializationWriter), null, null, null, null, null);
			this.ilg.BeginMethod(typeof(XmlSerializationWriter), "get_Writer", Array.Empty<Type>(), Array.Empty<string>(), CodeGenerator.PublicOverrideMethodAttributes | MethodAttributes.SpecialName);
			propertyBuilder.SetGetMethod(this.ilg.MethodBuilder);
			constructor = this.CreatedTypes[writerType].GetConstructor(CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			this.ilg.New(constructor);
			this.ilg.EndMethod();
			FieldBuilder memberInfo = this.GeneratePublicMethods("readMethods", "ReadMethods", readMethods, xmlMappings, typeBuilder);
			FieldBuilder memberInfo2 = this.GeneratePublicMethods("writeMethods", "WriteMethods", writerMethods, xmlMappings, typeBuilder);
			FieldBuilder memberInfo3 = this.GenerateTypedSerializers(serializers, typeBuilder);
			this.GenerateSupportedTypes(types, typeBuilder);
			this.GenerateGetSerializer(serializers, xmlMappings, typeBuilder);
			ConstructorInfo constructor2 = typeof(XmlSerializerImplementation).GetConstructor(CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			this.ilg = new CodeGenerator(typeBuilder);
			this.ilg.BeginMethod(typeof(void), ".ctor", Array.Empty<Type>(), Array.Empty<string>(), CodeGenerator.PublicMethodAttributes | MethodAttributes.RTSpecialName | MethodAttributes.SpecialName);
			this.ilg.Ldarg(0);
			this.ilg.Load(null);
			this.ilg.StoreMember(memberInfo);
			this.ilg.Ldarg(0);
			this.ilg.Load(null);
			this.ilg.StoreMember(memberInfo2);
			this.ilg.Ldarg(0);
			this.ilg.Load(null);
			this.ilg.StoreMember(memberInfo3);
			this.ilg.Ldarg(0);
			this.ilg.Call(constructor2);
			this.ilg.EndMethod();
			Type type = typeBuilder.CreateTypeInfo().AsType();
			this.CreatedTypes.Add(type.Name, type);
		}

		// Token: 0x060040E6 RID: 16614 RVA: 0x001B4464 File Offset: 0x001B3064
		internal static bool IsWildcard(SpecialMapping mapping)
		{
			if (mapping is SerializableMapping)
			{
				return ((SerializableMapping)mapping).IsAny;
			}
			return mapping.TypeDesc.CanBeElementValue;
		}

		// Token: 0x060040E7 RID: 16615 RVA: 0x001B5564 File Offset: 0x001B4164
		internal void ILGenLoad(string source)
		{
			this.ILGenLoad(source, null);
		}

		// Token: 0x060040E8 RID: 16616 RVA: 0x001B5570 File Offset: 0x001B4170
		internal void ILGenLoad(string source, Type type)
		{
			if (source.StartsWith("o.@", StringComparison.Ordinal))
			{
				MemberInfo memberInfo = this.memberInfos[source.Substring(3)];
				this.ilg.LoadMember(this.ilg.GetVariable("o"), memberInfo);
				if (type != null)
				{
					Type source2 = (memberInfo is FieldInfo) ? ((FieldInfo)memberInfo).FieldType : ((PropertyInfo)memberInfo).PropertyType;
					this.ilg.ConvertValue(source2, type);
					return;
				}
			}
			else
			{
				SourceInfo sourceInfo = new SourceInfo(source, null, null, null, this.ilg);
				sourceInfo.Load(type);
			}
		}

		// Token: 0x040022D4 RID: 8916
		private int _nextMethodNumber;

		// Token: 0x040022D5 RID: 8917
		private readonly Dictionary<TypeMapping, string> _methodNames = new Dictionary<TypeMapping, string>();

		// Token: 0x040022D6 RID: 8918
		private readonly Dictionary<string, MethodBuilderInfo> _methodBuilders = new Dictionary<string, MethodBuilderInfo>();

		// Token: 0x040022D7 RID: 8919
		internal Dictionary<string, Type> CreatedTypes = new Dictionary<string, Type>();

		// Token: 0x040022D8 RID: 8920
		internal Dictionary<string, MemberInfo> memberInfos = new Dictionary<string, MemberInfo>();

		// Token: 0x040022D9 RID: 8921
		private readonly ReflectionAwareILGen _raCodeGen;

		// Token: 0x040022DA RID: 8922
		private readonly TypeScope[] _scopes;

		// Token: 0x040022DB RID: 8923
		private readonly TypeDesc _stringTypeDesc;

		// Token: 0x040022DC RID: 8924
		private readonly TypeDesc _qnameTypeDesc;

		// Token: 0x040022DD RID: 8925
		private readonly string _className;

		// Token: 0x040022DE RID: 8926
		private TypeMapping[] _referencedMethods;

		// Token: 0x040022DF RID: 8927
		private int _references;

		// Token: 0x040022E0 RID: 8928
		private readonly HashSet<TypeMapping> _generatedMethods = new HashSet<TypeMapping>();

		// Token: 0x040022E1 RID: 8929
		private ModuleBuilder _moduleBuilder;

		// Token: 0x040022E2 RID: 8930
		private readonly TypeAttributes _typeAttributes;

		// Token: 0x040022E3 RID: 8931
		protected TypeBuilder typeBuilder;

		// Token: 0x040022E4 RID: 8932
		protected CodeGenerator ilg;

		// Token: 0x040022E5 RID: 8933
		private static readonly Dictionary<string, Regex> s_regexs = new Dictionary<string, Regex>();
	}
}
