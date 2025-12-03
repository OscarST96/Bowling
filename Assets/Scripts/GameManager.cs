using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Jugadores (ScriptableObjects)")]
    [SerializeField] private DataPlayers[] AllDataPlayers;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI[] textScore; // opcional: mostrará acumulados cuando tengas el sistema de puntos
    [SerializeField] private TextMeshProUGUI textPlayer;  // nombre/color jugador actual
    [SerializeField] private TextMeshProUGUI textCount;   // "Frame X - Tiro Y"

    // --- Estado interno ---
    private DataPlayers[] players;
    private bool initialized;

    // (tu código) - los mantengo por compatibilidad
    private int score;
    private int index = 0;       // (no usado) puedes borrarlo luego
    private int indexScore = 0;  // (no usado) puedes borrarlo luego

    // --- Turnos ---
    public int CurrentPlayerIndex { get; private set; } // 0..players.Length-1
    public int CurrentFrame { get; private set; } // 1..10
    public int CurrentRoll { get; private set; } // 1..3

    // Aux para frames 1..9
    int firstRollPins;

    // Aux para 10º frame
    int tenthFirst;
    int tenthSecond;
    int tenthExtrasLeft; // 0,1,2

    // Exponer players/score si los usas en otro lado
    public DataPlayers[] Players
    {
        get { return players; }
        set { players = value; }
    }
    public int Score
    {
        get { return score; }
        set { score = value; }
    }

    void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
    }

    void Start()
    {
        InitPlayers();
        StartMatch();
    }

    void Update()
    {
        // Nada aquí por ahora; el flujo se controla con RegisterRoll()
    }

    // ---------------------------
    //   Inicialización
    // ---------------------------
    void InitPlayers()
    {
        if (initialized) return;
        if (AllDataPlayers == null || AllDataPlayers.Length == 0)
        {
            Debug.LogError("No hay jugadores en AllDataPlayers.");
            return;
        }

        players = new DataPlayers[AllDataPlayers.Length];
        for (int i = 0; i < AllDataPlayers.Length; i++)
        {
            players[i] = AllDataPlayers[i];
            // Log opcional
            // Debug.Log($"Jugador {i+1}: {players[i].namePlayer}");
        }
        initialized = true;
        // Si quieres resetear sus UI/puntos aquí:
        for (int i = 0; i < players.Length; i++)
        {
            if (players[i].points != null && players[i].points.Length == 10)
                for (int f = 0; f < 10; f++) players[i].points[f] = 0;
            players[i].accumulated = 0;

            if (i < textScore.Length && textScore[i] != null)
                textScore[i].text = players[i].accumulated.ToString();
        }
    }

    public void StartMatch()
    {
        if (players == null || players.Length == 0) return;

        CurrentPlayerIndex = 0;
        CurrentFrame = 1;
        CurrentRoll = 1;

        firstRollPins = 0;
        tenthFirst = 0;
        tenthSecond = 0;
        tenthExtrasLeft = 0;

        UpdateTurnUI();
    }

    // ---------------------------
    //   Registrar un tiro
    // ---------------------------
    public void RegisterRoll(int pins)
    {
        if (players == null || players.Length == 0) return;

        pins = Mathf.Clamp(pins, 0, GetMaxPinsThisRoll());

        if (CurrentFrame <= 9)
            HandleFrames1to9(pins);
        else
            HandleFrame10(pins);
    }

    void HandleFrames1to9(int pins)
    {
        if (CurrentRoll == 1)
        {
            if (pins == 10) // STRIKE
            {
                CloseFrameForCurrentPlayer(); // termina su frame con un tiro
            }
            else
            {
                firstRollPins = pins;
                CurrentRoll = 2;
                UpdateTurnUI();
            }
        }
        else // CurrentRoll == 2
        {
            // segundo tiro limitado por 10 - first
            int second = Mathf.Clamp(pins, 0, 10 - firstRollPins);
            // da igual si es spare o abierto para turnos: se cierra el frame
            CloseFrameForCurrentPlayer();
        }
    }

    void HandleFrame10(int pins)
    {
        if (CurrentRoll == 1)
        {
            tenthFirst = pins;
            if (pins == 10) tenthExtrasLeft = 2; else tenthExtrasLeft = 0;
            CurrentRoll = 2;
            UpdateTurnUI();
        }
        else if (CurrentRoll == 2)
        {
            if (tenthFirst == 10)
            {
                // segundo tiro puede ser 0..10
                tenthSecond = Mathf.Clamp(pins, 0, 10);
                tenthExtrasLeft = 1; // queda 1 extra
                CurrentRoll = 3;
                UpdateTurnUI();
            }
            else
            {
                // segundo tiro limitado por 10 - first
                tenthSecond = Mathf.Clamp(pins, 0, 10 - tenthFirst);
                bool spare = (tenthFirst + tenthSecond == 10);
                if (spare)
                {
                    tenthExtrasLeft = 1;
                    CurrentRoll = 3;
                    UpdateTurnUI();
                }
                else
                {
                    // Abierto: sin extra → cerrar frame
                    FinishFrame10AndAdvance();
                }
            }
        }
        else // CurrentRoll == 3 (solo si hubo extra)
        {
            if (tenthFirst == 10)
            {
                int maxThird = (tenthSecond == 10) ? 10 : (10 - tenthSecond);
                pins = Mathf.Clamp(pins, 0, maxThird);
            }
            else
            {
                // spare: 3º 0..10
                pins = Mathf.Clamp(pins, 0, 10);
            }

            tenthExtrasLeft = 0;
            FinishFrame10AndAdvance();
        }
    }

    void FinishFrame10AndAdvance()
    {
        // (Sin sistema de puntos aún: solo turnos)
        tenthFirst = 0;
        tenthSecond = 0;
        tenthExtrasLeft = 0;

        CloseFrameForCurrentPlayer();
    }

    // ---------------------------
    //   Avance de jugador/frame
    // ---------------------------
    void CloseFrameForCurrentPlayer()
    {
        // Siguiente jugador
        CurrentPlayerIndex++;
        if (CurrentPlayerIndex >= players.Length)
        {
            CurrentPlayerIndex = 0;
            CurrentFrame++;
            if (CurrentFrame > 10)
            {
                // Fin de la partida
                CurrentFrame = 10;
                CurrentRoll = 1;
                Debug.Log("Partida terminada.");
                UpdateTurnUI();
                return;
            }
        }

        // Nuevo turno (primer tiro)
        CurrentRoll = 1;
        firstRollPins = 0;
        tenthFirst = tenthSecond = 0;
        tenthExtrasLeft = 0;

        UpdateTurnUI();
    }

    // ---------------------------
    //   Límite de pinos por tiro
    // ---------------------------
    public int GetMaxPinsThisRoll()
    {
        if (CurrentFrame <= 9)
        {
            if (CurrentRoll == 1) return 10;
            return 10 - firstRollPins;
        }
        // 10º frame
        if (CurrentRoll == 1) return 10;
        if (CurrentRoll == 2)
        {
            if (tenthFirst == 10) return 10;
            return 10 - tenthFirst;
        }
        // CurrentRoll == 3
        if (tenthFirst == 10)
            return (tenthSecond == 10) ? 10 : (10 - tenthSecond);
        else
            return 10; // spare
    }

    // ---------------------------
    //   UI
    // ---------------------------
    void UpdateTurnUI()
    {
        if (players == null || players.Length == 0) return;

        // Jugador actual
        if (textPlayer != null)
        {
            textPlayer.text = players[CurrentPlayerIndex].namePlayer;
            textPlayer.color = players[CurrentPlayerIndex].color;
        }

        // Contador
        if (textCount != null)
            textCount.text = $"0";

        // (Opcional) actualizar acumulados visibles; hoy no cambian sin sistema de puntos, pero dejamos la estructura
        for (int i = 0; i < textScore.Length && i < players.Length; i++)
        {
            if (textScore[i] != null)
                textScore[i].text = players[i].accumulated.ToString();
        }
    }
}