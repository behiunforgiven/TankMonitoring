using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace TankMonitoring.Properties;

[CompilerGenerated]
[DebuggerNonUserCode]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
internal class Resources
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static ResourceManager ResourceManager
	{
		get
		{
			if (object.ReferenceEquals(resourceMan, null))
			{
				ResourceManager resourceManager = new ResourceManager("TankMonitoring.Properties.Resources", typeof(Resources).Assembly);
				resourceMan = resourceManager;
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	internal static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	internal static Bitmap background
	{
		get
		{
			object obj = ResourceManager.GetObject("background", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap Banner
	{
		get
		{
			object obj = ResourceManager.GetObject("Banner", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap print
	{
		get
		{
			object obj = ResourceManager.GetObject("print", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal static Bitmap Splash
	{
		get
		{
			object obj = ResourceManager.GetObject("Splash", resourceCulture);
			return (Bitmap)obj;
		}
	}

	internal Resources()
	{
	}
}
