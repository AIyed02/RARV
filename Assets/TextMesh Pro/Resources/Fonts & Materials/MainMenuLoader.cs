using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuLoader : MonoBehaviour
{
    public void LoadLevel(string sceneName)
    {
        // Ici on charge la scène du labo par son index dans le Build Settings
        SceneManager.LoadScene(1); // <-- vérifie que "Lab" est bien l'index 1
        // Puis on ajoute la scène Visite ou Editeur par son nom
        SceneManager.LoadScene(sceneName, LoadSceneMode.Additive);
    }
}
