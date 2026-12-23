/*
	- TransitionEffect.cs -
	シーン移動前の演出を、差し替えられるようにする土台。
*/
using System.Collections;
using UnityEngine;

/// <summary>
/// 画面切り替え演出の基底クラス.
/// </summary>
public abstract class TransitionEffect : MonoBehaviour
{
	/// <summary>
	/// 演出を再生し、終わるまで待たせる.
	/// </summary>
	public abstract IEnumerator Play();
}
