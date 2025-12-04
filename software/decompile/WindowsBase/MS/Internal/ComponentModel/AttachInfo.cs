using System;
using System.ComponentModel;
using System.Reflection;
using System.Windows;

namespace MS.Internal.ComponentModel
{
	// Token: 0x020000A7 RID: 167
	internal class AttachInfo
	{
		// Token: 0x06000568 RID: 1384 RVA: 0x000366F6 File Offset: 0x00034CF6
		internal AttachInfo(DependencyProperty dp)
		{
			this._dp = dp;
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000569 RID: 1385 RVA: 0x00036705 File Offset: 0x00034D05
		private MethodInfo AttachMethod
		{
			get
			{
				if (!this._getMethodChecked)
				{
					this._getMethod = DependencyObjectPropertyDescriptor.GetAttachedPropertyMethod(this._dp);
					this._getMethodChecked = true;
				}
				return this._getMethod;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x00036730 File Offset: 0x00034D30
		private AttachedPropertyBrowsableAttribute[] Attributes
		{
			get
			{
				if (!this._attributesChecked)
				{
					MethodInfo attachMethod = this.AttachMethod;
					if (attachMethod != null)
					{
						object[] customAttributes = attachMethod.GetCustomAttributes(DependencyObjectPropertyDescriptor.AttachedPropertyBrowsableAttributeType, false);
						bool flag = false;
						for (int i = 0; i < customAttributes.Length; i++)
						{
							if (customAttributes[i] is AttachedPropertyBrowsableForTypeAttribute)
							{
								flag = true;
								break;
							}
						}
						AttachedPropertyBrowsableAttribute[] array;
						if (!flag && customAttributes.Length != 0)
						{
							array = new AttachedPropertyBrowsableAttribute[customAttributes.Length + 1];
							for (int j = 0; j < customAttributes.Length; j++)
							{
								array[j] = (AttachedPropertyBrowsableAttribute)customAttributes[j];
							}
							array[customAttributes.Length] = this.ParameterTypeAttribute;
						}
						else
						{
							array = new AttachedPropertyBrowsableAttribute[customAttributes.Length];
							for (int k = 0; k < customAttributes.Length; k++)
							{
								array[k] = (AttachedPropertyBrowsableAttribute)customAttributes[k];
							}
						}
						this._attributes = array;
					}
					this._attributesChecked = true;
				}
				return this._attributes;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x0003680C File Offset: 0x00034E0C
		private AttachedPropertyBrowsableAttribute ParameterTypeAttribute
		{
			get
			{
				if (!this._paramTypeAttributeChecked)
				{
					MethodInfo attachMethod = this.AttachMethod;
					if (attachMethod != null)
					{
						ParameterInfo[] parameters = attachMethod.GetParameters();
						TypeDescriptionProvider provider = TypeDescriptor.GetProvider(this._dp.OwnerType);
						this._paramTypeAttribute = new AttachedPropertyBrowsableForTypeAttribute(provider.GetRuntimeType(parameters[0].ParameterType));
					}
					this._paramTypeAttributeChecked = true;
				}
				return this._paramTypeAttribute;
			}
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x00036870 File Offset: 0x00034E70
		internal bool CanAttach(DependencyObject instance)
		{
			if (this.AttachMethod != null)
			{
				int num = 0;
				AttachedPropertyBrowsableAttribute[] attributes = this.Attributes;
				if (attributes != null)
				{
					num = attributes.Length;
					for (int i = 0; i < num; i++)
					{
						AttachedPropertyBrowsableAttribute attachedPropertyBrowsableAttribute = attributes[i];
						if (!attachedPropertyBrowsableAttribute.IsBrowsable(instance, this._dp))
						{
							bool flag = false;
							if (attachedPropertyBrowsableAttribute.UnionResults)
							{
								Type type = attachedPropertyBrowsableAttribute.GetType();
								for (int j = 0; j < num; j++)
								{
									AttachedPropertyBrowsableAttribute attachedPropertyBrowsableAttribute2 = attributes[j];
									if (type == attachedPropertyBrowsableAttribute2.GetType() && attachedPropertyBrowsableAttribute2.IsBrowsable(instance, this._dp))
									{
										flag = true;
										break;
									}
								}
							}
							if (!flag)
							{
								return false;
							}
						}
					}
				}
				return num > 0;
			}
			return false;
		}

		// Token: 0x04000BDF RID: 3039
		private readonly DependencyProperty _dp;

		// Token: 0x04000BE0 RID: 3040
		private MethodInfo _getMethod;

		// Token: 0x04000BE1 RID: 3041
		private AttachedPropertyBrowsableAttribute[] _attributes;

		// Token: 0x04000BE2 RID: 3042
		private AttachedPropertyBrowsableAttribute _paramTypeAttribute;

		// Token: 0x04000BE3 RID: 3043
		private bool _attributesChecked;

		// Token: 0x04000BE4 RID: 3044
		private bool _getMethodChecked;

		// Token: 0x04000BE5 RID: 3045
		private bool _paramTypeAttributeChecked;
	}
}
