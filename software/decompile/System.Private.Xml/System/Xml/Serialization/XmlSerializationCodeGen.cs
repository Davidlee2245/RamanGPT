using System;
using System.Collections;

namespace System.Xml.Serialization
{
	// Token: 0x02000630 RID: 1584
	internal class XmlSerializationCodeGen
	{
		// Token: 0x060040AD RID: 16557 RVA: 0x001B34C8 File Offset: 0x001B20C8
		internal XmlSerializationCodeGen(IndentedWriter writer, TypeScope[] scopes, string access, string className)
		{
			this._writer = writer;
			this._scopes = scopes;
			if (scopes.Length != 0)
			{
				this._stringTypeDesc = scopes[0].GetTypeDesc(typeof(string));
				this._qnameTypeDesc = scopes[0].GetTypeDesc(typeof(XmlQualifiedName));
			}
			this._raCodeGen = new ReflectionAwareCodeGen(writer);
			this._className = className;
			this._access = access;
		}

		// Token: 0x17001006 RID: 4102
		// (get) Token: 0x060040AE RID: 16558 RVA: 0x001B354E File Offset: 0x001B214E
		internal IndentedWriter Writer
		{
			get
			{
				return this._writer;
			}
		}

		// Token: 0x17001007 RID: 4103
		// (get) Token: 0x060040AF RID: 16559 RVA: 0x001B3556 File Offset: 0x001B2156
		// (set) Token: 0x060040B0 RID: 16560 RVA: 0x001B355E File Offset: 0x001B215E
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

		// Token: 0x17001008 RID: 4104
		// (get) Token: 0x060040B1 RID: 16561 RVA: 0x001B3567 File Offset: 0x001B2167
		internal ReflectionAwareCodeGen RaCodeGen
		{
			get
			{
				return this._raCodeGen;
			}
		}

		// Token: 0x17001009 RID: 4105
		// (get) Token: 0x060040B2 RID: 16562 RVA: 0x001B356F File Offset: 0x001B216F
		internal TypeDesc StringTypeDesc
		{
			get
			{
				return this._stringTypeDesc;
			}
		}

		// Token: 0x1700100A RID: 4106
		// (get) Token: 0x060040B3 RID: 16563 RVA: 0x001B3577 File Offset: 0x001B2177
		internal TypeDesc QnameTypeDesc
		{
			get
			{
				return this._qnameTypeDesc;
			}
		}

		// Token: 0x1700100B RID: 4107
		// (get) Token: 0x060040B4 RID: 16564 RVA: 0x001B357F File Offset: 0x001B217F
		internal string ClassName
		{
			get
			{
				return this._className;
			}
		}

		// Token: 0x1700100C RID: 4108
		// (get) Token: 0x060040B5 RID: 16565 RVA: 0x001B3587 File Offset: 0x001B2187
		internal string Access
		{
			get
			{
				return this._access;
			}
		}

		// Token: 0x1700100D RID: 4109
		// (get) Token: 0x060040B6 RID: 16566 RVA: 0x001B358F File Offset: 0x001B218F
		internal TypeScope[] Scopes
		{
			get
			{
				return this._scopes;
			}
		}

		// Token: 0x1700100E RID: 4110
		// (get) Token: 0x060040B7 RID: 16567 RVA: 0x001B3597 File Offset: 0x001B2197
		internal Hashtable MethodNames
		{
			get
			{
				return this._methodNames;
			}
		}

		// Token: 0x1700100F RID: 4111
		// (get) Token: 0x060040B8 RID: 16568 RVA: 0x001B359F File Offset: 0x001B219F
		internal Hashtable GeneratedMethods
		{
			get
			{
				return this._generatedMethods;
			}
		}

		// Token: 0x060040B9 RID: 16569 RVA: 0x00070D8A File Offset: 0x0006F98A
		internal virtual void GenerateMethod(TypeMapping mapping)
		{
		}

		// Token: 0x060040BA RID: 16570 RVA: 0x001B35A8 File Offset: 0x001B21A8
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

		// Token: 0x060040BB RID: 16571 RVA: 0x001B35E0 File Offset: 0x001B21E0
		internal string ReferenceMapping(TypeMapping mapping)
		{
			if (!mapping.IsSoap && this._generatedMethods[mapping] == null)
			{
				this._referencedMethods = this.EnsureArrayIndex(this._referencedMethods, this._references);
				TypeMapping[] referencedMethods = this._referencedMethods;
				int references = this._references;
				this._references = references + 1;
				referencedMethods[references] = mapping;
			}
			return (string)this._methodNames[mapping];
		}

		// Token: 0x060040BC RID: 16572 RVA: 0x001B3648 File Offset: 0x001B2248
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

		// Token: 0x060040BD RID: 16573 RVA: 0x001B367D File Offset: 0x001B227D
		internal void WriteQuotedCSharpString(string value)
		{
			this._raCodeGen.WriteQuotedCSharpString(value);
		}

		// Token: 0x060040BE RID: 16574 RVA: 0x001B368C File Offset: 0x001B228C
		internal void GenerateHashtableGetBegin(string privateName, string publicName)
		{
			this._writer.Write(typeof(Hashtable).FullName);
			this._writer.Write(" ");
			this._writer.Write(privateName);
			this._writer.WriteLine(" = null;");
			this._writer.Write("public override ");
			this._writer.Write(typeof(Hashtable).FullName);
			this._writer.Write(" ");
			this._writer.Write(publicName);
			this._writer.WriteLine(" {");
			IndentedWriter writer = this._writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			this._writer.WriteLine("get {");
			IndentedWriter writer2 = this._writer;
			indent = writer2.Indent;
			writer2.Indent = indent + 1;
			this._writer.Write("if (");
			this._writer.Write(privateName);
			this._writer.WriteLine(" == null) {");
			IndentedWriter writer3 = this._writer;
			indent = writer3.Indent;
			writer3.Indent = indent + 1;
			this._writer.Write(typeof(Hashtable).FullName);
			this._writer.Write(" _tmp = new ");
			this._writer.Write(typeof(Hashtable).FullName);
			this._writer.WriteLine("();");
		}

		// Token: 0x060040BF RID: 16575 RVA: 0x001B3804 File Offset: 0x001B2404
		internal void GenerateHashtableGetEnd(string privateName)
		{
			this._writer.Write("if (");
			this._writer.Write(privateName);
			this._writer.Write(" == null) ");
			this._writer.Write(privateName);
			this._writer.WriteLine(" = _tmp;");
			IndentedWriter writer = this._writer;
			int indent = writer.Indent;
			writer.Indent = indent - 1;
			this._writer.WriteLine("}");
			this._writer.Write("return ");
			this._writer.Write(privateName);
			this._writer.WriteLine(";");
			IndentedWriter writer2 = this._writer;
			indent = writer2.Indent;
			writer2.Indent = indent - 1;
			this._writer.WriteLine("}");
			IndentedWriter writer3 = this._writer;
			indent = writer3.Indent;
			writer3.Indent = indent - 1;
			this._writer.WriteLine("}");
		}

		// Token: 0x060040C0 RID: 16576 RVA: 0x001B38F4 File Offset: 0x001B24F4
		internal void GeneratePublicMethods(string privateName, string publicName, string[] methods, XmlMapping[] xmlMappings)
		{
			this.GenerateHashtableGetBegin(privateName, publicName);
			if (methods != null && methods.Length != 0 && xmlMappings != null && xmlMappings.Length == methods.Length)
			{
				for (int i = 0; i < methods.Length; i++)
				{
					if (methods[i] != null)
					{
						this._writer.Write("_tmp[");
						this.WriteQuotedCSharpString(xmlMappings[i].Key);
						this._writer.Write("] = ");
						this.WriteQuotedCSharpString(methods[i]);
						this._writer.WriteLine(";");
					}
				}
			}
			this.GenerateHashtableGetEnd(privateName);
		}

		// Token: 0x060040C1 RID: 16577 RVA: 0x001B3980 File Offset: 0x001B2580
		internal void GenerateSupportedTypes(Type[] types)
		{
			this._writer.Write("public override ");
			this._writer.Write(typeof(bool).FullName);
			this._writer.Write(" CanSerialize(");
			this._writer.Write(typeof(Type).FullName);
			this._writer.WriteLine(" type) {");
			IndentedWriter writer = this._writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			Hashtable hashtable = new Hashtable();
			foreach (Type type in types)
			{
				if (!(type == null) && (type.IsPublic || type.IsNestedPublic) && hashtable[type] == null && !DynamicAssemblies.IsTypeDynamic(type) && !type.IsGenericType && (!type.ContainsGenericParameters || !DynamicAssemblies.IsTypeDynamic(type.GetGenericArguments())))
				{
					hashtable[type] = type;
					this._writer.Write("if (type == typeof(");
					this._writer.Write(CodeIdentifier.GetCSharpName(type));
					this._writer.WriteLine(")) return true;");
				}
			}
			this._writer.WriteLine("return false;");
			IndentedWriter writer2 = this._writer;
			indent = writer2.Indent;
			writer2.Indent = indent - 1;
			this._writer.WriteLine("}");
		}

		// Token: 0x060040C2 RID: 16578 RVA: 0x001B3ADC File Offset: 0x001B26DC
		internal string GenerateBaseSerializer(string baseSerializer, string readerClass, string writerClass, CodeIdentifiers classes)
		{
			baseSerializer = CodeIdentifier.MakeValid(baseSerializer);
			baseSerializer = classes.AddUnique(baseSerializer, baseSerializer);
			this._writer.WriteLine();
			this._writer.Write("public abstract class ");
			this._writer.Write(CodeIdentifier.GetCSharpName(baseSerializer));
			this._writer.Write(" : ");
			this._writer.Write(typeof(XmlSerializer).FullName);
			this._writer.WriteLine(" {");
			IndentedWriter writer = this._writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			this._writer.Write("protected override ");
			this._writer.Write(typeof(XmlSerializationReader).FullName);
			this._writer.WriteLine(" CreateReader() {");
			IndentedWriter writer2 = this._writer;
			indent = writer2.Indent;
			writer2.Indent = indent + 1;
			this._writer.Write("return new ");
			this._writer.Write(readerClass);
			this._writer.WriteLine("();");
			IndentedWriter writer3 = this._writer;
			indent = writer3.Indent;
			writer3.Indent = indent - 1;
			this._writer.WriteLine("}");
			this._writer.Write("protected override ");
			this._writer.Write(typeof(XmlSerializationWriter).FullName);
			this._writer.WriteLine(" CreateWriter() {");
			IndentedWriter writer4 = this._writer;
			indent = writer4.Indent;
			writer4.Indent = indent + 1;
			this._writer.Write("return new ");
			this._writer.Write(writerClass);
			this._writer.WriteLine("();");
			IndentedWriter writer5 = this._writer;
			indent = writer5.Indent;
			writer5.Indent = indent - 1;
			this._writer.WriteLine("}");
			IndentedWriter writer6 = this._writer;
			indent = writer6.Indent;
			writer6.Indent = indent - 1;
			this._writer.WriteLine("}");
			return baseSerializer;
		}

		// Token: 0x060040C3 RID: 16579 RVA: 0x001B3CE0 File Offset: 0x001B28E0
		internal string GenerateTypedSerializer(string readMethod, string writeMethod, XmlMapping mapping, CodeIdentifiers classes, string baseSerializer, string readerClass, string writerClass)
		{
			string text = CodeIdentifier.MakeValid(Accessor.UnescapeName(mapping.Accessor.Mapping.TypeDesc.Name));
			text = classes.AddUnique(text + "Serializer", mapping);
			this._writer.WriteLine();
			this._writer.Write("public sealed class ");
			this._writer.Write(CodeIdentifier.GetCSharpName(text));
			this._writer.Write(" : ");
			this._writer.Write(baseSerializer);
			this._writer.WriteLine(" {");
			IndentedWriter writer = this._writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			this._writer.WriteLine();
			this._writer.Write("public override ");
			this._writer.Write(typeof(bool).FullName);
			this._writer.Write(" CanDeserialize(");
			this._writer.Write(typeof(XmlReader).FullName);
			this._writer.WriteLine(" xmlReader) {");
			IndentedWriter writer2 = this._writer;
			indent = writer2.Indent;
			writer2.Indent = indent + 1;
			if (mapping.Accessor.Any)
			{
				this._writer.WriteLine("return true;");
			}
			else
			{
				this._writer.Write("return xmlReader.IsStartElement(");
				this.WriteQuotedCSharpString(mapping.Accessor.Name);
				this._writer.Write(", ");
				this.WriteQuotedCSharpString(mapping.Accessor.Namespace);
				this._writer.WriteLine(");");
			}
			IndentedWriter writer3 = this._writer;
			indent = writer3.Indent;
			writer3.Indent = indent - 1;
			this._writer.WriteLine("}");
			if (writeMethod != null)
			{
				this._writer.WriteLine();
				this._writer.Write("protected override void Serialize(object objectToSerialize, ");
				this._writer.Write(typeof(XmlSerializationWriter).FullName);
				this._writer.WriteLine(" writer) {");
				IndentedWriter writer4 = this._writer;
				indent = writer4.Indent;
				writer4.Indent = indent + 1;
				this._writer.Write("((");
				this._writer.Write(writerClass);
				this._writer.Write(")writer).");
				this._writer.Write(writeMethod);
				this._writer.Write("(");
				if (mapping is XmlMembersMapping)
				{
					this._writer.Write("(object[])");
				}
				this._writer.WriteLine("objectToSerialize);");
				IndentedWriter writer5 = this._writer;
				indent = writer5.Indent;
				writer5.Indent = indent - 1;
				this._writer.WriteLine("}");
			}
			if (readMethod != null)
			{
				this._writer.WriteLine();
				this._writer.Write("protected override object Deserialize(");
				this._writer.Write(typeof(XmlSerializationReader).FullName);
				this._writer.WriteLine(" reader) {");
				IndentedWriter writer6 = this._writer;
				indent = writer6.Indent;
				writer6.Indent = indent + 1;
				this._writer.Write("return ((");
				this._writer.Write(readerClass);
				this._writer.Write(")reader).");
				this._writer.Write(readMethod);
				this._writer.WriteLine("();");
				IndentedWriter writer7 = this._writer;
				indent = writer7.Indent;
				writer7.Indent = indent - 1;
				this._writer.WriteLine("}");
			}
			IndentedWriter writer8 = this._writer;
			indent = writer8.Indent;
			writer8.Indent = indent - 1;
			this._writer.WriteLine("}");
			return text;
		}

		// Token: 0x060040C4 RID: 16580 RVA: 0x001B4094 File Offset: 0x001B2C94
		private void GenerateTypedSerializers(Hashtable serializers)
		{
			string privateName = "typedSerializers";
			this.GenerateHashtableGetBegin(privateName, "TypedSerializers");
			foreach (object obj in serializers.Keys)
			{
				string text = (string)obj;
				this._writer.Write("_tmp.Add(");
				this.WriteQuotedCSharpString(text);
				this._writer.Write(", new ");
				this._writer.Write((string)serializers[text]);
				this._writer.WriteLine("());");
			}
			this.GenerateHashtableGetEnd("typedSerializers");
		}

		// Token: 0x060040C5 RID: 16581 RVA: 0x001B4154 File Offset: 0x001B2D54
		private void GenerateGetSerializer(Hashtable serializers, XmlMapping[] xmlMappings)
		{
			this._writer.Write("public override ");
			this._writer.Write(typeof(XmlSerializer).FullName);
			this._writer.Write(" GetSerializer(");
			this._writer.Write(typeof(Type).FullName);
			this._writer.WriteLine(" type) {");
			IndentedWriter writer = this._writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			for (int i = 0; i < xmlMappings.Length; i++)
			{
				if (xmlMappings[i] is XmlTypeMapping)
				{
					Type type = xmlMappings[i].Accessor.Mapping.TypeDesc.Type;
					if (!(type == null) && (type.IsPublic || type.IsNestedPublic) && !DynamicAssemblies.IsTypeDynamic(type) && !type.IsGenericType && (!type.ContainsGenericParameters || !DynamicAssemblies.IsTypeDynamic(type.GetGenericArguments())))
					{
						this._writer.Write("if (type == typeof(");
						this._writer.Write(CodeIdentifier.GetCSharpName(type));
						this._writer.Write(")) return new ");
						this._writer.Write((string)serializers[xmlMappings[i].Key]);
						this._writer.WriteLine("();");
					}
				}
			}
			this._writer.WriteLine("return null;");
			IndentedWriter writer2 = this._writer;
			indent = writer2.Indent;
			writer2.Indent = indent - 1;
			this._writer.WriteLine("}");
		}

		// Token: 0x060040C6 RID: 16582 RVA: 0x001B42EC File Offset: 0x001B2EEC
		internal void GenerateSerializerContract(string className, XmlMapping[] xmlMappings, Type[] types, string readerType, string[] readMethods, string writerType, string[] writerMethods, Hashtable serializers)
		{
			this._writer.WriteLine();
			this._writer.Write("public class XmlSerializerContract : global::");
			this._writer.Write(typeof(XmlSerializerImplementation).FullName);
			this._writer.WriteLine(" {");
			IndentedWriter writer = this._writer;
			int indent = writer.Indent;
			writer.Indent = indent + 1;
			this._writer.Write("public override global::");
			this._writer.Write(typeof(XmlSerializationReader).FullName);
			this._writer.Write(" Reader { get { return new ");
			this._writer.Write(readerType);
			this._writer.WriteLine("(); } }");
			this._writer.Write("public override global::");
			this._writer.Write(typeof(XmlSerializationWriter).FullName);
			this._writer.Write(" Writer { get { return new ");
			this._writer.Write(writerType);
			this._writer.WriteLine("(); } }");
			this.GeneratePublicMethods("readMethods", "ReadMethods", readMethods, xmlMappings);
			this.GeneratePublicMethods("writeMethods", "WriteMethods", writerMethods, xmlMappings);
			this.GenerateTypedSerializers(serializers);
			this.GenerateSupportedTypes(types);
			this.GenerateGetSerializer(serializers, xmlMappings);
			IndentedWriter writer2 = this._writer;
			indent = writer2.Indent;
			writer2.Indent = indent - 1;
			this._writer.WriteLine("}");
		}

		// Token: 0x060040C7 RID: 16583 RVA: 0x001B4464 File Offset: 0x001B3064
		internal static bool IsWildcard(SpecialMapping mapping)
		{
			if (mapping is SerializableMapping)
			{
				return ((SerializableMapping)mapping).IsAny;
			}
			return mapping.TypeDesc.CanBeElementValue;
		}

		// Token: 0x040022C8 RID: 8904
		private readonly IndentedWriter _writer;

		// Token: 0x040022C9 RID: 8905
		private int _nextMethodNumber;

		// Token: 0x040022CA RID: 8906
		private readonly Hashtable _methodNames = new Hashtable();

		// Token: 0x040022CB RID: 8907
		private readonly ReflectionAwareCodeGen _raCodeGen;

		// Token: 0x040022CC RID: 8908
		private readonly TypeScope[] _scopes;

		// Token: 0x040022CD RID: 8909
		private readonly TypeDesc _stringTypeDesc;

		// Token: 0x040022CE RID: 8910
		private readonly TypeDesc _qnameTypeDesc;

		// Token: 0x040022CF RID: 8911
		private readonly string _access;

		// Token: 0x040022D0 RID: 8912
		private readonly string _className;

		// Token: 0x040022D1 RID: 8913
		private TypeMapping[] _referencedMethods;

		// Token: 0x040022D2 RID: 8914
		private int _references;

		// Token: 0x040022D3 RID: 8915
		private readonly Hashtable _generatedMethods = new Hashtable();
	}
}
