using UnityEngine; // Geeft toegang tot Unity-functionaliteiten zoals MonoBehaviour en Application.
using UnityEngine.SceneManagement; // Nodig om van scene te wisselen.

public class MainMenu : MonoBehaviour // Regelt de knoppen van het menuscherm.
{
    [Tooltip("Naam van de scene die START GAME opent. Moet in de Scene List van Build Profiles staan.")]
    [SerializeField] private string gameScene = "Checkpoint";

    public void StartGame() // START GAME: opent de spelscene.
    {
        SceneManager.LoadScene(gameScene);
    }

    public void QuitGame() // AFSLUITEN: sluit het spel af.
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // In Unity: stopt de Play-modus.
#else
        Application.Quit(); // In het echte spel (.exe): sluit het spel af.
#endif
    }
}
