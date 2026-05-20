// DecompilerFi decompiler from Assembly-CSharp.dll class: UnityEngine.DDraw
using System;
using System.Collections.Generic;

namespace UnityEngine
{
	public class DDraw : MonoBehaviour
	{
		public class BaseObject
		{
			public Vector3 position;

			public Matrix4x4 transform;

			public Color color;

			public float end;

			public float start;

			public float delta;

			public Stack<Matrix4x4> matrixStack = new Stack<Matrix4x4>();

			private static Vector3[] vDisc = new Vector3[16]
			{
				new Vector3(0.191f, 0.462f, 0f),
				new Vector3(0.354f, 0.354f, 0f),
				new Vector3(0.462f, 0.191f, 0f),
				new Vector3(0.5f, 0f, 0f),
				new Vector3(0.462f, -0.191f, 0f),
				new Vector3(0.354f, -0.354f, 0f),
				new Vector3(0.191f, -0.462f, 0f),
				new Vector3(0f, -0.5f, 0f),
				new Vector3(-0.191f, -0.462f, 0f),
				new Vector3(-0.354f, -0.354f, 0f),
				new Vector3(-0.462f, -0.191f, 0f),
				new Vector3(-0.5f, 0f, 0f),
				new Vector3(-0.462f, 0.191f, 0f),
				new Vector3(-0.354f, 0.354f, 0f),
				new Vector3(-0.191f, 0.462f, 0f),
				new Vector3(0f, 0.5f, 0f)
			};

			private static Vector3[] vPlane = new Vector3[4]
			{
				new Vector3(-0.5f, -0.5f, 0f),
				new Vector3(0.5f, -0.5f, 0f),
				new Vector3(0.5f, 0.5f, 0f),
				new Vector3(-0.5f, 0.5f, 0f)
			};

			public virtual void Draw()
			{
			}

			public virtual void DrawGUI()
			{
			}

			public virtual void Render()
			{
				matrixStack.Push(transform);
				GL.PushMatrix();
				GL.MultMatrix(transform);
				lineMaterial.SetPass(0);
				Draw();
				GL.PopMatrix();
			}

			public void PushMatrix(Matrix4x4 mat)
			{
				Matrix4x4 matrix4x = matrixStack.Peek() * mat;
				matrixStack.Push(matrix4x);
				GL.PushMatrix();
				GL.MultMatrix(matrix4x);
				lineMaterial.SetPass(0);
			}

			public void PopMatrix()
			{
				matrixStack.Pop();
				GL.PopMatrix();
			}

			public void DrawDisc()
			{
				Begin(1);
				for (int i = 1; i < vDisc.Length; i++)
				{
					GL.Vertex(vDisc[i - 1]);
					GL.Vertex(vDisc[i]);
				}
				GL.Vertex(vDisc[0]);
				GL.Vertex(vDisc[vDisc.Length - 1]);
				GL.End();
			}

			public void DrawPlane()
			{
				Begin(1);
				for (int i = 1; i < vPlane.Length; i++)
				{
					GL.Vertex(vDisc[i - 1]);
					GL.Vertex(vDisc[i]);
				}
				GL.Vertex(vDisc[0]);
				GL.Vertex(vDisc[vDisc.Length - 1]);
				GL.End();
			}

			internal void Begin(int type)
			{
				GL.Begin(type);
				float value = Vector3.Distance(Camera.current.transform.position, position);
				float num = Mathf.InverseLerp(30f, 0f, value);
				GL.Color(new Color(color.r * num, color.g * num, color.b * num, (1f - delta) * num));
			}
		}

		public class SphereObj : BaseObject
		{
			public void Draw()
			{
				for (float num = 0f; num <= 1f; num += 0.0625f)
				{
					float num2 = Mathf.Cos(num * (float)Math.PI * 1f);
					float d = Mathf.Sin(num * (float)Math.PI * 1f);
					PushMatrix(Matrix4x4.TRS(new Vector3(0f, 0f, num2 * 0.5f), Quaternion.identity, Vector3.one * d));
					DrawDisc();
					PopMatrix();
				}
			}
		}

		public class LineObj : BaseObject
		{
			public void Draw()
			{
				Begin(1);
				GL.Vertex(Vector3.zero);
				GL.Vertex(Vector3.forward);
				GL.End();
			}
		}

		public class CubeObj : BaseObject
		{
			public void Draw()
			{
				Begin(1);
				GL.Vertex(new Vector3(-0.5f, -0.5f, -0.5f));
				GL.Vertex(new Vector3(0.5f, -0.5f, -0.5f));
				GL.Vertex(new Vector3(-0.5f, -0.5f, -0.5f));
				GL.Vertex(new Vector3(-0.5f, -0.5f, 0.5f));
				GL.Vertex(new Vector3(-0.5f, -0.5f, 0.5f));
				GL.Vertex(new Vector3(0.5f, -0.5f, 0.5f));
				GL.Vertex(new Vector3(0.5f, -0.5f, -0.5f));
				GL.Vertex(new Vector3(0.5f, -0.5f, 0.5f));
				GL.Vertex(new Vector3(-0.5f, 0.5f, -0.5f));
				GL.Vertex(new Vector3(0.5f, 0.5f, -0.5f));
				GL.Vertex(new Vector3(-0.5f, 0.5f, -0.5f));
				GL.Vertex(new Vector3(-0.5f, 0.5f, 0.5f));
				GL.Vertex(new Vector3(-0.5f, 0.5f, 0.5f));
				GL.Vertex(new Vector3(0.5f, 0.5f, 0.5f));
				GL.Vertex(new Vector3(0.5f, 0.5f, -0.5f));
				GL.Vertex(new Vector3(0.5f, 0.5f, 0.5f));
				GL.Vertex(new Vector3(-0.5f, 0.5f, -0.5f));
				GL.Vertex(new Vector3(-0.5f, -0.5f, -0.5f));
				GL.Vertex(new Vector3(0.5f, 0.5f, -0.5f));
				GL.Vertex(new Vector3(0.5f, -0.5f, -0.5f));
				GL.Vertex(new Vector3(0.5f, 0.5f, 0.5f));
				GL.Vertex(new Vector3(0.5f, -0.5f, 0.5f));
				GL.Vertex(new Vector3(-0.5f, 0.5f, 0.5f));
				GL.Vertex(new Vector3(-0.5f, -0.5f, 0.5f));
				GL.End();
			}
		}

		public class ArrowHead : BaseObject
		{
			public void Draw()
			{
				DrawDisc();
				Begin(1);
				for (float num = 0f; num <= 1f; num += 0.0625f)
				{
					float x = Mathf.Cos(num * (float)Math.PI * 2f) * 0.5f;
					float y = Mathf.Sin(num * (float)Math.PI * 2f) * 0.5f;
					GL.Vertex3(x, y, 0f);
					GL.Vertex(Vector3.forward);
				}
				GL.End();
			}
		}

		public class TextObj : BaseObject
		{
			public string text = "unset";

			protected Rect rect = default(Rect);

			protected float fontSize = 10f;

			public void Draw()
			{
				Vector3 vector = Camera.main.WorldToScreenPoint(position);
				if (vector.z < 0f)
				{
					fontSize = 0f;
					return;
				}
				vector.y = (float)Screen.height - vector.y;
				rect.x = vector.x + 10f;
				rect.y = vector.y + 10f;
				rect.width = 1000f;
				rect.height = 1000f;
				float num = Vector3.Distance(position, Camera.main.transform.position);
				fontSize = 0.05f / num / (2f * Mathf.Tan(Camera.main.fieldOfView / 2f * ((float)Math.PI / 180f))) * (float)Camera.main.pixelHeight;
			}

			public void DrawGUI()
			{
				if (!(fontSize < 2f) && !(fontSize > 64f))
				{
					GUI.skin = skin;
					GUI.contentColor = new Color(color.r, color.g, color.b, Mathf.InverseLerp(0f, 13f, fontSize));
					GUI.skin.label.fontSize = (int)fontSize;
					GUI.Label(rect, text);
				}
			}
		}

		public class ScreenTextObj : BaseObject
		{
			public string text = "unset";

			public int x;

			public int y;

			protected Rect rect = default(Rect);

			public void Draw()
			{
			}

			public void DrawGUI()
			{
				float num = 20f;
				float num2 = (float)Screen.width - num * 2f;
				float num3 = (float)Screen.height - num * 2f;
				int num4 = 5;
				float num5 = num2 / (float)num4;
				int num6 = 16;
				float num7 = num3 / (float)num6;
				GUI.contentColor = new Color(color.r, color.g, color.b, 1f - delta);
				GUI.skin.label.fontSize = 11;
				GUI.skin.label.alignment = TextAnchor.UpperLeft;
				rect.width = num5;
				rect.height = num6;
				rect.x = num + (float)x * num5;
				rect.y = num + (float)y % num7 * (float)num6;
				GUI.Label(rect, text);
			}
		}

		public static GameObject store;

		public static DDraw singleton;

		public List<BaseObject> list = new List<BaseObject>();

		internal static int AutoYPosition;

		internal static float LastAutoY;

		private static Material lineMaterial;

		internal static GUISkin _skin;

		internal static GUISkin skin
		{
			get
			{
				if (_skin == null)
				{
					_skin = UnityEngine.Object.Instantiate(Resources.Load<GUISkin>("DebugSkin"));
				}
				return _skin;
			}
		}

		public static DDraw Get()
		{
			if (Camera.main == null)
			{
				return null;
			}
			if ((bool)singleton && singleton.gameObject != Camera.main.gameObject)
			{
				singleton = null;
			}
			if (!singleton)
			{
				singleton = UnityEngine.Object.FindObjectOfType<DDraw>();
				if (!singleton)
				{
					GameObject gameObject = Camera.main.gameObject;
					if (!gameObject)
					{
						return null;
					}
					singleton = gameObject.AddComponent<DDraw>();
				}
			}
			return singleton;
		}

		public static void Sphere(Vector3 vPos, float fRadius, Color color, float fDuration = 0.5f)
		{
			DDraw dDraw = Get();
			if ((bool)dDraw)
			{
				SphereObj sphereObj = new SphereObj();
				sphereObj.position = vPos;
				sphereObj.transform = Matrix4x4.TRS(vPos, Quaternion.identity, Vector3.one * fRadius * 2f);
				sphereObj.color = color;
				sphereObj.end = Time.time + fDuration;
				sphereObj.start = Time.time;
				dDraw.list.Add(sphereObj);
			}
		}

		public static void Line(Vector3 vPos, Vector3 vPosB, Color color, float fDuration = 0.5f)
		{
			Vector3 vector = vPosB - vPos;
			Line(vPos, vector.normalized, vector.magnitude, color, fDuration);
		}

		public static void Line(Vector3 vPos, Vector3 vNormal, float magnitude, Color color, float fDuration = 0.5f)
		{
			DDraw dDraw = Get();
			if ((bool)dDraw)
			{
				Quaternion q = Quaternion.identity;
				if (vNormal.magnitude > 0.01f)
				{
					q = Quaternion.LookRotation(vNormal);
				}
				LineObj lineObj = new LineObj();
				lineObj.position = vPos;
				lineObj.transform = Matrix4x4.TRS(vPos, q, new Vector3(1f, 1f, magnitude));
				lineObj.color = color;
				lineObj.end = Time.time + fDuration;
				lineObj.start = Time.time;
				dDraw.list.Add(lineObj);
			}
		}

		public static void Arrow(Vector3 vPos, Vector3 vPosB, float headSize, Color color, float fDuration = 0.5f)
		{
			Vector3 vector = vPosB - vPos;
			if (!Mathf.Approximately(vector.magnitude, 0f))
			{
				Arrow(vPos, vector.normalized, vector.magnitude, headSize, color, fDuration);
			}
		}

		public static void ArrowPadded(Vector3 vPos, Vector3 vPosB, float padding, float headSize, Color color, float fDuration = 0.5f)
		{
			Vector3 normalized = (vPosB - vPos).normalized;
			Arrow(vPos + normalized * padding, vPosB - normalized * padding, headSize, color, fDuration);
		}

		public static void Arrow(Vector3 vPos, Vector3 vNormal, float magnitude, float headSize, Color color, float fDuration = 0.5f)
		{
			if (!(Vector3.zero == vNormal))
			{
				Line(vPos, vNormal, magnitude - headSize, color, fDuration);
				DDraw dDraw = Get();
				if ((bool)dDraw)
				{
					ArrowHead arrowHead = new ArrowHead();
					arrowHead.position = vPos;
					arrowHead.transform = Matrix4x4.TRS(vPos + vNormal * (magnitude - headSize), Quaternion.LookRotation(vNormal), Vector3.one * headSize);
					arrowHead.color = color;
					arrowHead.end = Time.time + fDuration;
					arrowHead.start = Time.time;
					dDraw.list.Add(arrowHead);
				}
			}
		}

		public static void Bounds(Bounds bnds, Color color, float fDuration = 0.5f)
		{
			DDraw dDraw = Get();
			if ((bool)dDraw)
			{
				CubeObj cubeObj = new CubeObj();
				cubeObj.position = bnds.center;
				cubeObj.transform = Matrix4x4.TRS(bnds.center, Quaternion.identity, bnds.size);
				cubeObj.color = color;
				cubeObj.end = Time.time + fDuration;
				cubeObj.start = Time.time;
				dDraw.list.Add(cubeObj);
			}
		}

		public static void Bounds(Matrix4x4 matrix, Bounds bnds, Color color, float fDuration = 0.5f)
		{
			DDraw dDraw = Get();
			if ((bool)dDraw)
			{
				CubeObj cubeObj = new CubeObj();
				cubeObj.position = bnds.center;
				cubeObj.transform = matrix * Matrix4x4.TRS(bnds.center, Quaternion.identity, bnds.size);
				cubeObj.color = color;
				cubeObj.end = Time.time + fDuration;
				cubeObj.start = Time.time;
				dDraw.list.Add(cubeObj);
			}
		}

		public static void Box(Vector3 vPos, float fSize, Color color, float fDuration = 1f)
		{
			DDraw dDraw = Get();
			if ((bool)dDraw)
			{
				CubeObj cubeObj = new CubeObj();
				cubeObj.position = vPos;
				cubeObj.transform = Matrix4x4.TRS(vPos, Quaternion.identity, Vector3.one * fSize);
				cubeObj.color = color;
				cubeObj.end = Time.time + fDuration;
				cubeObj.start = Time.time;
				dDraw.list.Add(cubeObj);
			}
		}

		public static void Box(Vector3 vPos)
		{
			Box(vPos, 0.1f, Color.white);
		}

		public static void Box(Matrix4x4 matrix, Color color, float fDuration = 1f)
		{
			DDraw dDraw = Get();
			if ((bool)dDraw)
			{
				CubeObj cubeObj = new CubeObj();
				cubeObj.position = matrix.MultiplyPoint3x4(Vector3.zero);
				cubeObj.transform = matrix;
				cubeObj.color = color;
				cubeObj.end = Time.time + fDuration;
				cubeObj.start = Time.time;
				dDraw.list.Add(cubeObj);
			}
		}

		public static void Text(string text, Vector3 vPos, Color color, float fDuration = 0.5f)
		{
			DDraw dDraw = Get();
			if ((bool)dDraw)
			{
				TextObj textObj = new TextObj();
				textObj.text = text;
				textObj.position = vPos;
				textObj.color = color;
				textObj.end = Time.time + fDuration;
				textObj.start = Time.time;
				dDraw.list.Add(textObj);
			}
		}

		public static void ScreenText(string text, int x, int y, Color color, float fDuration = 0.5f)
		{
			DDraw dDraw = Get();
			if ((bool)dDraw)
			{
				ScreenTextObj screenTextObj = new ScreenTextObj();
				screenTextObj.text = text;
				screenTextObj.x = x;
				screenTextObj.y = y;
				screenTextObj.color = color;
				screenTextObj.end = Time.time + fDuration;
				screenTextObj.start = Time.time;
				dDraw.list.Add(screenTextObj);
			}
		}

		public static void ScreenText(string text, int x, Color color, float fDuration = 0.5f)
		{
			if (LastAutoY <= Time.time)
			{
				AutoYPosition = 0;
			}
			LastAutoY = Mathf.Max(LastAutoY, Time.time + fDuration);
			DDraw dDraw = Get();
			if ((bool)dDraw)
			{
				ScreenTextObj screenTextObj = new ScreenTextObj();
				screenTextObj.text = text;
				screenTextObj.x = x;
				screenTextObj.y = AutoYPosition;
				screenTextObj.color = color;
				screenTextObj.end = Time.time + fDuration;
				screenTextObj.start = Time.time;
				dDraw.list.Add(screenTextObj);
				AutoYPosition++;
			}
		}

		private void Awake()
		{
			singleton = this;
		}

		private void OnPostRender()
		{
			if (list.Count != 0)
			{
				CreateLineMaterial();
				list.RemoveAll((BaseObject o) => o.end <= Time.time);
				GL.PushMatrix();
				foreach (BaseObject item in list)
				{
					item.delta = Mathf.InverseLerp(item.start, item.end, Time.time);
					item.Render();
				}
				GL.PopMatrix();
			}
		}

		private void OnGUI()
		{
			if (list.Count != 0)
			{
				GUI.skin.label.alignment = TextAnchor.MiddleCenter;
				GUI.skin.label.fontSize = 10;
				GUI.contentColor = Color.white;
				foreach (BaseObject item in list)
				{
					item.DrawGUI();
				}
			}
		}

		private static void CreateLineMaterial()
		{
			if (!lineMaterial)
			{
				lineMaterial = new Material("Shader \"DDraw/Colored\" {SubShader { Pass {     Lighting Off Cull Off ZWrite Off Fog { Mode Off }     BindChannels {      Bind \"vertex\", vertex Bind \"color\", color }} } }");
				lineMaterial.hideFlags = HideFlags.HideAndDontSave;
				lineMaterial.shader.hideFlags = HideFlags.HideAndDontSave;
			}
		}
	}
}
