using System;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using dnSpy.Contracts.Hex.Classification.DnSpy;
using dnSpy.Contracts.Hex.Files.DnSpy;
using dnSpy.Contracts.Hex.Files.ToolTips;
using dnSpy.Contracts.Hex.Text;
using dnSpy.Contracts.Images;
using dnSpy.Contracts.Text;

namespace dnSpy.Hex.Files.DnSpy
{
	// Token: 0x0200040B RID: 1035
	[Export(typeof(ToolTipObjectFactory))]
	internal sealed class ToolTipObjectFactoryImpl : ToolTipObjectFactory
	{
		// Token: 0x06002290 RID: 8848 RVA: 0x0008E2D3 File Offset: 0x0008C4D3
		[ImportingConstructor]
		private ToolTipObjectFactoryImpl(HexTextElementCreatorProvider hexTextElementCreatorProvider)
		{
			this.hexTextElementCreatorProvider = hexTextElementCreatorProvider;
		}

		// Token: 0x06002291 RID: 8849 RVA: 0x0008E2E4 File Offset: 0x0008C4E4
		public override object Create(HexToolTipContent content)
		{
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			StackPanel res = new StackPanel
			{
				Orientation = Orientation.Vertical
			};
			Grid sigGrid = new Grid();
			sigGrid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = GridLength.Auto
			});
			sigGrid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(1.0, GridUnitType.Star)
			});
			res.Children.Add(sigGrid);
			for (int i = 1; i < content.Text.Length; i++)
			{
				HexClassifiedTextCollection text = content.Text[i];
				if (text.Count != 0)
				{
					res.Children.Add(this.CreateTextElement(text));
				}
			}
			ImageReference? imgRef = content.Image as ImageReference?;
			if (imgRef != null)
			{
				DsImage img = new DsImage
				{
					ImageReference = imgRef.Value,
					Margin = new Thickness(0.0, 0.0, 4.0, 0.0),
					VerticalAlignment = VerticalAlignment.Top,
					HorizontalAlignment = HorizontalAlignment.Left
				};
				Grid.SetColumn(img, 0);
				sigGrid.Children.Add(img);
			}
			if (content.Text.Length != 0)
			{
				FrameworkElement sig = this.CreateTextElement(content.Text[0]);
				Grid.SetColumn(sig, 1);
				sigGrid.Children.Add(sig);
			}
			return res;
		}

		// Token: 0x06002292 RID: 8850 RVA: 0x0008E44C File Offset: 0x0008C64C
		private FrameworkElement CreateTextElement(HexClassifiedTextCollection coll)
		{
			HexTextElementCreator creator = this.hexTextElementCreatorProvider.Create();
			foreach (HexClassifiedText text in coll)
			{
				creator.Writer.Write(ToolTipObjectFactoryImpl.GetColor(text.Tag), text.Text);
			}
			return creator.CreateTextElement(true, null);
		}

		// Token: 0x06002293 RID: 8851 RVA: 0x0008E4C0 File Offset: 0x0008C6C0
		private static object GetColor(string tag)
		{
			uint num = <PrivateImplementationDetails>.ComputeStringHash(tag);
			if (num <= 1615808600U)
			{
				if (num <= 679076413U)
				{
					if (num <= 263732487U)
					{
						if (num != 85497770U)
						{
							if (num == 263732487U)
							{
								if (tag == "Field")
								{
									return BoxedTextColor.InstanceField;
								}
							}
						}
						else if (tag == "ValueType")
						{
							return BoxedTextColor.ValueType;
						}
					}
					else if (num != 285367717U)
					{
						if (num != 568678429U)
						{
							if (num == 679076413U)
							{
								if (tag == "Char")
								{
									return BoxedTextColor.Char;
								}
							}
						}
						else if (tag == "Operator")
						{
							return BoxedTextColor.Operator;
						}
					}
					else if (tag == "StructureName")
					{
						return BoxedTextColor.ValueType;
					}
				}
				else if (num <= 874956302U)
				{
					if (num != 807252478U)
					{
						if (num == 874956302U)
						{
							if (tag == "DotNetHeapName")
							{
								return BoxedTextColor.HexTableName;
							}
						}
					}
					else if (tag == "FileDot")
					{
						return BoxedTextColor.Text;
					}
				}
				else if (num != 1041509726U)
				{
					if (num != 1248040185U)
					{
						if (num == 1615808600U)
						{
							if (tag == "String")
							{
								return BoxedTextColor.String;
							}
						}
					}
					else if (tag == "PathSeparator")
					{
						return BoxedTextColor.Text;
					}
				}
				else if (tag == "Text")
				{
					return BoxedTextColor.Text;
				}
			}
			else if (num <= 3760858280U)
			{
				if (num <= 2451950935U)
				{
					if (num != 1642719936U)
					{
						if (num == 2451950935U)
						{
							if (tag == "Punctuation")
							{
								return BoxedTextColor.Punctuation;
							}
						}
					}
					else if (tag == "Number")
					{
						return BoxedTextColor.Number;
					}
				}
				else if (num != 3454125988U)
				{
					if (num != 3696106309U)
					{
						if (num == 3760858280U)
						{
							if (tag == "Filename")
							{
								return BoxedTextColor.FileNameNoExtension;
							}
						}
					}
					else if (tag == "ArrayName")
					{
						return BoxedTextColor.Type;
					}
				}
				else if (tag == "Keyword")
				{
					return BoxedTextColor.Keyword;
				}
			}
			else if (num <= 4060707285U)
			{
				if (num != 3897416224U)
				{
					if (num == 4060707285U)
					{
						if (tag == "PathName")
						{
							return BoxedTextColor.DirectoryPart;
						}
					}
				}
				else if (tag == "Enum")
				{
					return BoxedTextColor.Enum;
				}
			}
			else if (num != 4086144241U)
			{
				if (num != 4221903396U)
				{
					if (num == 4293552652U)
					{
						if (tag == "EnumField")
						{
							return BoxedTextColor.EnumField;
						}
					}
				}
				else if (tag == "FileExtension")
				{
					return BoxedTextColor.FileExtension;
				}
			}
			else if (tag == "Error")
			{
				return BoxedTextColor.Error;
			}
			return BoxedTextColor.Text;
		}

		// Token: 0x04000D6B RID: 3435
		private readonly HexTextElementCreatorProvider hexTextElementCreatorProvider;
	}
}
