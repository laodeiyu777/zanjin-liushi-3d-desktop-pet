using System;
using System.IO;
using System.Resources;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ZanjinLiuShi.DesktopPet3D
{
	internal static class ResourceStore
	{
		public static string[] GetVoiceLines()
		{
			string text = ResourceStore.Manager.GetString("lines") ?? string.Empty;
			return text.Replace("\r", string.Empty).Trim().Split(new char[] { '\n' });
		}

		public static byte[] GetAudioBytes(int index)
		{
			string text = string.Format("audio_{0:D2}", index);
			return (byte[])ResourceStore.Manager.GetObject(text);
		}

		public static byte[] GetExitAudioBytes()
		{
			return (byte[])ResourceStore.Manager.GetObject("audio_bye");
		}

		public static ImageSource GetAppIcon()
		{
			byte[] array = (byte[])ResourceStore.Manager.GetObject("app_icon");
			if (array == null || array.Length == 0)
			{
				return null;
			}
			ImageSource imageSource;
			using (MemoryStream memoryStream = new MemoryStream(array))
			{
				BitmapFrame bitmapFrame = BitmapFrame.Create(memoryStream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.OnLoad);
				bitmapFrame.Freeze();
				imageSource = bitmapFrame;
			}
			return imageSource;
		}

		private static readonly ResourceManager Manager = new ResourceManager("ZanjinLiuShi.DesktopPet3D.Properties.Resources", typeof(ResourceStore).Assembly);
	}
}
