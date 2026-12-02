using UnityEngine; // Geeft toegang tot Unity-functionaliteiten zoals MonoBehaviour en Application.

public class MainMenu : MonoBehaviour // Regelt de knoppen van het menuscherm in de scene Checkpoint.
{
    [Tooltip("De Canvas met het hele menu. Wordt verborgen als het spel begint.")]
    [SerializeField] private GameObject menuCanvas;

    private void Awake() // Wordt automatisch uitgevoerd wanneer het GameObject wordt geladen.
    {
        menuCanvas.SetActive(true); // Toont het menu, ook als je het in de editor verborgen had.
    }

    public void StartGame() // START GAME: verbergt het menu en start het spel.
    {
        menuCanvas.SetActive(false);
        GameManager.Instance.StartGame();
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
