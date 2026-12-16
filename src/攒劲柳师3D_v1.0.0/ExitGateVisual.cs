using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;

namespace ZanjinLiuShi.DesktopPet3D
{
	internal sealed class ExitGateVisual : FrameworkElement
	{
		private static Brush CreateBrush(string hex)
		{
			return new SolidColorBrush((Color)ColorConverter.ConvertFromString("#" + hex));
		}

		private static Brush CreateGradient(string startHex, string endHex, double angle = 0.0)
		{
			return new LinearGradientBrush(((SolidColorBrush)ExitGateVisual.CreateBrush(startHex)).Color, ((SolidColorBrush)ExitGateVisual.CreateBrush(endHex)).Color, angle);
		}

		public static double SmoothStep(double value, double start, double end)
		{
			double num = Math.Max(0.0, Math.Min(1.0, (value - start) / (end - start)));
			return num * num * (3.0 - 2.0 * num);
		}

		private void DrawRoundedBox(double x, double y, double width, double height, Brush brush, double radius = 0.0)
		{
			this._drawing.DrawRoundedRectangle(brush, null, new Rect(x, y, width, height), radius, radius);
		}

		private void DrawCircle(double centerX, double centerY, double radius, string colorHex)
		{
			this._drawing.DrawEllipse(ExitGateVisual.CreateBrush(colorHex), null, new Point(centerX, centerY), radius, radius);
		}

		private void DrawCenteredText(string content, double centerX, double centerY, double fontSize, string colorHex)
		{
			FormattedText formattedText = new FormattedText(content, CultureInfo.GetCultureInfo("zh-CN"), FlowDirection.LeftToRight, new Typeface(new FontFamily("KaiTi, Microsoft YaHei UI"), FontStyles.Normal, FontWeights.Bold, FontStretches.Normal), fontSize, ExitGateVisual.CreateBrush(colorHex), 1.0);
			this._drawing.DrawText(formattedText, new Point(centerX - formattedText.Width / 2.0, centerY - formattedText.Height / 2.0));
		}

		private void DrawDoorPanel(double x, double y, double width, double height)
		{
			this.DrawRoundedBox(x, y, width, height, ExitGateVisual.CreateGradient("572511", "F7B86D", 70.0), 5.0);
			this.DrawRoundedBox(x + 5.0, y + 5.0, width - 10.0, height - 10.0, ExitGateVisual.CreateGradient("DFA25F", "793418", 70.0), 4.0);
			this.DrawRoundedBox(x + 11.0, y + 11.0, width - 22.0, height - 22.0, ExitGateVisual.CreateGradient("A15429", "DA9859", 75.0), 2.0);
		}

		protected override void OnRender(DrawingContext context)
		{
			this._drawing = context;
			double animationTime = this.AnimationTime;
			if (animationTime < 0.16)
			{
				return;
			}
			double num = ExitGateVisual.SmoothStep(animationTime, 0.16, 0.77) * (1.0 - ExitGateVisual.SmoothStep(animationTime, 3.48, 3.91));
			this._drawing.PushOpacity(num);
			this._drawing.PushTransform(new ScaleTransform(0.86 + 0.14 * num, 0.86 + 0.14 * num, 350.0, 658.0));
			if (!this.IsForeground)
			{
				this._drawing.DrawEllipse(ExitGateVisual.CreateBrush("4F160D09"), null, new Point(350.0, 665.0), 183.0, 12.0);
				this.DrawRoundedBox(182.0, 114.0, 336.0, 551.0, ExitGateVisual.CreateGradient("49241E", "321913", 90.0), 8.0);
				this.DrawRoundedBox(190.0, 124.0, 320.0, 531.0, ExitGateVisual.CreateGradient("AD5234", "68291F", 75.0), 0.0);
				this.DrawRoundedBox(203.0, 177.0, 294.0, 479.0, ExitGateVisual.CreateGradient("DB785C", "FFE2A1", 90.0), 0.0);
				this.DrawCircle(322.0, 365.0, 45.0, "FFF3BC");
				this._drawing.DrawGeometry(ExitGateVisual.CreateBrush("BB6B57"), null, Geometry.Parse("M203,427 L266,369 343,427 417,340 497,408 497,654 203,654 Z"));
				this._drawing.DrawGeometry(ExitGateVisual.CreateBrush("754955"), null, Geometry.Parse("M203,434 L252,400 358,477 460,389 497,404 497,654 203,654 Z"));
				this._drawing.DrawGeometry(ExitGateVisual.CreateGradient("423442", "272233", 90.0), null, Geometry.Parse("M203,456 L264,484 330,467 425,490 497,429 497,654 203,654 Z"));
				this.DrawRoundedBox(203.0, 526.0, 294.0, 130.0, ExitGateVisual.CreateGradient("92594B", "EAB079", 90.0), 0.0);
				this._drawing.DrawGeometry(ExitGateVisual.CreateBrush("FFCE89"), null, Geometry.Parse("M340,526 L368,526 443,654 249,654 Z"));
				this.DrawRoundedBox(165.0, 97.0, 370.0, 23.0, ExitGateVisual.CreateGradient("CC6E43", "582519", 90.0), 5.0);
				this.DrawRoundedBox(177.0, 119.0, 346.0, 8.0, ExitGateVisual.CreateBrush("E8AB61"), 2.0);
				this.DrawRoundedBox(225.0, 82.0, 250.0, 86.0, ExitGateVisual.CreateBrush("4C2419"), 6.0);
				this.DrawRoundedBox(230.0, 87.0, 240.0, 76.0, ExitGateVisual.CreateBrush("F0BA6F"), 3.0);
				this.DrawRoundedBox(234.0, 91.0, 232.0, 68.0, ExitGateVisual.CreateBrush("1E3438"), 3.0);
				this.DrawCenteredText("家和万事兴", 350.0, 125.0, 40.0, "FFDE93");
				for (int i = 0; i < 2; i++)
				{
					double num2 = (double)(185 + 312 * i);
					this.DrawRoundedBox(num2, 171.0, 18.0, 487.0, ExitGateVisual.CreateGradient("D07B42", "74301F", 0.0), 0.0);
					this.DrawRoundedBox(num2 + 2.0, 173.0, 2.0, 480.0, ExitGateVisual.CreateBrush("F2B268"), 0.0);
				}
				this.DrawRoundedBox(175.0, 650.0, 350.0, 20.0, ExitGateVisual.CreateGradient("F3B979", "683822", 90.0), 3.0);
			}
			if (this.IsForeground == animationTime >= 2.75)
			{
				double num3 = ExitGateVisual.SmoothStep(animationTime, 1.31, 1.99) - ExitGateVisual.SmoothStep(animationTime, 2.79, 3.36);
				this._drawing.PushTransform(new MatrixTransform(1.0 - 0.973 * num3, -0.098 * num3, 0.0, 1.0 - 0.12 * num3, 483.58099999999996 * num3, 98.26599999999999 * num3));
				this.DrawRoundedBox(203.0, 177.0, 294.0, 473.0, ExitGateVisual.CreateGradient("C17A40", "9A4723", 0.0), 3.0);
				for (int j = 0; j < 45; j++)
				{
					this.DrawRoundedBox((double)(205 + j * 73 % 289), 178.0, (double)(1 + j % 2), 470.0, ExitGateVisual.CreateBrush("1E50220E"), 0.0);
				}
				this.DrawDoorPanel(216.0, 190.0, 268.0, 177.0);
				this.DrawDoorPanel(216.0, 412.0, 268.0, 222.0);
				for (int k = 0; k < 4; k++)
				{
					this.DrawDoorPanel((double)(229 + k * 61), 424.0, 57.0, 197.0);
				}
				this._drawing.PushTransform(new RotateTransform(45.0, 350.0, 277.0));
				this.DrawRoundedBox(294.0, 221.0, 112.0, 112.0, ExitGateVisual.CreateBrush("8B2415"), 0.0);
				this.DrawRoundedBox(299.0, 226.0, 102.0, 102.0, ExitGateVisual.CreateBrush("CE3522"), 0.0);
				this._drawing.Pop();
				this.DrawCenteredText("福", 350.0, 277.0, 69.0, "FFDF90");
				for (int l = 0; l < 5; l++)
				{
					this.DrawCircle((double)(231 + 59 * l), 390.0, 9.0, "69351E");
					this.DrawCircle((double)(230 + 59 * l), 388.0, 6.0, "DE9B51");
				}
				this.DrawRoundedBox(232.0, 408.0, 23.0, 78.0, ExitGateVisual.CreateBrush("5D3522"), 6.0);
				this.DrawCircle(243.0, 425.0, 10.0, "FFCB72");
				this.DrawRoundedBox(240.0, 420.0, 55.0, 11.0, ExitGateVisual.CreateGradient("FFE99F", "B27937", 90.0), 5.0);
				this._drawing.Pop();
			}
			this._drawing.Pop();
			this._drawing.Pop();
		}

		public bool IsForeground;

		public double AnimationTime;

		private DrawingContext _drawing;
	}
}
