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
        Debug.Log("Afsluiten"); // In de editor zie je alleen dit bericht.
        Application.Quit(); // Werkt alleen in een build.
    }
}
