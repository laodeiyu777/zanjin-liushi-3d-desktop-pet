using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace ZanjinLiuShi.DesktopPet3D
{
	internal sealed class DesktopPetWindow : Window
	{
		public DesktopPetWindow()
		{
			base.Title = "攒劲柳师 3D v1.0.0";
			base.Icon = ResourceStore.GetAppIcon();
			base.WindowStyle = WindowStyle.None;
			base.ResizeMode = ResizeMode.NoResize;
			base.AllowsTransparency = true;
			base.Background = Brushes.Transparent;
			base.Topmost = true;
			base.Width = 256.0;
			base.Height = 366.0;
			base.WindowStartupLocation = WindowStartupLocation.Manual;
			Rect workArea = SystemParameters.WorkArea;
			base.Left = workArea.Right - base.Width - 12.0;
			base.Top = workArea.Bottom - base.Height - 6.0;
			base.Content = this._root;
			base.FontFamily = new FontFamily("Microsoft YaHei UI");
			StackPanel stackPanel = new StackPanel
			{
				Width = 540.0,
				Height = 772.0
			};
			Grid grid = new Grid
			{
				Width = 540.0,
				Height = 772.0
			};
			grid.Children.Add(this._gateBack);
			grid.Children.Add(stackPanel);
			grid.Children.Add(this._gateForeground);
			this._gateBack.IsHitTestVisible = false;
			this._gateForeground.IsHitTestVisible = false;
			this._root.Children.Add(new Viewbox
			{
				Child = grid
			});
			Grid grid2 = new Grid
			{
				Height = 172.0
			};
			stackPanel.Children.Add(grid2);
			stackPanel.Children.Add(this._body);
			this._bubbleBorder.Background = DesktopPetWindow.ParseBrush("#FFF6DD");
			this._bubbleBorder.BorderBrush = DesktopPetWindow.ParseBrush("#482716");
			this._bubbleBorder.BorderThickness = new Thickness(4.0);
			this._bubbleBorder.CornerRadius = new CornerRadius(28.0);
			this._bubbleBorder.Padding = new Thickness(18.0, 11.0, 18.0, 11.0);
			this._bubbleBorder.VerticalAlignment = VerticalAlignment.Bottom;
			this._bubbleBorder.HorizontalAlignment = HorizontalAlignment.Center;
			this._bubbleText.TextWrapping = TextWrapping.Wrap;
			this._bubbleText.TextAlignment = TextAlignment.Center;
			this._bubbleText.FontSize = 31.0;
			this._bubbleText.FontWeight = FontWeights.Bold;
			this._bubbleText.Foreground = DesktopPetWindow.ParseBrush("#382013");
			this._bubbleBorder.Child = this._bubbleText;
			grid2.Children.Add(this._bubbleBorder);
			this._body.UpdatePose(0.0, 0.0, 0.0, 0.0, 0, 0.0, 0.0);
			this._body.MouseWheel += delegate(object sender, MouseWheelEventArgs e)
			{
				this._targetSpin += (double)(Math.Sign(e.Delta) * 15);
				e.Handled = true;
			};
			this.BuildContextMenu();
			this._root.MouseLeftButtonDown += delegate(object sender, MouseButtonEventArgs e)
			{
				this._pointerHeld = true;
				this._dragStart = e.GetPosition(this._root);
				this._root.CaptureMouse();
			};
			this._root.MouseMove += delegate(object sender, MouseEventArgs e)
			{
				if (this._pointerHeld && e.LeftButton == MouseButtonState.Pressed && (e.GetPosition(this._root) - this._dragStart).Length > 4.0)
				{
					this._pointerHeld = false;
					this._tapCount = 0;
					this._root.ReleaseMouseCapture();
					base.DragMove();
				}
			};
			this._root.MouseLeftButtonUp += delegate(object sender, MouseButtonEventArgs e)
			{
				this._root.ReleaseMouseCapture();
				if (!this._pointerHeld)
				{
					return;
				}
				this._pointerHeld = false;
				this.HandleTap(e.GetPosition(this._body), this._stopwatch.Elapsed.TotalSeconds);
			};
			base.KeyDown += delegate(object sender, KeyEventArgs e)
			{
				if (e.Key == Key.Escape)
				{
					if (this._leaving)
					{
						this._exitCompleted = true;
						base.Close();
						return;
					}
					this.BeginExit();
				}
			};
			this.ShowBubble("点肚子拿馍，连点三下笑\n右键打开菜单", 6.0);
			this._clock.Interval = TimeSpan.FromMilliseconds(33.0);
			this._clock.Tick += delegate(object param0, EventArgs param1)
			{
				this.UpdateFrame();
			};
			this._clock.Start();
			base.Closing += delegate(object sender, CancelEventArgs e)
			{
				if (!this._exitCompleted && !this._leaving && !base.Dispatcher.HasShutdownStarted)
				{
					e.Cancel = true;
					this.BeginExit();
				}
			};
			base.Closed += delegate(object param0, EventArgs param1)
			{
				this._clock.Stop();
				this._soundPlayer.Stop();
				this._soundPlayer.Dispose();
				if (this._activeAudioStream != null)
				{
					this._activeAudioStream.Dispose();
					this._activeAudioStream = null;
				}
			};
		}

		private void BuildContextMenu()
		{
			ContextMenu contextMenu = new ContextMenu
			{
				FontSize = 14.0
			};
			this._root.ContextMenu = contextMenu;
			DesktopPetWindow.AddMenuItem(contextMenu, "攒劲柳师 3D  v1.0.0", null).IsEnabled = false;
			DesktopPetWindow.AddMenuItem(contextMenu, "请柳师谝两句", new Action(this.SpeakAdvice));
			DesktopPetWindow.AddMenuItem(contextMenu, "递个馍馍", new Action(this.FeedBun));
			DesktopPetWindow.AddMenuItem(contextMenu, "再听一遍", delegate
			{
				this.SpeakLine((this._lastLineIndex < 0) ? 0 : this._lastLineIndex, false);
			});
			DesktopPetWindow.AddMenuItem(contextMenu, "站起来活动一下", delegate
			{
				this._tapCount = 0;
				this._standUntilTime = this._stopwatch.Elapsed.TotalSeconds + 5.0;
				this._speechStartTime = this._stopwatch.Elapsed.TotalSeconds;
				this._voiceBytes = null;
				this._soundPlayer.Stop();
				this._poseMode = 0;
				this._bubbleBorder.Visibility = Visibility.Hidden;
			});
			DesktopPetWindow.AddMenuItem(contextMenu, "坐下打个盹", delegate
			{
				this._tapCount = 0;
				this._standUntilTime = 0.0;
				this._soundPlayer.Stop();
				this._voiceBytes = null;
				this._speechStartTime = this._stopwatch.Elapsed.TotalSeconds - 21.0;
				this._bubbleBorder.Visibility = Visibility.Hidden;
			});
			DesktopPetWindow.AddMenuItem(contextMenu, "睡醒伸懒腰", delegate
			{
				this._tapCount = 0;
				this._standUntilTime = 0.0;
				this._soundPlayer.Stop();
				this._voiceBytes = null;
				this._speechStartTime = this._stopwatch.Elapsed.TotalSeconds - 26.55;
				this._bubbleBorder.Visibility = Visibility.Hidden;
			});
			DesktopPetWindow.AddMenuItem(contextMenu, "转个身", delegate
			{
				this._targetSpin += 360.0;
			});
			DesktopPetWindow.AddMenuItem(contextMenu, "转回正面", delegate
			{
				this._targetSpin = 0.0;
				this._currentSpin %= 360.0;
			});
			MenuItem menuItem = DesktopPetWindow.AddMenuItem(contextMenu, "跟着鼠标看", delegate
			{
				this._followCursor = !this._followCursor;
			});
			menuItem.IsCheckable = true;
			menuItem.IsChecked = true;
			MenuItem menuItem2 = DesktopPetWindow.AddMenuItem(contextMenu, "原声簿 · 32 段", null);
			string[] array = new string[] { "招呼与笑声", "吃馍闲话", "宽心解愁", "人生道理", "柳师劝你", "人间百味" };
			int[][] array2 = new int[][]
			{
				new int[] { 0, 2 },
				new int[] { 1, 3 },
				new int[] { 5, 6, 7, 9, 10 },
				new int[] { 4, 8, 11, 12, 13 },
				new int[] { 14, 15, 16, 17, 18, 19, 20, 21 },
				new int[] { 22, 23, 24, 25, 26, 27, 28, 29, 30, 31 }
			};
			for (int i = 0; i < array2.Length; i++)
			{
				MenuItem menuItem3 = DesktopPetWindow.AddMenuItem(menuItem2, array[i], null);
				int[] array3 = array2[i];
				for (int j = 0; j < array3.Length; j++)
				{
					int num = array3[j];
					int lineIndex = num;
					DesktopPetWindow.AddMenuItem(menuItem3, this._words[lineIndex].Trim(), delegate
					{
						this.SpeakLine(lineIndex, false);
					});
				}
			}
			contextMenu.Items.Add(new Separator());
			MenuItem menuItem4 = DesktopPetWindow.AddMenuItem(contextMenu, "大小", null);
			DesktopPetWindow.AddMenuItem(menuItem4, "小", delegate
			{
				this.ResizePet(180.0);
			});
			DesktopPetWindow.AddMenuItem(menuItem4, "中", delegate
			{
				this.ResizePet(240.0);
			});
			DesktopPetWindow.AddMenuItem(menuItem4, "大", delegate
			{
				this.ResizePet(340.0);
			});
			MenuItem menuItem5 = DesktopPetWindow.AddMenuItem(contextMenu, "只看字幕", delegate
			{
				this._muted = !this._muted;
				this._soundPlayer.Stop();
			});
			menuItem5.IsCheckable = true;
			MenuItem menuItem6 = DesktopPetWindow.AddMenuItem(contextMenu, "保持置顶", delegate
			{
				base.Topmost = !base.Topmost;
			});
			menuItem6.IsCheckable = true;
			menuItem6.IsChecked = true;
			DesktopPetWindow.AddMenuItem(contextMenu, "关于攒劲柳师 (v1.0.0)", new Action(this.ShowAboutDialog));
			DesktopPetWindow.AddMenuItem(contextMenu, "请柳师回家（退出）", new Action(this.BeginExit));
		}

		private void ShowAboutDialog()
		{
			MessageBox.Show("攒劲柳师 3D 桌面宠物\n版本：v1.0.0（Build 1.0.0.0）\n发布日期：2026-12-16\n\n操作提示：\n• 点击身体/头部随机听柳师说话，点击肚子喂馍\n• 连点三下触发大笑起身\n• 鼠标滚轮可旋转人物视角，右键打开功能菜单", "关于攒劲柳师", MessageBoxButton.OK, MessageBoxImage.Asterisk);
		}

		private static MenuItem AddMenuItem(ItemsControl parent, string header, Action onClick)
		{
			MenuItem menuItem = new MenuItem
			{
				Header = header
			};
			if (onClick != null)
			{
				menuItem.Click += delegate(object param0, RoutedEventArgs param1)
				{
					onClick();
				};
			}
			parent.Items.Add(menuItem);
			return menuItem;
		}

		private static Brush ParseBrush(string colorHex)
		{
			return (Brush)new BrushConverter().ConvertFromString(colorHex);
		}

		private static double ClampUnit(double value)
		{
			return Math.Max(0.0, Math.Min(1.0, value));
		}

		private static double ComputeNapFactor(double elapsed)
		{
			double num = elapsed % 31.0;
			return Math.Max(0.0, Math.Min(1.0, Math.Min(num - 21.0, (27.7 - num) / 0.7)));
		}

		private int PickRandomLine()
		{
			if (this._poolRemaining == 0)
			{
				this._poolRemaining = this._words.Length;
				this._shufflePool = new int[this._poolRemaining];
				for (int i = 0; i < this._poolRemaining; i++)
				{
					this._shufflePool[i] = i;
				}
			}
			int num = this._rng.Next(this._poolRemaining);
			if (this._poolRemaining > 1 && this._shufflePool[num] == this._lastLineIndex)
			{
				num = (num + 1) % this._poolRemaining;
			}
			int num2 = this._shufflePool[num];
			this._shufflePool[num] = this._shufflePool[--this._poolRemaining];
			return num2;
		}

		private void AnalyzeVoiceEnvelope()
		{
			int num = (this._voiceBytes.Length - 78) / 960 + 1;
			this._voiceEnergy = new double[num];
			this._voiceTone = new double[num];
			for (int i = 0; i < num; i++)
			{
				double num2 = 0.0;
				double num3 = 0.0;
				double num4 = 0.0;
				double num5 = 0.0;
				double num6 = 0.0;
				int num7 = Math.Min(this._voiceBytes.Length - 1, 78 + 960 * (i + 1));
				for (int j = 78 + 960 * i; j < num7; j += 2)
				{
					double num8 = (double)BitConverter.ToInt16(this._voiceBytes, j);
					num5 += 0.075 * (num8 - num5);
					num6 += 0.36 * (num8 - num6);
					num2 += num5 * num5;
					num3 += (num6 - num5) * (num6 - num5);
					num4 += (num8 - num6) * (num8 - num6);
				}
				this._voiceEnergy[i] = Math.Sqrt(num3 + 0.12 * num2 + 0.12 * num4);
				this._voiceTone[i] = DesktopPetWindow.ClampUnit(1.35 * Math.Sqrt(num4 / (num3 + 0.23 * num2 + 1.0)) - 0.27);
			}
			double[] array = (double[])this._voiceEnergy.Clone();
			Array.Sort<double>(array);
			double num9 = array[num / 6] * 0.93;
			double num10 = array[(int)((double)num * 0.94)];
			for (int k = 0; k < num; k++)
			{
				this._voiceEnergy[k] = Math.Pow(DesktopPetWindow.ClampUnit((this._voiceEnergy[k] - num9) / Math.Max(1.0, num10 - num9)), 0.68);
			}
		}

		private void PlayAudioBytes(byte[] bytes)
		{
			this._soundPlayer.Stop();
			if (this._activeAudioStream != null)
			{
				this._activeAudioStream.Dispose();
				this._activeAudioStream = null;
			}
			if (bytes == null)
			{
				return;
			}
			this._activeAudioStream = new MemoryStream(bytes);
			this._soundPlayer.Stream = this._activeAudioStream;
			if (!this._muted)
			{
				this._soundPlayer.Play();
			}
		}

		private void HandleTap(Point pos, double now)
		{
			if (this._tapCount > 0 && now > this._tapDeadline)
			{
				this.FinishTap();
			}
			if (this._tapCount == 0)
			{
				this._tappedBelly = Math.Abs(pos.X - 270.0) < 118.0 && pos.Y > (double)((this._body.SitFactor > 0.5) ? 365 : 319) && pos.Y < (double)((this._body.SitFactor > 0.5) ? 510 : 459);
			}
			this._tapDeadline = now + 0.32;
			if (++this._tapCount == 3)
			{
				this._tapCount = 0;
				this.SpeakLine(2, false);
				this._standUntilTime = this._stopwatch.Elapsed.TotalSeconds + 2.38;
			}
		}

		private void FinishTap()
		{
			this._tapCount = 0;
			if (this._tappedBelly)
			{
				this.FeedBun();
				return;
			}
			this.SpeakLine(this.PickRandomLine(), false);
		}

		private void BeginExit()
		{
			if (this._leaving)
			{
				return;
			}
			this._body.WakingTime = -1.0;
			this._body.QuickSleepLevel = 0.0;
			this._leaving = true;
			this._exitBeganTime = this._stopwatch.Elapsed.TotalSeconds;
			this._initialSitFactor = this._body.SitFactor;
			this._initialTurnAngle = Math.IEEERemainder(this._currentSpin, 360.0);
			this._pointerHeld = false;
			this._tapCount = 0;
			this._root.ReleaseMouseCapture();
			this._root.IsHitTestVisible = false;
			this._soundPlayer.Stop();
			this._bubbleBorder.Visibility = Visibility.Hidden;
			if (!this._muted)
			{
				this.PlayAudioBytes(ResourceStore.GetExitAudioBytes());
			}
		}

		private void UpdateExitAnimation(double elapsed)
		{
			this._gateBack.AnimationTime = elapsed;
			this._gateForeground.AnimationTime = elapsed;
			this._gateBack.InvalidateVisual();
			this._gateForeground.InvalidateVisual();
			double num = ExitGateVisual.SmoothStep(elapsed, 0.0, 0.53);
			double num2 = ExitGateVisual.SmoothStep(elapsed, 0.32, 1.18);
			double num3 = ExitGateVisual.SmoothStep(elapsed, 1.43, 2.76);
			double num4 = Math.Sin((elapsed - 0.47) * 10.0) * ExitGateVisual.SmoothStep(elapsed, 0.34, 0.65) * (1.0 - ExitGateVisual.SmoothStep(elapsed, 2.48, 2.8));
			this._body.Stride = num4;
			this._body.Push = ExitGateVisual.SmoothStep(elapsed, 1.0, 1.36) * (1.0 - ExitGateVisual.SmoothStep(elapsed, 1.61, 2.0));
			this._body.SitFactor = this._initialSitFactor * (1.0 - num);
			double num5 = this._initialTurnAngle * (1.0 - num) + 47.0 * num + 71.0 * num2 + 62.0 * ExitGateVisual.SmoothStep(elapsed, 1.5, 2.33);
			this._body.UpdatePose(elapsed, 0.0, 0.0, 0.0, 0, 0.0, num5);
			double num6 = 1.0 - 0.26 * num2 - 0.31 * num3;
			double num7 = -142.0 * num2 + 223.0 * num3;
			double num8 = -72.0 * num2 - 116.0 * num3 - 6.0 * Math.Abs(num4);
			this._body.RenderTransform = new MatrixTransform(num6, 0.0, 0.0, num6, 270.0 * (1.0 - num6) + num7, 568.0 * (1.0 - num6) + num8);
			this._body.Opacity = 1.0 - ExitGateVisual.SmoothStep(elapsed, 3.29, 3.34);
		}

		private void UpdateFrame()
		{
			if (this._leaving)
			{
				double num = this._stopwatch.Elapsed.TotalSeconds - this._exitBeganTime;
				this.UpdateExitAnimation(num);
				if (num >= 3.94)
				{
					this._exitCompleted = true;
					base.Close();
				}
				return;
			}
			if (this._tapCount > 0 && this._stopwatch.Elapsed.TotalSeconds > this._tapDeadline)
			{
				this.FinishTap();
			}
			double totalSeconds = this._stopwatch.Elapsed.TotalSeconds;
			double num2 = totalSeconds - this._speechStartTime;
			double num3 = 0.0;
			double num4 = 0.0;
			this._body.WakingTime = -1.0;
			this._body.WakeCarry = 1.0;
			this._body.QuickSleepLevel = this._quickSleepLevel * (1.0 - ExitGateVisual.SmoothStep(num2, 0.0, 0.34));
			if (this._interruptedWaking >= 0.0 && num2 < 0.43 && this._voiceBytes != null)
			{
				this._body.WakingTime = this._interruptedWaking;
				this._body.WakeCarry = 1.0 - ExitGateVisual.SmoothStep(num2, 0.0, 0.43);
			}
			if (this._voiceBytes != null && num2 < (double)this._voiceBytes.Length / 48000.0 + 0.55)
			{
				num3 = Math.Max(0.0, Math.Min(1.0, Math.Min(num2 * 5.0, ((double)this._voiceBytes.Length / 48000.0 + 0.55 - num2) * 4.0)));
				int num5 = (int)(num2 * 50.0);
				if (num5 >= 0 && num5 < this._voiceEnergy.Length)
				{
					num4 = this._voiceEnergy[num5] * 0.58 + this._voiceEnergy[Math.Max(0, num5 - 1)] * 0.21 + this._voiceEnergy[Math.Min(num5 + 1, this._voiceEnergy.Length - 1)] * 0.21;
					this._mouthRound += 0.57 * (num4 * DesktopPetWindow.ClampUnit((0.5 - this._voiceTone[num5]) * 3.1) - this._mouthRound);
					this._mouthSpread += 0.57 * (num4 * DesktopPetWindow.ClampUnit((this._voiceTone[num5] - 0.3) * 2.1) - this._mouthSpread);
				}
			}
			else if (num2 > 20.0 && num2 % 31.0 > 21.0)
			{
				this._poseMode = 4;
				num3 = DesktopPetWindow.ComputeNapFactor(num2);
				this._body.WakingTime = num2 % 31.0 - 27.0;
			}
			Point position = Mouse.GetPosition(this._body);
			this._lookX += 0.16 * ((this._followCursor ? Math.Max(-1.0, Math.Min(1.0, (position.X - 270.0) / 490.0)) : 0.0) - this._lookX);
			this._lookY += 0.16 * ((this._followCursor ? Math.Max(-1.0, Math.Min(1.0, (position.Y - 176.0) / 480.0)) : 0.0) - this._lookY);
			this._mouthOpen += ((num4 > this._mouthOpen) ? 0.81 : 0.69) * (num4 - this._mouthOpen);
			if (num4 < 0.03)
			{
				this._mouthRound *= 0.5;
				this._mouthSpread *= 0.5;
			}
			this._body.LipRound = this._mouthRound;
			this._body.LipWide = this._mouthSpread;
			double num6 = (double)((totalSeconds < this._standUntilTime) ? 0 : 1);
			this._body.SitFactor += Math.Max(-0.08, Math.Min(0.08, num6 - this._body.SitFactor));
			this._currentSpin += 0.16 * (this._targetSpin - this._currentSpin);
			this._body.UpdatePose(totalSeconds, this._lookX, this._lookY, this._mouthOpen, this._poseMode, num3, this._currentSpin);
			if (DateTime.Now > this._bubbleExpireTime)
			{
				this._bubbleBorder.Visibility = Visibility.Hidden;
			}
		}

		private void ShowBubble(string text, double durationSeconds)
		{
			this._bubbleText.Text = text;
			this._bubbleBorder.Visibility = Visibility.Visible;
			this._bubbleExpireTime = DateTime.Now.AddSeconds(durationSeconds);
		}

		private void SpeakLine(int index, bool isFeeding = false)
		{
			this._interruptedWaking = ((this._poseMode == 4) ? this._body.WakingTime : (-1.0));
			this._quickSleepLevel = ((this._poseMode == 4) ? DesktopPetWindow.ComputeNapFactor(this._stopwatch.Elapsed.TotalSeconds - this._speechStartTime) : 0.0);
			this._tapCount = 0;
			this._lastLineIndex = index;
			this._poseMode = ((isFeeding || index == 1 || index == 3) ? 1 : ((index == 2) ? 2 : ((index >= 4) ? 3 : 0)));
			this._voiceBytes = ResourceStore.GetAudioBytes(index);
			this.AnalyzeVoiceEnvelope();
			this._mouthOpen = 0.0;
			this._mouthRound = 0.0;
			this._mouthSpread = 0.0;
			this._speechStartTime = this._stopwatch.Elapsed.TotalSeconds;
			string text = this._words[index].Trim();
			if (text.Length >= 15)
			{
				int num = text.IndexOf((index == 6) ? '？' : '，');
				if (num > 3 && num < 16)
				{
					text = text.Insert(num + 1, "\n");
				}
			}
			this.ShowBubble(text, Math.Max(2.4, (double)this._voiceBytes.Length / 48000.0 + 0.45));
			this.PlayAudioBytes(this._voiceBytes);
		}

		private void FeedBun()
		{
			this._standUntilTime = 0.0;
			this.SpeakLine((this._foodCounter++ % 2 == 0) ? 1 : 3, true);
		}

		private void SpeakAdvice()
		{
			this.SpeakLine(this._rng.Next(4, this._words.Length), false);
		}

		private void ResizePet(double width)
		{
			double num = base.Top + base.Height;
			base.Width = width;
			base.Height = width * 1.43;
			base.Top = num - base.Height;
			this.ClampToWorkArea();
		}

		private void ClampToWorkArea()
		{
			Rect workArea = SystemParameters.WorkArea;
			base.Left = Math.Max(workArea.Left, Math.Min(base.Left, workArea.Right - base.Width));
			base.Top = Math.Max(workArea.Top, Math.Min(base.Top, workArea.Bottom - base.Height));
		}

		internal const string AppVersion = "1.0.0";

		private const string WindowDisplayTitle = "攒劲柳师 3D v1.0.0";

		private const string MenuHeaderTitle = "攒劲柳师 3D  v1.0.0";

		private readonly string[] _words = ResourceStore.GetVoiceLines();

		private readonly Grid _root = new Grid();

		private readonly MasterModel3D _body = new MasterModel3D();

		private readonly Border _bubbleBorder = new Border();

		private readonly TextBlock _bubbleText = new TextBlock();

		private readonly SoundPlayer _soundPlayer = new SoundPlayer();

		private MemoryStream _activeAudioStream;

		private readonly DispatcherTimer _clock = new DispatcherTimer();

		private DateTime _bubbleExpireTime;

		private int _foodCounter;

		private int _lastLineIndex = -1;

		private readonly Random _rng = new Random();

		private int[] _shufflePool;

		private int _poolRemaining;

		private bool _muted;

		private Point _dragStart;

		private bool _pointerHeld;

		private byte[] _voiceBytes;

		private double _speechStartTime;

		private double _targetSpin;

		private double _lookX;

		private double _lookY;

		private double _currentSpin;

		private int _poseMode;

		private bool _followCursor = true;

		private readonly Stopwatch _stopwatch = Stopwatch.StartNew();

		private double _standUntilTime;

		private double _mouthOpen;

		private double _mouthRound;

		private double _mouthSpread;

		private double[] _voiceEnergy;

		private double[] _voiceTone;

		private int _tapCount;

		private double _tapDeadline;

		private bool _tappedBelly;

		private readonly ExitGateVisual _gateBack = new ExitGateVisual();

		private readonly ExitGateVisual _gateForeground = new ExitGateVisual
		{
			IsForeground = true
		};

		private bool _leaving;

		private bool _exitCompleted;

		private double _exitBeganTime;

		private double _initialSitFactor;

		private double _initialTurnAngle;

		private double _quickSleepLevel;

		private double _interruptedWaking = -1.0;
	}
}
