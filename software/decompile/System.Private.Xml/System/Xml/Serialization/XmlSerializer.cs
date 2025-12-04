using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace System.Xml.Serialization
{
	// Token: 0x0200064A RID: 1610
	[Nullable(0)]
	[NullableContext(1)]
	public class XmlSerializer
	{
		// Token: 0x17001052 RID: 4178
		// (get) Token: 0x06004342 RID: 17218 RVA: 0x001D6F6C File Offset: 0x001D5B6C
		// (set) Token: 0x06004343 RID: 17219 RVA: 0x001D6F73 File Offset: 0x001D5B73
		internal static SerializationMode Mode { get; set; } = SerializationMode.ReflectionAsBackup;

		// Token: 0x17001053 RID: 4179
		// (get) Token: 0x06004344 RID: 17220 RVA: 0x001D6F7B File Offset: 0x001D5B7B
		private static bool ReflectionMethodEnabled
		{
			get
			{
				return XmlSerializer.Mode == SerializationMode.ReflectionOnly || XmlSerializer.Mode == SerializationMode.ReflectionAsBackup;
			}
		}

		// Token: 0x17001054 RID: 4180
		// (get) Token: 0x06004345 RID: 17221 RVA: 0x001D6F90 File Offset: 0x001D5B90
		private static XmlSerializerNamespaces DefaultNamespaces
		{
			get
			{
				if (XmlSerializer.s_defaultNamespaces == null)
				{
					XmlSerializerNamespaces xmlSerializerNamespaces = new XmlSerializerNamespaces();
					xmlSerializerNamespaces.AddInternal("xsi", "http://www.w3.org/2001/XMLSchema-instance");
					xmlSerializerNamespaces.AddInternal("xsd", "http://www.w3.org/2001/XMLSchema");
					if (XmlSerializer.s_defaultNamespaces == null)
					{
						XmlSerializer.s_defaultNamespaces = xmlSerializerNamespaces;
					}
				}
				return XmlSerializer.s_defaultNamespaces;
			}
		}

		// Token: 0x06004346 RID: 17222 RVA: 0x000700C8 File Offset: 0x0006ECC8
		protected XmlSerializer()
		{
		}

		// Token: 0x06004347 RID: 17223 RVA: 0x001D6FE4 File Offset: 0x001D5BE4
		[NullableContext(2)]
		public XmlSerializer([Nullable(1)] Type type, XmlAttributeOverrides overrides, [Nullable(new byte[]
		{
			2,
			1
		})] Type[] extraTypes, XmlRootAttribute root, string defaultNamespace) : this(type, overrides, extraTypes, root, defaultNamespace, null)
		{
		}

		// Token: 0x06004348 RID: 17224 RVA: 0x001D6FF4 File Offset: 0x001D5BF4
		public XmlSerializer(Type type, [Nullable(2)] XmlRootAttribute root) : this(type, null, Array.Empty<Type>(), root, null, null)
		{
		}

		// Token: 0x06004349 RID: 17225 RVA: 0x001D7006 File Offset: 0x001D5C06
		public XmlSerializer(Type type, [Nullable(new byte[]
		{
			2,
			1
		})] Type[] extraTypes) : this(type, null, extraTypes, null, null, null)
		{
		}

		// Token: 0x0600434A RID: 17226 RVA: 0x001D7014 File Offset: 0x001D5C14
		public XmlSerializer(Type type, [Nullable(2)] XmlAttributeOverrides overrides) : this(type, overrides, Array.Empty<Type>(), null, null, null)
		{
		}

		// Token: 0x0600434B RID: 17227 RVA: 0x001D7026 File Offset: 0x001D5C26
		public XmlSerializer(XmlTypeMapping xmlTypeMapping)
		{
			if (xmlTypeMapping == null)
			{
				throw new ArgumentNullException("xmlTypeMapping");
			}
			this._tempAssembly = XmlSerializer.GenerateTempAssembly(xmlTypeMapping);
			this._mapping = xmlTypeMapping;
		}

		// Token: 0x0600434C RID: 17228 RVA: 0x001D704F File Offset: 0x001D5C4F
		public XmlSerializer(Type type) : this(type, null)
		{
		}

		// Token: 0x0600434D RID: 17229 RVA: 0x001D705C File Offset: 0x001D5C5C
		public XmlSerializer(Type type, [Nullable(2)] string defaultNamespace)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this.DefaultNamespace = defaultNamespace;
			this._rootType = type;
			this._mapping = XmlSerializer.GetKnownMapping(type, defaultNamespace);
			if (this._mapping != null)
			{
				this._primitiveType = type;
				return;
			}
			this._tempAssembly = XmlSerializer.s_cache[defaultNamespace, type];
			if (this._tempAssembly == null)
			{
				TempAssemblyCache obj = XmlSerializer.s_cache;
				lock (obj)
				{
					this._tempAssembly = XmlSerializer.s_cache[defaultNamespace, type];
					if (this._tempAssembly == null)
					{
						XmlSerializerImplementation contract = null;
						Assembly assembly = TempAssembly.LoadGeneratedAssembly(type, defaultNamespace, out contract);
						if (assembly == null)
						{
							if (XmlSerializer.Mode == SerializationMode.PreGenOnly)
							{
								AssemblyName name = type.Assembly.GetName();
								string tempAssemblyName = Compiler.GetTempAssemblyName(name, defaultNamespace);
								throw new FileLoadException(SR.Format(SR.FailLoadAssemblyUnderPregenMode, tempAssemblyName));
							}
							XmlReflectionImporter xmlReflectionImporter = new XmlReflectionImporter(defaultNamespace);
							this._mapping = xmlReflectionImporter.ImportTypeMapping(type, null, defaultNamespace);
							this._tempAssembly = XmlSerializer.GenerateTempAssembly(this._mapping, type, defaultNamespace);
						}
						else
						{
							this._mapping = XmlReflectionImporter.GetTopLevelMapping(type, defaultNamespace);
							this._tempAssembly = new TempAssembly(new XmlMapping[]
							{
								this._mapping
							}, assembly, contract);
						}
					}
					XmlSerializer.s_cache.Add(defaultNamespace, type, this._tempAssembly);
				}
			}
			if (this._mapping == null)
			{
				this._mapping = XmlReflectionImporter.GetTopLevelMapping(type, defaultNamespace);
			}
		}

		// Token: 0x0600434E RID: 17230 RVA: 0x001D71D8 File Offset: 0x001D5DD8
		[NullableContext(2)]
		public XmlSerializer([Nullable(1)] Type type, XmlAttributeOverrides overrides, [Nullable(new byte[]
		{
			2,
			1
		})] Type[] extraTypes, XmlRootAttribute root, string defaultNamespace, string location)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this.DefaultNamespace = defaultNamespace;
			this._rootType = type;
			this._mapping = this.GenerateXmlTypeMapping(type, overrides, extraTypes, root, defaultNamespace);
			this._tempAssembly = XmlSerializer.GenerateTempAssembly(this._mapping, type, defaultNamespace, location);
		}

		// Token: 0x0600434F RID: 17231 RVA: 0x001D7238 File Offset: 0x001D5E38
		private XmlTypeMapping GenerateXmlTypeMapping(Type type, XmlAttributeOverrides overrides, Type[] extraTypes, XmlRootAttribute root, string defaultNamespace)
		{
			XmlReflectionImporter xmlReflectionImporter = new XmlReflectionImporter(overrides, defaultNamespace);
			if (extraTypes != null)
			{
				for (int i = 0; i < extraTypes.Length; i++)
				{
					xmlReflectionImporter.IncludeType(extraTypes[i]);
				}
			}
			return xmlReflectionImporter.ImportTypeMapping(type, root, defaultNamespace);
		}

		// Token: 0x06004350 RID: 17232 RVA: 0x001D7273 File Offset: 0x001D5E73
		internal static TempAssembly GenerateTempAssembly(XmlMapping xmlMapping)
		{
			return XmlSerializer.GenerateTempAssembly(xmlMapping, null, null);
		}

		// Token: 0x06004351 RID: 17233 RVA: 0x001D727D File Offset: 0x001D5E7D
		internal static TempAssembly GenerateTempAssembly(XmlMapping xmlMapping, Type type, string defaultNamespace)
		{
			return XmlSerializer.GenerateTempAssembly(xmlMapping, type, defaultNamespace, null);
		}

		// Token: 0x06004352 RID: 17234 RVA: 0x001D7288 File Offset: 0x001D5E88
		internal static TempAssembly GenerateTempAssembly(XmlMapping xmlMapping, Type type, string defaultNamespace, string location)
		{
			if (xmlMapping == null)
			{
				throw new ArgumentNullException("xmlMapping");
			}
			xmlMapping.CheckShallow();
			if (xmlMapping.IsSoap)
			{
				return null;
			}
			return new TempAssembly(new XmlMapping[]
			{
				xmlMapping
			}, new Type[]
			{
				type
			}, defaultNamespace, location);
		}

		// Token: 0x06004353 RID: 17235 RVA: 0x001D72C3 File Offset: 0x001D5EC3
		public void Serialize(TextWriter textWriter, [Nullable(2)] object o)
		{
			this.Serialize(textWriter, o, null);
		}

		// Token: 0x06004354 RID: 17236 RVA: 0x001D72D0 File Offset: 0x001D5ED0
		[NullableContext(2)]
		public void Serialize([Nullable(1)] TextWriter textWriter, object o, XmlSerializerNamespaces namespaces)
		{
			this.Serialize(new XmlTextWriter(textWriter)
			{
				Formatting = Formatting.Indented,
				Indentation = 2
			}, o, namespaces);
		}

		// Token: 0x06004355 RID: 17237 RVA: 0x001D72FB File Offset: 0x001D5EFB
		public void Serialize(Stream stream, [Nullable(2)] object o)
		{
			this.Serialize(stream, o, null);
		}

		// Token: 0x06004356 RID: 17238 RVA: 0x001D7308 File Offset: 0x001D5F08
		[NullableContext(2)]
		public void Serialize([Nullable(1)] Stream stream, object o, XmlSerializerNamespaces namespaces)
		{
			this.Serialize(new XmlTextWriter(stream, null)
			{
				Formatting = Formatting.Indented,
				Indentation = 2
			}, o, namespaces);
		}

		// Token: 0x06004357 RID: 17239 RVA: 0x001D7334 File Offset: 0x001D5F34
		public void Serialize(XmlWriter xmlWriter, [Nullable(2)] object o)
		{
			this.Serialize(xmlWriter, o, null);
		}

		// Token: 0x06004358 RID: 17240 RVA: 0x001D733F File Offset: 0x001D5F3F
		[NullableContext(2)]
		public void Serialize([Nullable(1)] XmlWriter xmlWriter, object o, XmlSerializerNamespaces namespaces)
		{
			this.Serialize(xmlWriter, o, namespaces, null);
		}

		// Token: 0x06004359 RID: 17241 RVA: 0x001D734B File Offset: 0x001D5F4B
		[NullableContext(2)]
		public void Serialize([Nullable(1)] XmlWriter xmlWriter, object o, XmlSerializerNamespaces namespaces, string encodingStyle)
		{
			this.Serialize(xmlWriter, o, namespaces, encodingStyle, null);
		}

		// Token: 0x0600435A RID: 17242 RVA: 0x001D735C File Offset: 0x001D5F5C
		[NullableContext(2)]
		public void Serialize([Nullable(1)] XmlWriter xmlWriter, object o, XmlSerializerNamespaces namespaces, string encodingStyle, string id)
		{
			try
			{
				if (this._primitiveType != null)
				{
					if (encodingStyle != null && encodingStyle.Length > 0)
					{
						throw new InvalidOperationException(SR.Format(SR.XmlInvalidEncodingNotEncoded1, encodingStyle));
					}
					this.SerializePrimitive(xmlWriter, o, namespaces);
				}
				else if (XmlSerializer.ShouldUseReflectionBasedSerialization(this._mapping) || this._isReflectionBasedSerializer)
				{
					this.SerializeUsingReflection(xmlWriter, o, namespaces, encodingStyle, id);
				}
				else
				{
					if (this._tempAssembly == null || this._typedSerializer)
					{
						XmlSerializationWriter xmlSerializationWriter = this.CreateWriter();
						xmlSerializationWriter.Init(xmlWriter, (namespaces == null || namespaces.Count == 0) ? XmlSerializer.DefaultNamespaces : namespaces, encodingStyle, id, this._tempAssembly);
						try
						{
							this.Serialize(o, xmlSerializationWriter);
							goto IL_D6;
						}
						finally
						{
							xmlSerializationWriter.Dispose();
						}
					}
					this._tempAssembly.InvokeWriter(this._mapping, xmlWriter, o, (namespaces == null || namespaces.Count == 0) ? XmlSerializer.DefaultNamespaces : namespaces, encodingStyle, id);
				}
				IL_D6:;
			}
			catch (Exception innerException)
			{
				if (innerException is TargetInvocationException)
				{
					innerException = innerException.InnerException;
				}
				throw new InvalidOperationException(SR.XmlGenError, innerException);
			}
			xmlWriter.Flush();
		}

		// Token: 0x0600435B RID: 17243 RVA: 0x001D7480 File Offset: 0x001D6080
		private void SerializeUsingReflection(XmlWriter xmlWriter, object o, XmlSerializerNamespaces namespaces, string encodingStyle, string id)
		{
			XmlMapping mapping = this.GetMapping();
			ReflectionXmlSerializationWriter reflectionXmlSerializationWriter = new ReflectionXmlSerializationWriter(mapping, xmlWriter, (namespaces == null || namespaces.Count == 0) ? XmlSerializer.DefaultNamespaces : namespaces, encodingStyle, id);
			reflectionXmlSerializationWriter.WriteObject(o);
		}

		// Token: 0x0600435C RID: 17244 RVA: 0x001D74BA File Offset: 0x001D60BA
		private XmlMapping GetMapping()
		{
			if (this._mapping == null || !this._mapping.GenerateSerializer)
			{
				this._mapping = this.GenerateXmlTypeMapping(this._rootType, null, null, null, this.DefaultNamespace);
			}
			return this._mapping;
		}

		// Token: 0x0600435D RID: 17245 RVA: 0x001D74F4 File Offset: 0x001D60F4
		[return: Nullable(2)]
		public object Deserialize(Stream stream)
		{
			return this.Deserialize(new XmlTextReader(stream)
			{
				WhitespaceHandling = WhitespaceHandling.Significant,
				Normalization = true,
				XmlResolver = null
			}, null);
		}

		// Token: 0x0600435E RID: 17246 RVA: 0x001D7528 File Offset: 0x001D6128
		[return: Nullable(2)]
		public object Deserialize(TextReader textReader)
		{
			return this.Deserialize(new XmlTextReader(textReader)
			{
				WhitespaceHandling = WhitespaceHandling.Significant,
				Normalization = true,
				XmlResolver = null
			}, null);
		}

		// Token: 0x0600435F RID: 17247 RVA: 0x001D7559 File Offset: 0x001D6159
		[return: Nullable(2)]
		public object Deserialize(XmlReader xmlReader)
		{
			return this.Deserialize(xmlReader, null);
		}

		// Token: 0x06004360 RID: 17248 RVA: 0x001D7563 File Offset: 0x001D6163
		[return: Nullable(2)]
		public object Deserialize(XmlReader xmlReader, XmlDeserializationEvents events)
		{
			return this.Deserialize(xmlReader, null, events);
		}

		// Token: 0x06004361 RID: 17249 RVA: 0x001D756E File Offset: 0x001D616E
		[NullableContext(2)]
		public object Deserialize([Nullable(1)] XmlReader xmlReader, string encodingStyle)
		{
			return this.Deserialize(xmlReader, encodingStyle, this._events);
		}

		// Token: 0x06004362 RID: 17250 RVA: 0x001D7580 File Offset: 0x001D6180
		[NullableContext(2)]
		public object Deserialize([Nullable(1)] XmlReader xmlReader, string encodingStyle, XmlDeserializationEvents events)
		{
			events.sender = this;
			object result;
			try
			{
				if (this._primitiveType != null)
				{
					if (encodingStyle != null && encodingStyle.Length > 0)
					{
						throw new InvalidOperationException(SR.Format(SR.XmlInvalidEncodingNotEncoded1, encodingStyle));
					}
					result = this.DeserializePrimitive(xmlReader, events);
				}
				else if (XmlSerializer.ShouldUseReflectionBasedSerialization(this._mapping) || this._isReflectionBasedSerializer)
				{
					result = this.DeserializeUsingReflection(xmlReader, encodingStyle, events);
				}
				else
				{
					if (this._tempAssembly == null || this._typedSerializer)
					{
						XmlSerializationReader xmlSerializationReader = this.CreateReader();
						xmlSerializationReader.Init(xmlReader, events, encodingStyle, this._tempAssembly);
						try
						{
							return this.Deserialize(xmlSerializationReader);
						}
						finally
						{
							xmlSerializationReader.Dispose();
						}
					}
					result = this._tempAssembly.InvokeReader(this._mapping, xmlReader, events, encodingStyle);
				}
			}
			catch (Exception innerException)
			{
				if (innerException is TargetInvocationException)
				{
					innerException = innerException.InnerException;
				}
				if (xmlReader is IXmlLineInfo)
				{
					IXmlLineInfo xmlLineInfo = (IXmlLineInfo)xmlReader;
					throw new InvalidOperationException(SR.Format(SR.XmlSerializeErrorDetails, xmlLineInfo.LineNumber.ToString(CultureInfo.InvariantCulture), xmlLineInfo.LinePosition.ToString(CultureInfo.InvariantCulture)), innerException);
				}
				throw new InvalidOperationException(SR.XmlSerializeError, innerException);
			}
			return result;
		}

		// Token: 0x06004363 RID: 17251 RVA: 0x001D76C4 File Offset: 0x001D62C4
		private object DeserializeUsingReflection(XmlReader xmlReader, string encodingStyle, XmlDeserializationEvents events)
		{
			XmlMapping mapping = this.GetMapping();
			ReflectionXmlSerializationReader reflectionXmlSerializationReader = new ReflectionXmlSerializationReader(mapping, xmlReader, events, encodingStyle);
			return reflectionXmlSerializationReader.ReadObject();
		}

		// Token: 0x06004364 RID: 17252 RVA: 0x001D76E8 File Offset: 0x001D62E8
		private static bool ShouldUseReflectionBasedSerialization(XmlMapping mapping)
		{
			return XmlSerializer.Mode == SerializationMode.ReflectionOnly || (mapping != null && mapping.IsSoap);
		}

		// Token: 0x06004365 RID: 17253 RVA: 0x001D7700 File Offset: 0x001D6300
		public virtual bool CanDeserialize(XmlReader xmlReader)
		{
			if (this._primitiveType != null)
			{
				TypeDesc typeDesc = (TypeDesc)TypeScope.PrimtiveTypes[this._primitiveType];
				return xmlReader.IsStartElement(typeDesc.DataType.Name, string.Empty);
			}
			return this._tempAssembly != null && this._tempAssembly.CanRead(this._mapping, xmlReader);
		}

		// Token: 0x06004366 RID: 17254 RVA: 0x001D7764 File Offset: 0x001D6364
		public static XmlSerializer[] FromMappings([Nullable(new byte[]
		{
			2,
			1
		})] XmlMapping[] mappings)
		{
			return XmlSerializer.FromMappings(mappings, null);
		}

		// Token: 0x06004367 RID: 17255 RVA: 0x001D7770 File Offset: 0x001D6370
		public static XmlSerializer[] FromMappings([Nullable(new byte[]
		{
			2,
			1
		})] XmlMapping[] mappings, [Nullable(2)] Type type)
		{
			if (mappings == null || mappings.Length == 0)
			{
				return Array.Empty<XmlSerializer>();
			}
			bool flag = false;
			foreach (XmlMapping xmlMapping in mappings)
			{
				if (xmlMapping.IsSoap)
				{
					flag = true;
				}
			}
			if ((flag && XmlSerializer.ReflectionMethodEnabled) || XmlSerializer.Mode == SerializationMode.ReflectionOnly)
			{
				return XmlSerializer.GetReflectionBasedSerializers(mappings, type);
			}
			XmlSerializerImplementation xmlSerializerImplementation = null;
			Assembly left = (type == null) ? null : TempAssembly.LoadGeneratedAssembly(type, null, out xmlSerializerImplementation);
			if (!(left == null))
			{
				XmlSerializer[] array = new XmlSerializer[mappings.Length];
				for (int j = 0; j < array.Length; j++)
				{
					array[j] = (XmlSerializer)xmlSerializerImplementation.TypedSerializers[mappings[j].Key];
				}
				return array;
			}
			if (XmlSerializer.Mode == SerializationMode.PreGenOnly)
			{
				AssemblyName name = type.Assembly.GetName();
				string tempAssemblyName = Compiler.GetTempAssemblyName(name, null);
				throw new FileLoadException(SR.Format(SR.FailLoadAssemblyUnderPregenMode, tempAssemblyName));
			}
			if (XmlMapping.IsShallow(mappings))
			{
				return Array.Empty<XmlSerializer>();
			}
			if (type == null)
			{
				TempAssembly tempAssembly = new TempAssembly(mappings, new Type[]
				{
					type
				}, null, null);
				XmlSerializer[] array2 = new XmlSerializer[mappings.Length];
				xmlSerializerImplementation = tempAssembly.Contract;
				for (int k = 0; k < array2.Length; k++)
				{
					array2[k] = (XmlSerializer)xmlSerializerImplementation.TypedSerializers[mappings[k].Key];
					array2[k].SetTempAssembly(tempAssembly, mappings[k]);
				}
				return array2;
			}
			return XmlSerializer.GetSerializersFromCache(mappings, type);
		}

		// Token: 0x06004368 RID: 17256 RVA: 0x001D78EC File Offset: 0x001D64EC
		private static XmlSerializer[] GetReflectionBasedSerializers(XmlMapping[] mappings, Type type)
		{
			XmlSerializer[] array = new XmlSerializer[mappings.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new XmlSerializer();
				array[i]._rootType = type;
				array[i]._mapping = mappings[i];
				array[i]._isReflectionBasedSerializer = true;
			}
			return array;
		}

		// Token: 0x06004369 RID: 17257 RVA: 0x001D7938 File Offset: 0x001D6538
		internal static bool GenerateSerializer(Type[] types, XmlMapping[] mappings, Stream stream)
		{
			if (types == null || types.Length == 0)
			{
				return false;
			}
			if (mappings == null)
			{
				throw new ArgumentNullException("mappings");
			}
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			if (XmlMapping.IsShallow(mappings))
			{
				throw new InvalidOperationException(SR.XmlMelformMapping);
			}
			Assembly assembly = null;
			foreach (Type type in types)
			{
				if (DynamicAssemblies.IsTypeDynamic(type))
				{
					throw new InvalidOperationException(SR.Format(SR.XmlPregenTypeDynamic, type.FullName));
				}
				if (assembly == null)
				{
					assembly = type.Assembly;
				}
				else if (type.Assembly != assembly)
				{
					throw new ArgumentException(SR.Format(SR.XmlPregenOrphanType, type.FullName, assembly.Location), "types");
				}
			}
			return TempAssembly.GenerateSerializerToStream(mappings, types, null, assembly, new Hashtable(), stream);
		}

		// Token: 0x0600436A RID: 17258 RVA: 0x001D7A00 File Offset: 0x001D6600
		private static XmlSerializer[] GetSerializersFromCache(XmlMapping[] mappings, Type type)
		{
			XmlSerializer[] array = new XmlSerializer[mappings.Length];
			Dictionary<XmlSerializer.XmlSerializerMappingKey, XmlSerializer> dictionary = null;
			Dictionary<Type, Dictionary<XmlSerializer.XmlSerializerMappingKey, XmlSerializer>> obj = XmlSerializer.s_xmlSerializerTable;
			lock (obj)
			{
				if (!XmlSerializer.s_xmlSerializerTable.TryGetValue(type, out dictionary))
				{
					dictionary = new Dictionary<XmlSerializer.XmlSerializerMappingKey, XmlSerializer>();
					XmlSerializer.s_xmlSerializerTable[type] = dictionary;
				}
			}
			Dictionary<XmlSerializer.XmlSerializerMappingKey, XmlSerializer> obj2 = dictionary;
			lock (obj2)
			{
				Dictionary<XmlSerializer.XmlSerializerMappingKey, int> dictionary2 = new Dictionary<XmlSerializer.XmlSerializerMappingKey, int>();
				for (int i = 0; i < mappings.Length; i++)
				{
					XmlSerializer.XmlSerializerMappingKey key = new XmlSerializer.XmlSerializerMappingKey(mappings[i]);
					if (!dictionary.TryGetValue(key, out array[i]))
					{
						dictionary2.Add(key, i);
					}
				}
				if (dictionary2.Count > 0)
				{
					XmlMapping[] array2 = new XmlMapping[dictionary2.Count];
					int num = 0;
					foreach (XmlSerializer.XmlSerializerMappingKey xmlSerializerMappingKey in dictionary2.Keys)
					{
						array2[num++] = xmlSerializerMappingKey.Mapping;
					}
					TempAssembly tempAssembly = new TempAssembly(array2, new Type[]
					{
						type
					}, null, null);
					XmlSerializerImplementation contract = tempAssembly.Contract;
					foreach (XmlSerializer.XmlSerializerMappingKey xmlSerializerMappingKey2 in dictionary2.Keys)
					{
						num = dictionary2[xmlSerializerMappingKey2];
						array[num] = (XmlSerializer)contract.TypedSerializers[xmlSerializerMappingKey2.Mapping.Key];
						array[num].SetTempAssembly(tempAssembly, xmlSerializerMappingKey2.Mapping);
						dictionary[xmlSerializerMappingKey2] = array[num];
					}
				}
			}
			return array;
		}

		// Token: 0x0600436B RID: 17259 RVA: 0x001D7C14 File Offset: 0x001D6814
		public static XmlSerializer[] FromTypes([Nullable(new byte[]
		{
			2,
			1
		})] Type[] types)
		{
			if (types == null)
			{
				return Array.Empty<XmlSerializer>();
			}
			XmlReflectionImporter xmlReflectionImporter = new XmlReflectionImporter();
			XmlTypeMapping[] array = new XmlTypeMapping[types.Length];
			for (int i = 0; i < types.Length; i++)
			{
				array[i] = xmlReflectionImporter.ImportTypeMapping(types[i]);
			}
			XmlMapping[] mappings = array;
			return XmlSerializer.FromMappings(mappings);
		}

		// Token: 0x0600436C RID: 17260 RVA: 0x001D7C5B File Offset: 0x001D685B
		public static string GetXmlSerializerAssemblyName(Type type)
		{
			return XmlSerializer.GetXmlSerializerAssemblyName(type, null);
		}

		// Token: 0x0600436D RID: 17261 RVA: 0x001D7C64 File Offset: 0x001D6864
		public static string GetXmlSerializerAssemblyName(Type type, [Nullable(2)] string defaultNamespace)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return Compiler.GetTempAssemblyName(type.Assembly.GetName(), defaultNamespace);
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x0600436E RID: 17262 RVA: 0x001D7C8B File Offset: 0x001D688B
		// (remove) Token: 0x0600436F RID: 17263 RVA: 0x001D7CA9 File Offset: 0x001D68A9
		public event XmlNodeEventHandler UnknownNode
		{
			add
			{
				this._events.OnUnknownNode = (XmlNodeEventHandler)Delegate.Combine(this._events.OnUnknownNode, value);
			}
			remove
			{
				this._events.OnUnknownNode = (XmlNodeEventHandler)Delegate.Remove(this._events.OnUnknownNode, value);
			}
		}

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06004370 RID: 17264 RVA: 0x001D7CC7 File Offset: 0x001D68C7
		// (remove) Token: 0x06004371 RID: 17265 RVA: 0x001D7CE5 File Offset: 0x001D68E5
		public event XmlAttributeEventHandler UnknownAttribute
		{
			add
			{
				this._events.OnUnknownAttribute = (XmlAttributeEventHandler)Delegate.Combine(this._events.OnUnknownAttribute, value);
			}
			remove
			{
				this._events.OnUnknownAttribute = (XmlAttributeEventHandler)Delegate.Remove(this._events.OnUnknownAttribute, value);
			}
		}

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x06004372 RID: 17266 RVA: 0x001D7D03 File Offset: 0x001D6903
		// (remove) Token: 0x06004373 RID: 17267 RVA: 0x001D7D21 File Offset: 0x001D6921
		public event XmlElementEventHandler UnknownElement
		{
			add
			{
				this._events.OnUnknownElement = (XmlElementEventHandler)Delegate.Combine(this._events.OnUnknownElement, value);
			}
			remove
			{
				this._events.OnUnknownElement = (XmlElementEventHandler)Delegate.Remove(this._events.OnUnknownElement, value);
			}
		}

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x06004374 RID: 17268 RVA: 0x001D7D3F File Offset: 0x001D693F
		// (remove) Token: 0x06004375 RID: 17269 RVA: 0x001D7D5D File Offset: 0x001D695D
		public event UnreferencedObjectEventHandler UnreferencedObject
		{
			add
			{
				this._events.OnUnreferencedObject = (UnreferencedObjectEventHandler)Delegate.Combine(this._events.OnUnreferencedObject, value);
			}
			remove
			{
				this._events.OnUnreferencedObject = (UnreferencedObjectEventHandler)Delegate.Remove(this._events.OnUnreferencedObject, value);
			}
		}

		// Token: 0x06004376 RID: 17270 RVA: 0x00077CEF File Offset: 0x000768EF
		protected virtual XmlSerializationReader CreateReader()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004377 RID: 17271 RVA: 0x00077CEF File Offset: 0x000768EF
		protected virtual object Deserialize(XmlSerializationReader reader)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004378 RID: 17272 RVA: 0x00077CEF File Offset: 0x000768EF
		protected virtual XmlSerializationWriter CreateWriter()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06004379 RID: 17273 RVA: 0x00077CEF File Offset: 0x000768EF
		protected virtual void Serialize([Nullable(2)] object o, XmlSerializationWriter writer)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600437A RID: 17274 RVA: 0x001D7D7B File Offset: 0x001D697B
		internal void SetTempAssembly(TempAssembly tempAssembly, XmlMapping mapping)
		{
			this._tempAssembly = tempAssembly;
			this._mapping = mapping;
			this._typedSerializer = true;
		}

		// Token: 0x0600437B RID: 17275 RVA: 0x001D7D94 File Offset: 0x001D6994
		private static XmlTypeMapping GetKnownMapping(Type type, string ns)
		{
			if (ns != null && ns != string.Empty)
			{
				return null;
			}
			TypeDesc typeDesc = (TypeDesc)TypeScope.PrimtiveTypes[type];
			if (typeDesc == null)
			{
				return null;
			}
			XmlTypeMapping xmlTypeMapping = new XmlTypeMapping(null, new ElementAccessor
			{
				Name = typeDesc.DataType.Name
			});
			xmlTypeMapping.SetKeyInternal(XmlMapping.GenerateKey(type, null, null));
			return xmlTypeMapping;
		}

		// Token: 0x0600437C RID: 17276 RVA: 0x001D7DF8 File Offset: 0x001D69F8
		private void SerializePrimitive(XmlWriter xmlWriter, object o, XmlSerializerNamespaces namespaces)
		{
			XmlSerializationPrimitiveWriter xmlSerializationPrimitiveWriter = new XmlSerializationPrimitiveWriter();
			xmlSerializationPrimitiveWriter.Init(xmlWriter, namespaces, null, null, null);
			switch (this._primitiveType.GetTypeCode())
			{
			case TypeCode.Boolean:
				xmlSerializationPrimitiveWriter.Write_boolean(o);
				return;
			case TypeCode.Char:
				xmlSerializationPrimitiveWriter.Write_char(o);
				return;
			case TypeCode.SByte:
				xmlSerializationPrimitiveWriter.Write_byte(o);
				return;
			case TypeCode.Byte:
				xmlSerializationPrimitiveWriter.Write_unsignedByte(o);
				return;
			case TypeCode.Int16:
				xmlSerializationPrimitiveWriter.Write_short(o);
				return;
			case TypeCode.UInt16:
				xmlSerializationPrimitiveWriter.Write_unsignedShort(o);
				return;
			case TypeCode.Int32:
				xmlSerializationPrimitiveWriter.Write_int(o);
				return;
			case TypeCode.UInt32:
				xmlSerializationPrimitiveWriter.Write_unsignedInt(o);
				return;
			case TypeCode.Int64:
				xmlSerializationPrimitiveWriter.Write_long(o);
				return;
			case TypeCode.UInt64:
				xmlSerializationPrimitiveWriter.Write_unsignedLong(o);
				return;
			case TypeCode.Single:
				xmlSerializationPrimitiveWriter.Write_float(o);
				return;
			case TypeCode.Double:
				xmlSerializationPrimitiveWriter.Write_double(o);
				return;
			case TypeCode.Decimal:
				xmlSerializationPrimitiveWriter.Write_decimal(o);
				return;
			case TypeCode.DateTime:
				xmlSerializationPrimitiveWriter.Write_dateTime(o);
				return;
			case TypeCode.String:
				xmlSerializationPrimitiveWriter.Write_string(o);
				return;
			}
			if (this._primitiveType == typeof(XmlQualifiedName))
			{
				xmlSerializationPrimitiveWriter.Write_QName(o);
				return;
			}
			if (this._primitiveType == typeof(byte[]))
			{
				xmlSerializationPrimitiveWriter.Write_base64Binary(o);
				return;
			}
			if (this._primitiveType == typeof(Guid))
			{
				xmlSerializationPrimitiveWriter.Write_guid(o);
				return;
			}
			if (this._primitiveType == typeof(TimeSpan))
			{
				xmlSerializationPrimitiveWriter.Write_TimeSpan(o);
				return;
			}
			throw new InvalidOperationException(SR.Format(SR.XmlUnxpectedType, this._primitiveType.FullName));
		}

		// Token: 0x0600437D RID: 17277 RVA: 0x001D7F7C File Offset: 0x001D6B7C
		private object DeserializePrimitive(XmlReader xmlReader, XmlDeserializationEvents events)
		{
			XmlSerializationPrimitiveReader xmlSerializationPrimitiveReader = new XmlSerializationPrimitiveReader();
			xmlSerializationPrimitiveReader.Init(xmlReader, events, null, null);
			switch (this._primitiveType.GetTypeCode())
			{
			case TypeCode.Boolean:
				return xmlSerializationPrimitiveReader.Read_boolean();
			case TypeCode.Char:
				return xmlSerializationPrimitiveReader.Read_char();
			case TypeCode.SByte:
				return xmlSerializationPrimitiveReader.Read_byte();
			case TypeCode.Byte:
				return xmlSerializationPrimitiveReader.Read_unsignedByte();
			case TypeCode.Int16:
				return xmlSerializationPrimitiveReader.Read_short();
			case TypeCode.UInt16:
				return xmlSerializationPrimitiveReader.Read_unsignedShort();
			case TypeCode.Int32:
				return xmlSerializationPrimitiveReader.Read_int();
			case TypeCode.UInt32:
				return xmlSerializationPrimitiveReader.Read_unsignedInt();
			case TypeCode.Int64:
				return xmlSerializationPrimitiveReader.Read_long();
			case TypeCode.UInt64:
				return xmlSerializationPrimitiveReader.Read_unsignedLong();
			case TypeCode.Single:
				return xmlSerializationPrimitiveReader.Read_float();
			case TypeCode.Double:
				return xmlSerializationPrimitiveReader.Read_double();
			case TypeCode.Decimal:
				return xmlSerializationPrimitiveReader.Read_decimal();
			case TypeCode.DateTime:
				return xmlSerializationPrimitiveReader.Read_dateTime();
			case TypeCode.String:
				return xmlSerializationPrimitiveReader.Read_string();
			}
			object result;
			if (this._primitiveType == typeof(XmlQualifiedName))
			{
				result = xmlSerializationPrimitiveReader.Read_QName();
			}
			else if (this._primitiveType == typeof(byte[]))
			{
				result = xmlSerializationPrimitiveReader.Read_base64Binary();
			}
			else if (this._primitiveType == typeof(Guid))
			{
				result = xmlSerializationPrimitiveReader.Read_guid();
			}
			else
			{
				if (!(this._primitiveType == typeof(TimeSpan)))
				{
					throw new InvalidOperationException(SR.Format(SR.XmlUnxpectedType, this._primitiveType.FullName));
				}
				result = xmlSerializationPrimitiveReader.Read_TimeSpan();
			}
			return result;
		}

		// Token: 0x0400238E RID: 9102
		private TempAssembly _tempAssembly;

		// Token: 0x0400238F RID: 9103
		private bool _typedSerializer;

		// Token: 0x04002390 RID: 9104
		private readonly Type _primitiveType;

		// Token: 0x04002391 RID: 9105
		private XmlMapping _mapping;

		// Token: 0x04002392 RID: 9106
		private XmlDeserializationEvents _events;

		// Token: 0x04002393 RID: 9107
		internal string DefaultNamespace;

		// Token: 0x04002394 RID: 9108
		private Type _rootType;

		// Token: 0x04002395 RID: 9109
		private bool _isReflectionBasedSerializer;

		// Token: 0x04002396 RID: 9110
		private static readonly TempAssemblyCache s_cache = new TempAssemblyCache();

		// Token: 0x04002397 RID: 9111
		private static volatile XmlSerializerNamespaces s_defaultNamespaces;

		// Token: 0x04002398 RID: 9112
		private static readonly Dictionary<Type, Dictionary<XmlSerializer.XmlSerializerMappingKey, XmlSerializer>> s_xmlSerializerTable = new Dictionary<Type, Dictionary<XmlSerializer.XmlSerializerMappingKey, XmlSerializer>>();

		// Token: 0x0200064B RID: 1611
		private class XmlSerializerMappingKey
		{
			// Token: 0x0600437F RID: 17279 RVA: 0x001D815E File Offset: 0x001D6D5E
			public XmlSerializerMappingKey(XmlMapping mapping)
			{
				this.Mapping = mapping;
			}

			// Token: 0x06004380 RID: 17280 RVA: 0x001D8170 File Offset: 0x001D6D70
			public override bool Equals(object obj)
			{
				XmlSerializer.XmlSerializerMappingKey xmlSerializerMappingKey = obj as XmlSerializer.XmlSerializerMappingKey;
				return xmlSerializerMappingKey != null && !(this.Mapping.Key != xmlSerializerMappingKey.Mapping.Key) && !(this.Mapping.ElementName != xmlSerializerMappingKey.Mapping.ElementName) && !(this.Mapping.Namespace != xmlSerializerMappingKey.Mapping.Namespace) && this.Mapping.IsSoap == xmlSerializerMappingKey.Mapping.IsSoap;
			}

			// Token: 0x06004381 RID: 17281 RVA: 0x001D8204 File Offset: 0x001D6E04
			public override int GetHashCode()
			{
				int num = this.Mapping.IsSoap ? 0 : 1;
				if (this.Mapping.Key != null)
				{
					num ^= this.Mapping.Key.GetHashCode();
				}
				if (this.Mapping.ElementName != null)
				{
					num ^= this.Mapping.ElementName.GetHashCode();
				}
				if (this.Mapping.Namespace != null)
				{
					num ^= this.Mapping.Namespace.GetHashCode();
				}
				return num;
			}

			// Token: 0x04002399 RID: 9113
			public XmlMapping Mapping;
		}
	}
}
