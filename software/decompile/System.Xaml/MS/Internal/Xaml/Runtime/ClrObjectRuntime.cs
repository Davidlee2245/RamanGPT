using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Windows.Markup;
using System.Xaml;
using System.Xaml.Schema;
using System.Xml;
using System.Xml.Serialization;

namespace MS.Internal.Xaml.Runtime
{
	// Token: 0x020000BA RID: 186
	internal class ClrObjectRuntime : XamlRuntime
	{
		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060007E4 RID: 2020 RVA: 0x00034C61 File Offset: 0x00033A61
		// (set) Token: 0x060007E5 RID: 2021 RVA: 0x00034C69 File Offset: 0x00033A69
		public override IAddLineInfo LineInfo { get; set; }

		// Token: 0x060007E6 RID: 2022 RVA: 0x00034C72 File Offset: 0x00033A72
		public ClrObjectRuntime(XamlRuntimeSettings settings, bool isWriter)
		{
			if (settings != null)
			{
				this._ignoreCanConvert = settings.IgnoreCanConvert;
			}
			this._isWriter = isWriter;
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x00034C90 File Offset: 0x00033A90
		private static Exception UnwrapTargetInvocationException(Exception e)
		{
			if (e is TargetInvocationException && e.InnerException != null)
			{
				return e.InnerException;
			}
			return e;
		}

		// Token: 0x060007E8 RID: 2024 RVA: 0x00034CAC File Offset: 0x00033AAC
		public override object CreateInstance(XamlType xamlType, object[] args)
		{
			if (xamlType.IsUnknown)
			{
				throw this.CreateException(SR.Get("CannotCreateBadType", new object[]
				{
					xamlType.Name
				}));
			}
			object result;
			try
			{
				result = this.CreateInstanceWithCtor(xamlType, args);
			}
			catch (MissingMethodException innerException)
			{
				throw this.CreateException(SR.Get("NoConstructor", new object[]
				{
					xamlType.UnderlyingType
				}), innerException);
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex))
				{
					throw;
				}
				throw this.CreateException(SR.Get("ConstructorInvocation", new object[]
				{
					xamlType.UnderlyingType
				}), ClrObjectRuntime.UnwrapTargetInvocationException(ex));
			}
			return result;
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x00034D60 File Offset: 0x00033B60
		protected virtual object CreateInstanceWithCtor(XamlType xamlType, object[] args)
		{
			return xamlType.Invoker.CreateInstance(args);
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x00034D70 File Offset: 0x00033B70
		public override object CreateWithFactoryMethod(XamlType xamlType, string methodName, object[] args)
		{
			Type underlyingType = xamlType.UnderlyingType;
			if (underlyingType == null)
			{
				throw this.CreateException(SR.Get("CannotResolveTypeForFactoryMethod", new object[]
				{
					xamlType,
					methodName
				}));
			}
			string text = underlyingType.ToString() + "." + methodName;
			object obj = null;
			try
			{
				obj = this.InvokeFactoryMethod(underlyingType, methodName, args);
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex))
				{
					throw;
				}
				throw this.CreateException(SR.Get("MethodInvocation", new object[]
				{
					text
				}), ClrObjectRuntime.UnwrapTargetInvocationException(ex));
			}
			if (obj == null)
			{
				throw this.CreateException(SR.Get("FactoryReturnedNull", new object[]
				{
					text
				}));
			}
			return obj;
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x00034E28 File Offset: 0x00033C28
		protected virtual object InvokeFactoryMethod(Type type, string methodName, object[] args)
		{
			return SafeReflectionInvoker.InvokeMethod(this.GetFactoryMethod(type, methodName, args, BindingFlags.Static | BindingFlags.Public), null, args);
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x00034E3C File Offset: 0x00033C3C
		protected MethodInfo GetFactoryMethod(Type type, string methodName, object[] args, BindingFlags flags)
		{
			MethodInfo methodInfo = null;
			if (args == null || args.Length == 0)
			{
				methodInfo = type.GetMethod(methodName, flags, null, Type.EmptyTypes, null);
			}
			if (methodInfo == null)
			{
				MemberInfo[] member = type.GetMember(methodName, MemberTypes.Method, flags);
				MethodBase[] array = member as MethodBase[];
				if (array == null)
				{
					array = new MethodBase[member.Length];
					Array.Copy(member, array, member.Length);
				}
				methodInfo = (MethodInfo)this.BindToMethod(flags, array, args);
			}
			return methodInfo;
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x00034EA8 File Offset: 0x00033CA8
		protected MethodBase BindToMethod(BindingFlags bindingFlags, MethodBase[] candidates, object[] args)
		{
			object obj;
			return Type.DefaultBinder.BindToMethod(bindingFlags, candidates, ref args, null, null, null, out obj);
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x00034EC8 File Offset: 0x00033CC8
		public override object CreateFromValue(ServiceProviderContext serviceContext, XamlValueConverter<TypeConverter> ts, object value, XamlMember property)
		{
			if (ts == BuiltInValueConverter.String || ts == BuiltInValueConverter.Object)
			{
				return value;
			}
			return this.CreateObjectWithTypeConverter(serviceContext, ts, value);
		}

		// Token: 0x060007EF RID: 2031 RVA: 0x00034EF0 File Offset: 0x00033CF0
		public override bool CanConvertToString(IValueSerializerContext context, ValueSerializer serializer, object instance)
		{
			bool result;
			try
			{
				result = serializer.CanConvertToString(instance, context);
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex))
				{
					throw;
				}
				throw this.CreateException(SR.Get("TypeConverterFailed2", new object[]
				{
					instance,
					typeof(string)
				}), ex);
			}
			return result;
		}

		// Token: 0x060007F0 RID: 2032 RVA: 0x00034F50 File Offset: 0x00033D50
		public override bool CanConvertFrom<T>(ITypeDescriptorContext context, TypeConverter converter)
		{
			bool result;
			try
			{
				result = converter.CanConvertFrom(context, typeof(T));
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex))
				{
					throw;
				}
				throw this.CreateException(SR.Get("CanConvertFromFailed", new object[]
				{
					typeof(T),
					converter.GetType()
				}), ex);
			}
			return result;
		}

		// Token: 0x060007F1 RID: 2033 RVA: 0x00034FBC File Offset: 0x00033DBC
		public override bool CanConvertTo(ITypeDescriptorContext context, TypeConverter converter, Type type)
		{
			bool result;
			try
			{
				result = converter.CanConvertTo(context, type);
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex))
				{
					throw;
				}
				throw this.CreateException(SR.Get("CanConvertToFailed", new object[]
				{
					type,
					converter.GetType()
				}), ex);
			}
			return result;
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x00035018 File Offset: 0x00033E18
		public override string ConvertToString(IValueSerializerContext context, ValueSerializer serializer, object instance)
		{
			string result;
			try
			{
				result = serializer.ConvertToString(instance, context);
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex))
				{
					throw;
				}
				throw this.CreateException(SR.Get("TypeConverterFailed2", new object[]
				{
					instance,
					typeof(string)
				}), ex);
			}
			return result;
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x00035078 File Offset: 0x00033E78
		public override T ConvertToValue<T>(ITypeDescriptorContext context, TypeConverter converter, object instance)
		{
			T result;
			try
			{
				result = (T)((object)converter.ConvertTo(context, TypeConverterHelper.InvariantEnglishUS, instance, typeof(T)));
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex))
				{
					throw;
				}
				throw this.CreateException(SR.Get("TypeConverterFailed2", new object[]
				{
					instance,
					typeof(T)
				}), ex);
			}
			return result;
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x000350EC File Offset: 0x00033EEC
		public override object GetValue(object obj, XamlMember property, bool failIfWriteOnly)
		{
			object result;
			try
			{
				if (property.IsDirective)
				{
					result = this.CreateInstance(property.Type, null);
				}
				else
				{
					if (!failIfWriteOnly)
					{
						try
						{
							result = this.GetValue(property, obj);
							goto IL_34;
						}
						catch (NotSupportedException)
						{
							result = null;
							goto IL_34;
						}
					}
					result = this.GetValue(property, obj);
				}
				IL_34:;
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex))
				{
					throw;
				}
				throw this.CreateException(SR.Get("GetValue", new object[]
				{
					property
				}), ClrObjectRuntime.UnwrapTargetInvocationException(ex));
			}
			return result;
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x00035178 File Offset: 0x00033F78
		protected virtual object GetValue(XamlMember member, object obj)
		{
			return member.Invoker.GetValue(obj);
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x00035188 File Offset: 0x00033F88
		public override void SetValue(object inst, XamlMember property, object value)
		{
			try
			{
				if (!property.IsDirective)
				{
					this.SetValue(property, inst, value);
				}
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex))
				{
					throw;
				}
				throw this.CreateException(SR.Get("SetValue", new object[]
				{
					property
				}), ClrObjectRuntime.UnwrapTargetInvocationException(ex));
			}
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x000351E8 File Offset: 0x00033FE8
		protected virtual void SetValue(XamlMember member, object obj, object value)
		{
			member.Invoker.SetValue(obj, value);
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x000351F8 File Offset: 0x00033FF8
		public override void Add(object collection, XamlType collectionType, object value, XamlType valueXamlType)
		{
			try
			{
				collectionType.Invoker.AddToCollection(collection, value);
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex))
				{
					throw;
				}
				throw this.CreateException(SR.Get("AddCollection", new object[]
				{
					collectionType
				}), ClrObjectRuntime.UnwrapTargetInvocationException(ex));
			}
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x00035250 File Offset: 0x00034050
		public override void AddToDictionary(object collection, XamlType dictionaryType, object value, XamlType valueXamlType, object key)
		{
			try
			{
				dictionaryType.Invoker.AddToDictionary(collection, key, value);
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex))
				{
					throw;
				}
				throw this.CreateException(SR.Get("AddDictionary", new object[]
				{
					dictionaryType
				}), ClrObjectRuntime.UnwrapTargetInvocationException(ex));
			}
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x000352AC File Offset: 0x000340AC
		public override IList<object> GetCollectionItems(object collection, XamlType collectionType)
		{
			IEnumerator items = this.GetItems(collection, collectionType);
			List<object> list;
			try
			{
				list = new List<object>();
				while (items.MoveNext())
				{
					object item = items.Current;
					list.Add(item);
				}
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex))
				{
					throw;
				}
				throw this.CreateException(SR.Get("GetItemsException", new object[]
				{
					collectionType
				}), ex);
			}
			return list;
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x00035318 File Offset: 0x00034118
		public override IEnumerable<DictionaryEntry> GetDictionaryItems(object dictionary, XamlType dictionaryType)
		{
			IEnumerator items = this.GetItems(dictionary, dictionaryType);
			IEnumerable<DictionaryEntry> result;
			try
			{
				IDictionaryEnumerator dictionaryEnumerator = items as IDictionaryEnumerator;
				if (dictionaryEnumerator != null)
				{
					result = ClrObjectRuntime.DictionaryEntriesFromIDictionaryEnumerator(dictionaryEnumerator);
				}
				else
				{
					Type underlyingType = dictionaryType.KeyType.UnderlyingType;
					Type underlyingType2 = dictionaryType.ItemType.UnderlyingType;
					Type type = typeof(KeyValuePair<, >).MakeGenericType(new Type[]
					{
						underlyingType,
						underlyingType2
					});
					if (typeof(IEnumerator<>).MakeGenericType(new Type[]
					{
						type
					}).IsAssignableFrom(items.GetType()))
					{
						result = (IEnumerable<DictionaryEntry>)typeof(ClrObjectRuntime).GetMethod("DictionaryEntriesFromIEnumeratorKvp", BindingFlags.Static | BindingFlags.NonPublic).MakeGenericMethod(new Type[]
						{
							underlyingType,
							underlyingType2
						}).Invoke(null, new object[]
						{
							items
						});
					}
					else
					{
						result = ClrObjectRuntime.DictionaryEntriesFromIEnumerator(items);
					}
				}
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex))
				{
					throw;
				}
				throw this.CreateException(SR.Get("GetItemsException", new object[]
				{
					dictionaryType
				}), ex);
			}
			return result;
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x0003542C File Offset: 0x0003422C
		public override int AttachedPropertyCount(object instance)
		{
			int attachedPropertyCount;
			try
			{
				attachedPropertyCount = AttachablePropertyServices.GetAttachedPropertyCount(instance);
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex))
				{
					throw;
				}
				throw this.CreateException(SR.Get("APSException", new object[]
				{
					instance
				}));
			}
			return attachedPropertyCount;
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x00035478 File Offset: 0x00034278
		public override KeyValuePair<AttachableMemberIdentifier, object>[] GetAttachedProperties(object instance)
		{
			KeyValuePair<AttachableMemberIdentifier, object>[] result;
			try
			{
				KeyValuePair<AttachableMemberIdentifier, object>[] array = null;
				int attachedPropertyCount = AttachablePropertyServices.GetAttachedPropertyCount(instance);
				if (attachedPropertyCount > 0)
				{
					array = new KeyValuePair<AttachableMemberIdentifier, object>[attachedPropertyCount];
					AttachablePropertyServices.CopyPropertiesTo(instance, array, 0);
				}
				result = array;
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex))
				{
					throw;
				}
				throw this.CreateException(SR.Get("APSException", new object[]
				{
					instance
				}));
			}
			return result;
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x000354DC File Offset: 0x000342DC
		public override void SetConnectionId(object root, int connectionId, object instance)
		{
			try
			{
				IComponentConnector componentConnector = root as IComponentConnector;
				if (componentConnector != null)
				{
					componentConnector.Connect(connectionId, instance);
				}
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex))
				{
					throw;
				}
				throw this.CreateException(SR.Get("SetConnectionId"), ex);
			}
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x0003552C File Offset: 0x0003432C
		public override void InitializationGuard(XamlType xamlType, object obj, bool begin)
		{
			try
			{
				ISupportInitialize supportInitialize = obj as ISupportInitialize;
				if (supportInitialize != null)
				{
					if (begin)
					{
						supportInitialize.BeginInit();
					}
					else
					{
						supportInitialize.EndInit();
					}
				}
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex))
				{
					throw;
				}
				throw this.CreateException(SR.Get("InitializationGuard", new object[]
				{
					xamlType
				}), ex);
			}
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x00035590 File Offset: 0x00034390
		public override object CallProvideValue(MarkupExtension me, IServiceProvider serviceProvider)
		{
			object result;
			try
			{
				result = me.ProvideValue(serviceProvider);
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex))
				{
					throw;
				}
				throw this.CreateException(SR.Get("ProvideValue", new object[]
				{
					me.GetType()
				}), ex);
			}
			return result;
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x000355E4 File Offset: 0x000343E4
		public override void SetUriBase(XamlType xamlType, object obj, Uri baseUri)
		{
			try
			{
				IUriContext uriContext = obj as IUriContext;
				if (uriContext != null)
				{
					uriContext.BaseUri = baseUri;
				}
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex))
				{
					throw;
				}
				throw this.CreateException(SR.Get("AddDictionary", new object[]
				{
					xamlType
				}), ex);
			}
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x0003563C File Offset: 0x0003443C
		public override void SetXmlInstance(object inst, XamlMember property, XData xData)
		{
			IXmlSerializable xmlSerializable = this.GetValue(inst, property, true) as IXmlSerializable;
			if (xmlSerializable == null)
			{
				throw this.CreateException(SR.Get("XmlDataNull", new object[]
				{
					property.Name
				}));
			}
			XmlReader xmlReader = xData.XmlReader as XmlReader;
			if (xmlReader == null)
			{
				throw new XamlInternalException(SR.Get("XmlValueNotReader", new object[]
				{
					property.Name
				}));
			}
			try
			{
				xmlSerializable.ReadXml(xmlReader);
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex))
				{
					throw;
				}
				throw this.CreateException(SR.Get("SetXmlInstance", new object[]
				{
					property
				}), ex);
			}
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x000356EC File Offset: 0x000344EC
		public override TConverterBase GetConverterInstance<TConverterBase>(XamlValueConverter<TConverterBase> converter)
		{
			return converter.ConverterInstance;
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x000356F4 File Offset: 0x000344F4
		public override object DeferredLoad(ServiceProviderContext serviceContext, XamlValueConverter<XamlDeferringLoader> deferringLoader, XamlReader deferredContent)
		{
			object result;
			try
			{
				XamlDeferringLoader converterInstance = this.GetConverterInstance<XamlDeferringLoader>(deferringLoader);
				if (converterInstance == null)
				{
					throw new XamlObjectWriterException(SR.Get("DeferringLoaderInstanceNull", new object[]
					{
						deferringLoader
					}));
				}
				result = converterInstance.Load(deferredContent, serviceContext);
			}
			catch (Exception ex)
			{
				IXamlIndexingReader xamlIndexingReader = deferredContent as IXamlIndexingReader;
				if (xamlIndexingReader != null && xamlIndexingReader.CurrentIndex >= 0)
				{
					xamlIndexingReader.CurrentIndex = -1;
				}
				if (CriticalExceptions.IsCriticalException(ex) || ex is XamlException)
				{
					throw;
				}
				throw this.CreateException(SR.Get("DeferredLoad"), ex);
			}
			return result;
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x00035784 File Offset: 0x00034584
		public override XamlReader DeferredSave(IServiceProvider serviceContext, XamlValueConverter<XamlDeferringLoader> deferringLoader, object value)
		{
			XamlReader result;
			try
			{
				XamlDeferringLoader converterInstance = this.GetConverterInstance<XamlDeferringLoader>(deferringLoader);
				if (converterInstance == null)
				{
					throw new XamlObjectWriterException(SR.Get("DeferringLoaderInstanceNull", new object[]
					{
						deferringLoader
					}));
				}
				result = converterInstance.Save(value, serviceContext);
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex) || ex is XamlException)
				{
					throw;
				}
				throw this.CreateException(SR.Get("DeferredSave"), ex);
			}
			return result;
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x000357F8 File Offset: 0x000345F8
		public override ShouldSerializeResult ShouldSerialize(XamlMember member, object instance)
		{
			ShouldSerializeResult result;
			try
			{
				result = member.Invoker.ShouldSerializeValue(instance);
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex))
				{
					throw;
				}
				throw this.CreateException(SR.Get("ShouldSerializeFailed", new object[]
				{
					member
				}));
			}
			return result;
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x0003584C File Offset: 0x0003464C
		private object CreateObjectWithTypeConverter(ServiceProviderContext serviceContext, XamlValueConverter<TypeConverter> ts, object value)
		{
			TypeConverter converterInstance = this.GetConverterInstance<TypeConverter>(ts);
			object result;
			if (converterInstance != null)
			{
				if (this._ignoreCanConvert && value.GetType() == typeof(string))
				{
					result = converterInstance.ConvertFrom(serviceContext, TypeConverterHelper.InvariantEnglishUS, value);
				}
				else if (converterInstance.CanConvertFrom(value.GetType()))
				{
					result = converterInstance.ConvertFrom(serviceContext, TypeConverterHelper.InvariantEnglishUS, value);
				}
				else
				{
					result = value;
				}
			}
			else
			{
				result = value;
			}
			return result;
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x000358B8 File Offset: 0x000346B8
		protected virtual Delegate CreateDelegate(Type delegateType, object target, string methodName)
		{
			return SafeReflectionInvoker.CreateDelegate(delegateType, target, methodName);
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x000358C2 File Offset: 0x000346C2
		internal XamlRuntimeSettings GetSettings()
		{
			return new XamlRuntimeSettings
			{
				IgnoreCanConvert = this._ignoreCanConvert
			};
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x000358D5 File Offset: 0x000346D5
		private XamlException CreateException(string message)
		{
			return this.CreateException(message, null);
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x000358E0 File Offset: 0x000346E0
		private XamlException CreateException(string message, Exception innerException)
		{
			XamlException ex;
			if (this._isWriter)
			{
				ex = new XamlObjectWriterException(message, innerException);
			}
			else
			{
				ex = new XamlObjectReaderException(message, innerException);
			}
			if (this.LineInfo == null)
			{
				return ex;
			}
			return this.LineInfo.WithLineInfo(ex);
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x00035920 File Offset: 0x00034720
		private IEnumerator GetItems(object collection, XamlType collectionType)
		{
			IEnumerator items;
			try
			{
				items = collectionType.Invoker.GetItems(collection);
			}
			catch (Exception ex)
			{
				if (CriticalExceptions.IsCriticalException(ex))
				{
					throw;
				}
				throw this.CreateException(SR.Get("GetItemsException", new object[]
				{
					collectionType
				}), ClrObjectRuntime.UnwrapTargetInvocationException(ex));
			}
			if (items == null)
			{
				throw this.CreateException(SR.Get("GetItemsReturnedNull", new object[]
				{
					collectionType
				}));
			}
			return items;
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x00035998 File Offset: 0x00034798
		private static IEnumerable<DictionaryEntry> DictionaryEntriesFromIDictionaryEnumerator(IDictionaryEnumerator enumerator)
		{
			while (enumerator.MoveNext())
			{
				yield return enumerator.Entry;
			}
			yield break;
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x000359A8 File Offset: 0x000347A8
		private static IEnumerable<DictionaryEntry> DictionaryEntriesFromIEnumerator(IEnumerator enumerator)
		{
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				yield return (DictionaryEntry)obj;
			}
			yield break;
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x000359B8 File Offset: 0x000347B8
		private static IEnumerable<DictionaryEntry> DictionaryEntriesFromIEnumeratorKvp<TKey, TValue>(IEnumerator<KeyValuePair<TKey, TValue>> enumerator)
		{
			while (enumerator.MoveNext())
			{
				KeyValuePair<TKey, TValue> keyValuePair = enumerator.Current;
				object key = keyValuePair.Key;
				keyValuePair = enumerator.Current;
				yield return new DictionaryEntry(key, keyValuePair.Value);
			}
			yield break;
		}

		// Token: 0x040003DA RID: 986
		private bool _ignoreCanConvert;

		// Token: 0x040003DB RID: 987
		private bool _isWriter;
	}
}
