using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject panelStart;
    [SerializeField] private GameObject panelMultiplayers;
    [SerializeField] private GameObject panelGame;
    [SerializeField] private GameManager gameManager;

    [SerializeField] private GameObject GMUIM;
    void Awake()
    {
        DontDestroyOnLoad(GMUIM);
    }
    void Start()
    {
        panelStart.SetActive(true);
        panelMultiplayers.SetActive(false);
        panelGame.SetActive(false);
    }

    void Update()
    {
        
    }
    public void ButtonPlay()
    {
        DesactivePanel(panelStart);
        ActivePanel(panelMultiplayers);
    }
    public void ButtonMultiplayers(int sizeArray)
    {
        ActivePanel(panelGame);
        DesactivePanel(panelMultiplayers);
        gameManager.Players = new DataPlayers[sizeArray]; //Definimos el tamaño del arreglo.
        ChangeScene("Game");
    }
    private void ChangeScene(string scene)
    {
        SceneManager.LoadScene(scene);
    }
    private void ActivePanel(GameObject panel)
    {
        panel.SetActive(true);
    }
    private void DesactivePanel(GameObject panel)
    {
        panel.SetActive(false);
    }
}
