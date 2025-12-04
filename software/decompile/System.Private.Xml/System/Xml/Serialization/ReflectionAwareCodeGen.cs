using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using System.Text;

namespace System.Xml.Serialization
{
	// Token: 0x02000642 RID: 1602
	internal class ReflectionAwareCodeGen
	{
		// Token: 0x06004297 RID: 17047 RVA: 0x001CA633 File Offset: 0x001C9233
		internal ReflectionAwareCodeGen(IndentedWriter writer)
		{
			this._writer = writer;
		}

		// Token: 0x06004298 RID: 17048 RVA: 0x001CA644 File Offset: 0x001C9244
		internal void WriteReflectionInit(TypeScope scope)
		{
			foreach (object obj in scope.Types)
			{
				Type type = (Type)obj;
				TypeDesc typeDesc = scope.GetTypeDesc(type);
				if (typeDesc.UseReflection)
				{
					this.WriteTypeInfo(scope, typeDesc, type);
				}
			}
		}

		// Token: 0x06004299 RID: 17049 RVA: 0x001CA6B0 File Offset: 0x001C92B0
		private string WriteTypeInfo(TypeScope scope, TypeDesc typeDesc, Type type)
		{
			this.InitTheFirstTime();
			string csharpName = typeDesc.CSharpName;
			string text = (string)this._reflectionVariables[csharpName];
			if (text != null)
			{
				return text;
			}
			if (type.IsArray)
			{
				text = this.GenerateVariableName("array", typeDesc.CSharpName);
				TypeDesc arrayElementTypeDesc = typeDesc.ArrayElementTypeDesc;
				if (arrayElementTypeDesc.UseReflection)
				{
					string text2 = this.WriteTypeInfo(scope, arrayElementTypeDesc, scope.GetTypeFromTypeDesc(arrayElementTypeDesc));
					this._writer.WriteLine(string.Concat(new string[]
					{
						"static ",
						typeof(Type).FullName,
						" ",
						text,
						" = ",
						text2,
						".MakeArrayType();"
					}));
				}
				else
				{
					string text3 = this.WriteAssemblyInfo(type);
					this._writer.Write(string.Concat(new string[]
					{
						"static ",
						typeof(Type).FullName,
						" ",
						text,
						" = ",
						text3,
						".GetType("
					}));
					this.WriteQuotedCSharpString(type.FullName);
					this._writer.WriteLine(");");
				}
			}
			else
			{
				text = this.GenerateVariableName("type", typeDesc.CSharpName);
				Type underlyingType = Nullable.GetUnderlyingType(type);
				if (underlyingType != null)
				{
					string text4 = this.WriteTypeInfo(scope, scope.GetTypeDesc(underlyingType), underlyingType);
					this._writer.WriteLine(string.Concat(new string[]
					{
						"static ",
						typeof(Type).FullName,
						" ",
						text,
						" = typeof(System.Nullable<>).MakeGenericType(new ",
						typeof(Type).FullName,
						"[] {",
						text4,
						"});"
					}));
				}
				else
				{
					string text5 = this.WriteAssemblyInfo(type);
					this._writer.Write(string.Concat(new string[]
					{
						"static ",
						typeof(Type).FullName,
						" ",
						text,
						" = ",
						text5,
						".GetType("
					}));
					this.WriteQuotedCSharpString(type.FullName);
					this._writer.WriteLine(");");
				}
			}
			this._reflectionVariables.Add(csharpName, text);
			TypeMapping typeMappingFromTypeDesc = scope.GetTypeMappingFromTypeDesc(typeDesc);
			if (typeMappingFromTypeDesc != null)
			{
				this.WriteMappingInfo(typeMappingFromTypeDesc, text, type);
			}
			if (typeDesc.IsCollection || typeDesc.IsEnumerable)
			{
				TypeDesc arrayElementTypeDesc2 = typeDesc.ArrayElementTypeDesc;
				if (arrayElementTypeDesc2.UseReflection)
				{
					this.WriteTypeInfo(scope, arrayElementTypeDesc2, scope.GetTypeFromTypeDesc(arrayElementTypeDesc2));
				}
				this.WriteCollectionInfo(text, typeDesc, type);
			}
			return text;
		}

		// Token: 0x0600429A RID: 17050 RVA: 0x001CA96C File Offset: 0x001C956C
		[MemberNotNull("_reflectionVariables")]
		private void InitTheFirstTime()
		{
			if (this._reflectionVariables == null)
			{
				this._reflectionVariables = new Hashtable();
				this._writer.Write(string.Format(CultureInfo.InvariantCulture, "\r\n    sealed class XSFieldInfo {{\r\n       {3} fieldInfo;\r\n        public XSFieldInfo({2} t, {1} memberName){{\r\n            fieldInfo = t.GetField(memberName);\r\n        }}\r\n        public {0} this[{0} o] {{\r\n            get {{\r\n                return fieldInfo.GetValue(o);\r\n            }}\r\n            set {{\r\n                fieldInfo.SetValue(o, value);\r\n            }}\r\n        }}\r\n\r\n    }}\r\n    sealed class XSPropInfo {{\r\n        {4} propInfo;\r\n        public XSPropInfo({2} t, {1} memberName){{\r\n            propInfo = t.GetProperty(memberName);\r\n        }}\r\n        public {0} this[{0} o] {{\r\n            get {{\r\n                return propInfo.GetValue(o, null);\r\n            }}\r\n            set {{\r\n                propInfo.SetValue(o, value, null);\r\n            }}\r\n        }}\r\n    }}\r\n    sealed class XSArrayInfo {{\r\n        {4} propInfo;\r\n        public XSArrayInfo({4} propInfo){{\r\n            this.propInfo = propInfo;\r\n        }}\r\n        public {0} this[{0} a, int i] {{\r\n            get {{\r\n                return propInfo.GetValue(a, new {0}[]{{i}});\r\n            }}\r\n            set {{\r\n                propInfo.SetValue(a, value, new {0}[]{{i}});\r\n            }}\r\n        }}\r\n    }}\r\n", new object[]
				{
					"object",
					"string",
					typeof(Type).FullName,
					typeof(FieldInfo).FullName,
					typeof(PropertyInfo).FullName
				}));
				this.WriteDefaultIndexerInit(typeof(IList), typeof(Array).FullName, false, false);
			}
		}

		// Token: 0x0600429B RID: 17051 RVA: 0x001CAA18 File Offset: 0x001C9618
		private void WriteMappingInfo(TypeMapping mapping, string typeVariable, Type type)
		{
			string csharpName = mapping.TypeDesc.CSharpName;
			if (mapping is StructMapping)
			{
				StructMapping structMapping = mapping as StructMapping;
				for (int i = 0; i < structMapping.Members.Length; i++)
				{
					MemberMapping memberMapping = structMapping.Members[i];
					string text = this.WriteMemberInfo(type, csharpName, typeVariable, memberMapping.Name);
					if (memberMapping.CheckShouldPersist)
					{
						string memberName = "ShouldSerialize" + memberMapping.Name;
						text = this.WriteMethodInfo(csharpName, typeVariable, memberName, false, Array.Empty<string>());
					}
					if (memberMapping.CheckSpecified != SpecifiedAccessor.None)
					{
						string memberName2 = memberMapping.Name + "Specified";
						text = this.WriteMemberInfo(type, csharpName, typeVariable, memberName2);
					}
					if (memberMapping.ChoiceIdentifier != null)
					{
						string memberName3 = memberMapping.ChoiceIdentifier.MemberName;
						text = this.WriteMemberInfo(type, csharpName, typeVariable, memberName3);
					}
				}
				return;
			}
			if (mapping is EnumMapping)
			{
				FieldInfo[] fields = type.GetFields();
				for (int j = 0; j < fields.Length; j++)
				{
					this.WriteMemberInfo(type, csharpName, typeVariable, fields[j].Name);
				}
			}
		}

		// Token: 0x0600429C RID: 17052 RVA: 0x001CAB24 File Offset: 0x001C9724
		private void WriteCollectionInfo(string typeVariable, TypeDesc typeDesc, Type type)
		{
			string csharpName = CodeIdentifier.GetCSharpName(type);
			string csharpName2 = typeDesc.ArrayElementTypeDesc.CSharpName;
			bool useReflection = typeDesc.ArrayElementTypeDesc.UseReflection;
			if (typeDesc.IsCollection)
			{
				this.WriteDefaultIndexerInit(type, csharpName, typeDesc.UseReflection, useReflection);
			}
			else if (typeDesc.IsEnumerable)
			{
				if (typeDesc.IsGenericInterface)
				{
					this.WriteMethodInfo(csharpName, typeVariable, "System.Collections.Generic.IEnumerable*", true, Array.Empty<string>());
				}
				else if (!typeDesc.IsPrivateImplementation)
				{
					this.WriteMethodInfo(csharpName, typeVariable, "GetEnumerator", true, Array.Empty<string>());
				}
			}
			this.WriteMethodInfo(csharpName, typeVariable, "Add", false, new string[]
			{
				this.GetStringForTypeof(csharpName2, useReflection)
			});
		}

		// Token: 0x0600429D RID: 17053 RVA: 0x001CABCC File Offset: 0x001C97CC
		private string WriteAssemblyInfo(Type type)
		{
			string fullName = type.Assembly.FullName;
			string text = (string)this._reflectionVariables[fullName];
			if (text == null)
			{
				int num = fullName.IndexOf(',');
				string fullName2 = (num > -1) ? fullName.Substring(0, num) : fullName;
				text = this.GenerateVariableName("assembly", fullName2);
				this._writer.Write(string.Concat(new string[]
				{
					"static ",
					typeof(Assembly).FullName,
					" ",
					text,
					" = ResolveDynamicAssembly("
				}));
				this.WriteQuotedCSharpString(DynamicAssemblies.GetName(type.Assembly));
				this._writer.WriteLine(");");
				this._reflectionVariables.Add(fullName, text);
			}
			return text;
		}

		// Token: 0x0600429E RID: 17054 RVA: 0x001CAC98 File Offset: 0x001C9898
		private string WriteMemberInfo(Type type, string escapedName, string typeVariable, string memberName)
		{
			MemberInfo[] member = type.GetMember(memberName);
			for (int i = 0; i < member.Length; i++)
			{
				if (member[i] is PropertyInfo)
				{
					string text = this.GenerateVariableName("prop", memberName);
					this._writer.Write(string.Concat(new string[]
					{
						"static XSPropInfo ",
						text,
						" = new XSPropInfo(",
						typeVariable,
						", "
					}));
					this.WriteQuotedCSharpString(memberName);
					this._writer.WriteLine(");");
					this._reflectionVariables.Add(memberName + ":" + escapedName, text);
					return text;
				}
				if (member[i] is FieldInfo)
				{
					string text2 = this.GenerateVariableName("field", memberName);
					this._writer.Write(string.Concat(new string[]
					{
						"static XSFieldInfo ",
						text2,
						" = new XSFieldInfo(",
						typeVariable,
						", "
					}));
					this.WriteQuotedCSharpString(memberName);
					this._writer.WriteLine(");");
					this._reflectionVariables.Add(memberName + ":" + escapedName, text2);
					return text2;
				}
			}
			throw new InvalidOperationException(SR.Format(SR.XmlSerializerUnsupportedType, member[0]));
		}

		// Token: 0x0600429F RID: 17055 RVA: 0x001CADD8 File Offset: 0x001C99D8
		private string WriteMethodInfo(string escapedName, string typeVariable, string memberName, bool isNonPublic, params string[] paramTypes)
		{
			string text = this.GenerateVariableName("method", memberName);
			this._writer.Write(string.Concat(new string[]
			{
				"static ",
				typeof(MethodInfo).FullName,
				" ",
				text,
				" = ",
				typeVariable,
				".GetMethod("
			}));
			this.WriteQuotedCSharpString(memberName);
			this._writer.Write(", ");
			string fullName = typeof(BindingFlags).FullName;
			this._writer.Write(fullName);
			this._writer.Write(".Public | ");
			this._writer.Write(fullName);
			this._writer.Write(".Instance | ");
			this._writer.Write(fullName);
			this._writer.Write(".Static");
			if (isNonPublic)
			{
				this._writer.Write(" | ");
				this._writer.Write(fullName);
				this._writer.Write(".NonPublic");
			}
			this._writer.Write(", null, ");
			this._writer.Write("new " + typeof(Type).FullName + "[] { ");
			for (int i = 0; i < paramTypes.Length; i++)
			{
				this._writer.Write(paramTypes[i]);
				if (i < paramTypes.Length - 1)
				{
					this._writer.Write(", ");
				}
			}
			this._writer.WriteLine("}, null);");
			this._reflectionVariables.Add(memberName + ":" + escapedName, text);
			return text;
		}

		// Token: 0x060042A0 RID: 17056 RVA: 0x001CAF88 File Offset: 0x001C9B88
		private string WriteDefaultIndexerInit(Type type, string escapedName, bool collectionUseReflection, bool elementUseReflection)
		{
			string text = this.GenerateVariableName("item", escapedName);
			PropertyInfo defaultIndexer = TypeScope.GetDefaultIndexer(type, null);
			this._writer.Write("static XSArrayInfo ");
			this._writer.Write(text);
			this._writer.Write("= new XSArrayInfo(");
			this._writer.Write(this.GetStringForTypeof(CodeIdentifier.GetCSharpName(type), collectionUseReflection));
			this._writer.Write(".GetProperty(");
			this.WriteQuotedCSharpString(defaultIndexer.Name);
			this._writer.Write(",");
			this._writer.Write(this.GetStringForTypeof(CodeIdentifier.GetCSharpName(defaultIndexer.PropertyType), elementUseReflection));
			this._writer.Write(",new ");
			this._writer.Write(typeof(Type[]).FullName);
			this._writer.WriteLine("{typeof(int)}));");
			this._reflectionVariables.Add("0:" + escapedName, text);
			return text;
		}

		// Token: 0x060042A1 RID: 17057 RVA: 0x001CB08A File Offset: 0x001C9C8A
		private string GenerateVariableName(string prefix, string fullName)
		{
			this._nextReflectionVariableNumber++;
			return prefix + this._nextReflectionVariableNumber.ToString() + "_" + CodeIdentifier.MakeValidInternal(fullName.Replace('.', '_'));
		}

		// Token: 0x060042A2 RID: 17058 RVA: 0x001CB0C0 File Offset: 0x001C9CC0
		internal string GetReflectionVariable(string typeFullName, string memberName)
		{
			string key;
			if (memberName == null)
			{
				key = typeFullName;
			}
			else
			{
				key = memberName + ":" + typeFullName;
			}
			return (string)this._reflectionVariables[key];
		}

		// Token: 0x060042A3 RID: 17059 RVA: 0x001CB0F4 File Offset: 0x001C9CF4
		internal string GetStringForMethodInvoke(string obj, string escapedTypeName, string methodName, bool useReflection, params string[] args)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (useReflection)
			{
				stringBuilder.Append(this.GetReflectionVariable(escapedTypeName, methodName));
				stringBuilder.Append(".Invoke(");
				stringBuilder.Append(obj);
				stringBuilder.Append(", new object[] {");
			}
			else
			{
				stringBuilder.Append(obj);
				stringBuilder.Append(".@");
				stringBuilder.Append(methodName);
				stringBuilder.Append('(');
			}
			for (int i = 0; i < args.Length; i++)
			{
				if (i != 0)
				{
					stringBuilder.Append(", ");
				}
				stringBuilder.Append(args[i]);
			}
			if (useReflection)
			{
				stringBuilder.Append("})");
			}
			else
			{
				stringBuilder.Append(')');
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060042A4 RID: 17060 RVA: 0x001CB1AC File Offset: 0x001C9DAC
		internal string GetStringForEnumCompare(EnumMapping mapping, string memberName, bool useReflection)
		{
			if (!useReflection)
			{
				CodeIdentifier.CheckValidIdentifier(memberName);
				return mapping.TypeDesc.CSharpName + ".@" + memberName;
			}
			string stringForEnumMember = this.GetStringForEnumMember(mapping.TypeDesc.CSharpName, memberName, useReflection);
			return this.GetStringForEnumLongValue(stringForEnumMember, useReflection);
		}

		// Token: 0x060042A5 RID: 17061 RVA: 0x001CB1F8 File Offset: 0x001C9DF8
		internal string GetStringForEnumLongValue(string variable, bool useReflection)
		{
			if (useReflection)
			{
				return typeof(Convert).FullName + ".ToInt64(" + variable + ")";
			}
			return string.Concat(new string[]
			{
				"((",
				typeof(long).FullName,
				")",
				variable,
				")"
			});
		}

		// Token: 0x060042A6 RID: 17062 RVA: 0x001CB261 File Offset: 0x001C9E61
		internal string GetStringForTypeof(string typeFullName, bool useReflection)
		{
			if (useReflection)
			{
				return this.GetReflectionVariable(typeFullName, null);
			}
			return "typeof(" + typeFullName + ")";
		}

		// Token: 0x060042A7 RID: 17063 RVA: 0x001CB280 File Offset: 0x001C9E80
		internal string GetStringForMember(string obj, string memberName, TypeDesc typeDesc)
		{
			if (!typeDesc.UseReflection)
			{
				return obj + ".@" + memberName;
			}
			while (typeDesc != null)
			{
				string csharpName = typeDesc.CSharpName;
				string reflectionVariable = this.GetReflectionVariable(csharpName, memberName);
				if (reflectionVariable != null)
				{
					return reflectionVariable + "[" + obj + "]";
				}
				typeDesc = typeDesc.BaseTypeDesc;
				if (typeDesc != null && !typeDesc.UseReflection)
				{
					return string.Concat(new string[]
					{
						"((",
						typeDesc.CSharpName,
						")",
						obj,
						").@",
						memberName
					});
				}
			}
			return "[" + obj + "]";
		}

		// Token: 0x060042A8 RID: 17064 RVA: 0x001CB328 File Offset: 0x001C9F28
		internal string GetStringForEnumMember(string typeFullName, string memberName, bool useReflection)
		{
			if (!useReflection)
			{
				return typeFullName + ".@" + memberName;
			}
			string reflectionVariable = this.GetReflectionVariable(typeFullName, memberName);
			return reflectionVariable + "[null]";
		}

		// Token: 0x060042A9 RID: 17065 RVA: 0x001CB35C File Offset: 0x001C9F5C
		internal string GetStringForArrayMember(string arrayName, string subscript, TypeDesc arrayTypeDesc)
		{
			if (!arrayTypeDesc.UseReflection)
			{
				return arrayName + "[" + subscript + "]";
			}
			string typeFullName = arrayTypeDesc.IsCollection ? arrayTypeDesc.CSharpName : typeof(Array).FullName;
			string reflectionVariable = this.GetReflectionVariable(typeFullName, "0");
			return string.Concat(new string[]
			{
				reflectionVariable,
				"[",
				arrayName,
				", ",
				subscript,
				"]"
			});
		}

		// Token: 0x060042AA RID: 17066 RVA: 0x001CB3E0 File Offset: 0x001C9FE0
		internal string GetStringForMethod(string obj, string typeFullName, string memberName, bool useReflection)
		{
			if (!useReflection)
			{
				return obj + "." + memberName + "(";
			}
			string reflectionVariable = this.GetReflectionVariable(typeFullName, memberName);
			return reflectionVariable + ".Invoke(" + obj + ", new object[]{";
		}

		// Token: 0x060042AB RID: 17067 RVA: 0x001CB41D File Offset: 0x001CA01D
		internal string GetStringForCreateInstance(string escapedTypeName, bool useReflection, bool ctorInaccessible, bool cast)
		{
			return this.GetStringForCreateInstance(escapedTypeName, useReflection, ctorInaccessible, cast, string.Empty);
		}

		// Token: 0x060042AC RID: 17068 RVA: 0x001CB430 File Offset: 0x001CA030
		internal string GetStringForCreateInstance(string escapedTypeName, bool useReflection, bool ctorInaccessible, bool cast, string arg)
		{
			if (!useReflection && !ctorInaccessible)
			{
				return string.Concat(new string[]
				{
					"new ",
					escapedTypeName,
					"(",
					arg,
					")"
				});
			}
			return this.GetStringForCreateInstance(this.GetStringForTypeof(escapedTypeName, useReflection), (cast && !useReflection) ? escapedTypeName : null, ctorInaccessible, arg);
		}

		// Token: 0x060042AD RID: 17069 RVA: 0x001CB48C File Offset: 0x001CA08C
		internal string GetStringForCreateInstance(string type, string cast, bool nonPublic, string arg)
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (cast != null && cast.Length > 0)
			{
				stringBuilder.Append('(');
				stringBuilder.Append(cast);
				stringBuilder.Append(')');
			}
			stringBuilder.Append(typeof(Activator).FullName);
			stringBuilder.Append(".CreateInstance(");
			stringBuilder.Append(type);
			stringBuilder.Append(", ");
			string fullName = typeof(BindingFlags).FullName;
			stringBuilder.Append(fullName);
			stringBuilder.Append(".Instance | ");
			stringBuilder.Append(fullName);
			stringBuilder.Append(".Public | ");
			stringBuilder.Append(fullName);
			stringBuilder.Append(".CreateInstance");
			if (nonPublic)
			{
				stringBuilder.Append(" | ");
				stringBuilder.Append(fullName);
				stringBuilder.Append(".NonPublic");
			}
			if (arg == null || arg.Length == 0)
			{
				stringBuilder.Append(", null, new object[0], null)");
			}
			else
			{
				stringBuilder.Append(", null, new object[] { ");
				stringBuilder.Append(arg);
				stringBuilder.Append(" }, null)");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060042AE RID: 17070 RVA: 0x001CB5AC File Offset: 0x001CA1AC
		internal void WriteLocalDecl(string typeFullName, string variableName, string initValue, bool useReflection)
		{
			if (useReflection)
			{
				typeFullName = "object";
			}
			this._writer.Write(typeFullName);
			this._writer.Write(" ");
			this._writer.Write(variableName);
			if (initValue != null)
			{
				this._writer.Write(" = ");
				if (!useReflection && initValue != "null")
				{
					this._writer.Write("(" + typeFullName + ")");
				}
				this._writer.Write(initValue);
			}
			this._writer.WriteLine(";");
		}

		// Token: 0x060042AF RID: 17071 RVA: 0x001CB648 File Offset: 0x001CA248
		internal void WriteCreateInstance(string escapedName, string source, bool useReflection, bool ctorInaccessible)
		{
			this._writer.Write(useReflection ? "object" : escapedName);
			this._writer.Write(" ");
			this._writer.Write(source);
			this._writer.Write(" = ");
			this._writer.Write(this.GetStringForCreateInstance(escapedName, useReflection, ctorInaccessible, !useReflection && ctorInaccessible));
			this._writer.WriteLine(";");
		}

		// Token: 0x060042B0 RID: 17072 RVA: 0x001CB6C4 File Offset: 0x001CA2C4
		internal void WriteInstanceOf(string source, string escapedTypeName, bool useReflection)
		{
			if (!useReflection)
			{
				this._writer.Write(source);
				this._writer.Write(" is ");
				this._writer.Write(escapedTypeName);
				return;
			}
			this._writer.Write(this.GetReflectionVariable(escapedTypeName, null));
			this._writer.Write(".IsAssignableFrom(");
			this._writer.Write(source);
			this._writer.Write(".GetType())");
		}

		// Token: 0x060042B1 RID: 17073 RVA: 0x001CB73C File Offset: 0x001CA33C
		internal void WriteArrayLocalDecl(string typeName, string variableName, string initValue, TypeDesc arrayTypeDesc)
		{
			if (arrayTypeDesc.UseReflection)
			{
				if (arrayTypeDesc.IsEnumerable)
				{
					typeName = typeof(IEnumerable).FullName;
				}
				else if (arrayTypeDesc.IsCollection)
				{
					typeName = typeof(ICollection).FullName;
				}
				else
				{
					typeName = typeof(Array).FullName;
				}
			}
			this._writer.Write(typeName);
			this._writer.Write(" ");
			this._writer.Write(variableName);
			if (initValue != null)
			{
				this._writer.Write(" = ");
				if (initValue != "null")
				{
					this._writer.Write("(" + typeName + ")");
				}
				this._writer.Write(initValue);
			}
			this._writer.WriteLine(";");
		}

		// Token: 0x060042B2 RID: 17074 RVA: 0x001CB81C File Offset: 0x001CA41C
		internal void WriteEnumCase(string fullTypeName, ConstantMapping c, bool useReflection)
		{
			this._writer.Write("case ");
			if (useReflection)
			{
				this._writer.Write(c.Value.ToString(CultureInfo.InvariantCulture));
			}
			else
			{
				this._writer.Write(fullTypeName);
				this._writer.Write(".@");
				CodeIdentifier.CheckValidIdentifier(c.Name);
				this._writer.Write(c.Name);
			}
			this._writer.Write(": ");
		}

		// Token: 0x060042B3 RID: 17075 RVA: 0x001CB8A4 File Offset: 0x001CA4A4
		internal void WriteTypeCompare(string variable, string escapedTypeName, bool useReflection)
		{
			this._writer.Write(variable);
			this._writer.Write(" == ");
			this._writer.Write(this.GetStringForTypeof(escapedTypeName, useReflection));
		}

		// Token: 0x060042B4 RID: 17076 RVA: 0x001CB8D8 File Offset: 0x001CA4D8
		internal void WriteArrayTypeCompare(string variable, string escapedTypeName, string elementTypeName, bool useReflection)
		{
			if (!useReflection)
			{
				this._writer.Write(variable);
				this._writer.Write(" == typeof(");
				this._writer.Write(escapedTypeName);
				this._writer.Write(")");
				return;
			}
			this._writer.Write(variable);
			this._writer.Write(".IsArray ");
			this._writer.Write(" && ");
			this.WriteTypeCompare(variable + ".GetElementType()", elementTypeName, useReflection);
		}

		// Token: 0x060042B5 RID: 17077 RVA: 0x001CB964 File Offset: 0x001CA564
		internal static void WriteQuotedCSharpString(IndentedWriter writer, string value)
		{
			if (value == null)
			{
				writer.Write("null");
				return;
			}
			writer.Write("@\"");
			foreach (char c in value)
			{
				if (c < ' ')
				{
					if (c == '\r')
					{
						writer.Write("\\r");
					}
					else if (c == '\n')
					{
						writer.Write("\\n");
					}
					else if (c == '\t')
					{
						writer.Write("\\t");
					}
					else
					{
						byte b = (byte)c;
						writer.Write("\\x");
						writer.Write(HexConverter.ToCharUpper(b >> 4));
						writer.Write(HexConverter.ToCharUpper((int)b));
					}
				}
				else if (c == '"')
				{
					writer.Write("\"\"");
				}
				else
				{
					writer.Write(c);
				}
			}
			writer.Write("\"");
		}

		// Token: 0x060042B6 RID: 17078 RVA: 0x001CBA35 File Offset: 0x001CA635
		internal void WriteQuotedCSharpString(string value)
		{
			ReflectionAwareCodeGen.WriteQuotedCSharpString(this._writer, value);
		}

		// Token: 0x0400237E RID: 9086
		private Hashtable _reflectionVariables;

		// Token: 0x0400237F RID: 9087
		private int _nextReflectionVariableNumber;

		// Token: 0x04002380 RID: 9088
		private readonly IndentedWriter _writer;
	}
}
