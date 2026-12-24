/*
	- TextEffect.cs -
	文字を可愛く動かす処理を、どの画面からでも使えるようにする。
*/
using TMPro;
using UnityEngine;

/// <summary>
/// 文字演出クラス.
/// </summary>
public static class TextEffect
{
	/// <summary>
	/// 左の文字から順に跳ねさせる(rateは0～1).
	/// </summary>
	public static void Hop(TMP_Text text, float rate, float jumpRate, float jumpDelay)
	{
		text.ForceMeshUpdate(); //跳ねる前の形に戻す.

		TMP_TextInfo info = text.textInfo;
		float length = Mathf.Max(1.0f - jumpDelay * (info.characterCount - 1), 0.1f); //1文字が跳ねる長さ.

		for (int i = 0; i < info.characterCount; i++)
		{
			TMP_CharacterInfo character = info.characterInfo[i];
			if (!character.isVisible) continue;

			float progress = Mathf.Clamp01((rate - jumpDelay * i) / length);
			Vector3 offset = Vector3.up * (Mathf.Sin(progress * Mathf.PI) * text.fontSize * jumpRate);
			Vector3[] vertices = info.meshInfo[character.materialReferenceIndex].vertices;

			for (int v = 0; v < 4; v++)
			{
				vertices[character.vertexIndex + v] += offset;
			}
		}

		text.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
	}
}
