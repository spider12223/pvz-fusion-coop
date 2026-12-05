using Il2Cpp;
using MelonLoader;
using System.Collections.Generic;
using UnityEngine;

namespace MengxiLib.MelonLoader.Patch;

public class PositionRecorder : MonoBehaviour
{
	public struct RecordPosition
	{
		public Vector2 position;

		public float time;

		public PlantType plantType;

		public int index;

		public bool remove;

		public RecordPosition(Vector2 position, PlantType plantType)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			time = 0.05f;
			this.plantType = (PlantType)(-1);
			index = -1;
			remove = false;
			this.position = position;
			this.plantType = plantType;
			remove = true;
		}
	}

	public static List<RecordPosition> positions = new List<RecordPosition>();

	public static void AddPositonToList(Vector2 position, PlantType fromType)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		RecordPosition item = new RecordPosition(position, fromType);
		item.index = positions.Count;
		positions.Add(item);
	}

	public static void RemovePosition(int index)
	{
		if (index >= 0 && index < positions.Count)
		{
			RecordPosition value = positions[index];
			value.remove = true;
			positions[index] = value;
		}
	}

	public void Update()
	{
		for (int num = positions.Count - 1; num >= 0; num--)
		{
			RecordPosition recordPosition = positions[num];
			recordPosition.time -= Time.deltaTime;
			positions[num] = recordPosition;
			if (recordPosition.time <= 0f)
			{
				positions.Remove(recordPosition);
			}
			if (recordPosition.remove)
			{
				positions.Remove(recordPosition);
			}
		}
	}

	public static List<RecordPosition> GetRecordPositions(Vector2 center, float radius)
	{
		List<RecordPosition> list = new List<RecordPosition>();
		foreach (RecordPosition position in positions)
		{
			if (Vector2.Distance(center, position.position) < radius)
			{
				list.Add(position);
			}
		}
		return list;
	}
}
