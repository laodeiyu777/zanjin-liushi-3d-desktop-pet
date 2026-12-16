using System;
using System.Windows;

namespace ZanjinLiuShi.DesktopPet3D
{
	internal sealed class App : Application
	{
		[STAThread]
		internal static void Main(string[] args)
		{
			App app = new App();
			app.Run(new DesktopPetWindow());
		}
	}
}
