using System;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace ZanjinLiuShi.DesktopPet3D
{
	internal sealed class MasterModel3D : Viewport3D
	{
		public MasterModel3D()
		{
			base.Width = 540.0;
			base.Height = 600.0;
			base.Camera = new OrthographicCamera(new Point3D(0.0, 2.9, 13.0), new Vector3D(0.0, -0.045, -1.0), new Vector3D(0.0, 1.0, 0.0), 4.65);
			base.Children.Add(new ModelVisual3D
			{
				Content = this._world
			});
			this._world.Children.Add(new AmbientLight(MasterModel3D.CreateColor("837581")));
			this._world.Children.Add(new DirectionalLight(MasterModel3D.CreateColor("C7BBAC"), new Vector3D(0.58, -0.88, -1.0)));
			this._world.Children.Add(new DirectionalLight(MasterModel3D.CreateColor("94A0BF"), new Vector3D(-1.0, -0.3, 0.5)));
			this._world.Children.Add(new DirectionalLight(MasterModel3D.CreateColor("57453E"), new Vector3D(-0.45, 0.28, -1.0)));
			this._world.Children.Add(this._torso);
			this._world.Children.Add(this._head);
			this._head.Children.Add(this._eyes);
			this._head.Children.Add(this._eyelids);
			this._head.Children.Add(this._brows);
			this._eyes.Children.Add(this._pupils);
			this._head.Children.Add(this._mouth);
			this._torso.Children.Add(this._leftArm);
			this._torso.Children.Add(this._rightArm);
			this._lowerArms[0].Children.Add(this._finger);
			this._lowerArms[1].Children.Add(this._bun);
			MasterModel3D.AddEllipsoid(this._torso, "222132", 0.0, 1.62, 0.0, 0.97, 1.06, 0.69, 0.0, 0.0);
			MasterModel3D.AddEllipsoid(this._torso, "181824", 0.0, 2.41, 0.0, 0.65, 0.34, 0.54, 0.0, 0.0);
			MasterModel3D.AddEllipsoid(this._torso, "303443", 0.0, 1.59, -0.38, 1.09, 1.05, 0.52, 0.0, 0.0);
			for (int i = -1; i <= 1; i += 2)
			{
				int num = (i + 1) / 2;
				this._world.Children.Add(this._thighs[num]);
				this._world.Children.Add(this._shins[num]);
				this._world.Children.Add(this._shoes[num]);
				MasterModel3D.AddEllipsoid(this._thighs[num], "282C3D", 0.0, -0.26, 0.0, 0.389, 0.551, 0.39, 0.0, 0.0);
				MasterModel3D.AddEllipsoid(this._shins[num], (i == 1) ? "292D3F" : "222535", 0.0, -0.26, 0.0, 0.346, 0.478, 0.355, 0.0, 0.0);
				MasterModel3D.AddEllipsoid(this._shoes[num], "131622", 0.0, 0.0, 0.14, 0.405, 0.225, 0.55, 0.0, 1.0);
				MasterModel3D.AddEllipsoid(this._shoes[num], "373644", 0.0, -0.12, 0.14, 0.401, 0.105, 0.55, 0.0, 0.0);
				MasterModel3D.AddCurvedTube(this._shoes[num], "555463", 0.018, new Point3D[]
				{
					new Point3D(-0.213, 0.078, 0.563),
					new Point3D(-0.02, 0.148, 0.691),
					new Point3D(0.219, 0.058, 0.548)
				});
				MasterModel3D.AddEllipsoid(this._torso, "303443", (double)i * 0.833, 1.69, 0.02, 0.322, 1.0, 0.58, (double)(i * 6), 0.0);
				MasterModel3D.AddEllipsoid(this._torso, "44485A", (double)i * 0.743, 2.02, 0.462, 0.148, 0.627, 0.132, (double)(-(double)i * 17), 0.0);
				MasterModel3D.AddCurvedTube(this._torso, "171B26", 0.029, new Point3D[]
				{
					new Point3D((double)i * 0.687, 1.295, 0.501),
					new Point3D((double)i * 0.847, 1.354, 0.582),
					new Point3D((double)i * 1.026, 1.412, 0.525)
				});
				MasterModel3D.AddEllipsoid(this._torso, "ECAF52", (double)i * 0.808, 1.53, 0.548, 0.051, 0.051, 0.035, 0.0, 0.0);
				MasterModel3D.AddEllipsoid(this._torso, "ECAF52", (double)i * 0.85, 1.19, 0.492, 0.045, 0.045, 0.035, 0.0, 0.0);
				Model3DGroup model3DGroup = ((i < 0) ? this._leftArm : this._rightArm);
				MasterModel3D.AddEllipsoid(model3DGroup, "202332", 0.0, -0.331, 0.0, 0.281, 0.58, 0.322, 0.0, 0.0);
				model3DGroup.Children.Add(this._lowerArms[num]);
				Model3DGroup model3DGroup2 = this._lowerArms[num];
				MasterModel3D.AddEllipsoid(model3DGroup2, "202332", 0.0, -0.79, 0.0, 0.271, 0.354, 0.316, 0.0, 0.0);
				MasterModel3D.AddEllipsoid(model3DGroup2, "41485D", 0.0, -0.98, 0.0, 0.266, 0.138, 0.315, 0.0, 0.0);
				if (i == 1)
				{
					for (int j = 0; j < 15; j++)
					{
						MasterModel3D.AddEllipsoid(model3DGroup2, "782D21", 0.239 * Math.Sin((double)j * 0.419), -1.075, 0.273 * Math.Cos((double)j * 0.419), 0.054, 0.054, 0.054, 0.0, 0.0);
					}
				}
				MasterModel3D.AddEllipsoid(model3DGroup2, "ECB18B", 0.0, -1.23, 0.03, 0.245, 0.29, 0.243, 0.0, 0.0);
				for (int k = -1; k < 2; k++)
				{
					MasterModel3D.AddEllipsoid(model3DGroup2, "ECB18B", 0.099 * (double)k, -1.317, 0.16, 0.076, 0.121, 0.089, 0.0, 0.0);
				}
				MasterModel3D.AddEllipsoid(model3DGroup2, "ECB18B", (double)(-(double)i) * 0.165, -1.2, 0.169, 0.109, 0.18, 0.115, (double)(i * 23), 0.0);
			}
			MasterModel3D.AddEllipsoid(this._finger, "ECB18B", 0.0, 0.0, 0.0, 0.102, 0.315, 0.111, 0.0, 0.0);
			MasterModel3D.AddEllipsoid(this._bun, "FFD88A", 0.0, 0.0, 0.0, 0.402, 0.32, 0.35, 0.0, 0.0);
			for (int l = -2; l <= 2; l++)
			{
				MasterModel3D.AddEllipsoid(this._bun, "FFE5A7", (double)l * 0.114, 0.109, 0.08, 0.15, 0.218, 0.26, (double)(l * 17), 0.0);
			}
			MasterModel3D.AddSurface(this._head, "ECB18B", 64, 40, delegate(double u, double v)
			{
				double num2 = (u - 0.5) * 6.283185;
				double num3 = (v - 0.5) * 3.14159;
				double num4 = Math.Sin(num3);
				double num5 = Math.Cos(num3) * (1.0 + 0.064 * Math.Exp(-Math.Pow((num4 + 0.36) * 3.0, 2.0)));
				return new Point3D(1.1 * num5 * Math.Sin(num2), num4 * 1.128, 0.956 * num5 * Math.Cos(num2) + 0.075 * (1.0 - num4));
			}, 0.0);
			MasterModel3D.AddEllipsoid(this._head, "251E20", 0.0, 0.29, -0.229, 1.11, 0.923, 0.904, 0.0, 0.0);
			for (int m = -1; m <= 1; m += 2)
			{
				MasterModel3D.AddEllipsoid(this._head, "ECB18B", (double)m * 1.134, -0.1, 0.0, 0.208, 0.31, 0.175, (double)(-(double)m * 12), 0.0);
				MasterModel3D.AddEllipsoid(this._head, "DC805E", (double)m * 1.19, -0.104, 0.129, 0.102, 0.183, 0.054, (double)(-(double)m * 12), 0.0);
				MasterModel3D.AddEllipsoid(this._head, "251E20", (double)m * 1.045, 0.24, 0.226, 0.088, 0.329, 0.124, (double)(-(double)m * 10), 0.0);
				MasterModel3D.AddCurvedTube(this._eyelids, "472726", 0.018, new Point3D[]
				{
					new Point3D((double)m * 0.203, 0.073, 1.031),
					new Point3D((double)m * 0.411, 0.003, 1.016),
					new Point3D((double)m * 0.658, 0.105, 0.87)
				});
				MasterModel3D.AddEllipsoid(this._eyes, "FFF2DB", (double)m * 0.437, 0.0, 0.934, 0.262, 0.133, 0.099, (double)(m * 6), 0.0);
				MasterModel3D.AddEllipsoid(this._pupils, "472727", (double)m * 0.409, 0.005, 1.017, 0.112, 0.119, 0.047, 0.0, 0.0);
				MasterModel3D.AddEllipsoid(this._pupils, "170F18", (double)m * 0.41, 0.013, 1.052, 0.081, 0.094, 0.023, 0.0, 0.0);
				MasterModel3D.AddEllipsoid(this._pupils, "FFFFFF", (double)m * 0.41 - 0.027, 0.051, 1.076, 0.027, 0.029, 0.012, 0.0, 0.0);
				MasterModel3D.AddCurvedTube(this._head, "AB654B", 0.014, new Point3D[]
				{
					new Point3D((double)m * 0.217, -0.234, 1.114),
					new Point3D((double)m * 0.406, -0.325, 1.068),
					new Point3D((double)m * 0.399, -0.512, 0.982)
				});
				MasterModel3D.AddEllipsoid(this._head, "884832", (double)m * 0.119, -0.219, 1.208, 0.043, 0.024, 0.017, 0.0, 0.0);
				MasterModel3D.AddCurvedTube(this._brows, "251E20", 0.087, new Point3D[]
				{
					new Point3D((double)m * 0.128, -0.067, 1.042),
					new Point3D((double)m * 0.559, 0.206, 0.976),
					new Point3D((double)m * 0.853, 0.039, 0.71)
				});
				MasterModel3D.AddCurvedTube(this._head, "251E20", 0.067, new Point3D[]
				{
					new Point3D((double)m * 0.014, -0.303, 1.155),
					new Point3D((double)m * 0.231, -0.29, 1.18),
					new Point3D((double)m * 0.362, -0.461, 1.033)
				});
				MasterModel3D.AddEllipsoid(this._head, "E99973", (double)m * 0.151, -0.177, 1.111, 0.114, 0.094, 0.09, 0.0, 0.0);
			}
			MasterModel3D.AddEllipsoid(this._head, "EBA281", 0.0, -0.118, 1.113, 0.197, 0.172, 0.169, 0.0, 0.0);
			MasterModel3D.AddEllipsoid(this._mouth, "9D5246", 0.0, 0.0, 1.067, 0.247, 0.128, 0.049, 0.0, 0.0);
			MasterModel3D.AddEllipsoid(this._mouth, "4C1C21", 0.0, 0.0, 1.083, 0.222, 0.105, 0.052, 0.0, 0.0);
			MasterModel3D.AddEllipsoid(this._mouth, "FBE2CA", 0.0, 0.065, 1.123, 0.148, 0.022, 0.012, 0.0, 0.0);
			MasterModel3D.AddEllipsoid(this._mouth, "ED7266", 0.0, -0.057, 1.129, 0.135, 0.031, 0.012, 0.0, 0.0);
			MasterModel3D.AddEllipsoid(this._head, "191B2D", 0.0, 0.664, 0.0, 1.237, 0.241, 1.064, 0.0, 0.0);
			MasterModel3D.AddSurface(this._head, "202332", 76, 34, delegate(double u, double v)
			{
				double num6 = (u - 0.5) * 6.283185;
				double num7 = (v - 0.5) * 3.14159;
				double num8 = Math.Cos(num7) * (1.0 - 0.027 * Math.Pow(0.5 + 0.5 * Math.Cos(num6 * 6.0), 7.0));
				return new Point3D(1.338 * num8 * Math.Sin(num6), 0.92 + 0.5 * Math.Sin(num7) + 0.06 * Math.Sin(num6) * num8 + 0.036 * Math.Cos(6.0 * num6) * num8, 1.164 * num8 * Math.Cos(num6) - 0.024);
			}, 0.0);
			MasterModel3D.AddEllipsoid(this._head, "171B31", 0.0, 0.634, 0.733, 1.147, 0.094, 0.67, 0.0, 1.0);
			MasterModel3D.AddEllipsoid(this._head, "383F57", 0.0, 1.433, -0.01, 0.105, 0.045, 0.102, 0.0, 0.0);
			for (int n = -2; n <= 2; n++)
			{
				double seamAngle = (double)n * 1.047;
				MasterModel3D.AddSurface(this._head, "333747", 3, 24, delegate(double u, double v)
				{
					double num9 = seamAngle + 0.011 * (u - 0.5);
					double num10 = v * 1.49;
					double num11 = Math.Cos(num10) * (1.0 - 0.027 * Math.Pow(0.5 + 0.5 * Math.Cos(num9 * 6.0), 7.0));
					return new Point3D(1.342 * num11 * Math.Sin(num9), 0.923 + 0.5 * Math.Sin(num10) + 0.06 * Math.Sin(num9) * num11 + 0.036 * Math.Cos(6.0 * num9) * num11, 1.17 * num11 * Math.Cos(num9) - 0.024);
				}, 0.0);
			}
		}

		private static Color CreateColor(string hex)
		{
			return (Color)ColorConverter.ConvertFromString("#" + hex);
		}

		private static void ApplyTransform(Model3DGroup group, double x, double y, double z, double pitch = 0.0, double yaw = 0.0, double roll = 0.0, double scaleY = 1.0, double scaleX = 1.0)
		{
			Matrix3D identity = Matrix3D.Identity;
			identity.Scale(new Vector3D(scaleX, scaleY, 1.0));
			identity.Rotate(new Quaternion(new Vector3D(1.0, 0.0, 0.0), pitch));
			identity.Rotate(new Quaternion(new Vector3D(0.0, 0.0, 1.0), roll));
			identity.Rotate(new Quaternion(new Vector3D(0.0, 1.0, 0.0), yaw));
			identity.Translate(new Vector3D(x, y, z));
			group.Transform = new MatrixTransform3D(identity);
		}

		private static void AddSurface(Model3DGroup group, string colorHex, int uSegments, int vSegments, Func<double, double, Point3D> pointEvaluator, double shine = 0.0)
		{
			MeshGeometry3D meshGeometry3D = new MeshGeometry3D();
			for (int i = 0; i <= vSegments; i++)
			{
				for (int j = 0; j <= uSegments; j++)
				{
					meshGeometry3D.Positions.Add(pointEvaluator((double)j * 1.0 / (double)uSegments, (double)i * 1.0 / (double)vSegments));
					if (i * j != 0)
					{
						int num = i * (uSegments + 1) + j;
						int[] array = new int[]
						{
							num - uSegments - 2,
							num - uSegments - 1,
							num,
							num - uSegments - 2,
							num,
							num - 1
						};
						foreach (int num2 in array)
						{
							meshGeometry3D.TriangleIndices.Add(num2);
						}
					}
				}
			}
			MaterialGroup materialGroup = new MaterialGroup();
			materialGroup.Children.Add(new DiffuseMaterial(new SolidColorBrush(MasterModel3D.CreateColor(colorHex))));
			if (shine > 0.0)
			{
				materialGroup.Children.Add(new SpecularMaterial(new SolidColorBrush(Color.FromArgb((byte)shine, 42, 39, 36)), 26.0));
			}
			GeometryModel3D geometryModel3D = new GeometryModel3D(meshGeometry3D, materialGroup)
			{
				BackMaterial = materialGroup
			};
			geometryModel3D.Freeze();
			group.Children.Add(geometryModel3D);
		}

		private static void AddEllipsoid(Model3DGroup group, string colorHex, double x, double y, double z, double widthRadius, double heightRadius, double depthRadius, double rollDegrees = 0.0, double shine = 0.0)
		{
			double angle = rollDegrees * 0.0174533;
			int num = ((widthRadius + heightRadius > 1.0) ? 44 : 22);
			MasterModel3D.AddSurface(group, colorHex, num, num / 2, delegate(double u, double v)
			{
				double num2 = (u - 0.5) * 6.2831853;
				double num3 = (v - 0.5) * 3.1415926;
				double num4 = Math.Sin(num2) * Math.Cos(num3) * widthRadius;
				double num5 = Math.Sin(num3) * heightRadius;
				return new Point3D(x + num4 * Math.Cos(angle) - num5 * Math.Sin(angle), y + num4 * Math.Sin(angle) + num5 * Math.Cos(angle), z + depthRadius * Math.Cos(num2) * Math.Cos(num3));
			}, shine);
		}

		private static void AddCurvedTube(Model3DGroup group, string colorHex, double radius, params Point3D[] path)
		{
			MasterModel3D.AddSurface(group, colorHex, 12, 24, delegate(double u, double v)
			{
				double num = 1.0 - v;
				Point3D point3D = path[0];
				Point3D point3D2 = path[1];
				Point3D point3D3 = path[2];
				Vector3D vector3D = (point3D2 - point3D) * num + (point3D3 - point3D2) * v;
				vector3D.Normalize();
				Vector3D vector3D2 = Vector3D.CrossProduct(vector3D, new Vector3D(0.0, 0.0, 1.0));
				vector3D2.Normalize();
				Vector3D vector3D3 = Vector3D.CrossProduct(vector3D, vector3D2);
				double num2 = radius * Math.Pow(1E-05 + Math.Sin(3.14159 * v), 0.38);
				return point3D + (point3D2 - point3D) * (2.0 * num * v) + (point3D3 - point3D) * (v * v) + (vector3D2 * Math.Sin(u * 6.283) + vector3D3 * Math.Cos(u * 6.283)) * num2;
			}, 0.0);
		}

		private static void AlignLimbSegment(Model3DGroup group, Point3D start, Point3D end, double baseLength)
		{
			Vector3D vector3D = end - start;
			double num = vector3D.Length / baseLength;
			vector3D.Normalize();
			Vector3D vector3D2 = new Vector3D(0.0, -1.0, 0.0);
			Vector3D vector3D3 = Vector3D.CrossProduct(vector3D2, vector3D);
			Matrix3D identity = Matrix3D.Identity;
			double num2 = 1.0 + (num - 1.0) * 0.61;
			identity.Scale(new Vector3D(1.0, num2, 1.0));
			if (vector3D3.Length > 1E-06)
			{
				identity.Rotate(new Quaternion(vector3D3, Vector3D.AngleBetween(vector3D2, vector3D)));
			}
			identity.Translate((Vector3D)start + vector3D * ((num - num2) * 0.26));
			group.Transform = new MatrixTransform3D(identity);
		}

		private static double EvaluatePulse(double t, double a, double b, double c, double d)
		{
			return ExitGateVisual.SmoothStep(t, a, b) * (1.0 - ExitGateVisual.SmoothStep(t, c, d));
		}

		public void UpdatePose(double timeSeconds, double lookX, double lookY, double volume, int mode, double factor, double spinDegrees)
		{
			factor = Math.Max(0.0, Math.Min(1.0, factor));
			volume = Math.Max(0.0, Math.Min(1.0, volume));
			double num = Math.Sin(timeSeconds * 2.2);
			double num2 = ((mode == 2) ? factor : 0.0);
			double num3 = ((mode == 1) ? factor : 0.0);
			double num4 = ((mode == 3) ? factor : 0.0);
			double num5 = ((mode == 4) ? factor : 0.0);
			double wakingTime = this.WakingTime;
			double num6 = MasterModel3D.EvaluatePulse(wakingTime, 0.48, 1.34, 1.73, 2.57);
			double num7 = MasterModel3D.EvaluatePulse(wakingTime, 0.31, 0.78, 2.28, 2.74);
			double num8 = MasterModel3D.EvaluatePulse(wakingTime, 0.36, 1.23, 1.52, 2.03);
			double num9 = MasterModel3D.EvaluatePulse(wakingTime, 1.9, 2.28, 2.36, 2.75);
			double num10 = MasterModel3D.EvaluatePulse(wakingTime, 2.28, 2.78, 2.87, 3.45);
			double num11 = MasterModel3D.EvaluatePulse(wakingTime, 2.12, 2.2, 2.24, 2.36) + MasterModel3D.EvaluatePulse(wakingTime, 2.49, 2.57, 2.61, 2.75);
			num6 *= this.WakeCarry;
			num7 *= this.WakeCarry;
			num8 *= this.WakeCarry;
			num9 *= this.WakeCarry;
			num10 *= this.WakeCarry;
			num11 *= this.WakeCarry;
			num4 *= 1.0 - num7;
			num3 *= 1.0 - num7;
			num5 = Math.Max(num5, this.QuickSleepLevel);
			double num12 = Math.Max(0.045, Math.Min(1.0, Math.Abs((timeSeconds + 1.0) % 4.2 - 2.1) * 10.0)) * (1.0 - 0.93 * num5) * (1.0 - 0.83 * num2);
			if (wakingTime >= 0.0 && wakingTime < 3.45)
			{
				num12 = (1.0 - 0.93 * num5) * (1.0 - 0.94 * num8) * (1.0 - 0.97 * num11);
			}
			double num13 = this.SitFactor * this.SitFactor * (3.0 - 2.0 * this.SitFactor);
			lookX *= (1.0 - 0.46 * num13) * (1.0 - num5) * (1.0 - num7);
			lookY *= (1.0 - 0.5 * num13) * (1.0 - num5) * (1.0 - num7);
			double num14 = 0.124 * num6 - 0.032 * num9 + 0.035 * num + 0.065 * num2 * Math.Sin(timeSeconds * 21.0) - 0.49 * num13;
			for (int i = 0; i < 2; i++)
			{
				int num15 = i * 2 - 1;
				Point3D point3D = new Point3D((double)num15 * 0.405, 1.262 - 0.73 * num13, 0.0);
				Point3D point3D2 = new Point3D((double)num15 * (0.43 + 0.642 * num13), 0.736 - 0.185 * num13, 0.52 * num13);
				Point3D point3D3 = new Point3D((double)num15 * (0.48 - 0.88 * num13), 0.234 + (0.148 + (double)num15 * 0.108) * num13, (0.86 + (double)num15 * 0.087) * num13);
				point3D3.Z += (double)num15 * this.Stride * 0.34;
				point3D3.Y += Math.Max(0.0, (double)num15 * this.Stride) * 0.18;
				point3D2.Z += (double)num15 * this.Stride * 0.19;
				MasterModel3D.AlignLimbSegment(this._thighs[i], point3D, point3D2, 0.526);
				MasterModel3D.AlignLimbSegment(this._shins[i], point3D2, point3D3, 0.502);
				MasterModel3D.ApplyTransform(this._shoes[i], point3D3.X, point3D3.Y, point3D3.Z - 0.43 * num13, 0.0, (double)(-(double)num15) * 96.0 * num13, 0.0, 1.0 - 0.27 * num13, 1.0 - 0.39 * num13);
				double num16 = num13 * (1.0 - num7) * (1.0 - ((i == 0) ? num4 : num3));
				Matrix3D identity = Matrix3D.Identity;
				identity.Translate(new Vector3D(0.0, 0.62, 0.0));
				identity.Rotate(new Quaternion(new Vector3D(1.0, 0.0, 0.0), -43.0 * num16));
				identity.Rotate(new Quaternion(new Vector3D(0.0, 0.0, 1.0), (double)(-(double)num15) * 95.0 * num16));
				identity.Translate(new Vector3D((double)(-(double)num15) * 0.42 * num16, -0.62 - 0.38 * num16 - (double)num15 * 0.082 * num16, 0.35 * num16));
				this._lowerArms[i].Transform = new MatrixTransform3D(identity);
			}
			MasterModel3D.ApplyTransform(this._torso, 0.0, num14, 0.0, 0.0, lookX * 9.0, 0.0, 1.0, 1.0);
			MasterModel3D.ApplyTransform(this._head, 0.0, 3.37 + num14, 0.04, 4.0 - 18.0 * num6 + 10.0 * num9 + lookY * 10.0 + num5 * (15.0 + 3.0 * Math.Sin(timeSeconds * 3.0)) + num3 * 8.0 + volume * 2.4 - num2 * 12.0, lookX * 31.0 + num * 3.0 + num10 * 19.0, 4.0 * num6 - 4.0 * num10 + 2.0 * Math.Sin(timeSeconds * 1.45) + num4 * 7.0 + num2 * 6.0 * Math.Sin(timeSeconds * 12.0), 1.0, 1.0);
			MasterModel3D.ApplyTransform(this._eyelids, 0.0, 0.0, (num12 < 0.23) ? 0.0 : (-0.48), 0.0, 0.0, 0.0, 1.0, 1.0);
			MasterModel3D.ApplyTransform(this._eyes, 0.0, 0.078, (num12 < 0.23) ? (-0.48) : 0.0, 0.0, 0.0, 0.0, num12, 1.0);
			MasterModel3D.ApplyTransform(this._pupils, lookX * 0.06, -lookY * 0.03, 0.0, 0.0, 0.0, 0.0, 1.0, 1.0);
			MasterModel3D.ApplyTransform(this._brows, 0.0, 0.317 + 0.058 * num10 + 0.043 * num6 + volume * 0.058 + num2 * 0.056, 0.0, 0.0, 0.0, 0.0, 1.0 - 0.23 * num2, 1.0);
			double num17 = Math.Max(1.15 * num8, volume * (1.0 - 0.26 * this.LipWide));
			MasterModel3D.ApplyTransform(this._mouth, 0.0, -0.475 - 0.072 * num17 + 0.016 * num2, 0.014 * this.LipRound, 0.0, 0.0, 0.0, 0.087 + 1.04 * num17 + 0.12 * num2, 0.84 - 0.27 * num8 + 0.26 * this.LipWide - 0.31 * this.LipRound + 0.47 * num2);
			MasterModel3D.ApplyTransform(this._leftArm, -0.979, 2.26, 0.0, -9.0 - 144.0 * num6 - this.Push * 120.0 + this.Stride * 22.0 - num4 * (95.0 + 6.0 * Math.Sin(timeSeconds * 5.0)), -19.0 * num4 - 39.0 * num7, (-10.0 - num * 4.0) * (1.0 - num13), 1.0, 1.0);
			MasterModel3D.ApplyTransform(this._rightArm, 0.979, 2.26, 0.0, -10.0 - 143.0 * num6 - this.Stride * 22.0 - num3 * (87.0 + 3.0 * Math.Sin(timeSeconds * 4.0)), -24.0 * num3 + 39.0 * num7, (11.0 + num * 3.0) * (1.0 - num13), 1.0, 1.0);
			MasterModel3D.ApplyTransform(this._bun, 0.0, -1.46, -0.085, 97.0, 0.0, 0.0, num3, num3);
			MasterModel3D.ApplyTransform(this._finger, 0.0, -1.39, 0.351, -73.0, 0.0, 0.0, num4, num4);
			MasterModel3D.ApplyTransform(this._world, 0.0, 0.0, 0.0, 0.0, spinDegrees, 0.0, 1.0, 1.0);
		}

		private const string SkinColor = "ECB18B";

		private const string HairColor = "251E20";

		private const string NavyColor = "202332";

		private const string CoatColor = "303443";

		private const string GoldColor = "ECAF52";

		private readonly Model3DGroup _world = new Model3DGroup();

		private readonly Model3DGroup _head = new Model3DGroup();

		private readonly Model3DGroup _torso = new Model3DGroup();

		private readonly Model3DGroup _mouth = new Model3DGroup();

		private readonly Model3DGroup _eyes = new Model3DGroup();

		private readonly Model3DGroup _eyelids = new Model3DGroup();

		private readonly Model3DGroup _brows = new Model3DGroup();

		private readonly Model3DGroup _bun = new Model3DGroup();

		private readonly Model3DGroup _leftArm = new Model3DGroup();

		private readonly Model3DGroup _rightArm = new Model3DGroup();

		private readonly Model3DGroup _finger = new Model3DGroup();

		private readonly Model3DGroup _pupils = new Model3DGroup();

		private readonly Model3DGroup[] _thighs = new Model3DGroup[]
		{
			new Model3DGroup(),
			new Model3DGroup()
		};

		private readonly Model3DGroup[] _shins = new Model3DGroup[]
		{
			new Model3DGroup(),
			new Model3DGroup()
		};

		private readonly Model3DGroup[] _shoes = new Model3DGroup[]
		{
			new Model3DGroup(),
			new Model3DGroup()
		};

		private readonly Model3DGroup[] _lowerArms = new Model3DGroup[]
		{
			new Model3DGroup(),
			new Model3DGroup()
		};

		public double Stride;

		public double Push;

		public double SitFactor = 1.0;

		public double LipRound;

		public double LipWide;

		public double WakingTime = -1.0;

		public double QuickSleepLevel;

		public double WakeCarry = 1.0;
	}
}
