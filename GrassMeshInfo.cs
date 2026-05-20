// DecompilerFi decompiler from Assembly-CSharp.dll class: GrassMeshInfo
using System.Collections.Generic;
using UnityEngine;

public class GrassMeshInfo
{
	public List<Vector3> vertices = new List<Vector3>();

	public List<Vector3> normals = new List<Vector3>();

	public List<Vector2> uv = new List<Vector2>();

	public List<int> triangles = new List<int>();

	public List<Color> colors = new List<Color>();

	public void Clear()
	{
		vertices.Clear();
		normals.Clear();
		triangles.Clear();
		uv.Clear();
		colors.Clear();
	}
}
