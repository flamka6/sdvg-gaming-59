// DecompilerFi decompiler from Assembly-CSharp.dll class: MapInterface
using Painting;
using UnityEngine;
using UnityEngine.UI;

public class MapInterface : SingletonComponent<MapInterface>
{
	public RawImage mapImage;

	public Image cameraPositon;

	public ScrollRectEx scrollRect;

	public PaintableImageGrid fogGrid;

	public PaintableImageGrid paintGrid;

	public UIPaintBox paintBox;

	public NeedsCursor needsCursor;

	public Texture2D fogOfWarTexture;

	public bool followingPlayer = true;

	internal bool waitingForMouseUp;

	private Vector3 lastPosition = Vector3.zero;

	private float nextSave;

	public static bool isOpen;

	internal static MapEntity lastActiveMap;

	public static MapEntity localPlayerMap
	{
		get
		{
			if (BasePlayer.LocalPlayer == null)
			{
				return null;
			}
			Item item = BasePlayer.LocalPlayer.inventory.containerBelt.FindItemsByItemName("map");
			if (item == null)
			{
				return null;
			}
			MapEntity mapEntity = item.GetHeldEntity() as MapEntity;
			if (mapEntity == null)
			{
				return null;
			}
			return mapEntity;
		}
	}

	protected override void Awake()
	{
		base.Awake();
	}

	private void OnEnable()
	{
		isOpen = true;
		followingPlayer = true;
		needsCursor.enabled = false;
		paintBox.gameObject.SetActive(value: false);
	}

	private void OnDisable()
	{
		isOpen = false;
		needsCursor.enabled = false;
		paintBox.gameObject.SetActive(value: false);
	}

	private void CenterOn(Vector3 vec)
	{
		Vector2 pos = WorldPosToImagePos(vec);
		scrollRect.CenterOnPosition(pos);
	}

	private void Clear()
	{
		fogGrid.Clear();
		paintGrid.Clear();
	}

	private void Update()
	{
		if (Input.GetButton("FIRE_SECONDARY") && !needsCursor.enabled)
		{
			needsCursor.enabled = true;
			followingPlayer = false;
			waitingForMouseUp = true;
		}
		if (waitingForMouseUp && needsCursor.enabled && !Input.GetButton("FIRE_SECONDARY"))
		{
			waitingForMouseUp = false;
			paintBox.gameObject.SetActive(value: true);
		}
	}

	private Vector2 WorldPosToImagePos(Vector3 worldPos)
	{
		Vector3 vector = TerrainMeta.Normalize(worldPos);
		Vector3 v = default(Vector3);
		v.x = vector.x * scrollRect.content.rect.width;
		v.y = vector.z * scrollRect.content.rect.height;
		v.z = 0f;
		v.x -= scrollRect.content.rect.width * 0.5f;
		v.y -= scrollRect.content.rect.height * 0.5f;
		return v;
	}

	public void UpdatePlayerPosition(Vector3 position, Vector3 forward)
	{
		Vector3 vector = forward;
		vector.y = 0f;
		vector.Normalize();
		Vector2 v = WorldPosToImagePos(position);
		cameraPositon.rectTransform.localPosition = v;
		cameraPositon.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(vector.x, 0f - vector.z) * 57.29578f + 90f);
		if (followingPlayer)
		{
			CenterOn(position);
		}
		UpdateFogOfWar(position);
	}

	private void UpdateFogOfWar(Vector3 position)
	{
		if (!(Vector3.Distance(position, lastPosition) < 1f))
		{
			lastPosition = position;
			Vector3 vector = TerrainMeta.Normalize(position);
			Vector3 v = default(Vector3);
			v.x = vector.x * mapImage.rectTransform.rect.width;
			v.y = vector.z * mapImage.rectTransform.rect.height;
			v.z = 0f;
			fogGrid.DrawTexture(v, Vector2.one * 256f * 10f, fogOfWarTexture, Color.white, UIPaintableImage.DrawMode.Lighten);
		}
	}

	private void SaveUpdate(MapEntity ent)
	{
		if (nextSave > Time.realtimeSinceStartup)
		{
			return;
		}
		nextSave = Time.realtimeSinceStartup + 4f;
		UIPaintableImage[,] images = fogGrid.images;
		int length = images.GetLength(0);
		int length2 = images.GetLength(1);
		for (int i = 0; i < length; i++)
		{
			for (int j = 0; j < length2; j++)
			{
				UIPaintableImage uIPaintableImage = images[i, j];
				if (uIPaintableImage.imageHash == 0 && !uIPaintableImage.isLocked && !uIPaintableImage.isBlank)
				{
					byte[] data = uIPaintableImage.ToPng();
					if ((bool)ent)
					{
						ent.FogOfWarImageUpdate(uIPaintableImage.imageNumber, uIPaintableImage.imageHash, data);
					}
				}
			}
		}
		UIPaintableImage[,] images2 = paintGrid.images;
		int length3 = images2.GetLength(0);
		int length4 = images2.GetLength(1);
		for (int k = 0; k < length3; k++)
		{
			for (int l = 0; l < length4; l++)
			{
				UIPaintableImage uIPaintableImage2 = images2[k, l];
				if (uIPaintableImage2.imageHash == 0 && !uIPaintableImage2.isLocked && !uIPaintableImage2.isBlank)
				{
					byte[] data2 = uIPaintableImage2.ToPng();
					if ((bool)ent)
					{
						ent.PaintImageUpdate(uIPaintableImage2.imageNumber, uIPaintableImage2.imageHash, data2);
					}
				}
			}
		}
	}

	private void LoadGrid(MapEntity ent, PaintableImageGrid grid, uint[] imageArray)
	{
		UIPaintableImage[,] images = grid.images;
		int length = images.GetLength(0);
		int length2 = images.GetLength(1);
		for (int i = 0; i < length; i++)
		{
			for (int j = 0; j < length2; j++)
			{
				UIPaintableImage uIPaintableImage = images[i, j];
				if (!uIPaintableImage.isLocked)
				{
					continue;
				}
				uint num = 0u;
				if (imageArray != null)
				{
					num = imageArray[uIPaintableImage.imageNumber];
				}
				if (num == 0)
				{
					uIPaintableImage.ClearTexture();
					uIPaintableImage.isLocked = false;
					uIPaintableImage.isBlank = true;
					continue;
				}
				byte[] array = FileStorage.client.Get(num, FileStorage.Type.png);
				if (array == null)
				{
					if (!uIPaintableImage.isLoading)
					{
						ent.RequestFileFromServer(num, FileStorage.Type.png);
						uIPaintableImage.isLoading = true;
					}
					continue;
				}
				uIPaintableImage.FromData(array);
				uIPaintableImage.isLocked = false;
				uIPaintableImage.isLoading = false;
				return;
			}
		}
	}

	private void LoadUpdate(MapEntity ent)
	{
		LoadGrid(ent, fogGrid, (!ent) ? null : ent.fogImages);
		LoadGrid(ent, paintGrid, (!ent) ? null : ent.paintImages);
	}

	public static void SetOpen(bool open)
	{
		if (isOpen == open || SingletonComponent<MapInterface>.Instance == null)
		{
			return;
		}
		if (open)
		{
			MapEntity localPlayerMap = MapInterface.localPlayerMap;
			if (!(localPlayerMap == null))
			{
				SingletonComponent<MapInterface>.Instance.gameObject.SetActive(value: true);
				isOpen = true;
			}
		}
		else
		{
			SingletonComponent<MapInterface>.Instance.gameObject.SetActive(value: false);
			isOpen = false;
		}
	}

	public static void DoPlayerUpdate()
	{
		MapEntity localPlayerMap = MapInterface.localPlayerMap;
		if (localPlayerMap == null)
		{
			return;
		}
		BasePlayer localPlayer = BasePlayer.LocalPlayer;
		if (!(localPlayer == null) && !localPlayer.IsSleeping() && localPlayer.IsAlive() && !localPlayer.IsWounded())
		{
			if (lastActiveMap != localPlayerMap)
			{
				lastActiveMap = localPlayerMap;
				SingletonComponent<MapInterface>.Instance.Clear();
			}
			SingletonComponent<MapInterface>.Instance.LoadUpdate(localPlayerMap);
			SingletonComponent<MapInterface>.Instance.UpdatePlayerPosition(localPlayer.transform.position, localPlayer.eyes.Forward());
			SingletonComponent<MapInterface>.Instance.SaveUpdate(localPlayerMap);
		}
	}

	public void MapPaint(Vector2 pos, Brush brush)
	{
		if (!waitingForMouseUp && needsCursor.enabled)
		{
			paintGrid.DrawTexture(pos, brush.brushSize * 10f, brush.texture, (!brush.erase) ? brush.color : Color.clear, brush.erase ? UIPaintableImage.DrawMode.Erase : UIPaintableImage.DrawMode.AlphaBlended);
		}
	}
}
