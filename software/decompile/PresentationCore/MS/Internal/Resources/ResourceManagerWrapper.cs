using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Resources;
using MS.Internal.PresentationCore;

namespace MS.Internal.Resources
{
	// Token: 0x020001B4 RID: 436
	internal class ResourceManagerWrapper
	{
		// Token: 0x06001459 RID: 5209 RVA: 0x000BD4BC File Offset: 0x000BBABC
		internal ResourceManagerWrapper(Assembly assembly)
		{
			this._assembly = assembly;
		}

		// Token: 0x0600145A RID: 5210 RVA: 0x000BD4CC File Offset: 0x000BBACC
		internal Stream GetStream(string name)
		{
			Stream stream = null;
			try
			{
				stream = this.ResourceManager.GetStream(name, CultureInfo.CurrentUICulture);
			}
			catch (SystemException ex)
			{
				if (!(ex is MissingManifestResourceException) && !(ex is MissingSatelliteAssemblyException))
				{
					throw;
				}
			}
			if (stream == null && this.ResourceSet != null)
			{
				try
				{
					stream = (this.ResourceSet.GetObject(name) as Stream);
				}
				catch (SystemException ex2)
				{
					if (!(ex2 is MissingManifestResourceException))
					{
						throw;
					}
				}
			}
			return stream;
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x0600145B RID: 5211 RVA: 0x000BD554 File Offset: 0x000BBB54
		// (set) Token: 0x0600145C RID: 5212 RVA: 0x000BD55C File Offset: 0x000BBB5C
		internal Assembly Assembly
		{
			get
			{
				return this._assembly;
			}
			set
			{
				this._assembly = value;
				this._resourceManager = null;
				this._resourceSet = null;
				this._resourceList = null;
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x0600145D RID: 5213 RVA: 0x000BD57C File Offset: 0x000BBB7C
		internal IList ResourceList
		{
			get
			{
				if (this._resourceList == null)
				{
					this._resourceList = new ArrayList();
					if (this.ResourceManager != null)
					{
						CultureInfo neutralResourcesLanguage = this.GetNeutralResourcesLanguage();
						ResourceSet resourceSet = this.ResourceManager.GetResourceSet(neutralResourcesLanguage, true, false);
						if (resourceSet != null)
						{
							this.AddResourceNameToList(resourceSet, ref this._resourceList);
							resourceSet.Close();
						}
					}
					if (this.ResourceSet != null)
					{
						this.AddResourceNameToList(this.ResourceSet, ref this._resourceList);
					}
				}
				return this._resourceList;
			}
		}

		// Token: 0x0600145E RID: 5214 RVA: 0x000BD5F0 File Offset: 0x000BBBF0
		private CultureInfo GetNeutralResourcesLanguage()
		{
			CultureInfo result = CultureInfo.InvariantCulture;
			NeutralResourcesLanguageAttribute neutralResourcesLanguageAttribute = Attribute.GetCustomAttribute(this._assembly, typeof(NeutralResourcesLanguageAttribute)) as NeutralResourcesLanguageAttribute;
			if (neutralResourcesLanguageAttribute != null)
			{
				result = new CultureInfo(neutralResourcesLanguageAttribute.CultureName);
			}
			return result;
		}

		// Token: 0x0600145F RID: 5215 RVA: 0x000BD630 File Offset: 0x000BBC30
		private void AddResourceNameToList(ResourceSet rs, ref ArrayList resourceList)
		{
			IDictionaryEnumerator enumerator = rs.GetEnumerator();
			if (enumerator != null)
			{
				while (enumerator.MoveNext())
				{
					string value = enumerator.Key as string;
					resourceList.Add(value);
				}
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06001460 RID: 5216 RVA: 0x000BD668 File Offset: 0x000BBC68
		private ResourceSet ResourceSet
		{
			get
			{
				if (this._resourceSet == null)
				{
					ResourceManager resourceManager = new ResourceManager(SafeSecurityHelper.GetAssemblyPartialName(this._assembly) + ".unlocalizable.g", this._assembly);
					this._resourceSet = resourceManager.GetResourceSet(CultureInfo.InvariantCulture, true, false);
				}
				return this._resourceSet;
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06001461 RID: 5217 RVA: 0x000BD6B8 File Offset: 0x000BBCB8
		private ResourceManager ResourceManager
		{
			get
			{
				if (this._resourceManager == null)
				{
					string baseName = SafeSecurityHelper.GetAssemblyPartialName(this._assembly) + ".g";
					this._resourceManager = new ResourceManager(baseName, this._assembly);
				}
				return this._resourceManager;
			}
		}

		// Token: 0x04000DC5 RID: 3525
		private ResourceManager _resourceManager;

		// Token: 0x04000DC6 RID: 3526
		private ResourceSet _resourceSet;

		// Token: 0x04000DC7 RID: 3527
		private Assembly _assembly;

		// Token: 0x04000DC8 RID: 3528
		private ArrayList _resourceList;

		// Token: 0x04000DC9 RID: 3529
		private const string LocalizableResourceNameSuffix = ".g";

		// Token: 0x04000DCA RID: 3530
		private const string UnLocalizableResourceNameSuffix = ".unlocalizable.g";
	}
}
