using System.IO;
using System.Text;
using UnityEngine;

namespace SonicDash.Utils
{
	public class SpeedGraphExaminer : MonoBehaviour
	{
		[SerializeField]
		private SpeedDescriptor m_speedDescriptor;

		public void LogOutGraph()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (!(m_speedDescriptor == null))
			{
				float maxProgress = m_speedDescriptor.GetMaxProgress();
				float num = 0f;
				stringBuilder.AppendLine("Time,Speed");
				for (float num2 = 0f; num2 <= maxProgress; num2 += 0.5f)
				{
					num = m_speedDescriptor.GetSpeedAtProgress(num2);
					stringBuilder.AppendLine(num2 + "," + num);
				}
				string path = Application.persistentDataPath + "/SpeedGraphLog.csv";
				File.WriteAllText(path, stringBuilder.ToString());
			}
		}
	}
}
