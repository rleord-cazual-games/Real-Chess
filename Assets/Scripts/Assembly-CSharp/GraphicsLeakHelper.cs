using UnityEngine;
using UnityEngine.UI;

public class GraphicsLeakHelper : Graphic
{
	public static void ClearLeakyMesh()
	{
		if (Graphic.s_Mesh != null)
		{
			Object.Destroy(Graphic.s_Mesh);
			Graphic.s_Mesh = null;
		}
	}
}
