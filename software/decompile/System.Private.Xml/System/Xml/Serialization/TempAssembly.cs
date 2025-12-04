using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Reflection.Emit;
using System.Security;
using System.Text;
using System.Threading;

namespace System.Xml.Serialization
{
	// Token: 0x0200059C RID: 1436
	internal class TempAssembly
	{
		// Token: 0x06003B8D RID: 15245 RVA: 0x001951AE File Offset: 0x00193DAE
		internal TempAssembly(XmlMapping[] xmlMappings, Assembly assembly, XmlSerializerImplementation contract)
		{
			this._assembly = assembly;
			this.InitAssemblyMethods(xmlMappings);
			this._contract = contract;
		}

		// Token: 0x06003B8E RID: 15246 RVA: 0x001951CC File Offset: 0x00193DCC
		internal TempAssembly(XmlMapping[] xmlMappings, Type[] types, string defaultNamespace, string location)
		{
			bool flag = false;
			for (int i = 0; i < xmlMappings.Length; i++)
			{
				xmlMappings[i].CheckShallow();
				if (xmlMappings[i].IsSoap)
				{
					flag = true;
				}
			}
			bool flag2 = false;
			if (!flag)
			{
				bool useLegacySerializerGeneration = TempAssembly.UseLegacySerializerGeneration;
				try
				{
					this._assembly = TempAssembly.GenerateRefEmitAssembly(xmlMappings, types, defaultNamespace);
					goto IL_4C;
				}
				catch (CodeGeneratorConversionException)
				{
					flag2 = true;
					goto IL_4C;
				}
			}
			flag2 = true;
			IL_4C:
			if (flag2)
			{
				throw new PlatformNotSupportedException(SR.CompilingScriptsNotSupported);
			}
			this.InitAssemblyMethods(xmlMappings);
		}

		// Token: 0x17000EB5 RID: 3765
		// (get) Token: 0x06003B8F RID: 15247 RVA: 0x00070238 File Offset: 0x0006EE38
		internal static bool UseLegacySerializerGeneration
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000EB6 RID: 3766
		// (get) Token: 0x06003B90 RID: 15248 RVA: 0x0019524C File Offset: 0x00193E4C
		internal XmlSerializerImplementation Contract
		{
			get
			{
				if (this._contract == null)
				{
					this._contract = (XmlSerializerImplementation)Activator.CreateInstance(TempAssembly.GetTypeFromAssembly(this._assembly, "XmlSerializerContract"));
				}
				return this._contract;
			}
		}

		// Token: 0x06003B91 RID: 15249 RVA: 0x0019527C File Offset: 0x00193E7C
		internal void InitAssemblyMethods(XmlMapping[] xmlMappings)
		{
			this._methods = new TempAssembly.TempMethodDictionary();
			for (int i = 0; i < xmlMappings.Length; i++)
			{
				TempAssembly.TempMethod tempMethod = new TempAssembly.TempMethod();
				tempMethod.isSoap = xmlMappings[i].IsSoap;
				tempMethod.methodKey = xmlMappings[i].Key;
				XmlTypeMapping xmlTypeMapping = xmlMappings[i] as XmlTypeMapping;
				if (xmlTypeMapping != null)
				{
					tempMethod.name = xmlTypeMapping.ElementName;
					tempMethod.ns = xmlTypeMapping.Namespace;
				}
				this._methods.Add(xmlMappings[i].Key, tempMethod);
			}
		}

		// Token: 0x06003B92 RID: 15250 RVA: 0x001952FC File Offset: 0x00193EFC
		internal static Assembly LoadGeneratedAssembly(Type type, string defaultNamespace, out XmlSerializerImplementation contract)
		{
			Assembly assembly = null;
			contract = null;
			string text = null;
			object[] customAttributes = type.GetCustomAttributes(typeof(XmlSerializerAssemblyAttribute), false);
			if (customAttributes.Length == 0)
			{
				AssemblyName name = type.Assembly.GetName();
				text = Compiler.GetTempAssemblyName(name, defaultNamespace);
				name.Name = text;
				name.CodeBase = null;
				name.CultureInfo = CultureInfo.InvariantCulture;
				string text2 = null;
				try
				{
					if (!string.IsNullOrEmpty(type.Assembly.Location))
					{
						text2 = Path.Combine(Path.GetDirectoryName(type.Assembly.Location), text + ".dll");
					}
					if (string.IsNullOrEmpty(text2) || !File.Exists(text2))
					{
						Assembly entryAssembly = Assembly.GetEntryAssembly();
						if (!string.IsNullOrEmpty((entryAssembly != null) ? entryAssembly.Location : null))
						{
							text2 = Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), text + ".dll");
						}
					}
					if (!string.IsNullOrEmpty(text2))
					{
						assembly = Assembly.LoadFile(text2);
					}
				}
				catch (Exception ex)
				{
					if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
					{
						throw;
					}
					byte[] publicKeyToken = name.GetPublicKeyToken();
					if (publicKeyToken != null && publicKeyToken.Length != 0)
					{
						return null;
					}
				}
				if (assembly == null)
				{
					if (XmlSerializer.Mode == SerializationMode.PreGenOnly)
					{
						throw new Exception(SR.Format(SR.FailLoadAssemblyUnderPregenMode, text));
					}
					return null;
				}
				else
				{
					if (!TempAssembly.IsSerializerVersionMatch(assembly, type, defaultNamespace))
					{
						XmlSerializationEventSource.Log.XmlSerializerExpired(text, type.FullName);
						return null;
					}
					goto IL_203;
				}
				Assembly result;
				return result;
			}
			XmlSerializerAssemblyAttribute xmlSerializerAssemblyAttribute = (XmlSerializerAssemblyAttribute)customAttributes[0];
			if (xmlSerializerAssemblyAttribute.AssemblyName != null && xmlSerializerAssemblyAttribute.CodeBase != null)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlPregenInvalidXmlSerializerAssemblyAttribute, "AssemblyName", "CodeBase"));
			}
			if (xmlSerializerAssemblyAttribute.AssemblyName != null)
			{
				text = xmlSerializerAssemblyAttribute.AssemblyName;
				assembly = Assembly.LoadWithPartialName(text);
			}
			else if (xmlSerializerAssemblyAttribute.CodeBase != null && xmlSerializerAssemblyAttribute.CodeBase.Length > 0)
			{
				text = xmlSerializerAssemblyAttribute.CodeBase;
				assembly = Assembly.LoadFrom(text);
			}
			else
			{
				text = type.Assembly.FullName;
				assembly = type.Assembly;
			}
			if (assembly == null)
			{
				throw new FileNotFoundException(null, text);
			}
			IL_203:
			Type typeFromAssembly = TempAssembly.GetTypeFromAssembly(assembly, "XmlSerializerContract");
			contract = (XmlSerializerImplementation)Activator.CreateInstance(typeFromAssembly);
			if (contract.CanSerialize(type))
			{
				return assembly;
			}
			return null;
		}

		// Token: 0x06003B93 RID: 15251 RVA: 0x00195548 File Offset: 0x00194148
		private static bool IsSerializerVersionMatch(Assembly serializer, Type type, string defaultNamespace)
		{
			if (serializer == null)
			{
				return false;
			}
			object[] customAttributes = serializer.GetCustomAttributes(typeof(XmlSerializerVersionAttribute), false);
			if (customAttributes.Length != 1)
			{
				return false;
			}
			XmlSerializerVersionAttribute xmlSerializerVersionAttribute = (XmlSerializerVersionAttribute)customAttributes[0];
			return xmlSerializerVersionAttribute.ParentAssemblyId == TempAssembly.GenerateAssemblyId(type) && xmlSerializerVersionAttribute.Namespace == defaultNamespace;
		}

		// Token: 0x06003B94 RID: 15252 RVA: 0x001955A8 File Offset: 0x001941A8
		private static string GenerateAssemblyId(Type type)
		{
			Module[] modules = type.Assembly.GetModules();
			ArrayList arrayList = new ArrayList();
			for (int i = 0; i < modules.Length; i++)
			{
				arrayList.Add(modules[i].ModuleVersionId.ToString());
			}
			arrayList.Sort();
			StringBuilder stringBuilder = new StringBuilder();
			for (int j = 0; j < arrayList.Count; j++)
			{
				stringBuilder.Append(arrayList[j].ToString());
				stringBuilder.Append(',');
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06003B95 RID: 15253 RVA: 0x00195638 File Offset: 0x00194238
		internal static bool GenerateSerializerToStream(XmlMapping[] xmlMappings, Type[] types, string defaultNamespace, Assembly assembly, Hashtable assemblies, Stream stream)
		{
			Compiler compiler = new Compiler();
			bool result;
			try
			{
				Hashtable hashtable = new Hashtable();
				foreach (XmlMapping xmlMapping in xmlMappings)
				{
					hashtable[xmlMapping.Scope] = xmlMapping;
				}
				TypeScope[] array = new TypeScope[hashtable.Keys.Count];
				hashtable.Keys.CopyTo(array, 0);
				assemblies.Clear();
				Hashtable types2 = new Hashtable();
				foreach (TypeScope typeScope in array)
				{
					foreach (object obj in typeScope.Types)
					{
						Type type = (Type)obj;
						compiler.AddImport(type, types2);
						Assembly assembly2 = type.Assembly;
						string fullName = assembly2.FullName;
						if (assemblies[fullName] == null)
						{
							assemblies[fullName] = assembly2;
						}
					}
				}
				for (int k = 0; k < types.Length; k++)
				{
					compiler.AddImport(types[k], types2);
				}
				compiler.AddImport(typeof(object).Assembly);
				compiler.AddImport(typeof(XmlSerializer).Assembly);
				IndentedWriter indentedWriter = new IndentedWriter(compiler.Source, false);
				indentedWriter.WriteLine("[assembly:System.Security.AllowPartiallyTrustedCallers()]");
				indentedWriter.WriteLine("[assembly:System.Security.SecurityTransparent()]");
				indentedWriter.WriteLine("[assembly:System.Security.SecurityRules(System.Security.SecurityRuleSet.Level1)]");
				if (assembly != null && types.Length != 0)
				{
					for (int l = 0; l < types.Length; l++)
					{
						Type type2 = types[l];
						if (!(type2 == null) && DynamicAssemblies.IsTypeDynamic(type2))
						{
							throw new InvalidOperationException(SR.Format(SR.XmlPregenTypeDynamic, types[l].FullName));
						}
					}
					indentedWriter.Write("[assembly:");
					indentedWriter.Write(typeof(XmlSerializerVersionAttribute).FullName);
					indentedWriter.Write("(");
					indentedWriter.Write("ParentAssemblyId=");
					ReflectionAwareCodeGen.WriteQuotedCSharpString(indentedWriter, TempAssembly.GenerateAssemblyId(types[0]));
					indentedWriter.Write(", Version=");
					ReflectionAwareCodeGen.WriteQuotedCSharpString(indentedWriter, "1.0.0.0");
					if (defaultNamespace != null)
					{
						indentedWriter.Write(", Namespace=");
						ReflectionAwareCodeGen.WriteQuotedCSharpString(indentedWriter, defaultNamespace);
					}
					indentedWriter.WriteLine(")]");
				}
				CodeIdentifiers codeIdentifiers = new CodeIdentifiers();
				codeIdentifiers.AddUnique("XmlSerializationWriter", "XmlSerializationWriter");
				codeIdentifiers.AddUnique("XmlSerializationReader", "XmlSerializationReader");
				string text = null;
				if (types != null && types.Length == 1 && types[0] != null)
				{
					text = CodeIdentifier.MakeValid(types[0].Name);
					if (types[0].IsArray)
					{
						text += "Array";
					}
				}
				indentedWriter.WriteLine("namespace Microsoft.Xml.Serialization.GeneratedAssembly {");
				IndentedWriter indentedWriter2 = indentedWriter;
				int indent = indentedWriter2.Indent;
				indentedWriter2.Indent = indent + 1;
				indentedWriter.WriteLine();
				string text2 = "XmlSerializationWriter" + text;
				text2 = codeIdentifiers.AddUnique(text2, text2);
				XmlSerializationWriterCodeGen xmlSerializationWriterCodeGen = new XmlSerializationWriterCodeGen(indentedWriter, array, "public", text2);
				xmlSerializationWriterCodeGen.GenerateBegin();
				string[] array3 = new string[xmlMappings.Length];
				for (int m = 0; m < xmlMappings.Length; m++)
				{
					array3[m] = xmlSerializationWriterCodeGen.GenerateElement(xmlMappings[m]);
				}
				xmlSerializationWriterCodeGen.GenerateEnd();
				indentedWriter.WriteLine();
				string text3 = "XmlSerializationReader" + text;
				text3 = codeIdentifiers.AddUnique(text3, text3);
				XmlSerializationReaderCodeGen xmlSerializationReaderCodeGen = new XmlSerializationReaderCodeGen(indentedWriter, array, "public", text3);
				xmlSerializationReaderCodeGen.GenerateBegin();
				string[] array4 = new string[xmlMappings.Length];
				for (int n = 0; n < xmlMappings.Length; n++)
				{
					array4[n] = xmlSerializationReaderCodeGen.GenerateElement(xmlMappings[n]);
				}
				xmlSerializationReaderCodeGen.GenerateEnd(array4, xmlMappings, types);
				string baseSerializer = xmlSerializationReaderCodeGen.GenerateBaseSerializer("XmlSerializer1", text3, text2, codeIdentifiers);
				Hashtable hashtable2 = new Hashtable();
				for (int num = 0; num < xmlMappings.Length; num++)
				{
					if (hashtable2[xmlMappings[num].Key] == null)
					{
						hashtable2[xmlMappings[num].Key] = xmlSerializationReaderCodeGen.GenerateTypedSerializer(array4[num], array3[num], xmlMappings[num], codeIdentifiers, baseSerializer, text3, text2);
					}
				}
				xmlSerializationReaderCodeGen.GenerateSerializerContract("XmlSerializerContract", xmlMappings, types, text3, array4, text2, array3, hashtable2);
				IndentedWriter indentedWriter3 = indentedWriter;
				indent = indentedWriter3.Indent;
				indentedWriter3.Indent = indent - 1;
				indentedWriter.WriteLine("}");
				string s = compiler.Source.ToString();
				byte[] bytes = new UTF8Encoding(true).GetBytes(s);
				stream.Write(bytes, 0, bytes.Length);
				stream.Flush();
				result = true;
			}
			finally
			{
				compiler.Close();
			}
			return result;
		}

		// Token: 0x06003B96 RID: 15254 RVA: 0x00195B08 File Offset: 0x00194708
		internal static Assembly GenerateRefEmitAssembly(XmlMapping[] xmlMappings, Type[] types, string defaultNamespace)
		{
			Dictionary<TypeScope, XmlMapping> dictionary = new Dictionary<TypeScope, XmlMapping>();
			foreach (XmlMapping xmlMapping in xmlMappings)
			{
				dictionary[xmlMapping.Scope] = xmlMapping;
			}
			TypeScope[] array = new TypeScope[dictionary.Keys.Count];
			dictionary.Keys.CopyTo(array, 0);
			string name = "Microsoft.GeneratedCode";
			AssemblyBuilder assemblyBuilder = CodeGenerator.CreateAssemblyBuilder(name);
			if (types != null && types.Length != 0 && types[0] != null)
			{
				ConstructorInfo constructor = typeof(AssemblyVersionAttribute).GetConstructor(new Type[]
				{
					typeof(string)
				});
				string text = types[0].Assembly.GetName().Version.ToString();
				assemblyBuilder.SetCustomAttribute(new CustomAttributeBuilder(constructor, new object[]
				{
					text
				}));
			}
			CodeIdentifiers codeIdentifiers = new CodeIdentifiers();
			codeIdentifiers.AddUnique("XmlSerializationWriter", "XmlSerializationWriter");
			codeIdentifiers.AddUnique("XmlSerializationReader", "XmlSerializationReader");
			string text2 = null;
			if (types != null && types.Length == 1 && types[0] != null)
			{
				text2 = CodeIdentifier.MakeValid(types[0].Name);
				if (types[0].IsArray)
				{
					text2 += "Array";
				}
			}
			ModuleBuilder moduleBuilder = CodeGenerator.CreateModuleBuilder(assemblyBuilder, name);
			string text3 = "XmlSerializationWriter" + text2;
			text3 = codeIdentifiers.AddUnique(text3, text3);
			XmlSerializationWriterILGen xmlSerializationWriterILGen = new XmlSerializationWriterILGen(array, "public", text3);
			xmlSerializationWriterILGen.ModuleBuilder = moduleBuilder;
			xmlSerializationWriterILGen.GenerateBegin();
			string[] array2 = new string[xmlMappings.Length];
			for (int j = 0; j < xmlMappings.Length; j++)
			{
				array2[j] = xmlSerializationWriterILGen.GenerateElement(xmlMappings[j]);
			}
			Type type = xmlSerializationWriterILGen.GenerateEnd();
			string text4 = "XmlSerializationReader" + text2;
			text4 = codeIdentifiers.AddUnique(text4, text4);
			XmlSerializationReaderILGen xmlSerializationReaderILGen = new XmlSerializationReaderILGen(array, "public", text4);
			xmlSerializationReaderILGen.ModuleBuilder = moduleBuilder;
			xmlSerializationReaderILGen.CreatedTypes.Add(type.Name, type);
			xmlSerializationReaderILGen.GenerateBegin();
			string[] array3 = new string[xmlMappings.Length];
			for (int k = 0; k < xmlMappings.Length; k++)
			{
				array3[k] = xmlSerializationReaderILGen.GenerateElement(xmlMappings[k]);
			}
			xmlSerializationReaderILGen.GenerateEnd(array3, xmlMappings, types);
			string baseSerializer = xmlSerializationReaderILGen.GenerateBaseSerializer("XmlSerializer1", text4, text3, codeIdentifiers);
			Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
			for (int l = 0; l < xmlMappings.Length; l++)
			{
				if (!dictionary2.ContainsKey(xmlMappings[l].Key))
				{
					dictionary2[xmlMappings[l].Key] = xmlSerializationReaderILGen.GenerateTypedSerializer(array3[l], array2[l], xmlMappings[l], codeIdentifiers, baseSerializer, text4, text3);
				}
			}
			xmlSerializationReaderILGen.GenerateSerializerContract("XmlSerializerContract", xmlMappings, types, text4, array3, text3, array2, dictionary2);
			return type.Assembly;
		}

		// Token: 0x06003B97 RID: 15255 RVA: 0x00195DCC File Offset: 0x001949CC
		private static MethodInfo GetMethodFromType(Type type, string methodName)
		{
			MethodInfo method = type.GetMethod(methodName);
			if (method != null)
			{
				return method;
			}
			MissingMethodException ex = new MissingMethodException(type.FullName + "::" + methodName);
			throw ex;
		}

		// Token: 0x06003B98 RID: 15256 RVA: 0x00195E04 File Offset: 0x00194A04
		internal static Type GetTypeFromAssembly(Assembly assembly, string typeName)
		{
			typeName = "Microsoft.Xml.Serialization.GeneratedAssembly." + typeName;
			Type type = assembly.GetType(typeName);
			if (type == null)
			{
				throw new InvalidOperationException(SR.Format(SR.XmlMissingType, typeName, assembly.FullName));
			}
			return type;
		}

		// Token: 0x06003B99 RID: 15257 RVA: 0x00195E48 File Offset: 0x00194A48
		internal bool CanRead(XmlMapping mapping, XmlReader xmlReader)
		{
			if (mapping == null)
			{
				return false;
			}
			if (mapping.Accessor.Any)
			{
				return true;
			}
			TempAssembly.TempMethod tempMethod = this._methods[mapping.Key];
			return xmlReader.IsStartElement(tempMethod.name, tempMethod.ns);
		}

		// Token: 0x06003B9A RID: 15258 RVA: 0x00195E90 File Offset: 0x00194A90
		[return: NotNullIfNotNull("encodingStyle")]
		private string ValidateEncodingStyle(string encodingStyle, string methodKey)
		{
			if (encodingStyle != null && encodingStyle.Length > 0)
			{
				if (!this._methods[methodKey].isSoap)
				{
					throw new InvalidOperationException(SR.Format(SR.XmlInvalidEncodingNotEncoded1, encodingStyle));
				}
				if (encodingStyle != "http://schemas.xmlsoap.org/soap/encoding/" && encodingStyle != "http://www.w3.org/2003/05/soap-encoding")
				{
					throw new InvalidOperationException(SR.Format(SR.XmlInvalidEncoding3, encodingStyle, "http://schemas.xmlsoap.org/soap/encoding/", "http://www.w3.org/2003/05/soap-encoding"));
				}
			}
			else if (this._methods[methodKey].isSoap)
			{
				encodingStyle = "http://schemas.xmlsoap.org/soap/encoding/";
			}
			return encodingStyle;
		}

		// Token: 0x06003B9B RID: 15259 RVA: 0x00195F20 File Offset: 0x00194B20
		internal object InvokeReader(XmlMapping mapping, XmlReader xmlReader, XmlDeserializationEvents events, string encodingStyle)
		{
			XmlSerializationReader xmlSerializationReader = null;
			object result;
			try
			{
				encodingStyle = this.ValidateEncodingStyle(encodingStyle, mapping.Key);
				xmlSerializationReader = this.Contract.Reader;
				xmlSerializationReader.Init(xmlReader, events, encodingStyle, this);
				if (this._methods[mapping.Key].readMethod == null)
				{
					if (this._readerMethods == null)
					{
						this._readerMethods = this.Contract.ReadMethods;
					}
					string text = (string)this._readerMethods[mapping.Key];
					if (text == null)
					{
						throw new InvalidOperationException(SR.Format(SR.XmlNotSerializable, mapping.Accessor.Name));
					}
					this._methods[mapping.Key].readMethod = TempAssembly.GetMethodFromType(xmlSerializationReader.GetType(), text);
				}
				result = this._methods[mapping.Key].readMethod.Invoke(xmlSerializationReader, Array.Empty<object>());
			}
			catch (SecurityException innerException)
			{
				throw new InvalidOperationException(SR.XmlNoPartialTrust, innerException);
			}
			finally
			{
				if (xmlSerializationReader != null)
				{
					xmlSerializationReader.Dispose();
				}
			}
			return result;
		}

		// Token: 0x06003B9C RID: 15260 RVA: 0x0019603C File Offset: 0x00194C3C
		internal void InvokeWriter(XmlMapping mapping, XmlWriter xmlWriter, object o, XmlSerializerNamespaces namespaces, string encodingStyle, string id)
		{
			XmlSerializationWriter xmlSerializationWriter = null;
			try
			{
				encodingStyle = this.ValidateEncodingStyle(encodingStyle, mapping.Key);
				xmlSerializationWriter = this.Contract.Writer;
				xmlSerializationWriter.Init(xmlWriter, namespaces, encodingStyle, id, this);
				if (this._methods[mapping.Key].writeMethod == null)
				{
					if (this._writerMethods == null)
					{
						this._writerMethods = this.Contract.WriteMethods;
					}
					string text = (string)this._writerMethods[mapping.Key];
					if (text == null)
					{
						throw new InvalidOperationException(SR.Format(SR.XmlNotSerializable, mapping.Accessor.Name));
					}
					this._methods[mapping.Key].writeMethod = TempAssembly.GetMethodFromType(xmlSerializationWriter.GetType(), text);
				}
				this._methods[mapping.Key].writeMethod.Invoke(xmlSerializationWriter, new object[]
				{
					o
				});
			}
			catch (SecurityException innerException)
			{
				throw new InvalidOperationException(SR.XmlNoPartialTrust, innerException);
			}
			finally
			{
				if (xmlSerializationWriter != null)
				{
					xmlSerializationWriter.Dispose();
				}
			}
		}

		// Token: 0x040020DC RID: 8412
		private readonly Assembly _assembly;

		// Token: 0x040020DD RID: 8413
		private XmlSerializerImplementation _contract;

		// Token: 0x040020DE RID: 8414
		private IDictionary _writerMethods;

		// Token: 0x040020DF RID: 8415
		private IDictionary _readerMethods;

		// Token: 0x040020E0 RID: 8416
		private TempAssembly.TempMethodDictionary _methods;

		// Token: 0x0200059D RID: 1437
		internal class TempMethod
		{
			// Token: 0x040020E1 RID: 8417
			internal MethodInfo writeMethod;

			// Token: 0x040020E2 RID: 8418
			internal MethodInfo readMethod;

			// Token: 0x040020E3 RID: 8419
			internal string name;

			// Token: 0x040020E4 RID: 8420
			internal string ns;

			// Token: 0x040020E5 RID: 8421
			internal bool isSoap;

			// Token: 0x040020E6 RID: 8422
			internal string methodKey;
		}

		// Token: 0x0200059E RID: 1438
		internal sealed class TempMethodDictionary : Dictionary<string, TempAssembly.TempMethod>
		{
		}
	}
}
