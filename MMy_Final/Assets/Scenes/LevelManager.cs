using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
	public string sceneToLoad = "Gaunlent Runner";


	public void LoadGame ()
	{
		SceneManager.LoadScene(sceneToLoad);
	}
}
