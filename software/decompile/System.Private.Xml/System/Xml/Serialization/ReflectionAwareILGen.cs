using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Xml.Extensions;

namespace System.Xml.Serialization
{
	// Token: 0x02000645 RID: 1605
	internal class ReflectionAwareILGen
	{
		// Token: 0x06004317 RID: 17175 RVA: 0x000700C8 File Offset: 0x0006ECC8
		internal ReflectionAwareILGen()
		{
		}

		// Token: 0x06004318 RID: 17176 RVA: 0x001D66B8 File Offset: 0x001D52B8
		internal void WriteReflectionInit(TypeScope scope)
		{
			foreach (object obj in scope.Types)
			{
				Type type = (Type)obj;
				TypeDesc typeDesc = scope.GetTypeDesc(type);
			}
		}

		// Token: 0x06004319 RID: 17177 RVA: 0x001D6714 File Offset: 0x001D5314
		internal void ILGenForEnumLongValue(CodeGenerator ilg, string variable)
		{
			ArgBuilder arg = ilg.GetArg(variable);
			ilg.Ldarg(arg);
			ilg.ConvertValue(arg.ArgType, typeof(long));
		}

		// Token: 0x0600431A RID: 17178 RVA: 0x001D6746 File Offset: 0x001D5346
		internal string GetStringForTypeof(string typeFullName)
		{
			return "typeof(" + typeFullName + ")";
		}

		// Token: 0x0600431B RID: 17179 RVA: 0x001D6758 File Offset: 0x001D5358
		internal string GetStringForMember(string obj, string memberName, TypeDesc typeDesc)
		{
			return obj + ".@" + memberName;
		}

		// Token: 0x0600431C RID: 17180 RVA: 0x001D6766 File Offset: 0x001D5366
		internal SourceInfo GetSourceForMember(string obj, MemberMapping member, TypeDesc typeDesc, CodeGenerator ilg)
		{
			return this.GetSourceForMember(obj, member, member.MemberInfo, typeDesc, ilg);
		}

		// Token: 0x0600431D RID: 17181 RVA: 0x001D6779 File Offset: 0x001D5379
		internal SourceInfo GetSourceForMember(string obj, MemberMapping member, MemberInfo memberInfo, TypeDesc typeDesc, CodeGenerator ilg)
		{
			return new SourceInfo(this.GetStringForMember(obj, member.Name, typeDesc), obj, memberInfo, member.TypeDesc.Type, ilg);
		}

		// Token: 0x0600431E RID: 17182 RVA: 0x001D679E File Offset: 0x001D539E
		internal void ILGenForEnumMember(CodeGenerator ilg, Type type, string memberName)
		{
			ilg.Ldc(Enum.Parse(type, memberName, false));
		}

		// Token: 0x0600431F RID: 17183 RVA: 0x001D67AE File Offset: 0x001D53AE
		internal string GetStringForArrayMember(string arrayName, string subscript, TypeDesc arrayTypeDesc)
		{
			return arrayName + "[" + subscript + "]";
		}

		// Token: 0x06004320 RID: 17184 RVA: 0x001D67C1 File Offset: 0x001D53C1
		internal string GetStringForMethod(string obj, string typeFullName, string memberName)
		{
			return obj + "." + memberName + "(";
		}

		// Token: 0x06004321 RID: 17185 RVA: 0x001D67D4 File Offset: 0x001D53D4
		internal void ILGenForCreateInstance(CodeGenerator ilg, Type type, bool ctorInaccessible, bool cast)
		{
			if (ctorInaccessible)
			{
				this.ILGenForCreateInstance(ilg, type, cast ? type : null, ctorInaccessible);
				return;
			}
			ConstructorInfo constructor = type.GetConstructor(CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			if (constructor != null)
			{
				ilg.New(constructor);
				return;
			}
			LocalBuilder tempLocal = ilg.GetTempLocal(type);
			ilg.Ldloca(tempLocal);
			ilg.InitObj(type);
			ilg.Ldloc(tempLocal);
		}

		// Token: 0x06004322 RID: 17186 RVA: 0x001D6838 File Offset: 0x001D5438
		internal void ILGenForCreateInstance(CodeGenerator ilg, Type type, Type cast, bool nonPublic)
		{
			if (type == typeof(DBNull))
			{
				FieldInfo field = type.GetField("Value", CodeGenerator.StaticBindingFlags);
				ilg.LoadMember(field);
				return;
			}
			if (type.FullName == "System.Xml.Linq.XElement")
			{
				Type type2 = type.Assembly.GetType("System.Xml.Linq.XName");
				if (type2 != null)
				{
					MethodInfo method = type2.GetMethod("op_Implicit", CodeGenerator.StaticBindingFlags, new Type[]
					{
						typeof(string)
					});
					ConstructorInfo constructor = type.GetConstructor(CodeGenerator.InstanceBindingFlags, new Type[]
					{
						type2
					});
					if (method != null && constructor != null)
					{
						ilg.Ldstr("default");
						ilg.Call(method);
						ilg.New(constructor);
						return;
					}
				}
			}
			Label label = ilg.DefineLabel();
			Label label2 = ilg.DefineLabel();
			ilg.Ldc(type);
			MethodInfo method2 = typeof(IntrospectionExtensions).GetMethod("GetTypeInfo", CodeGenerator.StaticBindingFlags, new Type[]
			{
				typeof(Type)
			});
			ilg.Call(method2);
			LocalBuilder localBuilder = ilg.DeclareLocal(typeof(IEnumerator<>).MakeGenericType(new Type[]
			{
				typeof(ConstructorInfo)
			}), "e");
			MethodInfo method3 = typeof(TypeInfo).GetMethod("get_DeclaredConstructors");
			MethodInfo method4 = typeof(IEnumerable<>).MakeGenericType(new Type[]
			{
				typeof(ConstructorInfo)
			}).GetMethod("GetEnumerator");
			ilg.Call(method3);
			ilg.Call(method4);
			ilg.Stloc(localBuilder);
			ilg.WhileBegin();
			MethodInfo method5 = typeof(IEnumerator).GetMethod("get_Current");
			ilg.Ldloc(localBuilder);
			ilg.Call(method5);
			LocalBuilder localBuilder2 = ilg.DeclareLocal(typeof(ConstructorInfo), "constructorInfo");
			ilg.Stloc(localBuilder2);
			ilg.Ldloc(localBuilder2);
			MethodInfo method6 = typeof(ConstructorInfo).GetMethod("get_IsStatic");
			ilg.Call(method6);
			ilg.Brtrue(label2);
			ilg.Ldloc(localBuilder2);
			MethodInfo method7 = typeof(ConstructorInfo).GetMethod("GetParameters");
			ilg.Call(method7);
			ilg.Ldlen();
			ilg.Ldc(0);
			ilg.Cne();
			ilg.Brtrue(label2);
			MethodInfo method8 = typeof(ConstructorInfo).GetMethod("Invoke", new Type[]
			{
				typeof(object[])
			});
			ilg.Ldloc(localBuilder2);
			ilg.Load(null);
			ilg.Call(method8);
			ilg.Br(label);
			ilg.MarkLabel(label2);
			ilg.WhileBeginCondition();
			MethodInfo method9 = typeof(IEnumerator).GetMethod("MoveNext", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			ilg.Ldloc(localBuilder);
			ilg.Call(method9);
			ilg.WhileEndCondition();
			ilg.WhileEnd();
			MethodInfo method10 = typeof(Activator).GetMethod("CreateInstance", CodeGenerator.StaticBindingFlags, new Type[]
			{
				typeof(Type)
			});
			ilg.Ldc(type);
			ilg.Call(method10);
			ilg.MarkLabel(label);
			if (cast != null)
			{
				ilg.ConvertValue(method10.ReturnType, cast);
			}
		}

		// Token: 0x06004323 RID: 17187 RVA: 0x001D6B88 File Offset: 0x001D5788
		internal void WriteLocalDecl(string variableName, SourceInfo initValue)
		{
			Type type = initValue.Type;
			LocalBuilder localBuilder = initValue.ILG.DeclareOrGetLocal(type, variableName);
			if (initValue.Source != null)
			{
				if (initValue == "null")
				{
					initValue.ILG.Load(null);
				}
				else if (initValue.Arg.StartsWith("o.@", StringComparison.Ordinal))
				{
					initValue.ILG.LoadMember(initValue.ILG.GetLocal("o"), initValue.MemberInfo);
				}
				else if (initValue.Source.EndsWith(']'))
				{
					initValue.Load(initValue.Type);
				}
				else if (initValue.Source == "fixup.Source" || initValue.Source == "e.Current")
				{
					string[] array = initValue.Source.Split('.', StringSplitOptions.None);
					object variable = initValue.ILG.GetVariable(array[0]);
					PropertyInfo property = initValue.ILG.GetVariableType(variable).GetProperty(array[1]);
					initValue.ILG.LoadMember(variable, property);
					initValue.ILG.ConvertValue(property.PropertyType, localBuilder.LocalType);
				}
				else
				{
					object variable2 = initValue.ILG.GetVariable(initValue.Arg);
					initValue.ILG.Load(variable2);
					initValue.ILG.ConvertValue(initValue.ILG.GetVariableType(variable2), localBuilder.LocalType);
				}
				initValue.ILG.Stloc(localBuilder);
			}
		}

		// Token: 0x06004324 RID: 17188 RVA: 0x001D6D00 File Offset: 0x001D5900
		internal void WriteCreateInstance(string source, bool ctorInaccessible, Type type, CodeGenerator ilg)
		{
			LocalBuilder local = ilg.DeclareOrGetLocal(type, source);
			this.ILGenForCreateInstance(ilg, type, ctorInaccessible, ctorInaccessible);
			ilg.Stloc(local);
		}

		// Token: 0x06004325 RID: 17189 RVA: 0x001D6D2A File Offset: 0x001D592A
		internal void WriteInstanceOf(SourceInfo source, Type type, CodeGenerator ilg)
		{
			source.Load(typeof(object));
			ilg.IsInst(type);
			ilg.Load(null);
			ilg.Cne();
		}

		// Token: 0x06004326 RID: 17190 RVA: 0x001D6D50 File Offset: 0x001D5950
		internal void WriteArrayLocalDecl(string typeName, string variableName, SourceInfo initValue, TypeDesc arrayTypeDesc)
		{
			Type type = (typeName == arrayTypeDesc.CSharpName) ? arrayTypeDesc.Type : arrayTypeDesc.Type.MakeArrayType();
			LocalBuilder localBuilder = initValue.ILG.DeclareOrGetLocal(type, variableName);
			if (initValue != null)
			{
				initValue.Load(localBuilder.LocalType);
				initValue.ILG.Stloc(localBuilder);
			}
		}

		// Token: 0x06004327 RID: 17191 RVA: 0x001D6DB1 File Offset: 0x001D59B1
		internal void WriteTypeCompare(string variable, Type type, CodeGenerator ilg)
		{
			ilg.Ldloc(typeof(Type), variable);
			ilg.Ldc(type);
			ilg.Ceq();
		}

		// Token: 0x06004328 RID: 17192 RVA: 0x001D6DB1 File Offset: 0x001D59B1
		internal void WriteArrayTypeCompare(string variable, Type arrayType, CodeGenerator ilg)
		{
			ilg.Ldloc(typeof(Type), variable);
			ilg.Ldc(arrayType);
			ilg.Ceq();
		}

		// Token: 0x06004329 RID: 17193 RVA: 0x001D6DD4 File Offset: 0x001D59D4
		[return: NotNullIfNotNull("value")]
		internal static string GetQuotedCSharpString(string value)
		{
			if (value == null)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("@\"");
			stringBuilder.Append(ReflectionAwareILGen.GetCSharpString(value));
			stringBuilder.Append('"');
			return stringBuilder.ToString();
		}

		// Token: 0x0600432A RID: 17194 RVA: 0x001D6E14 File Offset: 0x001D5A14
		[return: NotNullIfNotNull("value")]
		internal static string GetCSharpString(string value)
		{
			if (value == null)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder();
			foreach (char c in value)
			{
				if (c < ' ')
				{
					if (c == '\r')
					{
						stringBuilder.Append("\\r");
					}
					else if (c == '\n')
					{
						stringBuilder.Append("\\n");
					}
					else if (c == '\t')
					{
						stringBuilder.Append("\\t");
					}
					else
					{
						byte b = (byte)c;
						stringBuilder.Append("\\x");
						stringBuilder.Append(HexConverter.ToCharUpper(b >> 4));
						stringBuilder.Append(HexConverter.ToCharUpper((int)b));
					}
				}
				else if (c == '"')
				{
					stringBuilder.Append("\"\"");
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString();
		}
	}
}
