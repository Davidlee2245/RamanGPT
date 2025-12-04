using System;
using System.Collections;
using System.Reflection;
using System.Reflection.Emit;
using System.Text.RegularExpressions;
using System.Xml.Extensions;

namespace System.Xml.Serialization
{
	// Token: 0x02000605 RID: 1541
	internal class SourceInfo
	{
		// Token: 0x06003E3F RID: 15935 RVA: 0x001A3506 File Offset: 0x001A2106
		public SourceInfo(string source, string arg, MemberInfo memberInfo, Type type, CodeGenerator ilg)
		{
			this.Source = source;
			this.Arg = (arg ?? source);
			this.MemberInfo = memberInfo;
			this.Type = type;
			this.ILG = ilg;
		}

		// Token: 0x06003E40 RID: 15936 RVA: 0x001A3538 File Offset: 0x001A2138
		public SourceInfo CastTo(TypeDesc td)
		{
			return new SourceInfo(string.Concat(new string[]
			{
				"((",
				td.CSharpName,
				")",
				this.Source,
				")"
			}), this.Arg, this.MemberInfo, td.Type, this.ILG);
		}

		// Token: 0x06003E41 RID: 15937 RVA: 0x001A3597 File Offset: 0x001A2197
		public void LoadAddress(Type elementType)
		{
			this.InternalLoad(elementType, true);
		}

		// Token: 0x06003E42 RID: 15938 RVA: 0x001A35A1 File Offset: 0x001A21A1
		public void Load(Type elementType)
		{
			this.InternalLoad(elementType, false);
		}

		// Token: 0x06003E43 RID: 15939 RVA: 0x001A35AC File Offset: 0x001A21AC
		private void InternalLoad(Type elementType, bool asAddress = false)
		{
			Match match = SourceInfo.s_regex.Match(this.Arg);
			if (match.Success)
			{
				object variable = this.ILG.GetVariable(match.Groups["a"].Value);
				Type variableType = this.ILG.GetVariableType(variable);
				object variable2 = this.ILG.GetVariable(match.Groups["ia"].Value);
				if (variableType.IsArray)
				{
					this.ILG.Load(variable);
					this.ILG.Load(variable2);
					Type elementType2 = variableType.GetElementType();
					if (CodeGenerator.IsNullableGenericType(elementType2))
					{
						this.ILG.Ldelema(elementType2);
						this.ConvertNullableValue(elementType2, elementType);
						return;
					}
					if (elementType2.IsValueType)
					{
						this.ILG.Ldelema(elementType2);
						if (!asAddress)
						{
							this.ILG.Ldobj(elementType2);
						}
					}
					else
					{
						this.ILG.Ldelem(elementType2);
					}
					if (elementType != null)
					{
						this.ILG.ConvertValue(elementType2, elementType);
						return;
					}
				}
				else
				{
					this.ILG.Load(variable);
					this.ILG.Load(variable2);
					MethodInfo methodInfo = variableType.GetMethod("get_Item", CodeGenerator.InstanceBindingFlags, new Type[]
					{
						typeof(int)
					});
					if (methodInfo == null && typeof(IList).IsAssignableFrom(variableType))
					{
						methodInfo = SourceInfo.s_iListGetItemMethod.Value;
					}
					this.ILG.Call(methodInfo);
					Type returnType = methodInfo.ReturnType;
					if (CodeGenerator.IsNullableGenericType(returnType))
					{
						LocalBuilder tempLocal = this.ILG.GetTempLocal(returnType);
						this.ILG.Stloc(tempLocal);
						this.ILG.Ldloca(tempLocal);
						this.ConvertNullableValue(returnType, elementType);
						return;
					}
					if (elementType != null && !returnType.IsAssignableFrom(elementType) && !elementType.IsAssignableFrom(returnType))
					{
						throw new CodeGeneratorConversionException(returnType, elementType, asAddress, "IsNotAssignableFrom");
					}
					this.Convert(returnType, elementType, asAddress);
					return;
				}
			}
			else
			{
				if (this.Source == "null")
				{
					this.ILG.Load(null);
					return;
				}
				Type type;
				if (this.Arg.StartsWith("o.@", StringComparison.Ordinal) || this.MemberInfo != null)
				{
					object variable3 = this.ILG.GetVariable(this.Arg.StartsWith("o.@", StringComparison.Ordinal) ? "o" : this.Arg);
					type = this.ILG.GetVariableType(variable3);
					if (type.IsValueType)
					{
						this.ILG.LoadAddress(variable3);
					}
					else
					{
						this.ILG.Load(variable3);
					}
				}
				else
				{
					object variable3 = this.ILG.GetVariable(this.Arg);
					type = this.ILG.GetVariableType(variable3);
					if (CodeGenerator.IsNullableGenericType(type) && type.GetGenericArguments()[0] == elementType)
					{
						this.ILG.LoadAddress(variable3);
						this.ConvertNullableValue(type, elementType);
					}
					else if (asAddress)
					{
						this.ILG.LoadAddress(variable3);
					}
					else
					{
						this.ILG.Load(variable3);
					}
				}
				if (this.MemberInfo != null)
				{
					Type type2 = (this.MemberInfo is FieldInfo) ? ((FieldInfo)this.MemberInfo).FieldType : ((PropertyInfo)this.MemberInfo).PropertyType;
					if (CodeGenerator.IsNullableGenericType(type2))
					{
						this.ILG.LoadMemberAddress(this.MemberInfo);
						this.ConvertNullableValue(type2, elementType);
						return;
					}
					this.ILG.LoadMember(this.MemberInfo);
					this.Convert(type2, elementType, asAddress);
					return;
				}
				else
				{
					match = SourceInfo.s_regex2.Match(this.Source);
					if (match.Success)
					{
						if (asAddress)
						{
							this.ILG.ConvertAddress(type, this.Type);
						}
						else
						{
							this.ILG.ConvertValue(type, this.Type);
						}
						type = this.Type;
					}
					this.Convert(type, elementType, asAddress);
				}
			}
		}

		// Token: 0x06003E44 RID: 15940 RVA: 0x001A399D File Offset: 0x001A259D
		private void Convert(Type sourceType, Type targetType, bool asAddress)
		{
			if (targetType != null)
			{
				if (asAddress)
				{
					this.ILG.ConvertAddress(sourceType, targetType);
					return;
				}
				this.ILG.ConvertValue(sourceType, targetType);
			}
		}

		// Token: 0x06003E45 RID: 15941 RVA: 0x001A39C8 File Offset: 0x001A25C8
		private void ConvertNullableValue(Type nullableType, Type targetType)
		{
			if (targetType != nullableType)
			{
				MethodInfo method = nullableType.GetMethod("get_Value", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				this.ILG.Call(method);
				if (targetType != null)
				{
					this.ILG.ConvertValue(method.ReturnType, targetType);
				}
			}
		}

		// Token: 0x06003E46 RID: 15942 RVA: 0x001A3A1B File Offset: 0x001A261B
		public static implicit operator string(SourceInfo source)
		{
			return source.Source;
		}

		// Token: 0x06003E47 RID: 15943 RVA: 0x001A3A23 File Offset: 0x001A2623
		public static bool operator !=(SourceInfo a, SourceInfo b)
		{
			if (a != null)
			{
				return !a.Equals(b);
			}
			return b != null;
		}

		// Token: 0x06003E48 RID: 15944 RVA: 0x001A3A38 File Offset: 0x001A2638
		public override bool Equals(object obj)
		{
			if (obj == null)
			{
				return this.Source == null;
			}
			SourceInfo sourceInfo = obj as SourceInfo;
			return sourceInfo != null && this.Source == sourceInfo.Source;
		}

		// Token: 0x06003E49 RID: 15945 RVA: 0x001A3A75 File Offset: 0x001A2675
		public override int GetHashCode()
		{
			if (this.Source != null)
			{
				return this.Source.GetHashCode();
			}
			return 0;
		}

		// Token: 0x040021F6 RID: 8694
		private static readonly Regex s_regex = new Regex("([(][(](?<t>[^)]+)[)])?(?<a>[^[]+)[[](?<ia>.+)[]][)]?");

		// Token: 0x040021F7 RID: 8695
		private static readonly Regex s_regex2 = new Regex("[(][(](?<cast>[^)]+)[)](?<arg>[^)]+)[)]");

		// Token: 0x040021F8 RID: 8696
		private static readonly Lazy<MethodInfo> s_iListGetItemMethod = new Lazy<MethodInfo>(() => typeof(IList).GetMethod("get_Item", new Type[]
		{
			typeof(int)
		}));

		// Token: 0x040021F9 RID: 8697
		public string Source;

		// Token: 0x040021FA RID: 8698
		public readonly string Arg;

		// Token: 0x040021FB RID: 8699
		public readonly MemberInfo MemberInfo;

		// Token: 0x040021FC RID: 8700
		public readonly Type Type;

		// Token: 0x040021FD RID: 8701
		public readonly CodeGenerator ILG;
	}
}
