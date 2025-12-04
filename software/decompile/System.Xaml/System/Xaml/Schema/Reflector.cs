using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Reflection;
using System.Threading;
using System.Windows.Markup;

namespace System.Xaml.Schema
{
	// Token: 0x02000079 RID: 121
	internal abstract class Reflector
	{
		// Token: 0x170001AE RID: 430
		// (get) Token: 0x060005C9 RID: 1481 RVA: 0x0002EC15 File Offset: 0x0002DA15
		// (set) Token: 0x060005CA RID: 1482 RVA: 0x0002EC22 File Offset: 0x0002DA22
		internal ICustomAttributeProvider CustomAttributeProvider
		{
			get
			{
				return this._attributeProvider.Value;
			}
			set
			{
				this._attributeProvider.Value = value;
			}
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x0002EC30 File Offset: 0x0002DA30
		internal void SetCustomAttributeProviderVolatile(ICustomAttributeProvider value)
		{
			this._attributeProvider.SetVolatile(value);
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x0002EC3E File Offset: 0x0002DA3E
		internal bool CustomAttributeProviderIsSet
		{
			get
			{
				return this._attributeProvider.IsSet;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x0002EC4B File Offset: 0x0002DA4B
		internal bool CustomAttributeProviderIsSetVolatile
		{
			get
			{
				return this._attributeProvider.IsSetVolatile;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060005CE RID: 1486
		protected abstract MemberInfo Member { get; }

		// Token: 0x060005CF RID: 1487 RVA: 0x0002EC58 File Offset: 0x0002DA58
		public bool IsAttributePresent(Type attributeType)
		{
			if (this.CustomAttributeProvider != null)
			{
				return this.CustomAttributeProvider.IsDefined(attributeType, false);
			}
			bool result;
			try
			{
				result = (this.GetAttribute(attributeType) != null);
			}
			catch (CustomAttributeFormatException)
			{
				this.CustomAttributeProvider = this.Member;
				result = this.IsAttributePresent(attributeType);
			}
			return result;
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x0002ECB4 File Offset: 0x0002DAB4
		public string GetAttributeString(Type attributeType, out bool checkedInherited)
		{
			if (this.CustomAttributeProvider == null)
			{
				string result;
				try
				{
					checkedInherited = false;
					CustomAttributeData attribute = this.GetAttribute(attributeType);
					if (attribute == null)
					{
						result = null;
					}
					else
					{
						result = (this.Extract<string>(attribute) ?? string.Empty);
					}
				}
				catch (CustomAttributeFormatException)
				{
					this.CustomAttributeProvider = this.Member;
					result = this.GetAttributeString(attributeType, out checkedInherited);
				}
				return result;
			}
			checkedInherited = true;
			object[] customAttributes = this.CustomAttributeProvider.GetCustomAttributes(attributeType, true);
			if (customAttributes.Length == 0)
			{
				return null;
			}
			if (attributeType == typeof(ContentPropertyAttribute))
			{
				return ((ContentPropertyAttribute)customAttributes[0]).Name;
			}
			if (attributeType == typeof(RuntimeNamePropertyAttribute))
			{
				return ((RuntimeNamePropertyAttribute)customAttributes[0]).Name;
			}
			if (attributeType == typeof(DictionaryKeyPropertyAttribute))
			{
				return ((DictionaryKeyPropertyAttribute)customAttributes[0]).Name;
			}
			if (attributeType == typeof(XamlSetMarkupExtensionAttribute))
			{
				return ((XamlSetMarkupExtensionAttribute)customAttributes[0]).XamlSetMarkupExtensionHandler;
			}
			if (attributeType == typeof(XamlSetTypeConverterAttribute))
			{
				return ((XamlSetTypeConverterAttribute)customAttributes[0]).XamlSetTypeConverterHandler;
			}
			if (attributeType == typeof(UidPropertyAttribute))
			{
				return ((UidPropertyAttribute)customAttributes[0]).Name;
			}
			if (attributeType == typeof(XmlLangPropertyAttribute))
			{
				return ((XmlLangPropertyAttribute)customAttributes[0]).Name;
			}
			if (attributeType == typeof(ConstructorArgumentAttribute))
			{
				return ((ConstructorArgumentAttribute)customAttributes[0]).ArgumentName;
			}
			return null;
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x0002EE34 File Offset: 0x0002DC34
		public IReadOnlyDictionary<char, char> GetBracketCharacterAttributes(Type attributeType)
		{
			if (this.CustomAttributeProvider != null)
			{
				object[] customAttributes = this.CustomAttributeProvider.GetCustomAttributes(attributeType, false);
				if (customAttributes.Length == 0)
				{
					return null;
				}
				if (attributeType == typeof(MarkupExtensionBracketCharactersAttribute))
				{
					Dictionary<char, char> dictionary = new Dictionary<char, char>();
					foreach (MarkupExtensionBracketCharactersAttribute markupExtensionBracketCharactersAttribute in customAttributes)
					{
						dictionary.Add(markupExtensionBracketCharactersAttribute.OpeningBracket, markupExtensionBracketCharactersAttribute.ClosingBracket);
					}
					return new ReadOnlyDictionary<char, char>(dictionary);
				}
				return null;
			}
			else
			{
				if (attributeType == typeof(MarkupExtensionBracketCharactersAttribute))
				{
					return this.TokenizeBracketCharacters(attributeType);
				}
				return null;
			}
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x0002EEC8 File Offset: 0x0002DCC8
		public T? GetAttributeValue<T>(Type attributeType) where T : struct
		{
			T? t;
			if (this.CustomAttributeProvider == null)
			{
				try
				{
					CustomAttributeData attribute = this.GetAttribute(attributeType);
					if (attribute == null)
					{
						t = null;
						t = t;
					}
					else
					{
						t = new T?(this.Extract<T>(attribute));
					}
				}
				catch (CustomAttributeFormatException)
				{
					this.CustomAttributeProvider = this.Member;
					t = this.GetAttributeValue<T>(attributeType);
				}
				return t;
			}
			object[] customAttributes = this.CustomAttributeProvider.GetCustomAttributes(attributeType, false);
			if (customAttributes.Length == 0)
			{
				t = null;
				return t;
			}
			if (attributeType == typeof(DesignerSerializationVisibilityAttribute))
			{
				return new T?((T)((object)((DesignerSerializationVisibilityAttribute)customAttributes[0]).Visibility));
			}
			if (attributeType == typeof(UsableDuringInitializationAttribute))
			{
				return new T?((T)((object)((UsableDuringInitializationAttribute)customAttributes[0]).Usable));
			}
			t = null;
			return t;
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x0002EFB4 File Offset: 0x0002DDB4
		public Type GetAttributeType(Type attributeType)
		{
			if (this.CustomAttributeProvider == null)
			{
				Type result;
				try
				{
					CustomAttributeData attribute = this.GetAttribute(attributeType);
					if (attribute == null)
					{
						result = null;
					}
					else
					{
						result = this.ExtractType(attribute);
					}
				}
				catch (CustomAttributeFormatException)
				{
					this.CustomAttributeProvider = this.Member;
					result = this.GetAttributeType(attributeType);
				}
				return result;
			}
			object[] customAttributes = this.CustomAttributeProvider.GetCustomAttributes(attributeType, false);
			if (customAttributes.Length == 0)
			{
				return null;
			}
			if (attributeType == typeof(TypeConverterAttribute))
			{
				return XamlNamespace.GetTypeFromFullTypeName(((TypeConverterAttribute)customAttributes[0]).ConverterTypeName);
			}
			if (attributeType == typeof(MarkupExtensionReturnTypeAttribute))
			{
				return ((MarkupExtensionReturnTypeAttribute)customAttributes[0]).ReturnType;
			}
			if (attributeType == typeof(ValueSerializerAttribute))
			{
				return ((ValueSerializerAttribute)customAttributes[0]).ValueSerializerType;
			}
			return null;
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x0002F088 File Offset: 0x0002DE88
		public Type[] GetAttributeTypes(Type attributeType, int count)
		{
			if (this.CustomAttributeProvider == null)
			{
				Type[] result;
				try
				{
					CustomAttributeData attribute = this.GetAttribute(attributeType);
					if (attribute == null)
					{
						result = null;
					}
					else
					{
						result = this.ExtractTypes(attribute, count);
					}
				}
				catch (CustomAttributeFormatException)
				{
					this.CustomAttributeProvider = this.Member;
					result = this.GetAttributeTypes(attributeType, count);
				}
				return result;
			}
			object[] customAttributes = this.CustomAttributeProvider.GetCustomAttributes(attributeType, false);
			if (customAttributes.Length == 0)
			{
				return null;
			}
			XamlDeferLoadAttribute xamlDeferLoadAttribute = (XamlDeferLoadAttribute)customAttributes[0];
			Type typeFromFullTypeName = XamlNamespace.GetTypeFromFullTypeName(xamlDeferLoadAttribute.LoaderTypeName);
			Type typeFromFullTypeName2 = XamlNamespace.GetTypeFromFullTypeName(xamlDeferLoadAttribute.ContentTypeName);
			return new Type[]
			{
				typeFromFullTypeName,
				typeFromFullTypeName2
			};
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x0002F128 File Offset: 0x0002DF28
		public List<T> GetAllAttributeContents<T>(Type attributeType)
		{
			if (this.CustomAttributeProvider == null)
			{
				List<T> result;
				try
				{
					List<CustomAttributeData> list = new List<CustomAttributeData>();
					this.GetAttributes(attributeType, list);
					if (list.Count == 0)
					{
						result = null;
					}
					else
					{
						List<T> list2 = new List<T>();
						foreach (CustomAttributeData cad in list)
						{
							T t = this.Extract<T>(cad);
							list2.Add((T)((object)t));
						}
						result = list2;
					}
				}
				catch (CustomAttributeFormatException)
				{
					this.CustomAttributeProvider = this.Member;
					result = this.GetAllAttributeContents<T>(attributeType);
				}
				return result;
			}
			object[] customAttributes = this.CustomAttributeProvider.GetCustomAttributes(attributeType, false);
			if (customAttributes.Length == 0)
			{
				return null;
			}
			List<T> list3 = new List<T>();
			if (attributeType == typeof(ContentWrapperAttribute))
			{
				foreach (ContentWrapperAttribute contentWrapperAttribute in customAttributes)
				{
					list3.Add((T)((object)contentWrapperAttribute.ContentWrapper));
				}
				return list3;
			}
			if (attributeType == typeof(DependsOnAttribute))
			{
				foreach (DependsOnAttribute dependsOnAttribute in customAttributes)
				{
					list3.Add((T)((object)dependsOnAttribute.Name));
				}
				return list3;
			}
			return null;
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x0002F288 File Offset: 0x0002E088
		protected static bool? GetFlag(int bitMask, int bitToCheck)
		{
			int validMask = Reflector.GetValidMask(bitToCheck);
			if ((bitMask & validMask) != 0)
			{
				return new bool?((bitMask & bitToCheck) != 0);
			}
			return null;
		}

		// Token: 0x060005D7 RID: 1495 RVA: 0x0002F2B6 File Offset: 0x0002E0B6
		protected static int GetValidMask(int flagMask)
		{
			return flagMask << 16;
		}

		// Token: 0x060005D8 RID: 1496 RVA: 0x0002F2BC File Offset: 0x0002E0BC
		protected static void SetFlag(ref int bitMask, int bitToSet, bool value)
		{
			int mask = Reflector.GetValidMask(bitToSet) + (value ? bitToSet : 0);
			Reflector.SetBit(ref bitMask, mask);
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x0002F2E0 File Offset: 0x0002E0E0
		protected static void SetBit(ref int flags, int mask)
		{
			bool flag;
			do
			{
				int num = flags;
				int value = num | mask;
				flag = (num == Interlocked.CompareExchange(ref flags, value, num));
			}
			while (!flag);
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x0002F303 File Offset: 0x0002E103
		private static bool TypesAreEqual(Type userType, Type builtInType)
		{
			if (userType.Assembly.ReflectionOnly)
			{
				return LooseTypeExtensions.AssemblyQualifiedNameEquals(userType, builtInType);
			}
			return userType == builtInType;
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0002F324 File Offset: 0x0002E124
		private ReadOnlyDictionary<char, char> TokenizeBracketCharacters(Type attributeType)
		{
			if (attributeType == typeof(MarkupExtensionBracketCharactersAttribute))
			{
				IList<CustomAttributeData> list = new List<CustomAttributeData>();
				this.GetAttributes(attributeType, list);
				Dictionary<char, char> dictionary = new Dictionary<char, char>();
				foreach (CustomAttributeData customAttributeData in list)
				{
					char key = (char)customAttributeData.ConstructorArguments[0].Value;
					char value = (char)customAttributeData.ConstructorArguments[1].Value;
					dictionary.Add(key, value);
				}
				return new ReadOnlyDictionary<char, char>(dictionary);
			}
			return null;
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x0002F3D4 File Offset: 0x0002E1D4
		private Type ExtractType(CustomAttributeData cad)
		{
			Type type = null;
			if (cad.ConstructorArguments.Count == 1)
			{
				type = this.ExtractType(cad.ConstructorArguments[0]);
			}
			if (type == null)
			{
				this.ThrowInvalidMetadata(cad, 1, typeof(Type));
			}
			return type;
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x0002F420 File Offset: 0x0002E220
		private Type[] ExtractTypes(CustomAttributeData cad, int count)
		{
			if (cad.ConstructorArguments.Count != count)
			{
				this.ThrowInvalidMetadata(cad, count, typeof(Type));
			}
			Type[] array = new Type[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = this.ExtractType(cad.ConstructorArguments[i]);
				if (array[i] == null)
				{
					this.ThrowInvalidMetadata(cad, count, typeof(Type));
				}
			}
			return array;
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x0002F494 File Offset: 0x0002E294
		private Type ExtractType(CustomAttributeTypedArgument arg)
		{
			if (arg.ArgumentType == typeof(Type))
			{
				return (Type)arg.Value;
			}
			if (arg.ArgumentType == typeof(string))
			{
				return XamlNamespace.GetTypeFromFullTypeName((string)arg.Value);
			}
			return null;
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x0002F4F4 File Offset: 0x0002E2F4
		private T Extract<T>(CustomAttributeData cad)
		{
			if (cad.ConstructorArguments.Count == 0)
			{
				return default(T);
			}
			if (cad.ConstructorArguments.Count > 1 || !Reflector.TypesAreEqual(cad.ConstructorArguments[0].ArgumentType, typeof(T)))
			{
				this.ThrowInvalidMetadata(cad, 1, typeof(T));
			}
			return (T)((object)cad.ConstructorArguments[0].Value);
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0002F576 File Offset: 0x0002E376
		protected void EnsureAttributeData()
		{
			if (this._attributeData == null)
			{
				this._attributeData = CustomAttributeData.GetCustomAttributes(this.Member);
			}
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0002F594 File Offset: 0x0002E394
		private CustomAttributeData GetAttribute(Type attributeType)
		{
			this.EnsureAttributeData();
			for (int i = 0; i < this._attributeData.Count; i++)
			{
				if (Reflector.TypesAreEqual(this._attributeData[i].Constructor.DeclaringType, attributeType))
				{
					return this._attributeData[i];
				}
			}
			return null;
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x0002F5EC File Offset: 0x0002E3EC
		private void GetAttributes(Type attributeType, IList<CustomAttributeData> cads)
		{
			this.EnsureAttributeData();
			for (int i = 0; i < this._attributeData.Count; i++)
			{
				if (Reflector.TypesAreEqual(this._attributeData[i].Constructor.DeclaringType, attributeType))
				{
					cads.Add(this._attributeData[i]);
				}
			}
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0002F645 File Offset: 0x0002E445
		protected void ThrowInvalidMetadata(CustomAttributeData cad, int expectedCount, Type expectedType)
		{
			throw new XamlSchemaException(SR.Get("UnexpectedConstructorArg", new object[]
			{
				cad.Constructor.DeclaringType,
				this.Member,
				expectedCount,
				expectedType
			}));
		}

		// Token: 0x04000349 RID: 841
		protected NullableReference<ICustomAttributeProvider> _attributeProvider;

		// Token: 0x0400034A RID: 842
		protected IList<CustomAttributeData> _attributeData;
	}
}
