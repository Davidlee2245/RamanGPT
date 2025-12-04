using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Reflection.Emit;
using System.Security;
using System.Text.RegularExpressions;
using System.Xml.Extensions;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x0200063C RID: 1596
	internal class XmlSerializationReaderILGen : XmlSerializationILGen
	{
		// Token: 0x17001036 RID: 4150
		// (get) Token: 0x060041C5 RID: 16837 RVA: 0x001C0B86 File Offset: 0x001BF786
		internal Dictionary<string, EnumMapping> Enums
		{
			get
			{
				if (this._enums == null)
				{
					this._enums = new Dictionary<string, EnumMapping>();
				}
				return this._enums;
			}
		}

		// Token: 0x060041C6 RID: 16838 RVA: 0x001C0BA1 File Offset: 0x001BF7A1
		internal XmlSerializationReaderILGen(TypeScope[] scopes, string access, string className) : base(scopes, access, className)
		{
		}

		// Token: 0x060041C7 RID: 16839 RVA: 0x001C0BC4 File Offset: 0x001BF7C4
		internal void GenerateBegin()
		{
			this.typeBuilder = CodeGenerator.CreateTypeBuilder(base.ModuleBuilder, base.ClassName, base.TypeAttributes | TypeAttributes.BeforeFieldInit, typeof(XmlSerializationReader), Array.Empty<Type>());
			foreach (TypeScope typeScope in base.Scopes)
			{
				foreach (object obj in typeScope.TypeMappings)
				{
					TypeMapping typeMapping = (TypeMapping)obj;
					if (typeMapping is StructMapping || typeMapping is EnumMapping || typeMapping is NullableMapping)
					{
						base.MethodNames.Add(typeMapping, this.NextMethodName(typeMapping.TypeDesc.Name));
					}
				}
				base.RaCodeGen.WriteReflectionInit(typeScope);
			}
		}

		// Token: 0x060041C8 RID: 16840 RVA: 0x001C0CB4 File Offset: 0x001BF8B4
		internal override void GenerateMethod(TypeMapping mapping)
		{
			if (!base.GeneratedMethods.Add(mapping))
			{
				return;
			}
			if (mapping is StructMapping)
			{
				this.WriteStructMethod((StructMapping)mapping);
				return;
			}
			if (mapping is EnumMapping)
			{
				this.WriteEnumMethod((EnumMapping)mapping);
				return;
			}
			if (mapping is NullableMapping)
			{
				this.WriteNullableMethod((NullableMapping)mapping);
			}
		}

		// Token: 0x060041C9 RID: 16841 RVA: 0x001C0D10 File Offset: 0x001BF910
		internal void GenerateEnd(string[] methods, XmlMapping[] xmlMappings, Type[] types)
		{
			base.GenerateReferencedMethods();
			this.GenerateInitCallbacksMethod();
			this.ilg = new CodeGenerator(this.typeBuilder);
			this.ilg.BeginMethod(typeof(void), "InitIDs", Array.Empty<Type>(), Array.Empty<string>(), CodeGenerator.ProtectedOverrideMethodAttributes);
			MethodInfo method = typeof(XmlSerializationReader).GetMethod("get_Reader", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			MethodInfo method2 = typeof(XmlReader).GetMethod("get_NameTable", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			MethodInfo method3 = typeof(XmlNameTable).GetMethod("Add", CodeGenerator.InstanceBindingFlags, new Type[]
			{
				typeof(string)
			});
			foreach (string text in this._idNames.Keys)
			{
				this.ilg.Ldarg(0);
				this.ilg.Ldarg(0);
				this.ilg.Call(method);
				this.ilg.Call(method2);
				this.ilg.Ldstr(base.GetCSharpString(text));
				this.ilg.Call(method3);
				this.ilg.StoreMember(this._idNameFields[text]);
			}
			this.ilg.EndMethod();
			this.typeBuilder.DefineDefaultConstructor(CodeGenerator.PublicMethodAttributes);
			Type type = this.typeBuilder.CreateTypeInfo().AsType();
			this.CreatedTypes.Add(type.Name, type);
		}

		// Token: 0x060041CA RID: 16842 RVA: 0x001C0EBC File Offset: 0x001BFABC
		internal string GenerateElement(XmlMapping xmlMapping)
		{
			if (!xmlMapping.IsReadable)
			{
				return null;
			}
			if (!xmlMapping.GenerateSerializer)
			{
				throw new ArgumentException(SR.XmlInternalError, "xmlMapping");
			}
			if (xmlMapping is XmlTypeMapping)
			{
				return this.GenerateTypeElement((XmlTypeMapping)xmlMapping);
			}
			if (xmlMapping is XmlMembersMapping)
			{
				return this.GenerateMembersElement((XmlMembersMapping)xmlMapping);
			}
			throw new ArgumentException(SR.XmlInternalError, "xmlMapping");
		}

		// Token: 0x060041CB RID: 16843 RVA: 0x001C0F24 File Offset: 0x001BFB24
		private void WriteIsStartTag(string name, string ns)
		{
			this.WriteID(name);
			this.WriteID(ns);
			MethodInfo method = typeof(XmlSerializationReader).GetMethod("get_Reader", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			MethodInfo method2 = typeof(XmlReader).GetMethod("IsStartElement", CodeGenerator.InstanceBindingFlags, new Type[]
			{
				typeof(string),
				typeof(string)
			});
			this.ilg.Ldarg(0);
			this.ilg.Call(method);
			this.ilg.Ldarg(0);
			this.ilg.LoadMember(this._idNameFields[name ?? string.Empty]);
			this.ilg.Ldarg(0);
			this.ilg.LoadMember(this._idNameFields[ns ?? string.Empty]);
			this.ilg.Call(method2);
			this.ilg.If();
		}

		// Token: 0x060041CC RID: 16844 RVA: 0x001C1024 File Offset: 0x001BFC24
		private void WriteUnknownNode(string func, string node, ElementAccessor e, bool anyIfs)
		{
			if (anyIfs)
			{
				this.ilg.Else();
			}
			List<Type> list = new List<Type>();
			this.ilg.Ldarg(0);
			if (node == "null")
			{
				this.ilg.Load(null);
			}
			else
			{
				object variable = this.ilg.GetVariable("p");
				this.ilg.Load(variable);
				this.ilg.ConvertValue(this.ilg.GetVariableType(variable), typeof(object));
			}
			list.Add(typeof(object));
			if (e != null)
			{
				string text = (e.Form == XmlSchemaForm.Qualified) ? e.Namespace : "";
				text += ":";
				text += e.Name;
				this.ilg.Ldstr(ReflectionAwareILGen.GetCSharpString(text));
				list.Add(typeof(string));
			}
			MethodInfo method = typeof(XmlSerializationReader).GetMethod(func, CodeGenerator.InstanceBindingFlags, list.ToArray());
			this.ilg.Call(method);
			if (anyIfs)
			{
				this.ilg.EndIf();
			}
		}

		// Token: 0x060041CD RID: 16845 RVA: 0x001C1148 File Offset: 0x001BFD48
		private void GenerateInitCallbacksMethod()
		{
			this.ilg = new CodeGenerator(this.typeBuilder);
			this.ilg.BeginMethod(typeof(void), "InitCallbacks", Array.Empty<Type>(), Array.Empty<string>(), CodeGenerator.ProtectedOverrideMethodAttributes);
			this.ilg.EndMethod();
		}

		// Token: 0x060041CE RID: 16846 RVA: 0x001C119B File Offset: 0x001BFD9B
		private string GenerateMembersElement(XmlMembersMapping xmlMembersMapping)
		{
			return this.GenerateLiteralMembersElement(xmlMembersMapping);
		}

		// Token: 0x060041CF RID: 16847 RVA: 0x001B9BDC File Offset: 0x001B87DC
		private string GetChoiceIdentifierSource(MemberMapping[] mappings, MemberMapping member)
		{
			string result = null;
			if (member.ChoiceIdentifier != null)
			{
				for (int i = 0; i < mappings.Length; i++)
				{
					if (mappings[i].Name == member.ChoiceIdentifier.MemberName)
					{
						result = "p[" + i.ToString(CultureInfo.InvariantCulture) + "]";
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x060041D0 RID: 16848 RVA: 0x001C11A4 File Offset: 0x001BFDA4
		private string GetChoiceIdentifierSource(MemberMapping mapping, string parent, TypeDesc parentTypeDesc)
		{
			if (mapping.ChoiceIdentifier == null)
			{
				return "";
			}
			CodeIdentifier.CheckValidIdentifier(mapping.ChoiceIdentifier.MemberName);
			return base.RaCodeGen.GetStringForMember(parent, mapping.ChoiceIdentifier.MemberName, parentTypeDesc);
		}

		// Token: 0x060041D1 RID: 16849 RVA: 0x001C11DC File Offset: 0x001BFDDC
		private string GenerateLiteralMembersElement(XmlMembersMapping xmlMembersMapping)
		{
			ElementAccessor accessor = xmlMembersMapping.Accessor;
			MemberMapping[] members = ((MembersMapping)accessor.Mapping).Members;
			bool hasWrapperElement = ((MembersMapping)accessor.Mapping).HasWrapperElement;
			string text = this.NextMethodName(accessor.Name);
			this.ilg = new CodeGenerator(this.typeBuilder);
			this.ilg.BeginMethod(typeof(object[]), text, Array.Empty<Type>(), Array.Empty<string>(), CodeGenerator.PublicMethodAttributes);
			this.ilg.Load(null);
			this.ilg.Stloc(this.ilg.ReturnLocal);
			MethodInfo method = typeof(XmlSerializationReader).GetMethod("get_Reader", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			MethodInfo method2 = typeof(XmlReader).GetMethod("MoveToContent", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			this.ilg.Ldarg(0);
			this.ilg.Call(method);
			this.ilg.Call(method2);
			this.ilg.Pop();
			LocalBuilder localBuilder = this.ilg.DeclareLocal(typeof(object[]), "p");
			this.ilg.NewArray(typeof(object), members.Length);
			this.ilg.Stloc(localBuilder);
			this.InitializeValueTypes("p", members);
			if (hasWrapperElement)
			{
				this.WriteWhileNotLoopStart();
				this.WriteIsStartTag(accessor.Name, (accessor.Form == XmlSchemaForm.Qualified) ? accessor.Namespace : "");
			}
			XmlSerializationReaderILGen.Member anyText = null;
			XmlSerializationReaderILGen.Member anyElement = null;
			XmlSerializationReaderILGen.Member anyAttribute = null;
			List<XmlSerializationReaderILGen.Member> list = new List<XmlSerializationReaderILGen.Member>();
			List<XmlSerializationReaderILGen.Member> list2 = new List<XmlSerializationReaderILGen.Member>();
			List<XmlSerializationReaderILGen.Member> list3 = new List<XmlSerializationReaderILGen.Member>();
			for (int i = 0; i < members.Length; i++)
			{
				MemberMapping memberMapping = members[i];
				string text2 = "p[" + i.ToString(CultureInfo.InvariantCulture) + "]";
				string arraySource = text2;
				if (memberMapping.Xmlns != null)
				{
					arraySource = string.Concat(new string[]
					{
						"((",
						memberMapping.TypeDesc.CSharpName,
						")",
						text2,
						")"
					});
				}
				string choiceIdentifierSource = this.GetChoiceIdentifierSource(members, memberMapping);
				XmlSerializationReaderILGen.Member member = new XmlSerializationReaderILGen.Member(this, text2, arraySource, "a", i, memberMapping, choiceIdentifierSource);
				XmlSerializationReaderILGen.Member member2 = new XmlSerializationReaderILGen.Member(this, text2, null, "a", i, memberMapping, choiceIdentifierSource);
				if (!memberMapping.IsSequence)
				{
					member.ParamsReadSource = "paramsRead[" + i.ToString(CultureInfo.InvariantCulture) + "]";
				}
				if (memberMapping.CheckSpecified == SpecifiedAccessor.ReadWrite)
				{
					string b = memberMapping.Name + "Specified";
					for (int j = 0; j < members.Length; j++)
					{
						if (members[j].Name == b)
						{
							member.CheckSpecifiedSource = "p[" + j.ToString(CultureInfo.InvariantCulture) + "]";
							break;
						}
					}
				}
				bool flag = false;
				if (memberMapping.Text != null)
				{
					anyText = member2;
				}
				if (memberMapping.Attribute != null && memberMapping.Attribute.Any)
				{
					anyAttribute = member2;
				}
				if (memberMapping.Attribute != null || memberMapping.Xmlns != null)
				{
					list3.Add(member);
				}
				else if (memberMapping.Text != null)
				{
					list2.Add(member);
				}
				if (!memberMapping.IsSequence)
				{
					for (int k = 0; k < memberMapping.Elements.Length; k++)
					{
						if (memberMapping.Elements[k].Any && memberMapping.Elements[k].Name.Length == 0)
						{
							anyElement = member2;
							if (memberMapping.Attribute == null && memberMapping.Text == null)
							{
								list2.Add(member2);
							}
							flag = true;
							break;
						}
					}
				}
				if (memberMapping.Attribute != null || memberMapping.Text != null || flag)
				{
					list.Add(member2);
				}
				else if (memberMapping.TypeDesc.IsArrayLike && (memberMapping.Elements.Length != 1 || !(memberMapping.Elements[0].Mapping is ArrayMapping)))
				{
					list.Add(member2);
					list2.Add(member2);
				}
				else
				{
					if (memberMapping.TypeDesc.IsArrayLike && !memberMapping.TypeDesc.IsArray)
					{
						member.ParamsReadSource = null;
					}
					list.Add(member);
				}
			}
			XmlSerializationReaderILGen.Member[] array = list.ToArray();
			XmlSerializationReaderILGen.Member[] members2 = list2.ToArray();
			if (array.Length != 0 && array[0].Mapping.IsReturnValue)
			{
				MethodInfo method3 = typeof(XmlSerializationReader).GetMethod("set_IsReturnValue", CodeGenerator.InstanceBindingFlags, new Type[]
				{
					typeof(bool)
				});
				this.ilg.Ldarg(0);
				this.ilg.Ldc(true);
				this.ilg.Call(method3);
			}
			this.WriteParamsRead(members.Length);
			if (list3.Count > 0)
			{
				XmlSerializationReaderILGen.Member[] members3 = list3.ToArray();
				this.WriteMemberBegin(members3);
				this.WriteAttributes(members3, anyAttribute, "UnknownNode", localBuilder);
				this.WriteMemberEnd(members3);
				MethodInfo method4 = typeof(XmlReader).GetMethod("MoveToElement", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				this.ilg.Ldarg(0);
				this.ilg.Call(method);
				this.ilg.Call(method4);
				this.ilg.Pop();
			}
			this.WriteMemberBegin(members2);
			if (hasWrapperElement)
			{
				MethodInfo method5 = typeof(XmlReader).GetMethod("get_IsEmptyElement", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				this.ilg.Ldarg(0);
				this.ilg.Call(method);
				this.ilg.Call(method5);
				this.ilg.If();
				MethodInfo method6 = typeof(XmlReader).GetMethod("Skip", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				this.ilg.Ldarg(0);
				this.ilg.Call(method);
				this.ilg.Call(method6);
				this.ilg.Ldarg(0);
				this.ilg.Call(method);
				this.ilg.Call(method2);
				this.ilg.Pop();
				this.ilg.WhileContinue();
				this.ilg.EndIf();
				MethodInfo method7 = typeof(XmlReader).GetMethod("ReadStartElement", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				this.ilg.Ldarg(0);
				this.ilg.Call(method);
				this.ilg.Call(method7);
			}
			if (this.IsSequence(array))
			{
				this.ilg.Ldc(0);
				this.ilg.Stloc(typeof(int), "state");
			}
			this.WriteWhileNotLoopStart();
			string text3 = "UnknownNode((object)p, " + this.ExpectedElements(array) + ");";
			this.WriteMemberElements(array, text3, text3, anyElement, anyText);
			this.ilg.Ldarg(0);
			this.ilg.Call(method);
			this.ilg.Call(method2);
			this.ilg.Pop();
			this.WriteWhileLoopEnd();
			this.WriteMemberEnd(members2);
			if (hasWrapperElement)
			{
				MethodInfo method8 = typeof(XmlSerializationReader).GetMethod("ReadEndElement", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				this.ilg.Ldarg(0);
				this.ilg.Call(method8);
				this.WriteUnknownNode("UnknownNode", "null", accessor, true);
				this.ilg.Ldarg(0);
				this.ilg.Call(method);
				this.ilg.Call(method2);
				this.ilg.Pop();
				this.WriteWhileLoopEnd();
			}
			this.ilg.Ldloc(this.ilg.GetLocal("p"));
			this.ilg.EndMethod();
			return text;
		}

		// Token: 0x060041D2 RID: 16850 RVA: 0x001C19B0 File Offset: 0x001C05B0
		private void InitializeValueTypes(string arrayName, MemberMapping[] mappings)
		{
			for (int i = 0; i < mappings.Length; i++)
			{
				if (mappings[i].TypeDesc.IsValueType)
				{
					LocalBuilder local = this.ilg.GetLocal(arrayName);
					this.ilg.Ldloc(local);
					this.ilg.Ldc(i);
					base.RaCodeGen.ILGenForCreateInstance(this.ilg, mappings[i].TypeDesc.Type, false, false);
					this.ilg.ConvertValue(mappings[i].TypeDesc.Type, typeof(object));
					this.ilg.Stelem(local.LocalType.GetElementType());
				}
			}
		}

		// Token: 0x060041D3 RID: 16851 RVA: 0x001C1A60 File Offset: 0x001C0660
		private string GenerateTypeElement(XmlTypeMapping xmlTypeMapping)
		{
			ElementAccessor accessor = xmlTypeMapping.Accessor;
			TypeMapping mapping = accessor.Mapping;
			string text = this.NextMethodName(accessor.Name);
			this.ilg = new CodeGenerator(this.typeBuilder);
			this.ilg.BeginMethod(typeof(object), text, Array.Empty<Type>(), Array.Empty<string>(), CodeGenerator.PublicMethodAttributes);
			LocalBuilder localBuilder = this.ilg.DeclareLocal(typeof(object), "o");
			this.ilg.Load(null);
			this.ilg.Stloc(localBuilder);
			XmlSerializationReaderILGen.Member[] array = new XmlSerializationReaderILGen.Member[]
			{
				new XmlSerializationReaderILGen.Member(this, "o", "o", "a", 0, new MemberMapping
				{
					TypeDesc = mapping.TypeDesc,
					Elements = new ElementAccessor[]
					{
						accessor
					}
				})
			};
			MethodInfo method = typeof(XmlSerializationReader).GetMethod("get_Reader", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			MethodInfo method2 = typeof(XmlReader).GetMethod("MoveToContent", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			this.ilg.Ldarg(0);
			this.ilg.Call(method);
			this.ilg.Call(method2);
			this.ilg.Pop();
			string elseString = "UnknownNode(null, " + this.ExpectedElements(array) + ");";
			this.WriteMemberElements(array, "throw CreateUnknownNodeException();", elseString, accessor.Any ? array[0] : null, null);
			this.ilg.Ldloc(localBuilder);
			this.ilg.Stloc(this.ilg.ReturnLocal);
			this.ilg.Ldloc(this.ilg.ReturnLocal);
			this.ilg.EndMethod();
			return text;
		}

		// Token: 0x060041D4 RID: 16852 RVA: 0x001C1C28 File Offset: 0x001C0828
		private string NextMethodName(string name)
		{
			string str = "Read";
			int nextMethodNumber = base.NextMethodNumber + 1;
			base.NextMethodNumber = nextMethodNumber;
			return str + nextMethodNumber.ToString(CultureInfo.InvariantCulture) + "_" + CodeIdentifier.MakeValidInternal(name);
		}

		// Token: 0x060041D5 RID: 16853 RVA: 0x001C1C68 File Offset: 0x001C0868
		private string NextIdName(string name)
		{
			string str = "id";
			int nextIdNumber = this._nextIdNumber + 1;
			this._nextIdNumber = nextIdNumber;
			return str + nextIdNumber.ToString(CultureInfo.InvariantCulture) + "_" + CodeIdentifier.MakeValidInternal(name);
		}

		// Token: 0x060041D6 RID: 16854 RVA: 0x001C1CA8 File Offset: 0x001C08A8
		private void WritePrimitive(TypeMapping mapping, string source)
		{
			if (mapping is EnumMapping)
			{
				string text = base.ReferenceMapping(mapping);
				if (text == null)
				{
					throw new InvalidOperationException(SR.Format(SR.XmlMissingMethodEnum, mapping.TypeDesc.Name));
				}
				MethodBuilder methodInfo = base.EnsureMethodBuilder(this.typeBuilder, text, CodeGenerator.PrivateMethodAttributes, mapping.TypeDesc.Type, new Type[]
				{
					typeof(string)
				});
				this.ilg.Ldarg(0);
				if (source == "Reader.ReadElementString()" || source == "Reader.ReadString()")
				{
					MethodInfo method = typeof(XmlSerializationReader).GetMethod("get_Reader", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
					MethodInfo method2 = typeof(XmlReader).GetMethod((source == "Reader.ReadElementString()") ? "ReadElementContentAsString" : "ReadContentAsString", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
					this.ilg.Ldarg(0);
					this.ilg.Call(method);
					this.ilg.Call(method2);
				}
				else if (source == "Reader.Value")
				{
					MethodInfo method3 = typeof(XmlSerializationReader).GetMethod("get_Reader", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
					MethodInfo method4 = typeof(XmlReader).GetMethod("get_Value", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
					this.ilg.Ldarg(0);
					this.ilg.Call(method3);
					this.ilg.Call(method4);
				}
				else if (source == "vals[i]")
				{
					LocalBuilder local = this.ilg.GetLocal("vals");
					LocalBuilder local2 = this.ilg.GetLocal("i");
					this.ilg.LoadArrayElement(local, local2);
				}
				else
				{
					if (!(source == "false"))
					{
						throw Globals.NotSupported("Unexpected: " + source);
					}
					this.ilg.Ldc(false);
				}
				this.ilg.Call(methodInfo);
				return;
			}
			else
			{
				if (mapping.TypeDesc != base.StringTypeDesc)
				{
					if (mapping.TypeDesc.FormatterName == "String")
					{
						if (source == "vals[i]")
						{
							if (mapping.TypeDesc.CollapseWhitespace)
							{
								this.ilg.Ldarg(0);
							}
							LocalBuilder local3 = this.ilg.GetLocal("vals");
							LocalBuilder local4 = this.ilg.GetLocal("i");
							this.ilg.LoadArrayElement(local3, local4);
							if (mapping.TypeDesc.CollapseWhitespace)
							{
								MethodInfo method5 = typeof(XmlSerializationReader).GetMethod("CollapseWhitespace", CodeGenerator.InstanceBindingFlags, null, new Type[]
								{
									typeof(string)
								}, null);
								this.ilg.Call(method5);
								return;
							}
						}
						else
						{
							MethodInfo method6 = typeof(XmlSerializationReader).GetMethod("get_Reader", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
							MethodInfo method7 = typeof(XmlReader).GetMethod((source == "Reader.Value") ? "get_Value" : "ReadElementContentAsString", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
							if (mapping.TypeDesc.CollapseWhitespace)
							{
								this.ilg.Ldarg(0);
							}
							this.ilg.Ldarg(0);
							this.ilg.Call(method6);
							this.ilg.Call(method7);
							if (mapping.TypeDesc.CollapseWhitespace)
							{
								MethodInfo method8 = typeof(XmlSerializationReader).GetMethod("CollapseWhitespace", CodeGenerator.InstanceBindingFlags, new Type[]
								{
									typeof(string)
								});
								this.ilg.Call(method8);
								return;
							}
						}
					}
					else
					{
						Type type = (source == "false") ? typeof(bool) : typeof(string);
						MethodInfo method9;
						if (mapping.TypeDesc.HasCustomFormatter)
						{
							BindingFlags bindingFlags = CodeGenerator.StaticBindingFlags;
							if ((mapping.TypeDesc.FormatterName == "ByteArrayBase64" && source == "false") || (mapping.TypeDesc.FormatterName == "ByteArrayHex" && source == "false") || mapping.TypeDesc.FormatterName == "XmlQualifiedName")
							{
								bindingFlags = CodeGenerator.InstanceBindingFlags;
								this.ilg.Ldarg(0);
							}
							method9 = typeof(XmlSerializationReader).GetMethod("To" + mapping.TypeDesc.FormatterName, bindingFlags, new Type[]
							{
								type
							});
						}
						else
						{
							method9 = typeof(XmlConvert).GetMethod("To" + mapping.TypeDesc.FormatterName, CodeGenerator.StaticBindingFlags, new Type[]
							{
								type
							});
						}
						if (source == "Reader.ReadElementString()" || source == "Reader.ReadString()")
						{
							MethodInfo method10 = typeof(XmlSerializationReader).GetMethod("get_Reader", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
							MethodInfo method11 = typeof(XmlReader).GetMethod((source == "Reader.ReadElementString()") ? "ReadElementContentAsString" : "ReadContentAsString", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
							this.ilg.Ldarg(0);
							this.ilg.Call(method10);
							this.ilg.Call(method11);
						}
						else if (source == "Reader.Value")
						{
							MethodInfo method12 = typeof(XmlSerializationReader).GetMethod("get_Reader", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
							MethodInfo method13 = typeof(XmlReader).GetMethod("get_Value", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
							this.ilg.Ldarg(0);
							this.ilg.Call(method12);
							this.ilg.Call(method13);
						}
						else if (source == "vals[i]")
						{
							LocalBuilder local5 = this.ilg.GetLocal("vals");
							LocalBuilder local6 = this.ilg.GetLocal("i");
							this.ilg.LoadArrayElement(local5, local6);
						}
						else
						{
							this.ilg.Ldc(false);
						}
						this.ilg.Call(method9);
					}
					return;
				}
				if (source == "Reader.ReadElementString()" || source == "Reader.ReadString()")
				{
					MethodInfo method14 = typeof(XmlSerializationReader).GetMethod("get_Reader", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
					MethodInfo method15 = typeof(XmlReader).GetMethod((source == "Reader.ReadElementString()") ? "ReadElementContentAsString" : "ReadContentAsString", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
					this.ilg.Ldarg(0);
					this.ilg.Call(method14);
					this.ilg.Call(method15);
					return;
				}
				if (source == "Reader.Value")
				{
					MethodInfo method16 = typeof(XmlSerializationReader).GetMethod("get_Reader", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
					MethodInfo method17 = typeof(XmlReader).GetMethod("get_Value", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
					this.ilg.Ldarg(0);
					this.ilg.Call(method16);
					this.ilg.Call(method17);
					return;
				}
				if (source == "vals[i]")
				{
					LocalBuilder local7 = this.ilg.GetLocal("vals");
					LocalBuilder local8 = this.ilg.GetLocal("i");
					this.ilg.LoadArrayElement(local7, local8);
					return;
				}
				throw Globals.NotSupported("Unexpected: " + source);
			}
		}

		// Token: 0x060041D7 RID: 16855 RVA: 0x001C243C File Offset: 0x001C103C
		private string MakeUnique(EnumMapping mapping, string name)
		{
			string text = name;
			EnumMapping enumMapping;
			if (this.Enums.TryGetValue(text, out enumMapping))
			{
				if (enumMapping == mapping)
				{
					return null;
				}
				int num = 0;
				while (enumMapping != null)
				{
					num++;
					text = name + num.ToString(CultureInfo.InvariantCulture);
					enumMapping = this.Enums[text];
				}
			}
			this.Enums.Add(text, mapping);
			return text;
		}

		// Token: 0x060041D8 RID: 16856 RVA: 0x001C249C File Offset: 0x001C109C
		private string WriteHashtable(EnumMapping mapping, string typeName, out MethodBuilder get_TableName)
		{
			get_TableName = null;
			CodeIdentifier.CheckValidIdentifier(typeName);
			string text = this.MakeUnique(mapping, typeName + "Values");
			if (text == null)
			{
				return CodeIdentifier.GetCSharpName(typeName);
			}
			string fieldName = this.MakeUnique(mapping, "_" + text);
			text = CodeIdentifier.GetCSharpName(text);
			FieldBuilder memberInfo = this.typeBuilder.DefineField(fieldName, typeof(Hashtable), FieldAttributes.Private);
			PropertyBuilder propertyBuilder = this.typeBuilder.DefineProperty(text, PropertyAttributes.None, CallingConventions.HasThis, typeof(Hashtable), null, null, null, null, null);
			this.ilg = new CodeGenerator(this.typeBuilder);
			this.ilg.BeginMethod(typeof(Hashtable), "get_" + text, Array.Empty<Type>(), Array.Empty<string>(), MethodAttributes.Private | MethodAttributes.FamANDAssem | MethodAttributes.HideBySig | MethodAttributes.SpecialName);
			this.ilg.Ldarg(0);
			this.ilg.LoadMember(memberInfo);
			this.ilg.Load(null);
			this.ilg.If(Cmp.EqualTo);
			ConstructorInfo constructor = typeof(Hashtable).GetConstructor(CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			LocalBuilder localBuilder = this.ilg.DeclareLocal(typeof(Hashtable), "h");
			this.ilg.New(constructor);
			this.ilg.Stloc(localBuilder);
			ConstantMapping[] constants = mapping.Constants;
			MethodInfo method = typeof(Hashtable).GetMethod("Add", CodeGenerator.InstanceBindingFlags, new Type[]
			{
				typeof(object),
				typeof(object)
			});
			for (int i = 0; i < constants.Length; i++)
			{
				this.ilg.Ldloc(localBuilder);
				this.ilg.Ldstr(base.GetCSharpString(constants[i].XmlName));
				this.ilg.Ldc(Enum.ToObject(mapping.TypeDesc.Type, constants[i].Value));
				this.ilg.ConvertValue(mapping.TypeDesc.Type, typeof(long));
				this.ilg.ConvertValue(typeof(long), typeof(object));
				this.ilg.Call(method);
			}
			this.ilg.Ldarg(0);
			this.ilg.Ldloc(localBuilder);
			this.ilg.StoreMember(memberInfo);
			this.ilg.EndIf();
			this.ilg.Ldarg(0);
			this.ilg.LoadMember(memberInfo);
			get_TableName = this.ilg.EndMethod();
			propertyBuilder.SetGetMethod(get_TableName);
			return text;
		}

		// Token: 0x060041D9 RID: 16857 RVA: 0x001C2738 File Offset: 0x001C1338
		private void WriteEnumMethod(EnumMapping mapping)
		{
			MethodBuilder methodInfo = null;
			if (mapping.IsFlags)
			{
				this.WriteHashtable(mapping, mapping.TypeDesc.Name, out methodInfo);
			}
			string methodName;
			base.MethodNames.TryGetValue(mapping, out methodName);
			string csharpName = mapping.TypeDesc.CSharpName;
			List<Type> list = new List<Type>();
			List<string> list2 = new List<string>();
			Type type = mapping.TypeDesc.Type;
			Type underlyingType = Enum.GetUnderlyingType(type);
			list.Add(typeof(string));
			list2.Add("s");
			this.ilg = new CodeGenerator(this.typeBuilder);
			this.ilg.BeginMethod(type, base.GetMethodBuilder(methodName), list.ToArray(), list2.ToArray(), CodeGenerator.PrivateMethodAttributes);
			ConstantMapping[] constants = mapping.Constants;
			if (mapping.IsFlags)
			{
				MethodInfo method = typeof(XmlSerializationReader).GetMethod("ToEnum", CodeGenerator.StaticBindingFlags, new Type[]
				{
					typeof(string),
					typeof(Hashtable),
					typeof(string)
				});
				this.ilg.Ldarg("s");
				this.ilg.Ldarg(0);
				this.ilg.Call(methodInfo);
				this.ilg.Ldstr(base.GetCSharpString(csharpName));
				this.ilg.Call(method);
				if (underlyingType != typeof(long))
				{
					this.ilg.ConvertValue(typeof(long), underlyingType);
				}
				this.ilg.Stloc(this.ilg.ReturnLocal);
				this.ilg.Br(this.ilg.ReturnLabel);
			}
			else
			{
				List<Label> list3 = new List<Label>();
				List<object> list4 = new List<object>();
				Label label = this.ilg.DefineLabel();
				Label label2 = this.ilg.DefineLabel();
				LocalBuilder tempLocal = this.ilg.GetTempLocal(typeof(string));
				this.ilg.Ldarg("s");
				this.ilg.Stloc(tempLocal);
				this.ilg.Ldloc(tempLocal);
				this.ilg.Brfalse(label);
				HashSet<string> hashSet = new HashSet<string>();
				foreach (ConstantMapping constantMapping in constants)
				{
					CodeIdentifier.CheckValidIdentifier(constantMapping.Name);
					if (hashSet.Add(constantMapping.XmlName))
					{
						Label label3 = this.ilg.DefineLabel();
						this.ilg.Ldloc(tempLocal);
						this.ilg.Ldstr(base.GetCSharpString(constantMapping.XmlName));
						MethodInfo method2 = typeof(string).GetMethod("op_Equality", CodeGenerator.StaticBindingFlags, new Type[]
						{
							typeof(string),
							typeof(string)
						});
						this.ilg.Call(method2);
						this.ilg.Brtrue(label3);
						list3.Add(label3);
						list4.Add(Enum.ToObject(mapping.TypeDesc.Type, constantMapping.Value));
					}
				}
				this.ilg.Br(label);
				for (int j = 0; j < list3.Count; j++)
				{
					this.ilg.MarkLabel(list3[j]);
					this.ilg.Ldc(list4[j]);
					this.ilg.Stloc(this.ilg.ReturnLocal);
					this.ilg.Br(this.ilg.ReturnLabel);
				}
				MethodInfo method3 = typeof(XmlSerializationReader).GetMethod("CreateUnknownConstantException", CodeGenerator.InstanceBindingFlags, new Type[]
				{
					typeof(string),
					typeof(Type)
				});
				this.ilg.MarkLabel(label);
				this.ilg.Ldarg(0);
				this.ilg.Ldarg("s");
				this.ilg.Ldc(mapping.TypeDesc.Type);
				this.ilg.Call(method3);
				this.ilg.Throw();
				this.ilg.MarkLabel(label2);
			}
			this.ilg.MarkLabel(this.ilg.ReturnLabel);
			this.ilg.Ldloc(this.ilg.ReturnLocal);
			this.ilg.EndMethod();
		}

		// Token: 0x060041DA RID: 16858 RVA: 0x001C2BAC File Offset: 0x001C17AC
		private void WriteDerivedTypes(StructMapping mapping, bool isTypedReturn, string returnTypeName)
		{
			for (StructMapping structMapping = mapping.DerivedMappings; structMapping != null; structMapping = structMapping.NextDerivedMapping)
			{
				this.ilg.InitElseIf();
				this.WriteQNameEqual("xsiType", structMapping.TypeName, structMapping.Namespace);
				this.ilg.AndIf();
				string methodName = base.ReferenceMapping(structMapping);
				List<Type> list = new List<Type>();
				this.ilg.Ldarg(0);
				if (structMapping.TypeDesc.IsNullable)
				{
					this.ilg.Ldarg("isNullable");
					list.Add(typeof(bool));
				}
				this.ilg.Ldc(false);
				list.Add(typeof(bool));
				MethodBuilder methodBuilder = base.EnsureMethodBuilder(this.typeBuilder, methodName, CodeGenerator.PrivateMethodAttributes, structMapping.TypeDesc.Type, list.ToArray());
				this.ilg.Call(methodBuilder);
				this.ilg.ConvertValue(methodBuilder.ReturnType, this.ilg.ReturnLocal.LocalType);
				this.ilg.Stloc(this.ilg.ReturnLocal);
				this.ilg.Br(this.ilg.ReturnLabel);
				this.WriteDerivedTypes(structMapping, isTypedReturn, returnTypeName);
			}
		}

		// Token: 0x060041DB RID: 16859 RVA: 0x001C2CE8 File Offset: 0x001C18E8
		private void WriteEnumAndArrayTypes()
		{
			foreach (TypeScope typeScope in base.Scopes)
			{
				foreach (object obj in typeScope.TypeMappings)
				{
					Mapping mapping = (Mapping)obj;
					if (mapping is EnumMapping)
					{
						EnumMapping enumMapping = (EnumMapping)mapping;
						this.ilg.InitElseIf();
						this.WriteQNameEqual("xsiType", enumMapping.TypeName, enumMapping.Namespace);
						this.ilg.AndIf();
						MethodInfo method = typeof(XmlSerializationReader).GetMethod("get_Reader", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
						MethodInfo method2 = typeof(XmlReader).GetMethod("ReadStartElement", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
						this.ilg.Ldarg(0);
						this.ilg.Call(method);
						this.ilg.Call(method2);
						string methodName = base.ReferenceMapping(enumMapping);
						LocalBuilder localBuilder = this.ilg.DeclareOrGetLocal(typeof(object), "e");
						MethodBuilder methodBuilder = base.EnsureMethodBuilder(this.typeBuilder, methodName, CodeGenerator.PrivateMethodAttributes, enumMapping.TypeDesc.Type, new Type[]
						{
							typeof(string)
						});
						MethodInfo method3 = typeof(XmlSerializationReader).GetMethod("CollapseWhitespace", CodeGenerator.InstanceBindingFlags, new Type[]
						{
							typeof(string)
						});
						MethodInfo method4 = typeof(XmlReader).GetMethod("ReadContentAsString", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
						this.ilg.Ldarg(0);
						this.ilg.Ldarg(0);
						this.ilg.Ldarg(0);
						this.ilg.Call(method);
						this.ilg.Call(method4);
						this.ilg.Call(method3);
						this.ilg.Call(methodBuilder);
						this.ilg.ConvertValue(methodBuilder.ReturnType, localBuilder.LocalType);
						this.ilg.Stloc(localBuilder);
						MethodInfo method5 = typeof(XmlSerializationReader).GetMethod("ReadEndElement", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
						this.ilg.Ldarg(0);
						this.ilg.Call(method5);
						this.ilg.Ldloc(localBuilder);
						this.ilg.Stloc(this.ilg.ReturnLocal);
						this.ilg.Br(this.ilg.ReturnLabel);
					}
					else if (mapping is ArrayMapping)
					{
						ArrayMapping arrayMapping = (ArrayMapping)mapping;
						if (arrayMapping.TypeDesc.HasDefaultConstructor)
						{
							this.ilg.InitElseIf();
							this.WriteQNameEqual("xsiType", arrayMapping.TypeName, arrayMapping.Namespace);
							this.ilg.AndIf();
							this.ilg.EnterScope();
							MemberMapping memberMapping = new MemberMapping();
							memberMapping.TypeDesc = arrayMapping.TypeDesc;
							memberMapping.Elements = arrayMapping.Elements;
							string text = "a";
							string arrayName = "z";
							XmlSerializationReaderILGen.Member member = new XmlSerializationReaderILGen.Member(this, text, arrayName, 0, memberMapping);
							TypeDesc typeDesc = arrayMapping.TypeDesc;
							LocalBuilder localBuilder2 = this.ilg.DeclareLocal(arrayMapping.TypeDesc.Type, text);
							if (arrayMapping.TypeDesc.IsValueType)
							{
								base.RaCodeGen.ILGenForCreateInstance(this.ilg, typeDesc.Type, false, false);
							}
							else
							{
								this.ilg.Load(null);
							}
							this.ilg.Stloc(localBuilder2);
							this.WriteArray(member.Source, member.ArrayName, arrayMapping, false, false, -1, 0);
							this.ilg.Ldloc(localBuilder2);
							this.ilg.Stloc(this.ilg.ReturnLocal);
							this.ilg.Br(this.ilg.ReturnLabel);
							this.ilg.ExitScope();
						}
					}
				}
			}
		}

		// Token: 0x060041DC RID: 16860 RVA: 0x001C311C File Offset: 0x001C1D1C
		private void WriteNullableMethod(NullableMapping nullableMapping)
		{
			string methodName;
			base.MethodNames.TryGetValue(nullableMapping, out methodName);
			this.ilg = new CodeGenerator(this.typeBuilder);
			this.ilg.BeginMethod(nullableMapping.TypeDesc.Type, base.GetMethodBuilder(methodName), new Type[]
			{
				typeof(bool)
			}, new string[]
			{
				"checkType"
			}, CodeGenerator.PrivateMethodAttributes);
			LocalBuilder localBuilder = this.ilg.DeclareLocal(nullableMapping.TypeDesc.Type, "o");
			this.ilg.LoadAddress(localBuilder);
			this.ilg.InitObj(nullableMapping.TypeDesc.Type);
			MethodInfo method = typeof(XmlSerializationReader).GetMethod("ReadNull", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			this.ilg.Ldarg(0);
			this.ilg.Call(method);
			this.ilg.If();
			this.ilg.Ldloc(localBuilder);
			this.ilg.Stloc(this.ilg.ReturnLocal);
			this.ilg.Br(this.ilg.ReturnLabel);
			this.ilg.EndIf();
			this.WriteElement("o", null, null, new ElementAccessor
			{
				Mapping = nullableMapping.BaseMapping,
				Any = false,
				IsNullable = nullableMapping.BaseMapping.TypeDesc.IsNullable
			}, null, null, false, false, -1, -1);
			this.ilg.Ldloc(localBuilder);
			this.ilg.Stloc(this.ilg.ReturnLocal);
			this.ilg.Br(this.ilg.ReturnLabel);
			this.ilg.MarkLabel(this.ilg.ReturnLabel);
			this.ilg.Ldloc(this.ilg.ReturnLocal);
			this.ilg.EndMethod();
		}

		// Token: 0x060041DD RID: 16861 RVA: 0x001C3302 File Offset: 0x001C1F02
		private void WriteStructMethod(StructMapping structMapping)
		{
			this.WriteLiteralStructMethod(structMapping);
		}

		// Token: 0x060041DE RID: 16862 RVA: 0x001C330C File Offset: 0x001C1F0C
		private void WriteLiteralStructMethod(StructMapping structMapping)
		{
			string methodName;
			base.MethodNames.TryGetValue(structMapping, out methodName);
			string csharpName = structMapping.TypeDesc.CSharpName;
			this.ilg = new CodeGenerator(this.typeBuilder);
			List<Type> list = new List<Type>();
			List<string> list2 = new List<string>();
			if (structMapping.TypeDesc.IsNullable)
			{
				list.Add(typeof(bool));
				list2.Add("isNullable");
			}
			list.Add(typeof(bool));
			list2.Add("checkType");
			this.ilg.BeginMethod(structMapping.TypeDesc.Type, base.GetMethodBuilder(methodName), list.ToArray(), list2.ToArray(), CodeGenerator.PrivateMethodAttributes);
			LocalBuilder localBuilder = this.ilg.DeclareLocal(typeof(XmlQualifiedName), "xsiType");
			LocalBuilder localBuilder2 = this.ilg.DeclareLocal(typeof(bool), "isNull");
			MethodInfo method = typeof(XmlSerializationReader).GetMethod("GetXsiType", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			MethodInfo method2 = typeof(XmlSerializationReader).GetMethod("ReadNull", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			Label label = this.ilg.DefineLabel();
			Label label2 = this.ilg.DefineLabel();
			this.ilg.Ldarg("checkType");
			this.ilg.Brtrue(label);
			this.ilg.Load(null);
			this.ilg.Br_S(label2);
			this.ilg.MarkLabel(label);
			this.ilg.Ldarg(0);
			this.ilg.Call(method);
			this.ilg.MarkLabel(label2);
			this.ilg.Stloc(localBuilder);
			this.ilg.Ldc(false);
			this.ilg.Stloc(localBuilder2);
			if (structMapping.TypeDesc.IsNullable)
			{
				this.ilg.Ldarg("isNullable");
				this.ilg.If();
				this.ilg.Ldarg(0);
				this.ilg.Call(method2);
				this.ilg.Stloc(localBuilder2);
				this.ilg.EndIf();
			}
			this.ilg.Ldarg("checkType");
			this.ilg.If();
			if (structMapping.TypeDesc.IsRoot)
			{
				this.ilg.Ldloc(localBuilder2);
				this.ilg.If();
				this.ilg.Ldloc(localBuilder);
				this.ilg.Load(null);
				this.ilg.If(Cmp.NotEqualTo);
				MethodInfo method3 = typeof(XmlSerializationReader).GetMethod("ReadTypedNull", CodeGenerator.InstanceBindingFlags, new Type[]
				{
					localBuilder.LocalType
				});
				this.ilg.Ldarg(0);
				this.ilg.Ldloc(localBuilder);
				this.ilg.Call(method3);
				this.ilg.Stloc(this.ilg.ReturnLocal);
				this.ilg.Br(this.ilg.ReturnLabel);
				this.ilg.Else();
				if (structMapping.TypeDesc.IsValueType)
				{
					throw Globals.NotSupported(SR.Arg_NeverValueType);
				}
				this.ilg.Load(null);
				this.ilg.Stloc(this.ilg.ReturnLocal);
				this.ilg.Br(this.ilg.ReturnLabel);
				this.ilg.EndIf();
				this.ilg.EndIf();
			}
			this.ilg.Ldloc(typeof(XmlQualifiedName), "xsiType");
			this.ilg.Load(null);
			this.ilg.Ceq();
			if (!structMapping.TypeDesc.IsRoot)
			{
				label = this.ilg.DefineLabel();
				label2 = this.ilg.DefineLabel();
				this.ilg.Brtrue(label);
				this.WriteQNameEqual("xsiType", structMapping.TypeName, structMapping.Namespace);
				this.ilg.Br_S(label2);
				this.ilg.MarkLabel(label);
				this.ilg.Ldc(true);
				this.ilg.MarkLabel(label2);
			}
			this.ilg.If();
			if (structMapping.TypeDesc.IsRoot)
			{
				ConstructorInfo constructor = typeof(XmlQualifiedName).GetConstructor(CodeGenerator.InstanceBindingFlags, new Type[]
				{
					typeof(string),
					typeof(string)
				});
				MethodInfo method4 = typeof(XmlSerializationReader).GetMethod("ReadTypedPrimitive", CodeGenerator.InstanceBindingFlags, new Type[]
				{
					typeof(XmlQualifiedName)
				});
				this.ilg.Ldarg(0);
				this.ilg.Ldstr("anyType");
				this.ilg.Ldstr("http://www.w3.org/2001/XMLSchema");
				this.ilg.New(constructor);
				this.ilg.Call(method4);
				this.ilg.Stloc(this.ilg.ReturnLocal);
				this.ilg.Br(this.ilg.ReturnLabel);
			}
			this.WriteDerivedTypes(structMapping, !structMapping.TypeDesc.IsRoot, csharpName);
			if (structMapping.TypeDesc.IsRoot)
			{
				this.WriteEnumAndArrayTypes();
			}
			this.ilg.Else();
			if (structMapping.TypeDesc.IsRoot)
			{
				MethodInfo method5 = typeof(XmlSerializationReader).GetMethod("ReadTypedPrimitive", CodeGenerator.InstanceBindingFlags, new Type[]
				{
					localBuilder.LocalType
				});
				this.ilg.Ldarg(0);
				this.ilg.Ldloc(localBuilder);
				this.ilg.Call(method5);
				this.ilg.Stloc(this.ilg.ReturnLocal);
				this.ilg.Br(this.ilg.ReturnLabel);
			}
			else
			{
				MethodInfo method6 = typeof(XmlSerializationReader).GetMethod("CreateUnknownTypeException", CodeGenerator.InstanceBindingFlags, new Type[]
				{
					typeof(XmlQualifiedName)
				});
				this.ilg.Ldarg(0);
				this.ilg.Ldloc(localBuilder);
				this.ilg.Call(method6);
				this.ilg.Throw();
			}
			this.ilg.EndIf();
			this.ilg.EndIf();
			if (structMapping.TypeDesc.IsNullable)
			{
				this.ilg.Ldloc(typeof(bool), "isNull");
				this.ilg.If();
				this.ilg.Load(null);
				this.ilg.Stloc(this.ilg.ReturnLocal);
				this.ilg.Br(this.ilg.ReturnLabel);
				this.ilg.EndIf();
			}
			if (structMapping.TypeDesc.IsAbstract)
			{
				MethodInfo method7 = typeof(XmlSerializationReader).GetMethod("CreateAbstractTypeException", CodeGenerator.InstanceBindingFlags, new Type[]
				{
					typeof(string),
					typeof(string)
				});
				this.ilg.Ldarg(0);
				this.ilg.Ldstr(base.GetCSharpString(structMapping.TypeName));
				this.ilg.Ldstr(base.GetCSharpString(structMapping.Namespace));
				this.ilg.Call(method7);
				this.ilg.Throw();
			}
			else
			{
				if (structMapping.TypeDesc.Type != null && typeof(XmlSchemaObject).IsAssignableFrom(structMapping.TypeDesc.Type))
				{
					MethodInfo method8 = typeof(XmlSerializationReader).GetMethod("set_DecodeName", CodeGenerator.InstanceBindingFlags, new Type[]
					{
						typeof(bool)
					});
					this.ilg.Ldarg(0);
					this.ilg.Ldc(false);
					this.ilg.Call(method8);
				}
				this.WriteCreateMapping(structMapping, "o");
				LocalBuilder local = this.ilg.GetLocal("o");
				MemberMapping[] settableMembers = TypeScope.GetSettableMembers(structMapping, this.memberInfos);
				XmlSerializationReaderILGen.Member member = null;
				XmlSerializationReaderILGen.Member member2 = null;
				XmlSerializationReaderILGen.Member member3 = null;
				bool flag = structMapping.HasExplicitSequence();
				List<XmlSerializationReaderILGen.Member> list3 = new List<XmlSerializationReaderILGen.Member>(settableMembers.Length);
				List<XmlSerializationReaderILGen.Member> list4 = new List<XmlSerializationReaderILGen.Member>(settableMembers.Length);
				List<XmlSerializationReaderILGen.Member> list5 = new List<XmlSerializationReaderILGen.Member>(settableMembers.Length);
				for (int i = 0; i < settableMembers.Length; i++)
				{
					MemberMapping memberMapping = settableMembers[i];
					CodeIdentifier.CheckValidIdentifier(memberMapping.Name);
					string stringForMember = base.RaCodeGen.GetStringForMember("o", memberMapping.Name, structMapping.TypeDesc);
					XmlSerializationReaderILGen.Member member4 = new XmlSerializationReaderILGen.Member(this, stringForMember, "a", i, memberMapping, this.GetChoiceIdentifierSource(memberMapping, "o", structMapping.TypeDesc));
					if (!memberMapping.IsSequence)
					{
						member4.ParamsReadSource = "paramsRead[" + i.ToString(CultureInfo.InvariantCulture) + "]";
					}
					member4.IsNullable = memberMapping.TypeDesc.IsNullable;
					if (memberMapping.CheckSpecified == SpecifiedAccessor.ReadWrite)
					{
						member4.CheckSpecifiedSource = base.RaCodeGen.GetStringForMember("o", memberMapping.Name + "Specified", structMapping.TypeDesc);
					}
					if (memberMapping.Text != null)
					{
						member = member4;
					}
					if (memberMapping.Attribute != null && memberMapping.Attribute.Any)
					{
						member3 = member4;
					}
					if (!flag)
					{
						for (int j = 0; j < memberMapping.Elements.Length; j++)
						{
							if (memberMapping.Elements[j].Any && (memberMapping.Elements[j].Name == null || memberMapping.Elements[j].Name.Length == 0))
							{
								member2 = member4;
								break;
							}
						}
					}
					else if (memberMapping.IsParticle && !memberMapping.IsSequence)
					{
						StructMapping structMapping2;
						structMapping.FindDeclaringMapping(memberMapping, out structMapping2, structMapping.TypeName);
						throw new InvalidOperationException(SR.Format(SR.XmlSequenceHierarchy, new object[]
						{
							structMapping.TypeDesc.FullName,
							memberMapping.Name,
							structMapping2.TypeDesc.FullName,
							"Order"
						}));
					}
					if (memberMapping.Attribute == null && memberMapping.Elements.Length == 1 && memberMapping.Elements[0].Mapping is ArrayMapping)
					{
						list5.Add(new XmlSerializationReaderILGen.Member(this, stringForMember, stringForMember, "a", i, memberMapping, this.GetChoiceIdentifierSource(memberMapping, "o", structMapping.TypeDesc))
						{
							CheckSpecifiedSource = member4.CheckSpecifiedSource
						});
					}
					else
					{
						list5.Add(member4);
					}
					if (memberMapping.TypeDesc.IsArrayLike)
					{
						list3.Add(member4);
						if (memberMapping.TypeDesc.IsArrayLike && (memberMapping.Elements.Length != 1 || !(memberMapping.Elements[0].Mapping is ArrayMapping)))
						{
							member4.ParamsReadSource = null;
							if (member4 != member && member4 != member2)
							{
								list4.Add(member4);
							}
						}
						else if (!memberMapping.TypeDesc.IsArray)
						{
							member4.ParamsReadSource = null;
						}
					}
				}
				if (member2 != null)
				{
					list4.Add(member2);
				}
				if (member != null && member != member2)
				{
					list4.Add(member);
				}
				XmlSerializationReaderILGen.Member[] members = list3.ToArray();
				XmlSerializationReaderILGen.Member[] members2 = list4.ToArray();
				XmlSerializationReaderILGen.Member[] members3 = list5.ToArray();
				this.WriteMemberBegin(members);
				this.WriteParamsRead(settableMembers.Length);
				this.WriteAttributes(members3, member3, "UnknownNode", local);
				if (member3 != null)
				{
					this.WriteMemberEnd(members);
				}
				MethodInfo method9 = typeof(XmlSerializationReader).GetMethod("get_Reader", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				MethodInfo method10 = typeof(XmlReader).GetMethod("MoveToElement", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				this.ilg.Ldarg(0);
				this.ilg.Call(method9);
				this.ilg.Call(method10);
				this.ilg.Pop();
				MethodInfo method11 = typeof(XmlReader).GetMethod("get_IsEmptyElement", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				this.ilg.Ldarg(0);
				this.ilg.Call(method9);
				this.ilg.Call(method11);
				this.ilg.If();
				MethodInfo method12 = typeof(XmlReader).GetMethod("Skip", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				this.ilg.Ldarg(0);
				this.ilg.Call(method9);
				this.ilg.Call(method12);
				this.WriteMemberEnd(members2);
				this.ilg.Ldloc(local);
				this.ilg.Stloc(this.ilg.ReturnLocal);
				this.ilg.Br(this.ilg.ReturnLabel);
				this.ilg.EndIf();
				MethodInfo method13 = typeof(XmlReader).GetMethod("ReadStartElement", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				this.ilg.Ldarg(0);
				this.ilg.Call(method9);
				this.ilg.Call(method13);
				if (this.IsSequence(members3))
				{
					this.ilg.Ldc(0);
					this.ilg.Stloc(typeof(int), "state");
				}
				this.WriteWhileNotLoopStart();
				string text = "UnknownNode((object)o, " + this.ExpectedElements(members3) + ");";
				this.WriteMemberElements(members3, text, text, member2, member);
				MethodInfo method14 = typeof(XmlReader).GetMethod("MoveToContent", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				this.ilg.Ldarg(0);
				this.ilg.Call(method9);
				this.ilg.Call(method14);
				this.ilg.Pop();
				this.WriteWhileLoopEnd();
				this.WriteMemberEnd(members2);
				MethodInfo method15 = typeof(XmlSerializationReader).GetMethod("ReadEndElement", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				this.ilg.Ldarg(0);
				this.ilg.Call(method15);
				this.ilg.Ldloc(structMapping.TypeDesc.Type, "o");
				this.ilg.Stloc(this.ilg.ReturnLocal);
			}
			this.ilg.MarkLabel(this.ilg.ReturnLabel);
			this.ilg.Ldloc(this.ilg.ReturnLocal);
			this.ilg.EndMethod();
		}

		// Token: 0x060041DF RID: 16863 RVA: 0x001C4184 File Offset: 0x001C2D84
		private void WriteQNameEqual(string source, string name, string ns)
		{
			this.WriteID(name);
			this.WriteID(ns);
			MethodInfo method = typeof(XmlQualifiedName).GetMethod("get_Name", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			MethodInfo method2 = typeof(XmlQualifiedName).GetMethod("get_Namespace", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			Label label = this.ilg.DefineLabel();
			Label label2 = this.ilg.DefineLabel();
			LocalBuilder local = this.ilg.GetLocal(source);
			this.ilg.Ldloc(local);
			this.ilg.Call(method);
			this.ilg.Ldarg(0);
			this.ilg.LoadMember(this._idNameFields[name ?? string.Empty]);
			this.ilg.Bne(label2);
			this.ilg.Ldloc(local);
			this.ilg.Call(method2);
			this.ilg.Ldarg(0);
			this.ilg.LoadMember(this._idNameFields[ns ?? string.Empty]);
			this.ilg.Ceq();
			this.ilg.Br_S(label);
			this.ilg.MarkLabel(label2);
			this.ilg.Ldc(false);
			this.ilg.MarkLabel(label);
		}

		// Token: 0x060041E0 RID: 16864 RVA: 0x001C42D6 File Offset: 0x001C2ED6
		private void WriteXmlNodeEqual(string source, string name, string ns)
		{
			this.WriteXmlNodeEqual(source, name, ns, true);
		}

		// Token: 0x060041E1 RID: 16865 RVA: 0x001C42E4 File Offset: 0x001C2EE4
		private void WriteXmlNodeEqual(string source, string name, string ns, bool doAndIf)
		{
			bool flag = string.IsNullOrEmpty(name);
			if (!flag)
			{
				this.WriteID(name);
			}
			this.WriteID(ns);
			MethodInfo method = typeof(XmlSerializationReader).GetMethod("get_" + source, CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			MethodInfo method2 = typeof(XmlReader).GetMethod("get_LocalName", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			MethodInfo method3 = typeof(XmlReader).GetMethod("get_NamespaceURI", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			Label label = this.ilg.DefineLabel();
			Label label2 = this.ilg.DefineLabel();
			if (!flag)
			{
				this.ilg.Ldarg(0);
				this.ilg.Call(method);
				this.ilg.Call(method2);
				this.ilg.Ldarg(0);
				this.ilg.LoadMember(this._idNameFields[name ?? string.Empty]);
				this.ilg.Bne(label);
			}
			this.ilg.Ldarg(0);
			this.ilg.Call(method);
			this.ilg.Call(method3);
			this.ilg.Ldarg(0);
			this.ilg.LoadMember(this._idNameFields[ns ?? string.Empty]);
			this.ilg.Ceq();
			if (!flag)
			{
				this.ilg.Br_S(label2);
				this.ilg.MarkLabel(label);
				this.ilg.Ldc(false);
				this.ilg.MarkLabel(label2);
			}
			if (doAndIf)
			{
				this.ilg.AndIf();
			}
		}

		// Token: 0x060041E2 RID: 16866 RVA: 0x001C4488 File Offset: 0x001C3088
		private void WriteID(string name)
		{
			if (name == null)
			{
				name = "";
			}
			string text;
			if (!this._idNames.TryGetValue(name, out text))
			{
				text = this.NextIdName(name);
				this._idNames.Add(name, text);
				this._idNameFields.Add(name, this.typeBuilder.DefineField(text, typeof(string), FieldAttributes.Private));
			}
		}

		// Token: 0x060041E3 RID: 16867 RVA: 0x001C44E8 File Offset: 0x001C30E8
		private void WriteAttributes(XmlSerializationReaderILGen.Member[] members, XmlSerializationReaderILGen.Member anyAttribute, string elseCall, LocalBuilder firstParam)
		{
			int num = 0;
			XmlSerializationReaderILGen.Member member = null;
			List<AttributeAccessor> list = new List<AttributeAccessor>();
			MethodInfo method = typeof(XmlSerializationReader).GetMethod("get_Reader", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			MethodInfo method2 = typeof(XmlReader).GetMethod("MoveToNextAttribute", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			this.ilg.WhileBegin();
			foreach (XmlSerializationReaderILGen.Member member2 in members)
			{
				if (member2.Mapping.Xmlns != null)
				{
					member = member2;
				}
				else if (!member2.Mapping.Ignore)
				{
					AttributeAccessor attribute = member2.Mapping.Attribute;
					if (attribute != null && !attribute.Any)
					{
						list.Add(attribute);
						if (num++ > 0)
						{
							this.ilg.InitElseIf();
						}
						else
						{
							this.ilg.InitIf();
						}
						if (member2.ParamsReadSource != null)
						{
							this.ILGenParamsReadSource(member2.ParamsReadSource);
							this.ilg.Ldc(false);
							this.ilg.AndIf(Cmp.EqualTo);
						}
						if (attribute.IsSpecialXmlNamespace)
						{
							this.WriteXmlNodeEqual("Reader", attribute.Name, "http://www.w3.org/XML/1998/namespace");
						}
						else
						{
							this.WriteXmlNodeEqual("Reader", attribute.Name, (attribute.Form == XmlSchemaForm.Qualified) ? attribute.Namespace : "");
						}
						this.WriteAttribute(member2);
					}
				}
			}
			if (num > 0)
			{
				this.ilg.InitElseIf();
			}
			else
			{
				this.ilg.InitIf();
			}
			if (member != null)
			{
				MethodInfo method3 = typeof(XmlSerializationReader).GetMethod("IsXmlnsAttribute", CodeGenerator.InstanceBindingFlags, new Type[]
				{
					typeof(string)
				});
				MethodInfo method4 = typeof(XmlReader).GetMethod("get_Name", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				MethodInfo method5 = typeof(XmlReader).GetMethod("get_LocalName", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				MethodInfo method6 = typeof(XmlReader).GetMethod("get_Value", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				this.ilg.Ldarg(0);
				this.ilg.Ldarg(0);
				this.ilg.Call(method);
				this.ilg.Call(method4);
				this.ilg.Call(method3);
				this.ilg.Ldc(true);
				this.ilg.AndIf(Cmp.EqualTo);
				base.ILGenLoad(member.Source);
				this.ilg.Load(null);
				this.ilg.If(Cmp.EqualTo);
				this.WriteSourceBegin(member.Source);
				ConstructorInfo constructor = member.Mapping.TypeDesc.Type.GetConstructor(CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				this.ilg.New(constructor);
				this.WriteSourceEnd(member.Source, member.Mapping.TypeDesc.Type);
				this.ilg.EndIf();
				Label label = this.ilg.DefineLabel();
				Label label2 = this.ilg.DefineLabel();
				MethodInfo method7 = member.Mapping.TypeDesc.Type.GetMethod("Add", CodeGenerator.InstanceBindingFlags, new Type[]
				{
					typeof(string),
					typeof(string)
				});
				MethodInfo method8 = typeof(string).GetMethod("get_Length", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				base.ILGenLoad(member.ArraySource, member.Mapping.TypeDesc.Type);
				this.ilg.Ldarg(0);
				this.ilg.Call(method);
				this.ilg.Call(method4);
				this.ilg.Call(method8);
				this.ilg.Ldc(5);
				this.ilg.Beq(label);
				this.ilg.Ldarg(0);
				this.ilg.Call(method);
				this.ilg.Call(method5);
				this.ilg.Br(label2);
				this.ilg.MarkLabel(label);
				this.ilg.Ldstr(string.Empty);
				this.ilg.MarkLabel(label2);
				this.ilg.Ldarg(0);
				this.ilg.Call(method);
				this.ilg.Call(method6);
				this.ilg.Call(method7);
				this.ilg.Else();
			}
			else
			{
				MethodInfo method9 = typeof(XmlSerializationReader).GetMethod("IsXmlnsAttribute", CodeGenerator.InstanceBindingFlags, new Type[]
				{
					typeof(string)
				});
				MethodInfo method10 = typeof(XmlReader).GetMethod("get_Name", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				this.ilg.Ldarg(0);
				this.ilg.Ldarg(0);
				this.ilg.Call(method);
				this.ilg.Call(method10);
				this.ilg.Call(method9);
				this.ilg.Ldc(false);
				this.ilg.AndIf(Cmp.EqualTo);
			}
			if (anyAttribute != null)
			{
				LocalBuilder localBuilder = this.ilg.DeclareOrGetLocal(typeof(XmlAttribute), "attr");
				MethodInfo method11 = typeof(XmlSerializationReader).GetMethod("get_Document", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				MethodInfo method12 = typeof(XmlDocument).GetMethod("ReadNode", CodeGenerator.InstanceBindingFlags, new Type[]
				{
					typeof(XmlReader)
				});
				this.ilg.Ldarg(0);
				this.ilg.Call(method11);
				this.ilg.Ldarg(0);
				this.ilg.Call(method);
				this.ilg.Call(method12);
				this.ilg.ConvertValue(method12.ReturnType, localBuilder.LocalType);
				this.ilg.Stloc(localBuilder);
				MethodInfo method13 = typeof(XmlSerializationReader).GetMethod("ParseWsdlArrayType", CodeGenerator.InstanceBindingFlags, new Type[]
				{
					localBuilder.LocalType
				});
				this.ilg.Ldarg(0);
				this.ilg.Ldloc(localBuilder);
				this.ilg.Call(method13);
				this.WriteAttribute(anyAttribute);
			}
			else
			{
				List<Type> list2 = new List<Type>();
				this.ilg.Ldarg(0);
				list2.Add(typeof(object));
				this.ilg.Ldloc(firstParam);
				this.ilg.ConvertValue(firstParam.LocalType, typeof(object));
				if (list.Count > 0)
				{
					string text = "";
					for (int j = 0; j < list.Count; j++)
					{
						AttributeAccessor attributeAccessor = list[j];
						if (j > 0)
						{
							text += ", ";
						}
						text += (attributeAccessor.IsSpecialXmlNamespace ? "http://www.w3.org/XML/1998/namespace" : (((attributeAccessor.Form == XmlSchemaForm.Qualified) ? attributeAccessor.Namespace : "") + ":" + attributeAccessor.Name));
					}
					list2.Add(typeof(string));
					this.ilg.Ldstr(text);
				}
				MethodInfo method14 = typeof(XmlSerializationReader).GetMethod(elseCall, CodeGenerator.InstanceBindingFlags, list2.ToArray());
				this.ilg.Call(method14);
			}
			this.ilg.EndIf();
			this.ilg.WhileBeginCondition();
			this.ilg.Ldarg(0);
			this.ilg.Call(method);
			this.ilg.Call(method2);
			this.ilg.WhileEndCondition();
			this.ilg.WhileEnd();
		}

		// Token: 0x060041E4 RID: 16868 RVA: 0x001C4CA8 File Offset: 0x001C38A8
		private void WriteAttribute(XmlSerializationReaderILGen.Member member)
		{
			AttributeAccessor attribute = member.Mapping.Attribute;
			if (attribute.Mapping is SpecialMapping)
			{
				SpecialMapping specialMapping = (SpecialMapping)attribute.Mapping;
				if (specialMapping.TypeDesc.Kind == TypeKind.Attribute)
				{
					this.WriteSourceBegin(member.ArraySource);
					this.ilg.Ldloc("attr");
					this.WriteSourceEnd(member.ArraySource, member.Mapping.TypeDesc.IsArrayLike ? member.Mapping.TypeDesc.ArrayElementTypeDesc.Type : member.Mapping.TypeDesc.Type);
				}
				else
				{
					if (!specialMapping.TypeDesc.CanBeAttributeValue)
					{
						throw new InvalidOperationException(SR.XmlInternalError);
					}
					LocalBuilder local = this.ilg.GetLocal("attr");
					this.ilg.Ldloc(local);
					if (local.LocalType == typeof(XmlAttribute))
					{
						this.ilg.Load(null);
						this.ilg.Cne();
					}
					else
					{
						this.ilg.IsInst(typeof(XmlAttribute));
					}
					this.ilg.If();
					this.WriteSourceBegin(member.ArraySource);
					this.ilg.Ldloc(local);
					this.ilg.ConvertValue(local.LocalType, typeof(XmlAttribute));
					this.WriteSourceEnd(member.ArraySource, member.Mapping.TypeDesc.IsArrayLike ? member.Mapping.TypeDesc.ArrayElementTypeDesc.Type : member.Mapping.TypeDesc.Type);
					this.ilg.EndIf();
				}
			}
			else if (attribute.IsList)
			{
				LocalBuilder localBuilder = this.ilg.DeclareOrGetLocal(typeof(string), "listValues");
				LocalBuilder localBuilder2 = this.ilg.DeclareOrGetLocal(typeof(string[]), "vals");
				MethodInfo method = typeof(string).GetMethod("Split", CodeGenerator.InstanceBindingFlags, new Type[]
				{
					typeof(char[])
				});
				MethodInfo method2 = typeof(XmlSerializationReader).GetMethod("get_Reader", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				MethodInfo method3 = typeof(XmlReader).GetMethod("get_Value", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				this.ilg.Ldarg(0);
				this.ilg.Call(method2);
				this.ilg.Call(method3);
				this.ilg.Stloc(localBuilder);
				this.ilg.Ldloc(localBuilder);
				this.ilg.Load(null);
				this.ilg.Call(method);
				this.ilg.Stloc(localBuilder2);
				LocalBuilder local2 = this.ilg.DeclareOrGetLocal(typeof(int), "i");
				this.ilg.For(local2, 0, localBuilder2);
				string arraySource = this.GetArraySource(member.Mapping.TypeDesc, member.ArrayName);
				this.WriteSourceBegin(arraySource);
				this.WritePrimitive(attribute.Mapping, "vals[i]");
				this.WriteSourceEnd(arraySource, member.Mapping.TypeDesc.ArrayElementTypeDesc.Type);
				this.ilg.EndFor();
			}
			else
			{
				this.WriteSourceBegin(member.ArraySource);
				this.WritePrimitive(attribute.Mapping, attribute.IsList ? "vals[i]" : "Reader.Value");
				this.WriteSourceEnd(member.ArraySource, member.Mapping.TypeDesc.IsArrayLike ? member.Mapping.TypeDesc.ArrayElementTypeDesc.Type : member.Mapping.TypeDesc.Type);
			}
			if (member.Mapping.CheckSpecified == SpecifiedAccessor.ReadWrite && member.CheckSpecifiedSource != null && member.CheckSpecifiedSource.Length > 0)
			{
				this.ILGenSet(member.CheckSpecifiedSource, true);
			}
			if (member.ParamsReadSource != null)
			{
				this.ILGenParamsReadSource(member.ParamsReadSource, true);
			}
		}

		// Token: 0x060041E5 RID: 16869 RVA: 0x001C50C0 File Offset: 0x001C3CC0
		private void WriteMemberBegin(XmlSerializationReaderILGen.Member[] members)
		{
			foreach (XmlSerializationReaderILGen.Member member in members)
			{
				if (member.IsArrayLike)
				{
					string arrayName = member.ArrayName;
					string name = "c" + arrayName;
					TypeDesc typeDesc = member.Mapping.TypeDesc;
					if (member.Mapping.TypeDesc.IsArray)
					{
						this.WriteArrayLocalDecl(typeDesc.CSharpName, arrayName, "null", typeDesc);
						this.ilg.Ldc(0);
						this.ilg.Stloc(typeof(int), name);
						if (member.Mapping.ChoiceIdentifier != null)
						{
							this.WriteArrayLocalDecl(member.Mapping.ChoiceIdentifier.Mapping.TypeDesc.CSharpName + "[]", member.ChoiceArrayName, "null", member.Mapping.ChoiceIdentifier.Mapping.TypeDesc);
							this.ilg.Ldc(0);
							this.ilg.Stloc(typeof(int), "c" + member.ChoiceArrayName);
						}
					}
					else if (member.Source[member.Source.Length - 1] == '(' || member.Source[member.Source.Length - 1] == '{')
					{
						this.WriteCreateInstance(arrayName, typeDesc.CannotNew, typeDesc.Type);
						this.WriteSourceBegin(member.Source);
						this.ilg.Ldloc(this.ilg.GetLocal(arrayName));
						this.WriteSourceEnd(member.Source, typeDesc.Type);
					}
					else
					{
						if (member.IsList && !member.Mapping.ReadOnly && member.Mapping.TypeDesc.IsNullable)
						{
							base.ILGenLoad(member.Source, typeof(object));
							this.ilg.Load(null);
							this.ilg.If(Cmp.EqualTo);
							if (!member.Mapping.TypeDesc.HasDefaultConstructor)
							{
								MethodInfo method = typeof(XmlSerializationReader).GetMethod("CreateReadOnlyCollectionException", CodeGenerator.InstanceBindingFlags, new Type[]
								{
									typeof(string)
								});
								this.ilg.Ldarg(0);
								this.ilg.Ldstr(base.GetCSharpString(member.Mapping.TypeDesc.CSharpName));
								this.ilg.Call(method);
								this.ilg.Throw();
							}
							else
							{
								this.WriteSourceBegin(member.Source);
								base.RaCodeGen.ILGenForCreateInstance(this.ilg, member.Mapping.TypeDesc.Type, typeDesc.CannotNew, true);
								this.WriteSourceEnd(member.Source, member.Mapping.TypeDesc.Type);
							}
							this.ilg.EndIf();
						}
						this.WriteLocalDecl(arrayName, new SourceInfo(member.Source, member.Source, member.Mapping.MemberInfo, member.Mapping.TypeDesc.Type, this.ilg));
					}
				}
			}
		}

		// Token: 0x060041E6 RID: 16870 RVA: 0x001C53F0 File Offset: 0x001C3FF0
		private string ExpectedElements(XmlSerializationReaderILGen.Member[] members)
		{
			if (this.IsSequence(members))
			{
				return "null";
			}
			string text = string.Empty;
			bool flag = true;
			foreach (XmlSerializationReaderILGen.Member member in members)
			{
				if (member.Mapping.Xmlns == null && !member.Mapping.Ignore && !member.Mapping.IsText && !member.Mapping.IsAttribute)
				{
					foreach (ElementAccessor elementAccessor in member.Mapping.Elements)
					{
						string str = (elementAccessor.Form == XmlSchemaForm.Qualified) ? elementAccessor.Namespace : "";
						if (!elementAccessor.Any || (elementAccessor.Name != null && elementAccessor.Name.Length != 0))
						{
							if (!flag)
							{
								text += ", ";
							}
							text = text + str + ":" + elementAccessor.Name;
							flag = false;
						}
					}
				}
			}
			return ReflectionAwareILGen.GetQuotedCSharpString(text);
		}

		// Token: 0x060041E7 RID: 16871 RVA: 0x001C54FC File Offset: 0x001C40FC
		private void WriteMemberElements(XmlSerializationReaderILGen.Member[] members, string elementElseString, string elseString, XmlSerializationReaderILGen.Member anyElement, XmlSerializationReaderILGen.Member anyText)
		{
			if (anyText != null)
			{
				this.ilg.Load(null);
				this.ilg.Stloc(typeof(string), "tmp");
			}
			MethodInfo method = typeof(XmlReader).GetMethod("get_NodeType", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			MethodInfo method2 = typeof(XmlSerializationReader).GetMethod("get_Reader", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			int intVar = 1;
			this.ilg.Ldarg(0);
			this.ilg.Call(method2);
			this.ilg.Call(method);
			this.ilg.Ldc(intVar);
			this.ilg.If(Cmp.EqualTo);
			this.WriteMemberElementsIf(members, anyElement, elementElseString);
			if (anyText != null)
			{
				this.WriteMemberText(anyText, elseString);
			}
			this.ilg.Else();
			this.ILGenElseString(elseString);
			this.ilg.EndIf();
		}

		// Token: 0x060041E8 RID: 16872 RVA: 0x001C55E4 File Offset: 0x001C41E4
		private void WriteMemberText(XmlSerializationReaderILGen.Member anyText, string elseString)
		{
			this.ilg.InitElseIf();
			Label label = this.ilg.DefineLabel();
			Label label2 = this.ilg.DefineLabel();
			MethodInfo method = typeof(XmlSerializationReader).GetMethod("get_Reader", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			MethodInfo method2 = typeof(XmlReader).GetMethod("get_NodeType", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			this.ilg.Ldarg(0);
			this.ilg.Call(method);
			this.ilg.Call(method2);
			this.ilg.Ldc(XmlNodeType.Text);
			this.ilg.Ceq();
			this.ilg.Brtrue(label);
			this.ilg.Ldarg(0);
			this.ilg.Call(method);
			this.ilg.Call(method2);
			this.ilg.Ldc(XmlNodeType.CDATA);
			this.ilg.Ceq();
			this.ilg.Brtrue(label);
			this.ilg.Ldarg(0);
			this.ilg.Call(method);
			this.ilg.Call(method2);
			this.ilg.Ldc(XmlNodeType.Whitespace);
			this.ilg.Ceq();
			this.ilg.Brtrue(label);
			this.ilg.Ldarg(0);
			this.ilg.Call(method);
			this.ilg.Call(method2);
			this.ilg.Ldc(XmlNodeType.SignificantWhitespace);
			this.ilg.Ceq();
			this.ilg.Br(label2);
			this.ilg.MarkLabel(label);
			this.ilg.Ldc(true);
			this.ilg.MarkLabel(label2);
			this.ilg.AndIf();
			if (anyText != null)
			{
				this.WriteText(anyText);
			}
		}

		// Token: 0x060041E9 RID: 16873 RVA: 0x001C57C0 File Offset: 0x001C43C0
		private void WriteText(XmlSerializationReaderILGen.Member member)
		{
			TextAccessor text = member.Mapping.Text;
			if (!(text.Mapping is SpecialMapping))
			{
				if (member.IsArrayLike)
				{
					this.WriteSourceBegin(member.ArraySource);
					if (text.Mapping.TypeDesc.CollapseWhitespace)
					{
						this.ilg.Ldarg(0);
					}
					MethodInfo method = typeof(XmlSerializationReader).GetMethod("get_Reader", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
					MethodInfo method2 = typeof(XmlReader).GetMethod("ReadContentAsString", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
					this.ilg.Ldarg(0);
					this.ilg.Call(method);
					this.ilg.Call(method2);
					if (text.Mapping.TypeDesc.CollapseWhitespace)
					{
						MethodInfo method3 = typeof(XmlSerializationReader).GetMethod("CollapseWhitespace", CodeGenerator.InstanceBindingFlags, new Type[]
						{
							typeof(string)
						});
						this.ilg.Call(method3);
					}
				}
				else if (text.Mapping.TypeDesc == base.StringTypeDesc || text.Mapping.TypeDesc.FormatterName == "String")
				{
					LocalBuilder local = this.ilg.GetLocal("tmp");
					MethodInfo method4 = typeof(XmlSerializationReader).GetMethod("ReadString", CodeGenerator.InstanceBindingFlags, new Type[]
					{
						typeof(string),
						typeof(bool)
					});
					this.ilg.Ldarg(0);
					this.ilg.Ldloc(local);
					this.ilg.Ldc(text.Mapping.TypeDesc.CollapseWhitespace);
					this.ilg.Call(method4);
					this.ilg.Stloc(local);
					this.WriteSourceBegin(member.ArraySource);
					this.ilg.Ldloc(local);
				}
				else
				{
					this.WriteSourceBegin(member.ArraySource);
					this.WritePrimitive(text.Mapping, "Reader.ReadString()");
				}
				this.WriteSourceEnd(member.ArraySource, text.Mapping.TypeDesc.Type);
				return;
			}
			SpecialMapping specialMapping = (SpecialMapping)text.Mapping;
			this.WriteSourceBeginTyped(member.ArraySource, specialMapping.TypeDesc);
			TypeKind kind = specialMapping.TypeDesc.Kind;
			if (kind == TypeKind.Node)
			{
				MethodInfo method5 = typeof(XmlSerializationReader).GetMethod("get_Reader", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				MethodInfo method6 = typeof(XmlReader).GetMethod("ReadContentAsString", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				MethodInfo method7 = typeof(XmlSerializationReader).GetMethod("get_Document", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				MethodInfo method8 = typeof(XmlDocument).GetMethod("CreateTextNode", CodeGenerator.InstanceBindingFlags, new Type[]
				{
					typeof(string)
				});
				this.ilg.Ldarg(0);
				this.ilg.Call(method7);
				this.ilg.Ldarg(0);
				this.ilg.Call(method5);
				this.ilg.Call(method6);
				this.ilg.Call(method8);
				this.WriteSourceEnd(member.ArraySource, specialMapping.TypeDesc.Type);
				return;
			}
			throw new InvalidOperationException(SR.XmlInternalError);
		}

		// Token: 0x060041EA RID: 16874 RVA: 0x001C5B2C File Offset: 0x001C472C
		private void WriteMemberElementsElse(XmlSerializationReaderILGen.Member anyElement, string elementElseString)
		{
			if (anyElement != null)
			{
				ElementAccessor[] elements = anyElement.Mapping.Elements;
				for (int i = 0; i < elements.Length; i++)
				{
					ElementAccessor elementAccessor = elements[i];
					if (elementAccessor.Any && elementAccessor.Name.Length == 0)
					{
						this.WriteElement(anyElement.ArraySource, anyElement.ArrayName, anyElement.ChoiceArraySource, elementAccessor, anyElement.Mapping.ChoiceIdentifier, (anyElement.Mapping.CheckSpecified == SpecifiedAccessor.ReadWrite) ? anyElement.CheckSpecifiedSource : null, false, false, -1, i);
						return;
					}
				}
				return;
			}
			this.ILGenElementElseString(elementElseString);
		}

		// Token: 0x060041EB RID: 16875 RVA: 0x001C5BB8 File Offset: 0x001C47B8
		private bool IsSequence(XmlSerializationReaderILGen.Member[] members)
		{
			for (int i = 0; i < members.Length; i++)
			{
				if (members[i].Mapping.IsParticle && members[i].Mapping.IsSequence)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060041EC RID: 16876 RVA: 0x001C5BF4 File Offset: 0x001C47F4
		private void WriteMemberElementsIf(XmlSerializationReaderILGen.Member[] members, XmlSerializationReaderILGen.Member anyElement, string elementElseString)
		{
			int num = 0;
			bool flag = this.IsSequence(members);
			int num2 = 0;
			foreach (XmlSerializationReaderILGen.Member member in members)
			{
				if (member.Mapping.Xmlns == null && !member.Mapping.Ignore && (!flag || (!member.Mapping.IsText && !member.Mapping.IsAttribute)))
				{
					bool flag2 = true;
					ChoiceIdentifierAccessor choiceIdentifier = member.Mapping.ChoiceIdentifier;
					ElementAccessor[] elements = member.Mapping.Elements;
					for (int j = 0; j < elements.Length; j++)
					{
						ElementAccessor elementAccessor = elements[j];
						string ns = (elementAccessor.Form == XmlSchemaForm.Qualified) ? elementAccessor.Namespace : "";
						if (flag || !elementAccessor.Any || (elementAccessor.Name != null && elementAccessor.Name.Length != 0))
						{
							if (!flag2 || (!flag && num > 0))
							{
								this.ilg.InitElseIf();
							}
							else if (flag)
							{
								if (num2 > 0)
								{
									this.ilg.InitElseIf();
								}
								else
								{
									this.ilg.InitIf();
								}
								this.ilg.Ldloc("state");
								this.ilg.Ldc(num2);
								this.ilg.AndIf(Cmp.EqualTo);
								this.ilg.InitIf();
							}
							else
							{
								this.ilg.InitIf();
							}
							num++;
							flag2 = false;
							if (member.ParamsReadSource != null)
							{
								this.ILGenParamsReadSource(member.ParamsReadSource);
								this.ilg.Ldc(false);
								this.ilg.AndIf(Cmp.EqualTo);
							}
							Label label = this.ilg.DefineLabel();
							Label label2 = this.ilg.DefineLabel();
							if (member.Mapping.IsReturnValue)
							{
								MethodInfo method = typeof(XmlSerializationReader).GetMethod("get_IsReturnValue", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
								this.ilg.Ldarg(0);
								this.ilg.Call(method);
								this.ilg.Brtrue(label);
							}
							if (flag && elementAccessor.Any && elementAccessor.AnyNamespaces == null)
							{
								this.ilg.Ldc(true);
							}
							else
							{
								this.WriteXmlNodeEqual("Reader", elementAccessor.Name, ns, false);
							}
							if (member.Mapping.IsReturnValue)
							{
								this.ilg.Br_S(label2);
								this.ilg.MarkLabel(label);
								this.ilg.Ldc(true);
								this.ilg.MarkLabel(label2);
							}
							this.ilg.AndIf();
							this.WriteElement(member.ArraySource, member.ArrayName, member.ChoiceArraySource, elementAccessor, choiceIdentifier, (member.Mapping.CheckSpecified == SpecifiedAccessor.ReadWrite) ? member.CheckSpecifiedSource : null, member.IsList && member.Mapping.TypeDesc.IsNullable, member.Mapping.ReadOnly, member.FixupIndex, j);
							if (member.Mapping.IsReturnValue)
							{
								MethodInfo method2 = typeof(XmlSerializationReader).GetMethod("set_IsReturnValue", CodeGenerator.InstanceBindingFlags, new Type[]
								{
									typeof(bool)
								});
								this.ilg.Ldarg(0);
								this.ilg.Ldc(false);
								this.ilg.Call(method2);
							}
							if (member.ParamsReadSource != null)
							{
								this.ILGenParamsReadSource(member.ParamsReadSource, true);
							}
						}
					}
					if (flag)
					{
						if (member.IsArrayLike)
						{
							this.ilg.Else();
						}
						else
						{
							this.ilg.EndIf();
						}
						num2++;
						this.ilg.Ldc(num2);
						this.ilg.Stloc(this.ilg.GetLocal("state"));
						if (member.IsArrayLike)
						{
							this.ilg.EndIf();
						}
					}
				}
			}
			if (num > 0)
			{
				this.ilg.Else();
			}
			this.WriteMemberElementsElse(anyElement, elementElseString);
			if (num > 0)
			{
				this.ilg.EndIf();
			}
		}

		// Token: 0x060041ED RID: 16877 RVA: 0x001C5FF8 File Offset: 0x001C4BF8
		private string GetArraySource(TypeDesc typeDesc, string arrayName)
		{
			return this.GetArraySource(typeDesc, arrayName, false);
		}

		// Token: 0x060041EE RID: 16878 RVA: 0x001C6004 File Offset: 0x001C4C04
		private string GetArraySource(TypeDesc typeDesc, string arrayName, bool multiRef)
		{
			string text = "c" + arrayName;
			string text2 = "";
			if (multiRef)
			{
				text2 = "soap = (System.Object[])EnsureArrayIndex(soap, " + text + "+2, typeof(System.Object)); ";
			}
			if (typeDesc.IsArray)
			{
				string csharpName = typeDesc.ArrayElementTypeDesc.CSharpName;
				string text3 = "(" + csharpName + "[])";
				text2 = string.Concat(new string[]
				{
					text2,
					arrayName,
					" = ",
					text3,
					"EnsureArrayIndex(",
					arrayName,
					", ",
					text,
					", ",
					base.RaCodeGen.GetStringForTypeof(csharpName),
					");"
				});
				string stringForArrayMember = base.RaCodeGen.GetStringForArrayMember(arrayName, text + "++", typeDesc);
				if (multiRef)
				{
					text2 = text2 + " soap[1] = " + arrayName + ";";
					text2 = string.Concat(new string[]
					{
						text2,
						" if (ReadReference(out soap[",
						text,
						"+2])) ",
						stringForArrayMember,
						" = null; else "
					});
				}
				return text2 + stringForArrayMember;
			}
			return base.RaCodeGen.GetStringForMethod(arrayName, typeDesc.CSharpName, "Add");
		}

		// Token: 0x060041EF RID: 16879 RVA: 0x001C613D File Offset: 0x001C4D3D
		private void WriteMemberEnd(XmlSerializationReaderILGen.Member[] members)
		{
			this.WriteMemberEnd(members, false);
		}

		// Token: 0x060041F0 RID: 16880 RVA: 0x001C6148 File Offset: 0x001C4D48
		private void WriteMemberEnd(XmlSerializationReaderILGen.Member[] members, bool soapRefs)
		{
			foreach (XmlSerializationReaderILGen.Member member in members)
			{
				if (member.IsArrayLike)
				{
					TypeDesc typeDesc = member.Mapping.TypeDesc;
					if (typeDesc.IsArray)
					{
						this.WriteSourceBegin(member.Source);
						string text = member.ArrayName;
						string name = "c" + text;
						MethodInfo method = typeof(XmlSerializationReader).GetMethod("ShrinkArray", CodeGenerator.InstanceBindingFlags, new Type[]
						{
							typeof(Array),
							typeof(int),
							typeof(Type),
							typeof(bool)
						});
						this.ilg.Ldarg(0);
						this.ilg.Ldloc(this.ilg.GetLocal(text));
						this.ilg.Ldloc(this.ilg.GetLocal(name));
						this.ilg.Ldc(typeDesc.ArrayElementTypeDesc.Type);
						this.ilg.Ldc(member.IsNullable);
						this.ilg.Call(method);
						this.ilg.ConvertValue(method.ReturnType, typeDesc.Type);
						this.WriteSourceEnd(member.Source, typeDesc.Type);
						if (member.Mapping.ChoiceIdentifier != null)
						{
							this.WriteSourceBegin(member.ChoiceSource);
							text = member.ChoiceArrayName;
							name = "c" + text;
							this.ilg.Ldarg(0);
							this.ilg.Ldloc(this.ilg.GetLocal(text));
							this.ilg.Ldloc(this.ilg.GetLocal(name));
							this.ilg.Ldc(member.Mapping.ChoiceIdentifier.Mapping.TypeDesc.Type);
							this.ilg.Ldc(member.IsNullable);
							this.ilg.Call(method);
							this.ilg.ConvertValue(method.ReturnType, member.Mapping.ChoiceIdentifier.Mapping.TypeDesc.Type.MakeArrayType());
							this.WriteSourceEnd(member.ChoiceSource, member.Mapping.ChoiceIdentifier.Mapping.TypeDesc.Type.MakeArrayType());
						}
					}
					else if (typeDesc.IsValueType)
					{
						LocalBuilder local = this.ilg.GetLocal(member.ArrayName);
						this.WriteSourceBegin(member.Source);
						this.ilg.Ldloc(local);
						this.WriteSourceEnd(member.Source, local.LocalType);
					}
				}
			}
		}

		// Token: 0x060041F1 RID: 16881 RVA: 0x001C63F0 File Offset: 0x001C4FF0
		private void WriteSourceBeginTyped(string source, TypeDesc typeDesc)
		{
			this.WriteSourceBegin(source);
		}

		// Token: 0x060041F2 RID: 16882 RVA: 0x001C63FC File Offset: 0x001C4FFC
		private void WriteSourceBegin(string source)
		{
			object obj;
			if (this.ilg.TryGetVariable(source, out obj))
			{
				Type variableType = this.ilg.GetVariableType(obj);
				if (CodeGenerator.IsNullableGenericType(variableType))
				{
					this.ilg.LoadAddress(obj);
				}
				return;
			}
			if (source.StartsWith("o.@", StringComparison.Ordinal))
			{
				this.ilg.LdlocAddress(this.ilg.GetLocal("o"));
				return;
			}
			Regex regex = XmlSerializationILGen.NewRegex("(?<locA1>[^ ]+) = .+EnsureArrayIndex[(](?<locA2>[^,]+), (?<locI1>[^,]+),[^;]+;(?<locA3>[^[]+)[[](?<locI2>[^+]+)[+][+][]]");
			Match match = regex.Match(source);
			if (match.Success)
			{
				LocalBuilder local = this.ilg.GetLocal(match.Groups["locA1"].Value);
				LocalBuilder local2 = this.ilg.GetLocal(match.Groups["locI1"].Value);
				Type elementType = local.LocalType.GetElementType();
				MethodInfo method = typeof(XmlSerializationReader).GetMethod("EnsureArrayIndex", CodeGenerator.InstanceBindingFlags, new Type[]
				{
					typeof(Array),
					typeof(int),
					typeof(Type)
				});
				this.ilg.Ldarg(0);
				this.ilg.Ldloc(local);
				this.ilg.Ldloc(local2);
				this.ilg.Ldc(elementType);
				this.ilg.Call(method);
				this.ilg.Castclass(local.LocalType);
				this.ilg.Stloc(local);
				this.ilg.Ldloc(local);
				this.ilg.Ldloc(local2);
				this.ilg.Dup();
				this.ilg.Ldc(1);
				this.ilg.Add();
				this.ilg.Stloc(local2);
				if (CodeGenerator.IsNullableGenericType(elementType) || elementType.IsValueType)
				{
					this.ilg.Ldelema(elementType);
				}
				return;
			}
			if (source.EndsWith(".Add(", StringComparison.Ordinal))
			{
				int length = source.LastIndexOf(".Add(", StringComparison.Ordinal);
				LocalBuilder local3 = this.ilg.GetLocal(source.Substring(0, length));
				this.ilg.LdlocAddress(local3);
				return;
			}
			regex = XmlSerializationILGen.NewRegex("(?<a>[^[]+)[[](?<ia>.+)[]]");
			match = regex.Match(source);
			if (match.Success)
			{
				this.ilg.Load(this.ilg.GetVariable(match.Groups["a"].Value));
				this.ilg.Load(this.ilg.GetVariable(match.Groups["ia"].Value));
				return;
			}
			throw Globals.NotSupported("Unexpected: " + source);
		}

		// Token: 0x060041F3 RID: 16883 RVA: 0x001C66A7 File Offset: 0x001C52A7
		private void WriteSourceEnd(string source, Type elementType)
		{
			this.WriteSourceEnd(source, elementType, elementType);
		}

		// Token: 0x060041F4 RID: 16884 RVA: 0x001C66B4 File Offset: 0x001C52B4
		private void WriteSourceEnd(string source, Type elementType, Type stackType)
		{
			object obj;
			if (this.ilg.TryGetVariable(source, out obj))
			{
				Type variableType = this.ilg.GetVariableType(obj);
				if (CodeGenerator.IsNullableGenericType(variableType))
				{
					this.ilg.Call(variableType.GetConstructor(variableType.GetGenericArguments()));
					return;
				}
				this.ilg.ConvertValue(stackType, elementType);
				this.ilg.ConvertValue(elementType, variableType);
				this.ilg.Stloc((LocalBuilder)obj);
				return;
			}
			else
			{
				if (source.StartsWith("o.@", StringComparison.Ordinal))
				{
					MemberInfo memberInfo = this.memberInfos[source.Substring(3)];
					this.ilg.ConvertValue(stackType, (memberInfo is FieldInfo) ? ((FieldInfo)memberInfo).FieldType : ((PropertyInfo)memberInfo).PropertyType);
					this.ilg.StoreMember(memberInfo);
					return;
				}
				Regex regex = XmlSerializationILGen.NewRegex("(?<locA1>[^ ]+) = .+EnsureArrayIndex[(](?<locA2>[^,]+), (?<locI1>[^,]+),[^;]+;(?<locA3>[^[]+)[[](?<locI2>[^+]+)[+][+][]]");
				Match match = regex.Match(source);
				if (match.Success)
				{
					object variable = this.ilg.GetVariable(match.Groups["locA1"].Value);
					Type elementType2 = this.ilg.GetVariableType(variable).GetElementType();
					this.ilg.ConvertValue(elementType, elementType2);
					if (CodeGenerator.IsNullableGenericType(elementType2) || elementType2.IsValueType)
					{
						this.ilg.Stobj(elementType2);
						return;
					}
					this.ilg.Stelem(elementType2);
					return;
				}
				else
				{
					if (source.EndsWith(".Add(", StringComparison.Ordinal))
					{
						int length = source.LastIndexOf(".Add(", StringComparison.Ordinal);
						LocalBuilder local = this.ilg.GetLocal(source.Substring(0, length));
						MethodInfo method = local.LocalType.GetMethod("Add", CodeGenerator.InstanceBindingFlags, new Type[]
						{
							elementType
						});
						Type parameterType = method.GetParameters()[0].ParameterType;
						this.ilg.ConvertValue(stackType, parameterType);
						this.ilg.Call(method);
						if (method.ReturnType != typeof(void))
						{
							this.ilg.Pop();
						}
						return;
					}
					regex = XmlSerializationILGen.NewRegex("(?<a>[^[]+)[[](?<ia>.+)[]]");
					match = regex.Match(source);
					if (match.Success)
					{
						Type variableType2 = this.ilg.GetVariableType(this.ilg.GetVariable(match.Groups["a"].Value));
						Type elementType3 = variableType2.GetElementType();
						this.ilg.ConvertValue(stackType, elementType3);
						this.ilg.Stelem(elementType3);
						return;
					}
					throw Globals.NotSupported("Unexpected: " + source);
				}
			}
		}

		// Token: 0x060041F5 RID: 16885 RVA: 0x001C693C File Offset: 0x001C553C
		private void WriteArray(string source, string arrayName, ArrayMapping arrayMapping, bool readOnly, bool isNullable, int fixupIndex, int elementIndex)
		{
			MethodInfo method = typeof(XmlSerializationReader).GetMethod("ReadNull", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			this.ilg.Ldarg(0);
			this.ilg.Call(method);
			this.ilg.IfNot();
			MemberMapping memberMapping = new MemberMapping();
			memberMapping.Elements = arrayMapping.Elements;
			memberMapping.TypeDesc = arrayMapping.TypeDesc;
			memberMapping.ReadOnly = readOnly;
			if (source.StartsWith("o.@", StringComparison.Ordinal))
			{
				memberMapping.MemberInfo = this.memberInfos[source.Substring(3)];
			}
			XmlSerializationReaderILGen.Member member = new XmlSerializationReaderILGen.Member(this, source, arrayName, elementIndex, memberMapping, false);
			member.IsNullable = false;
			XmlSerializationReaderILGen.Member[] members = new XmlSerializationReaderILGen.Member[]
			{
				member
			};
			this.WriteMemberBegin(members);
			Label label = this.ilg.DefineLabel();
			Label label2 = this.ilg.DefineLabel();
			if (readOnly)
			{
				this.ilg.Load(this.ilg.GetVariable(member.ArrayName));
				this.ilg.Load(null);
				this.ilg.Beq(label);
			}
			MethodInfo method2 = typeof(XmlSerializationReader).GetMethod("get_Reader", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			MethodInfo method3 = typeof(XmlReader).GetMethod("get_IsEmptyElement", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			this.ilg.Ldarg(0);
			this.ilg.Call(method2);
			this.ilg.Call(method3);
			if (readOnly)
			{
				this.ilg.Br_S(label2);
				this.ilg.MarkLabel(label);
				this.ilg.Ldc(true);
				this.ilg.MarkLabel(label2);
			}
			this.ilg.If();
			MethodInfo method4 = typeof(XmlReader).GetMethod("Skip", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			this.ilg.Ldarg(0);
			this.ilg.Call(method2);
			this.ilg.Call(method4);
			this.ilg.Else();
			MethodInfo method5 = typeof(XmlReader).GetMethod("ReadStartElement", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			this.ilg.Ldarg(0);
			this.ilg.Call(method2);
			this.ilg.Call(method5);
			this.WriteWhileNotLoopStart();
			string text = "UnknownNode(null, " + this.ExpectedElements(members) + ");";
			this.WriteMemberElements(members, text, text, null, null);
			MethodInfo method6 = typeof(XmlReader).GetMethod("MoveToContent", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			this.ilg.Ldarg(0);
			this.ilg.Call(method2);
			this.ilg.Call(method6);
			this.ilg.Pop();
			this.WriteWhileLoopEnd();
			MethodInfo method7 = typeof(XmlSerializationReader).GetMethod("ReadEndElement", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			this.ilg.Ldarg(0);
			this.ilg.Call(method7);
			this.ilg.EndIf();
			this.WriteMemberEnd(members, false);
			if (isNullable)
			{
				this.ilg.Else();
				member.IsNullable = true;
				this.WriteMemberBegin(members);
				this.WriteMemberEnd(members);
			}
			this.ilg.EndIf();
		}

		// Token: 0x060041F6 RID: 16886 RVA: 0x001C6C8C File Offset: 0x001C588C
		private void WriteElement(string source, string arrayName, string choiceSource, ElementAccessor element, ChoiceIdentifierAccessor choice, string checkSpecified, bool checkForNull, bool readOnly, int fixupIndex, int elementIndex)
		{
			if (checkSpecified != null && checkSpecified.Length > 0)
			{
				this.ILGenSet(checkSpecified, true);
			}
			if (element.Mapping is ArrayMapping)
			{
				this.WriteArray(source, arrayName, (ArrayMapping)element.Mapping, readOnly, element.IsNullable, fixupIndex, elementIndex);
			}
			else if (element.Mapping is NullableMapping)
			{
				string methodName = base.ReferenceMapping(element.Mapping);
				this.WriteSourceBegin(source);
				this.ilg.Ldarg(0);
				this.ilg.Ldc(true);
				MethodBuilder methodInfo = base.EnsureMethodBuilder(this.typeBuilder, methodName, CodeGenerator.PrivateMethodAttributes, element.Mapping.TypeDesc.Type, new Type[]
				{
					typeof(bool)
				});
				this.ilg.Call(methodInfo);
				this.WriteSourceEnd(source, element.Mapping.TypeDesc.Type);
			}
			else if (element.Mapping is PrimitiveMapping)
			{
				bool flag = false;
				if (element.IsNullable)
				{
					MethodInfo method = typeof(XmlSerializationReader).GetMethod("ReadNull", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
					this.ilg.Ldarg(0);
					this.ilg.Call(method);
					this.ilg.If();
					this.WriteSourceBegin(source);
					if (element.Mapping.TypeDesc.IsValueType)
					{
						throw Globals.NotSupported("No such condition.  PrimitiveMapping && IsNullable = String, XmlQualifiedName and never IsValueType");
					}
					this.ilg.Load(null);
					this.WriteSourceEnd(source, element.Mapping.TypeDesc.Type);
					this.ilg.Else();
					flag = true;
				}
				if (element.Default != null && element.Default != DBNull.Value && element.Mapping.TypeDesc.IsValueType)
				{
					MethodInfo method2 = typeof(XmlSerializationReader).GetMethod("get_Reader", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
					MethodInfo method3 = typeof(XmlReader).GetMethod("get_IsEmptyElement", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
					this.ilg.Ldarg(0);
					this.ilg.Call(method2);
					this.ilg.Call(method3);
					this.ilg.If();
					MethodInfo method4 = typeof(XmlReader).GetMethod("Skip", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
					this.ilg.Ldarg(0);
					this.ilg.Call(method2);
					this.ilg.Call(method4);
					this.ilg.Else();
					flag = true;
				}
				if (element.Mapping.TypeDesc.Type == typeof(TimeSpan))
				{
					MethodInfo method5 = typeof(XmlSerializationReader).GetMethod("get_Reader", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
					MethodInfo method6 = typeof(XmlReader).GetMethod("get_IsEmptyElement", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
					this.ilg.Ldarg(0);
					this.ilg.Call(method5);
					this.ilg.Call(method6);
					this.ilg.If();
					this.WriteSourceBegin(source);
					MethodInfo method7 = typeof(XmlReader).GetMethod("Skip", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
					this.ilg.Ldarg(0);
					this.ilg.Call(method5);
					this.ilg.Call(method7);
					ConstructorInfo constructor = typeof(TimeSpan).GetConstructor(CodeGenerator.InstanceBindingFlags, null, new Type[]
					{
						typeof(long)
					}, null);
					this.ilg.Ldc(default(TimeSpan).Ticks);
					this.ilg.New(constructor);
					this.WriteSourceEnd(source, element.Mapping.TypeDesc.Type);
					this.ilg.Else();
					this.WriteSourceBegin(source);
					this.WritePrimitive(element.Mapping, "Reader.ReadElementString()");
					this.WriteSourceEnd(source, element.Mapping.TypeDesc.Type);
					this.ilg.EndIf();
				}
				else
				{
					this.WriteSourceBegin(source);
					if (element.Mapping.TypeDesc == base.QnameTypeDesc)
					{
						MethodInfo method8 = typeof(XmlSerializationReader).GetMethod("ReadElementQualifiedName", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
						this.ilg.Ldarg(0);
						this.ilg.Call(method8);
					}
					else
					{
						string formatterName = element.Mapping.TypeDesc.FormatterName;
						string source2;
						if (formatterName == "ByteArrayBase64" || formatterName == "ByteArrayHex")
						{
							source2 = "false";
						}
						else
						{
							source2 = "Reader.ReadElementString()";
						}
						this.WritePrimitive(element.Mapping, source2);
					}
					this.WriteSourceEnd(source, element.Mapping.TypeDesc.Type);
				}
				if (flag)
				{
					this.ilg.EndIf();
				}
			}
			else if (element.Mapping is StructMapping)
			{
				TypeMapping mapping = element.Mapping;
				string methodName2 = base.ReferenceMapping(mapping);
				if (checkForNull)
				{
					MethodInfo method9 = typeof(XmlSerializationReader).GetMethod("get_Reader", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
					MethodInfo method10 = typeof(XmlReader).GetMethod("Skip", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
					this.ilg.Ldloc(arrayName);
					this.ilg.Load(null);
					this.ilg.If(Cmp.EqualTo);
					this.ilg.Ldarg(0);
					this.ilg.Call(method9);
					this.ilg.Call(method10);
					this.ilg.Else();
				}
				this.WriteSourceBegin(source);
				List<Type> list = new List<Type>();
				this.ilg.Ldarg(0);
				if (mapping.TypeDesc.IsNullable)
				{
					this.ilg.Load(element.IsNullable);
					list.Add(typeof(bool));
				}
				this.ilg.Ldc(true);
				list.Add(typeof(bool));
				MethodBuilder methodInfo2 = base.EnsureMethodBuilder(this.typeBuilder, methodName2, CodeGenerator.PrivateMethodAttributes, mapping.TypeDesc.Type, list.ToArray());
				this.ilg.Call(methodInfo2);
				this.WriteSourceEnd(source, mapping.TypeDesc.Type);
				if (checkForNull)
				{
					this.ilg.EndIf();
				}
			}
			else
			{
				if (!(element.Mapping is SpecialMapping))
				{
					throw new InvalidOperationException(SR.XmlInternalError);
				}
				SpecialMapping specialMapping = (SpecialMapping)element.Mapping;
				TypeKind kind = specialMapping.TypeDesc.Kind;
				if (kind != TypeKind.Node)
				{
					if (kind != TypeKind.Serializable)
					{
						throw new InvalidOperationException(SR.XmlInternalError);
					}
					SerializableMapping serializableMapping = (SerializableMapping)element.Mapping;
					if (serializableMapping.DerivedMappings != null)
					{
						MethodInfo method11 = typeof(XmlSerializationReader).GetMethod("GetXsiType", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
						Label label = this.ilg.DefineLabel();
						Label label2 = this.ilg.DefineLabel();
						LocalBuilder localBuilder = this.ilg.DeclareOrGetLocal(typeof(XmlQualifiedName), "tser");
						this.ilg.Ldarg(0);
						this.ilg.Call(method11);
						this.ilg.Stloc(localBuilder);
						this.ilg.Ldloc(localBuilder);
						this.ilg.Load(null);
						this.ilg.Ceq();
						this.ilg.Brtrue(label);
						this.WriteQNameEqual("tser", serializableMapping.XsiType.Name, serializableMapping.XsiType.Namespace);
						this.ilg.Br_S(label2);
						this.ilg.MarkLabel(label);
						this.ilg.Ldc(true);
						this.ilg.MarkLabel(label2);
						this.ilg.If();
					}
					this.WriteSourceBeginTyped(source, serializableMapping.TypeDesc);
					bool flag2 = !element.Any && XmlSerializationILGen.IsWildcard(serializableMapping);
					Type typeFromHandle = typeof(XmlSerializationReader);
					string methodName3 = "ReadSerializable";
					BindingFlags instanceBindingFlags = CodeGenerator.InstanceBindingFlags;
					Type[] parameterTypes;
					if (!flag2)
					{
						(parameterTypes = new Type[1])[0] = typeof(IXmlSerializable);
					}
					else
					{
						Type[] array = new Type[2];
						array[0] = typeof(IXmlSerializable);
						parameterTypes = array;
						array[1] = typeof(bool);
					}
					MethodInfo method12 = typeFromHandle.GetMethod(methodName3, instanceBindingFlags, parameterTypes);
					this.ilg.Ldarg(0);
					base.RaCodeGen.ILGenForCreateInstance(this.ilg, serializableMapping.TypeDesc.Type, serializableMapping.TypeDesc.CannotNew, false);
					if (serializableMapping.TypeDesc.CannotNew)
					{
						this.ilg.ConvertValue(typeof(object), typeof(IXmlSerializable));
					}
					if (flag2)
					{
						this.ilg.Ldc(true);
					}
					this.ilg.Call(method12);
					if (serializableMapping.TypeDesc != null)
					{
						this.ilg.ConvertValue(typeof(IXmlSerializable), serializableMapping.TypeDesc.Type);
					}
					this.WriteSourceEnd(source, serializableMapping.TypeDesc.Type);
					if (serializableMapping.DerivedMappings != null)
					{
						this.WriteDerivedSerializable(serializableMapping, serializableMapping, source, flag2);
						this.WriteUnknownNode("UnknownNode", "null", null, true);
					}
				}
				else
				{
					bool flag3 = specialMapping.TypeDesc.FullName == typeof(XmlDocument).FullName;
					this.WriteSourceBeginTyped(source, specialMapping.TypeDesc);
					MethodInfo method13 = typeof(XmlSerializationReader).GetMethod(flag3 ? "ReadXmlDocument" : "ReadXmlNode", CodeGenerator.InstanceBindingFlags, new Type[]
					{
						typeof(bool)
					});
					this.ilg.Ldarg(0);
					this.ilg.Ldc(!element.Any);
					this.ilg.Call(method13);
					if (specialMapping.TypeDesc != null)
					{
						this.ilg.Castclass(specialMapping.TypeDesc.Type);
					}
					this.WriteSourceEnd(source, specialMapping.TypeDesc.Type);
				}
			}
			if (choice != null)
			{
				this.WriteSourceBegin(choiceSource);
				CodeIdentifier.CheckValidIdentifier(choice.MemberIds[elementIndex]);
				base.RaCodeGen.ILGenForEnumMember(this.ilg, choice.Mapping.TypeDesc.Type, choice.MemberIds[elementIndex]);
				this.WriteSourceEnd(choiceSource, choice.Mapping.TypeDesc.Type);
			}
		}

		// Token: 0x060041F7 RID: 16887 RVA: 0x001C7738 File Offset: 0x001C6338
		private void WriteDerivedSerializable(SerializableMapping head, SerializableMapping mapping, string source, bool isWrappedAny)
		{
			if (mapping == null)
			{
				return;
			}
			for (SerializableMapping serializableMapping = mapping.DerivedMappings; serializableMapping != null; serializableMapping = serializableMapping.NextDerivedMapping)
			{
				Label label = this.ilg.DefineLabel();
				Label label2 = this.ilg.DefineLabel();
				LocalBuilder local = this.ilg.GetLocal("tser");
				this.ilg.InitElseIf();
				this.ilg.Ldloc(local);
				this.ilg.Load(null);
				this.ilg.Ceq();
				this.ilg.Brtrue(label);
				this.WriteQNameEqual("tser", serializableMapping.XsiType.Name, serializableMapping.XsiType.Namespace);
				this.ilg.Br_S(label2);
				this.ilg.MarkLabel(label);
				this.ilg.Ldc(true);
				this.ilg.MarkLabel(label2);
				this.ilg.AndIf();
				if (serializableMapping.Type != null)
				{
					if (head.Type.IsAssignableFrom(serializableMapping.Type))
					{
						this.WriteSourceBeginTyped(source, head.TypeDesc);
						Type typeFromHandle = typeof(XmlSerializationReader);
						string methodName = "ReadSerializable";
						BindingFlags instanceBindingFlags = CodeGenerator.InstanceBindingFlags;
						Type[] parameterTypes;
						if (!isWrappedAny)
						{
							(parameterTypes = new Type[1])[0] = typeof(IXmlSerializable);
						}
						else
						{
							Type[] array = new Type[2];
							array[0] = typeof(IXmlSerializable);
							parameterTypes = array;
							array[1] = typeof(bool);
						}
						MethodInfo method = typeFromHandle.GetMethod(methodName, instanceBindingFlags, parameterTypes);
						this.ilg.Ldarg(0);
						base.RaCodeGen.ILGenForCreateInstance(this.ilg, serializableMapping.TypeDesc.Type, serializableMapping.TypeDesc.CannotNew, false);
						if (serializableMapping.TypeDesc.CannotNew)
						{
							this.ilg.ConvertValue(typeof(object), typeof(IXmlSerializable));
						}
						if (isWrappedAny)
						{
							this.ilg.Ldc(true);
						}
						this.ilg.Call(method);
						if (head.TypeDesc != null)
						{
							this.ilg.ConvertValue(typeof(IXmlSerializable), head.TypeDesc.Type);
						}
						this.WriteSourceEnd(source, head.TypeDesc.Type);
					}
					else
					{
						MethodInfo method2 = typeof(XmlSerializationReader).GetMethod("CreateBadDerivationException", CodeGenerator.InstanceBindingFlags, new Type[]
						{
							typeof(string),
							typeof(string),
							typeof(string),
							typeof(string),
							typeof(string),
							typeof(string)
						});
						this.ilg.Ldarg(0);
						this.ilg.Ldstr(base.GetCSharpString(serializableMapping.XsiType.Name));
						this.ilg.Ldstr(base.GetCSharpString(serializableMapping.XsiType.Namespace));
						this.ilg.Ldstr(base.GetCSharpString(head.XsiType.Name));
						this.ilg.Ldstr(base.GetCSharpString(head.XsiType.Namespace));
						this.ilg.Ldstr(base.GetCSharpString(serializableMapping.Type.FullName));
						this.ilg.Ldstr(base.GetCSharpString(head.Type.FullName));
						this.ilg.Call(method2);
						this.ilg.Throw();
					}
				}
				else
				{
					MethodInfo method3 = typeof(XmlSerializationReader).GetMethod("CreateMissingIXmlSerializableType", CodeGenerator.InstanceBindingFlags, new Type[]
					{
						typeof(string),
						typeof(string),
						typeof(string)
					});
					this.ilg.Ldarg(0);
					this.ilg.Ldstr(base.GetCSharpString(serializableMapping.XsiType.Name));
					this.ilg.Ldstr(base.GetCSharpString(serializableMapping.XsiType.Namespace));
					this.ilg.Ldstr(base.GetCSharpString(head.Type.FullName));
					this.ilg.Call(method3);
					this.ilg.Throw();
				}
				this.WriteDerivedSerializable(head, serializableMapping, source, isWrappedAny);
			}
		}

		// Token: 0x060041F8 RID: 16888 RVA: 0x001C7B70 File Offset: 0x001C6770
		private void WriteWhileNotLoopStart()
		{
			MethodInfo method = typeof(XmlSerializationReader).GetMethod("get_Reader", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			MethodInfo method2 = typeof(XmlReader).GetMethod("MoveToContent", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			this.ilg.Ldarg(0);
			this.ilg.Call(method);
			this.ilg.Call(method2);
			this.ilg.Pop();
			this.ilg.WhileBegin();
		}

		// Token: 0x060041F9 RID: 16889 RVA: 0x001C7BF8 File Offset: 0x001C67F8
		private void WriteWhileLoopEnd()
		{
			this.ilg.WhileBeginCondition();
			int intVar = 0;
			int intVar2 = 15;
			MethodInfo method = typeof(XmlSerializationReader).GetMethod("get_Reader", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			MethodInfo method2 = typeof(XmlReader).GetMethod("get_NodeType", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
			Label label = this.ilg.DefineLabel();
			Label label2 = this.ilg.DefineLabel();
			this.ilg.Ldarg(0);
			this.ilg.Call(method);
			this.ilg.Call(method2);
			this.ilg.Ldc(intVar2);
			this.ilg.Beq(label);
			this.ilg.Ldarg(0);
			this.ilg.Call(method);
			this.ilg.Call(method2);
			this.ilg.Ldc(intVar);
			this.ilg.Cne();
			this.ilg.Br_S(label2);
			this.ilg.MarkLabel(label);
			this.ilg.Ldc(false);
			this.ilg.MarkLabel(label2);
			this.ilg.WhileEndCondition();
			this.ilg.WhileEnd();
		}

		// Token: 0x060041FA RID: 16890 RVA: 0x001C7D30 File Offset: 0x001C6930
		private void WriteParamsRead(int length)
		{
			LocalBuilder local = this.ilg.DeclareLocal(typeof(bool[]), "paramsRead");
			this.ilg.NewArray(typeof(bool), length);
			this.ilg.Stloc(local);
		}

		// Token: 0x060041FB RID: 16891 RVA: 0x001C7D80 File Offset: 0x001C6980
		private void WriteCreateMapping(TypeMapping mapping, string local)
		{
			string csharpName = mapping.TypeDesc.CSharpName;
			bool cannotNew = mapping.TypeDesc.CannotNew;
			LocalBuilder local2 = this.ilg.DeclareLocal(mapping.TypeDesc.Type, local);
			if (cannotNew)
			{
				this.ilg.BeginExceptionBlock();
			}
			base.RaCodeGen.ILGenForCreateInstance(this.ilg, mapping.TypeDesc.Type, mapping.TypeDesc.CannotNew, true);
			this.ilg.Stloc(local2);
			if (cannotNew)
			{
				this.ilg.Leave();
				this.WriteCatchException(typeof(MissingMethodException));
				MethodInfo method = typeof(XmlSerializationReader).GetMethod("CreateInaccessibleConstructorException", CodeGenerator.InstanceBindingFlags, new Type[]
				{
					typeof(string)
				});
				this.ilg.Ldarg(0);
				this.ilg.Ldstr(base.GetCSharpString(csharpName));
				this.ilg.Call(method);
				this.ilg.Throw();
				this.WriteCatchException(typeof(SecurityException));
				MethodInfo method2 = typeof(XmlSerializationReader).GetMethod("CreateCtorHasSecurityException", CodeGenerator.InstanceBindingFlags, new Type[]
				{
					typeof(string)
				});
				this.ilg.Ldarg(0);
				this.ilg.Ldstr(base.GetCSharpString(csharpName));
				this.ilg.Call(method2);
				this.ilg.Throw();
				this.ilg.EndExceptionBlock();
			}
		}

		// Token: 0x060041FC RID: 16892 RVA: 0x001C7F01 File Offset: 0x001C6B01
		private void WriteCatchException(Type exceptionType)
		{
			this.ilg.BeginCatchBlock(exceptionType);
			this.ilg.Pop();
		}

		// Token: 0x060041FD RID: 16893 RVA: 0x001C7F1A File Offset: 0x001C6B1A
		private void WriteArrayLocalDecl(string typeName, string variableName, string initValue, TypeDesc arrayTypeDesc)
		{
			base.RaCodeGen.WriteArrayLocalDecl(typeName, variableName, new SourceInfo(initValue, initValue, null, arrayTypeDesc.Type, this.ilg), arrayTypeDesc);
		}

		// Token: 0x060041FE RID: 16894 RVA: 0x001C7F40 File Offset: 0x001C6B40
		private void WriteCreateInstance(string source, bool ctorInaccessible, Type type)
		{
			base.RaCodeGen.WriteCreateInstance(source, ctorInaccessible, type, this.ilg);
		}

		// Token: 0x060041FF RID: 16895 RVA: 0x001C7F56 File Offset: 0x001C6B56
		private void WriteLocalDecl(string variableName, SourceInfo initValue)
		{
			base.RaCodeGen.WriteLocalDecl(variableName, initValue);
		}

		// Token: 0x06004200 RID: 16896 RVA: 0x001C7F68 File Offset: 0x001C6B68
		private void ILGenElseString(string elseString)
		{
			MethodInfo method = typeof(XmlSerializationReader).GetMethod("UnknownNode", CodeGenerator.InstanceBindingFlags, new Type[]
			{
				typeof(object)
			});
			MethodInfo method2 = typeof(XmlSerializationReader).GetMethod("UnknownNode", CodeGenerator.InstanceBindingFlags, new Type[]
			{
				typeof(object),
				typeof(string)
			});
			Regex regex = XmlSerializationILGen.NewRegex("UnknownNode[(]null, @[\"](?<qnames>[^\"]*)[\"][)];");
			Match match = regex.Match(elseString);
			if (match.Success)
			{
				this.ilg.Ldarg(0);
				this.ilg.Load(null);
				this.ilg.Ldstr(match.Groups["qnames"].Value);
				this.ilg.Call(method2);
				return;
			}
			regex = XmlSerializationILGen.NewRegex("UnknownNode[(][(]object[)](?<o>[^,]+), @[\"](?<qnames>[^\"]*)[\"][)];");
			match = regex.Match(elseString);
			if (match.Success)
			{
				this.ilg.Ldarg(0);
				LocalBuilder local = this.ilg.GetLocal(match.Groups["o"].Value);
				this.ilg.Ldloc(local);
				this.ilg.ConvertValue(local.LocalType, typeof(object));
				this.ilg.Ldstr(match.Groups["qnames"].Value);
				this.ilg.Call(method2);
				return;
			}
			regex = XmlSerializationILGen.NewRegex("UnknownNode[(][(]object[)](?<o>[^,]+), null[)];");
			match = regex.Match(elseString);
			if (match.Success)
			{
				this.ilg.Ldarg(0);
				LocalBuilder local2 = this.ilg.GetLocal(match.Groups["o"].Value);
				this.ilg.Ldloc(local2);
				this.ilg.ConvertValue(local2.LocalType, typeof(object));
				this.ilg.Load(null);
				this.ilg.Call(method2);
				return;
			}
			regex = XmlSerializationILGen.NewRegex("UnknownNode[(][(]object[)](?<o>[^)]+)[)];");
			match = regex.Match(elseString);
			if (match.Success)
			{
				this.ilg.Ldarg(0);
				LocalBuilder local3 = this.ilg.GetLocal(match.Groups["o"].Value);
				this.ilg.Ldloc(local3);
				this.ilg.ConvertValue(local3.LocalType, typeof(object));
				this.ilg.Call(method);
				return;
			}
			throw Globals.NotSupported("Unexpected: " + elseString);
		}

		// Token: 0x06004201 RID: 16897 RVA: 0x001C81F8 File Offset: 0x001C6DF8
		private void ILGenParamsReadSource(string paramsReadSource)
		{
			Regex regex = XmlSerializationILGen.NewRegex("paramsRead\\[(?<index>[0-9]+)\\]");
			Match match = regex.Match(paramsReadSource);
			if (match.Success)
			{
				this.ilg.LoadArrayElement(this.ilg.GetLocal("paramsRead"), int.Parse(match.Groups["index"].Value, CultureInfo.InvariantCulture));
				return;
			}
			throw Globals.NotSupported("Unexpected: " + paramsReadSource);
		}

		// Token: 0x06004202 RID: 16898 RVA: 0x001C8270 File Offset: 0x001C6E70
		private void ILGenParamsReadSource(string paramsReadSource, bool value)
		{
			Regex regex = XmlSerializationILGen.NewRegex("paramsRead\\[(?<index>[0-9]+)\\]");
			Match match = regex.Match(paramsReadSource);
			if (match.Success)
			{
				this.ilg.StoreArrayElement(this.ilg.GetLocal("paramsRead"), int.Parse(match.Groups["index"].Value, CultureInfo.InvariantCulture), value);
				return;
			}
			throw Globals.NotSupported("Unexpected: " + paramsReadSource);
		}

		// Token: 0x06004203 RID: 16899 RVA: 0x001C82F0 File Offset: 0x001C6EF0
		private void ILGenElementElseString(string elementElseString)
		{
			if (elementElseString == "throw CreateUnknownNodeException();")
			{
				MethodInfo method = typeof(XmlSerializationReader).GetMethod("CreateUnknownNodeException", CodeGenerator.InstanceBindingFlags, Array.Empty<Type>());
				this.ilg.Ldarg(0);
				this.ilg.Call(method);
				this.ilg.Throw();
				return;
			}
			if (elementElseString.StartsWith("UnknownNode(", StringComparison.Ordinal))
			{
				this.ILGenElseString(elementElseString);
				return;
			}
			throw Globals.NotSupported("Unexpected: " + elementElseString);
		}

		// Token: 0x06004204 RID: 16900 RVA: 0x001C8373 File Offset: 0x001C6F73
		private void ILGenSet(string source, object value)
		{
			this.WriteSourceBegin(source);
			this.ilg.Load(value);
			this.WriteSourceEnd(source, (value == null) ? typeof(object) : value.GetType());
		}

		// Token: 0x04002359 RID: 9049
		private readonly Dictionary<string, string> _idNames = new Dictionary<string, string>();

		// Token: 0x0400235A RID: 9050
		private readonly Dictionary<string, FieldBuilder> _idNameFields = new Dictionary<string, FieldBuilder>();

		// Token: 0x0400235B RID: 9051
		private Dictionary<string, EnumMapping> _enums;

		// Token: 0x0400235C RID: 9052
		private int _nextIdNumber;

		// Token: 0x0200063D RID: 1597
		private class Member
		{
			// Token: 0x06004205 RID: 16901 RVA: 0x001C83A4 File Offset: 0x001C6FA4
			internal Member(XmlSerializationReaderILGen outerClass, string source, string arrayName, int i, MemberMapping mapping) : this(outerClass, source, null, arrayName, i, mapping, false, null)
			{
			}

			// Token: 0x06004206 RID: 16902 RVA: 0x001C83C4 File Offset: 0x001C6FC4
			internal Member(XmlSerializationReaderILGen outerClass, string source, string arrayName, int i, MemberMapping mapping, string choiceSource) : this(outerClass, source, null, arrayName, i, mapping, false, choiceSource)
			{
			}

			// Token: 0x06004207 RID: 16903 RVA: 0x001C83E4 File Offset: 0x001C6FE4
			internal Member(XmlSerializationReaderILGen outerClass, string source, string arraySource, string arrayName, int i, MemberMapping mapping) : this(outerClass, source, arraySource, arrayName, i, mapping, false, null)
			{
			}

			// Token: 0x06004208 RID: 16904 RVA: 0x001C8404 File Offset: 0x001C7004
			internal Member(XmlSerializationReaderILGen outerClass, string source, string arraySource, string arrayName, int i, MemberMapping mapping, string choiceSource) : this(outerClass, source, arraySource, arrayName, i, mapping, false, choiceSource)
			{
			}

			// Token: 0x06004209 RID: 16905 RVA: 0x001C8424 File Offset: 0x001C7024
			internal Member(XmlSerializationReaderILGen outerClass, string source, string arrayName, int i, MemberMapping mapping, bool multiRef) : this(outerClass, source, null, arrayName, i, mapping, multiRef, null)
			{
			}

			// Token: 0x0600420A RID: 16906 RVA: 0x001C8444 File Offset: 0x001C7044
			internal Member(XmlSerializationReaderILGen outerClass, string source, string arraySource, string arrayName, int i, MemberMapping mapping, bool multiRef, string choiceSource)
			{
				this._source = source;
				this._arrayName = arrayName + "_" + i.ToString(CultureInfo.InvariantCulture);
				this._choiceArrayName = "choice_" + this._arrayName;
				this._choiceSource = choiceSource;
				if (mapping.TypeDesc.IsArrayLike)
				{
					if (arraySource != null)
					{
						this._arraySource = arraySource;
					}
					else
					{
						this._arraySource = outerClass.GetArraySource(mapping.TypeDesc, this._arrayName, multiRef);
					}
					this._isArray = mapping.TypeDesc.IsArray;
					this._isList = !this._isArray;
					if (mapping.ChoiceIdentifier != null)
					{
						this._choiceArraySource = outerClass.GetArraySource(mapping.TypeDesc, this._choiceArrayName, multiRef);
						string choiceArrayName = this._choiceArrayName;
						string text = "c" + choiceArrayName;
						string csharpName = mapping.ChoiceIdentifier.Mapping.TypeDesc.CSharpName;
						string text2 = "(" + csharpName + "[])";
						string str = string.Concat(new string[]
						{
							choiceArrayName,
							" = ",
							text2,
							"EnsureArrayIndex(",
							choiceArrayName,
							", ",
							text,
							", ",
							outerClass.RaCodeGen.GetStringForTypeof(csharpName),
							");"
						});
						this._choiceArraySource = str + outerClass.RaCodeGen.GetStringForArrayMember(choiceArrayName, text + "++", mapping.ChoiceIdentifier.Mapping.TypeDesc);
					}
					else
					{
						this._choiceArraySource = this._choiceSource;
					}
				}
				else
				{
					this._arraySource = ((arraySource == null) ? source : arraySource);
					this._choiceArraySource = this._choiceSource;
				}
				this._mapping = mapping;
			}

			// Token: 0x17001037 RID: 4151
			// (get) Token: 0x0600420B RID: 16907 RVA: 0x001C8618 File Offset: 0x001C7218
			internal MemberMapping Mapping
			{
				get
				{
					return this._mapping;
				}
			}

			// Token: 0x17001038 RID: 4152
			// (get) Token: 0x0600420C RID: 16908 RVA: 0x001C8620 File Offset: 0x001C7220
			internal string Source
			{
				get
				{
					return this._source;
				}
			}

			// Token: 0x17001039 RID: 4153
			// (get) Token: 0x0600420D RID: 16909 RVA: 0x001C8628 File Offset: 0x001C7228
			internal string ArrayName
			{
				get
				{
					return this._arrayName;
				}
			}

			// Token: 0x1700103A RID: 4154
			// (get) Token: 0x0600420E RID: 16910 RVA: 0x001C8630 File Offset: 0x001C7230
			internal string ArraySource
			{
				get
				{
					return this._arraySource;
				}
			}

			// Token: 0x1700103B RID: 4155
			// (get) Token: 0x0600420F RID: 16911 RVA: 0x001C8638 File Offset: 0x001C7238
			internal bool IsList
			{
				get
				{
					return this._isList;
				}
			}

			// Token: 0x1700103C RID: 4156
			// (get) Token: 0x06004210 RID: 16912 RVA: 0x001C8640 File Offset: 0x001C7240
			internal bool IsArrayLike
			{
				get
				{
					return this._isArray || this._isList;
				}
			}

			// Token: 0x1700103D RID: 4157
			// (get) Token: 0x06004211 RID: 16913 RVA: 0x001C8652 File Offset: 0x001C7252
			// (set) Token: 0x06004212 RID: 16914 RVA: 0x001C865A File Offset: 0x001C725A
			internal bool IsNullable
			{
				get
				{
					return this._isNullable;
				}
				set
				{
					this._isNullable = value;
				}
			}

			// Token: 0x1700103E RID: 4158
			// (get) Token: 0x06004213 RID: 16915 RVA: 0x001C8663 File Offset: 0x001C7263
			internal int FixupIndex
			{
				get
				{
					return this._fixupIndex;
				}
			}

			// Token: 0x1700103F RID: 4159
			// (get) Token: 0x06004214 RID: 16916 RVA: 0x001C866B File Offset: 0x001C726B
			// (set) Token: 0x06004215 RID: 16917 RVA: 0x001C8673 File Offset: 0x001C7273
			internal string ParamsReadSource
			{
				get
				{
					return this._paramsReadSource;
				}
				set
				{
					this._paramsReadSource = value;
				}
			}

			// Token: 0x17001040 RID: 4160
			// (get) Token: 0x06004216 RID: 16918 RVA: 0x001C867C File Offset: 0x001C727C
			// (set) Token: 0x06004217 RID: 16919 RVA: 0x001C8684 File Offset: 0x001C7284
			internal string CheckSpecifiedSource
			{
				get
				{
					return this._checkSpecifiedSource;
				}
				set
				{
					this._checkSpecifiedSource = value;
				}
			}

			// Token: 0x17001041 RID: 4161
			// (get) Token: 0x06004218 RID: 16920 RVA: 0x001C868D File Offset: 0x001C728D
			internal string ChoiceSource
			{
				get
				{
					return this._choiceSource;
				}
			}

			// Token: 0x17001042 RID: 4162
			// (get) Token: 0x06004219 RID: 16921 RVA: 0x001C8695 File Offset: 0x001C7295
			internal string ChoiceArrayName
			{
				get
				{
					return this._choiceArrayName;
				}
			}

			// Token: 0x17001043 RID: 4163
			// (get) Token: 0x0600421A RID: 16922 RVA: 0x001C869D File Offset: 0x001C729D
			internal string ChoiceArraySource
			{
				get
				{
					return this._choiceArraySource;
				}
			}

			// Token: 0x0400235D RID: 9053
			private readonly string _source;

			// Token: 0x0400235E RID: 9054
			private readonly string _arrayName;

			// Token: 0x0400235F RID: 9055
			private readonly string _arraySource;

			// Token: 0x04002360 RID: 9056
			private readonly string _choiceArrayName;

			// Token: 0x04002361 RID: 9057
			private readonly string _choiceSource;

			// Token: 0x04002362 RID: 9058
			private readonly string _choiceArraySource;

			// Token: 0x04002363 RID: 9059
			private readonly MemberMapping _mapping;

			// Token: 0x04002364 RID: 9060
			private readonly bool _isArray;

			// Token: 0x04002365 RID: 9061
			private readonly bool _isList;

			// Token: 0x04002366 RID: 9062
			private bool _isNullable;

			// Token: 0x04002367 RID: 9063
			private int _fixupIndex = -1;

			// Token: 0x04002368 RID: 9064
			private string _paramsReadSource;

			// Token: 0x04002369 RID: 9065
			private string _checkSpecifiedSource;
		}
	}
}
