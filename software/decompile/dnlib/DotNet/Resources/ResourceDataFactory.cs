using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace dnlib.DotNet.Resources
{
	// Token: 0x020001BB RID: 443
	public class ResourceDataFactory
	{
		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x0600181E RID: 6174 RVA: 0x0004C52A File Offset: 0x0004A72A
		protected ModuleDef Module
		{
			get
			{
				return this.module;
			}
		}

		// Token: 0x0600181F RID: 6175 RVA: 0x0004C532 File Offset: 0x0004A732
		public ResourceDataFactory(ModuleDef module)
		{
			this.module = module;
			this.moduleMD = (module as ModuleDefMD);
		}

		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x06001820 RID: 6176 RVA: 0x0004C56D File Offset: 0x0004A76D
		public int Count
		{
			get
			{
				return this.dict.Count;
			}
		}

		// Token: 0x06001821 RID: 6177 RVA: 0x0004C57A File Offset: 0x0004A77A
		public BuiltInResourceData CreateNull()
		{
			return new BuiltInResourceData(ResourceTypeCode.Null, null);
		}

		// Token: 0x06001822 RID: 6178 RVA: 0x0004C583 File Offset: 0x0004A783
		public BuiltInResourceData Create(string value)
		{
			return new BuiltInResourceData(ResourceTypeCode.String, value);
		}

		// Token: 0x06001823 RID: 6179 RVA: 0x0004C58C File Offset: 0x0004A78C
		public BuiltInResourceData Create(bool value)
		{
			return new BuiltInResourceData(ResourceTypeCode.Boolean, value);
		}

		// Token: 0x06001824 RID: 6180 RVA: 0x0004C59A File Offset: 0x0004A79A
		public BuiltInResourceData Create(char value)
		{
			return new BuiltInResourceData(ResourceTypeCode.Char, value);
		}

		// Token: 0x06001825 RID: 6181 RVA: 0x0004C5A8 File Offset: 0x0004A7A8
		public BuiltInResourceData Create(byte value)
		{
			return new BuiltInResourceData(ResourceTypeCode.Byte, value);
		}

		// Token: 0x06001826 RID: 6182 RVA: 0x0004C5B6 File Offset: 0x0004A7B6
		public BuiltInResourceData Create(sbyte value)
		{
			return new BuiltInResourceData(ResourceTypeCode.SByte, value);
		}

		// Token: 0x06001827 RID: 6183 RVA: 0x0004C5C4 File Offset: 0x0004A7C4
		public BuiltInResourceData Create(short value)
		{
			return new BuiltInResourceData(ResourceTypeCode.Int16, value);
		}

		// Token: 0x06001828 RID: 6184 RVA: 0x0004C5D2 File Offset: 0x0004A7D2
		public BuiltInResourceData Create(ushort value)
		{
			return new BuiltInResourceData(ResourceTypeCode.UInt16, value);
		}

		// Token: 0x06001829 RID: 6185 RVA: 0x0004C5E0 File Offset: 0x0004A7E0
		public BuiltInResourceData Create(int value)
		{
			return new BuiltInResourceData(ResourceTypeCode.Int32, value);
		}

		// Token: 0x0600182A RID: 6186 RVA: 0x0004C5EE File Offset: 0x0004A7EE
		public BuiltInResourceData Create(uint value)
		{
			return new BuiltInResourceData(ResourceTypeCode.UInt32, value);
		}

		// Token: 0x0600182B RID: 6187 RVA: 0x0004C5FD File Offset: 0x0004A7FD
		public BuiltInResourceData Create(long value)
		{
			return new BuiltInResourceData(ResourceTypeCode.Int64, value);
		}

		// Token: 0x0600182C RID: 6188 RVA: 0x0004C60C File Offset: 0x0004A80C
		public BuiltInResourceData Create(ulong value)
		{
			return new BuiltInResourceData(ResourceTypeCode.UInt64, value);
		}

		// Token: 0x0600182D RID: 6189 RVA: 0x0004C61B File Offset: 0x0004A81B
		public BuiltInResourceData Create(float value)
		{
			return new BuiltInResourceData(ResourceTypeCode.Single, value);
		}

		// Token: 0x0600182E RID: 6190 RVA: 0x0004C62A File Offset: 0x0004A82A
		public BuiltInResourceData Create(double value)
		{
			return new BuiltInResourceData(ResourceTypeCode.Double, value);
		}

		// Token: 0x0600182F RID: 6191 RVA: 0x0004C639 File Offset: 0x0004A839
		public BuiltInResourceData Create(decimal value)
		{
			return new BuiltInResourceData(ResourceTypeCode.Decimal, value);
		}

		// Token: 0x06001830 RID: 6192 RVA: 0x0004C648 File Offset: 0x0004A848
		public BuiltInResourceData Create(DateTime value)
		{
			return new BuiltInResourceData(ResourceTypeCode.DateTime, value);
		}

		// Token: 0x06001831 RID: 6193 RVA: 0x0004C657 File Offset: 0x0004A857
		public BuiltInResourceData Create(TimeSpan value)
		{
			return new BuiltInResourceData(ResourceTypeCode.TimeSpan, value);
		}

		// Token: 0x06001832 RID: 6194 RVA: 0x0004C666 File Offset: 0x0004A866
		public BuiltInResourceData Create(byte[] value)
		{
			return new BuiltInResourceData(ResourceTypeCode.ByteArray, value);
		}

		// Token: 0x06001833 RID: 6195 RVA: 0x0004C670 File Offset: 0x0004A870
		public BuiltInResourceData CreateStream(byte[] value)
		{
			return new BuiltInResourceData(ResourceTypeCode.Stream, value);
		}

		// Token: 0x06001834 RID: 6196 RVA: 0x0004C67A File Offset: 0x0004A87A
		public BinaryResourceData CreateSerialized(byte[] value, UserResourceType type)
		{
			return new BinaryResourceData(this.CreateUserResourceType(type.Name, true), value);
		}

		// Token: 0x06001835 RID: 6197 RVA: 0x0004C690 File Offset: 0x0004A890
		public BinaryResourceData CreateSerialized(byte[] value)
		{
			string str;
			string str2;
			if (!this.GetSerializedTypeAndAssemblyName(value, out str, out str2))
			{
				throw new ApplicationException("Could not get serialized type name");
			}
			string fullName = str2 + ", " + str;
			return new BinaryResourceData(this.CreateUserResourceType(fullName), value);
		}

		// Token: 0x06001836 RID: 6198 RVA: 0x0004C6D0 File Offset: 0x0004A8D0
		private bool GetSerializedTypeAndAssemblyName(byte[] value, out string assemblyName, out string typeName)
		{
			try
			{
				new BinaryFormatter
				{
					Binder = new ResourceDataFactory.MyBinder()
				}.Deserialize(new MemoryStream(value));
			}
			catch (ResourceDataFactory.MyBinder.OkException ex)
			{
				assemblyName = ex.AssemblyName;
				typeName = ex.TypeName;
				return true;
			}
			catch
			{
			}
			assemblyName = null;
			typeName = null;
			return false;
		}

		// Token: 0x06001837 RID: 6199 RVA: 0x0004C738 File Offset: 0x0004A938
		public UserResourceType CreateUserResourceType(string fullName)
		{
			return this.CreateUserResourceType(fullName, false);
		}

		// Token: 0x06001838 RID: 6200 RVA: 0x0004C744 File Offset: 0x0004A944
		private UserResourceType CreateUserResourceType(string fullName, bool useFullName)
		{
			UserResourceType userResourceType;
			if (this.dict.TryGetValue(fullName, out userResourceType))
			{
				return userResourceType;
			}
			string text = useFullName ? fullName : this.GetRealTypeFullName(fullName);
			userResourceType = new UserResourceType(text, ResourceTypeCode.UserTypes + this.dict.Count);
			this.dict[fullName] = userResourceType;
			this.dict[text] = userResourceType;
			return userResourceType;
		}

		// Token: 0x06001839 RID: 6201 RVA: 0x0004C7A4 File Offset: 0x0004A9A4
		private string GetRealTypeFullName(string fullName)
		{
			ITypeDefOrRef typeDefOrRef = TypeNameParser.ParseReflection(this.module, fullName, null);
			if (typeDefOrRef == null)
			{
				return fullName;
			}
			IAssembly definitionAssembly = typeDefOrRef.DefinitionAssembly;
			if (definitionAssembly == null)
			{
				return fullName;
			}
			string result = fullName;
			string realAssemblyName = this.GetRealAssemblyName(definitionAssembly);
			if (!string.IsNullOrEmpty(realAssemblyName))
			{
				result = typeDefOrRef.ReflectionFullName + ", " + realAssemblyName;
			}
			return result;
		}

		// Token: 0x0600183A RID: 6202 RVA: 0x0004C7F8 File Offset: 0x0004A9F8
		private string GetRealAssemblyName(IAssembly asm)
		{
			string fullName = asm.FullName;
			string result;
			if (!this.asmNameToAsmFullName.TryGetValue(fullName, out result))
			{
				result = (this.asmNameToAsmFullName[fullName] = this.TryGetRealAssemblyName(asm));
			}
			return result;
		}

		// Token: 0x0600183B RID: 6203 RVA: 0x0004C834 File Offset: 0x0004AA34
		private string TryGetRealAssemblyName(IAssembly asm)
		{
			UTF8String name = asm.Name;
			if (name == this.module.CorLibTypes.AssemblyRef.Name)
			{
				return this.module.CorLibTypes.AssemblyRef.FullName;
			}
			if (this.moduleMD != null)
			{
				AssemblyRef assemblyRef = this.moduleMD.GetAssemblyRef(name);
				if (assemblyRef != null)
				{
					return assemblyRef.FullName;
				}
			}
			return this.GetAssemblyFullName(name);
		}

		// Token: 0x0600183C RID: 6204 RVA: 0x0004C8A6 File Offset: 0x0004AAA6
		protected virtual string GetAssemblyFullName(string simpleName)
		{
			return null;
		}

		// Token: 0x0600183D RID: 6205 RVA: 0x0004C8A9 File Offset: 0x0004AAA9
		public List<UserResourceType> GetSortedTypes()
		{
			List<UserResourceType> list = new List<UserResourceType>(this.dict.Values);
			list.Sort((UserResourceType a, UserResourceType b) => ((int)a.Code).CompareTo((int)b.Code));
			return list;
		}

		// Token: 0x0400087D RID: 2173
		private readonly ModuleDef module;

		// Token: 0x0400087E RID: 2174
		private readonly ModuleDefMD moduleMD;

		// Token: 0x0400087F RID: 2175
		private readonly Dictionary<string, UserResourceType> dict = new Dictionary<string, UserResourceType>(StringComparer.Ordinal);

		// Token: 0x04000880 RID: 2176
		private readonly Dictionary<string, string> asmNameToAsmFullName = new Dictionary<string, string>(StringComparer.Ordinal);

		// Token: 0x0200033B RID: 827
		private sealed class MyBinder : SerializationBinder
		{
			// Token: 0x06002356 RID: 9046 RVA: 0x0006DE05 File Offset: 0x0006C005
			public override Type BindToType(string assemblyName, string typeName)
			{
				throw new ResourceDataFactory.MyBinder.OkException
				{
					AssemblyName = assemblyName,
					TypeName = typeName
				};
			}

			// Token: 0x02000361 RID: 865
			public class OkException : Exception
			{
				// Token: 0x170009FF RID: 2559
				// (get) Token: 0x06002385 RID: 9093 RVA: 0x0006E629 File Offset: 0x0006C829
				// (set) Token: 0x06002386 RID: 9094 RVA: 0x0006E631 File Offset: 0x0006C831
				public string AssemblyName { get; set; }

				// Token: 0x17000A00 RID: 2560
				// (get) Token: 0x06002387 RID: 9095 RVA: 0x0006E63A File Offset: 0x0006C83A
				// (set) Token: 0x06002388 RID: 9096 RVA: 0x0006E642 File Offset: 0x0006C842
				public string TypeName { get; set; }
			}
		}
	}
}
