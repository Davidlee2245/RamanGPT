using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace System.Xml.Xsl
{
	// Token: 0x020003DD RID: 989
	[NullableContext(1)]
	[Nullable(0)]
	public class XsltArgumentList
	{
		// Token: 0x060028D2 RID: 10450 RVA: 0x0013FE42 File Offset: 0x0013EA42
		[return: Nullable(2)]
		public object GetParam(string name, string namespaceUri)
		{
			return this._parameters[new XmlQualifiedName(name, namespaceUri)];
		}

		// Token: 0x060028D3 RID: 10451 RVA: 0x0013FE56 File Offset: 0x0013EA56
		[return: Nullable(2)]
		public object GetExtensionObject(string namespaceUri)
		{
			return this._extensions[namespaceUri];
		}

		// Token: 0x060028D4 RID: 10452 RVA: 0x0013FE64 File Offset: 0x0013EA64
		public void AddParam(string name, string namespaceUri, object parameter)
		{
			XsltArgumentList.CheckArgumentNull(name, "name");
			XsltArgumentList.CheckArgumentNull(namespaceUri, "namespaceUri");
			XsltArgumentList.CheckArgumentNull(parameter, "parameter");
			XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(name, namespaceUri);
			xmlQualifiedName.Verify();
			this._parameters.Add(xmlQualifiedName, parameter);
		}

		// Token: 0x060028D5 RID: 10453 RVA: 0x0013FEAD File Offset: 0x0013EAAD
		public void AddExtensionObject(string namespaceUri, object extension)
		{
			XsltArgumentList.CheckArgumentNull(namespaceUri, "namespaceUri");
			XsltArgumentList.CheckArgumentNull(extension, "extension");
			this._extensions.Add(namespaceUri, extension);
		}

		// Token: 0x060028D6 RID: 10454 RVA: 0x0013FED4 File Offset: 0x0013EAD4
		[return: Nullable(2)]
		public object RemoveParam(string name, string namespaceUri)
		{
			XmlQualifiedName key = new XmlQualifiedName(name, namespaceUri);
			object result = this._parameters[key];
			this._parameters.Remove(key);
			return result;
		}

		// Token: 0x060028D7 RID: 10455 RVA: 0x0013FF04 File Offset: 0x0013EB04
		[return: Nullable(2)]
		public object RemoveExtensionObject(string namespaceUri)
		{
			object result = this._extensions[namespaceUri];
			this._extensions.Remove(namespaceUri);
			return result;
		}

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x060028D8 RID: 10456 RVA: 0x0013FF2B File Offset: 0x0013EB2B
		// (remove) Token: 0x060028D9 RID: 10457 RVA: 0x0013FF44 File Offset: 0x0013EB44
		public event XsltMessageEncounteredEventHandler XsltMessageEncountered
		{
			add
			{
				this.xsltMessageEncountered = (XsltMessageEncounteredEventHandler)Delegate.Combine(this.xsltMessageEncountered, value);
			}
			remove
			{
				this.xsltMessageEncountered = (XsltMessageEncounteredEventHandler)Delegate.Remove(this.xsltMessageEncountered, value);
			}
		}

		// Token: 0x060028DA RID: 10458 RVA: 0x0013FF5D File Offset: 0x0013EB5D
		public void Clear()
		{
			this._parameters.Clear();
			this._extensions.Clear();
			this.xsltMessageEncountered = null;
		}

		// Token: 0x060028DB RID: 10459 RVA: 0x0013FF7C File Offset: 0x0013EB7C
		private static void CheckArgumentNull(object param, string paramName)
		{
			if (param == null)
			{
				throw new ArgumentNullException(paramName);
			}
		}

		// Token: 0x04001680 RID: 5760
		private readonly Hashtable _parameters = new Hashtable();

		// Token: 0x04001681 RID: 5761
		private readonly Hashtable _extensions = new Hashtable();

		// Token: 0x04001682 RID: 5762
		internal XsltMessageEncounteredEventHandler xsltMessageEncountered;
	}
}
