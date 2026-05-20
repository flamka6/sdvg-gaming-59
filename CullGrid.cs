// DecompilerFi decompiler from Assembly-CSharp.dll class: CullGrid
using System;
using System.Collections;
using UnityEngine;

public class CullGrid : SingletonComponent<CullGrid>
{
	private struct CellCoordinates
	{
		public int x;

		public int z;

		public CellCoordinates(int x, int z)
		{
			this.x = x;
			this.z = z;
		}
	}

	public float CellSize = 50f;

	public int EnterDistance = 4;

	public int LeaveDistance = 5;

	private float cellSize;

	private float cellSizeHalf;

	private float cellSizeInverse;

	private int cellCount;

	private int cellCountHalf;

	private CullCell[,] cells;

	private CellCoordinates curCell;

	public void Refresh()
	{
		if (cells == null)
		{
			Init();
		}
		else
		{
			LeaveAll();
		}
		try
		{
			EnterAll();
		}
		catch (Exception exception)
		{
			UnityEngine.Debug.LogException(exception, base.gameObject);
		}
		StopCoroutine("UpdateCoroutine");
		StartCoroutine("UpdateCoroutine");
	}

	public void Add(Vector3 worldPos, ICullable cullable)
	{
		if (cells == null)
		{
			Init();
		}
		CellCoordinates cellCoordinates = WorldToCell(worldPos);
		CullCell cullCell = cells[cellCoordinates.x, cellCoordinates.z];
		cullCell.Members.Add(cullable);
		if (cullCell.Visible)
		{
			cullable.EnterView();
		}
	}

	public void Remove(Vector3 worldPos, ICullable cullable)
	{
		if (cells == null)
		{
			Init();
		}
		CellCoordinates cellCoordinates = WorldToCell(worldPos);
		CullCell cullCell = cells[cellCoordinates.x, cellCoordinates.z];
		cullCell.Members.Remove(cullable);
		if (cullCell.Visible)
		{
			cullable.LeaveView();
		}
	}

	private IEnumerator UpdateCoroutine()
	{
		while (true)
		{
			yield return new WaitForEndOfFrame();
			CellCoordinates newCell = GetCurrentCellCoordinates();
			int dx = newCell.x - curCell.x;
			int dz = newCell.z - curCell.z;
			if (Mathf.Abs(dx) > 0)
			{
				int minLeaveX = (dx <= 0) ? (newCell.x + LeaveDistance + 1) : (curCell.x - LeaveDistance);
				int maxLeaveX = (dx <= 0) ? (curCell.x + LeaveDistance + 1) : (newCell.x - LeaveDistance);
				for (int x2 = minLeaveX; x2 < maxLeaveX; x2++)
				{
					if (x2 < 0 || x2 >= cellCount)
					{
						continue;
					}
					for (int z3 = curCell.z - LeaveDistance; z3 <= curCell.z + LeaveDistance; z3++)
					{
						if (z3 >= 0 && z3 < cellCount)
						{
							CullCell cell3 = cells[x2, z3];
							if (cell3.Visible)
							{
								cell3.LeaveView();
								yield return new WaitForEndOfFrame();
							}
						}
					}
				}
				int minEnterX = (dx <= 0) ? (newCell.x - EnterDistance) : (curCell.x + EnterDistance + 1);
				int maxEnterX = (dx <= 0) ? (curCell.x - EnterDistance) : (newCell.x + EnterDistance + 1);
				for (int x4 = minEnterX; x4 < maxEnterX; x4++)
				{
					if (x4 < 0 || x4 >= cellCount)
					{
						continue;
					}
					for (int z4 = newCell.z - EnterDistance; z4 <= newCell.z + EnterDistance; z4++)
					{
						if (z4 >= 0 && z4 < cellCount)
						{
							CullCell cell4 = cells[x4, z4];
							if (!cell4.Visible)
							{
								cell4.EnterView();
								yield return new WaitForEndOfFrame();
							}
						}
					}
				}
				curCell.x = newCell.x;
			}
			if (Mathf.Abs(dz) <= 0)
			{
				continue;
			}
			int minLeaveZ = (dz <= 0) ? (newCell.z + LeaveDistance + 1) : (curCell.z - LeaveDistance);
			int maxLeaveZ = (dz <= 0) ? (curCell.z + LeaveDistance + 1) : (newCell.z - LeaveDistance);
			for (int z2 = minLeaveZ; z2 < maxLeaveZ; z2++)
			{
				if (z2 < 0 || z2 >= cellCount)
				{
					continue;
				}
				for (int x = curCell.x - LeaveDistance; x <= curCell.x + LeaveDistance; x++)
				{
					if (x >= 0 && x < cellCount)
					{
						CullCell cell = cells[x, z2];
						if (cell.Visible)
						{
							cell.LeaveView();
							yield return new WaitForEndOfFrame();
						}
					}
				}
			}
			int minEnterZ = (dz <= 0) ? (newCell.z - EnterDistance) : (curCell.z + EnterDistance + 1);
			int maxEnterZ = (dz <= 0) ? (curCell.z - EnterDistance) : (newCell.z + EnterDistance + 1);
			for (int z = minEnterZ; z < maxEnterZ; z++)
			{
				if (z < 0 || z >= cellCount)
				{
					continue;
				}
				for (int x3 = newCell.x - EnterDistance; x3 <= newCell.x + EnterDistance; x3++)
				{
					if (x3 >= 0 && x3 < cellCount)
					{
						CullCell cell2 = cells[x3, z];
						if (!cell2.Visible)
						{
							cell2.EnterView();
							yield return new WaitForEndOfFrame();
						}
					}
				}
			}
			curCell.z = newCell.z;
		}
	}

	protected void OnDrawGizmosSelected()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		for (int i = 0; i < cellCount; i++)
		{
			for (int j = 0; j < cellCount; j++)
			{
				CullCell cullCell = cells[i, j];
				CellCoordinates cellPos = new CellCoordinates(i, j);
				Vector3 center = CellToWorld(cellPos);
				Gizmos.color = ((cellPos.x == curCell.x && cellPos.z == curCell.z) ? Color.blue : ((!cullCell.Visible) ? Color.red : Color.green));
				Gizmos.DrawCube(center, new Vector3(cellSize, 0f, cellSize));
				Gizmos.color = Color.black;
				Gizmos.DrawWireCube(center, new Vector3(cellSize, 0f, cellSize));
			}
		}
	}

	private void Init()
	{
		cellSize = CellSize;
		cellSizeHalf = cellSize * 0.5f;
		cellSizeInverse = 1f / cellSize;
		Vector3 size = TerrainMeta.Size;
		cellCount = Mathf.CeilToInt(size.x * cellSizeInverse);
		cellCountHalf = cellCount / 2;
		cells = new CullCell[cellCount, cellCount];
		for (int i = 0; i < cellCount; i++)
		{
			for (int j = 0; j < cellCount; j++)
			{
				cells[i, j] = new CullCell();
			}
		}
		curCell = GetCurrentCellCoordinates();
	}

	private void LeaveAll()
	{
		for (int i = curCell.x - EnterDistance; i <= curCell.x + EnterDistance; i++)
		{
			if (i < 0 || i >= cellCount)
			{
				continue;
			}
			for (int j = curCell.z - EnterDistance; j <= curCell.z + EnterDistance; j++)
			{
				if (j >= 0 && j < cellCount)
				{
					CullCell cullCell = cells[i, j];
					if (cullCell.Visible)
					{
						cullCell.LeaveView();
					}
				}
			}
		}
	}

	private void EnterAll()
	{
		for (int i = curCell.x - EnterDistance; i <= curCell.x + EnterDistance; i++)
		{
			if (i < 0 || i >= cellCount)
			{
				continue;
			}
			for (int j = curCell.z - EnterDistance; j <= curCell.z + EnterDistance; j++)
			{
				if (j >= 0 && j < cellCount)
				{
					CullCell cullCell = cells[i, j];
					if (!cullCell.Visible)
					{
						cullCell.EnterView();
					}
				}
			}
		}
	}

	private CellCoordinates WorldToCell(Vector3 worldPos)
	{
		int num = Mathf.CeilToInt(worldPos.x * cellSizeInverse);
		int num2 = Mathf.CeilToInt(worldPos.z * cellSizeInverse);
		num = Mathx.Clamp(num + cellCountHalf, 0, cellCount - 1);
		num2 = Mathx.Clamp(num2 + cellCountHalf, 0, cellCount - 1);
		return new CellCoordinates(num, num2);
	}

	private Vector3 CellToWorld(CellCoordinates cellPos)
	{
		float x = (float)(cellPos.x - cellCountHalf) * cellSize - cellSizeHalf;
		float z = (float)(cellPos.z - cellCountHalf) * cellSize - cellSizeHalf;
		return new Vector3(x, 0f, z);
	}

	private CellCoordinates GetCurrentCellCoordinates()
	{
		return (!MainCamera.mainCamera) ? curCell : WorldToCell(MainCamera.position);
	}
}
