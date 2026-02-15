using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public int m_MaxLosses = 5;     
    public float m_StartDelay = 3f;         
    public float m_EndDelay = 3f;           
    public CameraControl m_CameraControl;   
    public Text m_MessageText;              
    public Text m_TimerText;
    public GameObject m_TankPrefab;         
    public TankManager[] m_Tanks;   

    public float m_MaxGameTime = 240f; // 4 minutos
    private float m_Timer;   

    [Header("Enemigos / Obstáculos")]
    public GameObject m_EnemyPrefab;       
    public Transform[] m_EnemySpawnPoints; 
   


    private int m_RoundNumber;              
    private WaitForSeconds m_StartWait;     
    private WaitForSeconds m_EndWait;       
    private TankManager m_RoundWinner;
    private TankManager m_GameWinner;       


    private void Start()
    {
        m_StartWait = new WaitForSeconds(m_StartDelay);
        m_EndWait = new WaitForSeconds(m_EndDelay);

        SpawnAllTanks();
        SetCameraTargets();

        for (int i = 0; i < m_Tanks.Length; i++)
        {
            m_Tanks[i].m_Wins = 0;
            m_Tanks[i].m_Losses = 0;
        }

        StartCoroutine(GameLoop());
    }

    private void SpawnAllTanks()
    {
        for (int i = 0; i < m_Tanks.Length; i++)
        {
            m_Tanks[i].m_Instance =
                Instantiate(m_TankPrefab, m_Tanks[i].m_SpawnPoint.position, m_Tanks[i].m_SpawnPoint.rotation) as GameObject;
            m_Tanks[i].m_PlayerNumber = i + 1;
            m_Tanks[i].Setup();
        }
    }


    private void SetCameraTargets()
    {
        Transform[] targets = new Transform[m_Tanks.Length];

        for (int i = 0; i < targets.Length; i++)
        {
            targets[i] = m_Tanks[i].m_Instance.transform;
        }

        m_CameraControl.m_Targets = targets;
    }


    private IEnumerator GameLoop()
    {
        yield return StartCoroutine(RoundStarting());
        yield return StartCoroutine(RoundPlaying());
        yield return StartCoroutine(RoundEnding());

        // SI HAY GANADOR O SE ACABÓ EL TIEMPO, REINICIAMOS TODO
        if (m_GameWinner != null || m_Timer >= m_MaxGameTime)
        {
            Time.timeScale = 0f;

        }
        else 
        {
            StartCoroutine(GameLoop());
        }
    }

    private IEnumerator RoundStarting()
    {
        ResetAllTanks ();
        DisableTankControl ();
        m_CameraControl.SetStartPositionAndSize ();

        m_RoundNumber++;
        m_MessageText.text = "ROUND " + m_RoundNumber;

        yield return m_StartWait;
    }


    private IEnumerator RoundPlaying()
    {
        EnableTankControl();
        m_MessageText.text = string.Empty; 

        while (!OneTankLeft() && m_Timer < m_MaxGameTime)
        {
            m_Timer += Time.deltaTime; 

            if (m_Timer >= m_MaxGameTime)
            {
                break;
            }
            
            ActualizarTextoReloj();
            yield return null;
        }
    }

    private void ActualizarTextoReloj()
    {
        if (m_TimerText == null) return; 

        float tiempoRestante = m_MaxGameTime - m_Timer;
        if (tiempoRestante < 0) tiempoRestante = 0;

        int minutos = Mathf.FloorToInt(tiempoRestante / 60);
        int segundos = Mathf.FloorToInt(tiempoRestante % 60);

        m_TimerText.text = string.Format("{0:00}:{1:00}", minutos, segundos);
        
        if (tiempoRestante < 30f) {
            m_TimerText.color = Color.red;
        }
    }

    private IEnumerator RoundEnding()
    {
    DisableTankControl();
    m_RoundWinner = null;

    
    if (m_Timer >= m_MaxGameTime)
    {
        m_GameWinner = null;
    }
    else
    {
        m_RoundWinner = GetRoundWinner();

        if (m_RoundWinner != null)
        {
            // ganador gana ronda
            m_RoundWinner.m_Wins++;

            // los demás pierden
            for (int i = 0; i < m_Tanks.Length; i++)
            {
                if (m_Tanks[i] != m_RoundWinner)
                m_Tanks[i].m_Losses++;
            }
        }
        else
        {
            // empate todos pierden
            for (int i = 0; i < m_Tanks.Length; i++)
                m_Tanks[i].m_Losses++;
        }
    }

        // verificar si alguien llegó a 5 pérdidas
        m_GameWinner = GetGameWinner();

        m_MessageText.text = EndMessage();

        yield return m_EndWait;
    }



    private bool OneTankLeft()
    {
        int numTanksLeft = 0;
        for (int i = 0; i < m_Tanks.Length; i++)
        {
            if (m_Tanks[i].m_Instance.activeSelf)
                numTanksLeft++;
        }
        return numTanksLeft <= 1;
    }


    private TankManager GetRoundWinner()
    {
        for (int i = 0; i < m_Tanks.Length; i++)
        {
            if (m_Tanks[i].m_Instance.activeSelf)
                return m_Tanks[i];
        }
        return null;
    }


    private TankManager GetGameWinner()
    {
        for (int i = 0; i < m_Tanks.Length; i++)
        {
            if (m_Tanks[i].m_Losses >= m_MaxLosses)
            {
               // gana el que NO perdió
                for (int j = 0; j < m_Tanks.Length; j++)
                {
                    if (j != i)
                        return m_Tanks[j];
               }
           }
    }
    return null;
    }



    private string EndMessage()
    {
        string message = "EMPATE!";

        if (m_Timer >= m_MaxGameTime && m_GameWinner == null)
        {
            message = "¡TIEMPO AGOTADO!\nAMBOS JUGADORES PIERDEN";
        }
        else if (m_RoundWinner != null)
        {
            message = m_RoundWinner.m_ColoredPlayerText + " GANA LA RONDA!";
        }

        message += "\n\n";

        for (int i = 0; i < m_Tanks.Length; i++)
        {
            message += m_Tanks[i].m_ColoredPlayerText +
           " | Ganadas: " + m_Tanks[i].m_Wins +
           " | Perdidas: " + m_Tanks[i].m_Losses + "\n";
 
        }

        message += "\nTIEMPO: " + m_Timer.ToString("F1") + "s / " + m_MaxGameTime + "s";

        if (m_GameWinner != null)
        {
            message = m_GameWinner.m_ColoredPlayerText + " GANA EL JUEGO!";
            message += "\nEl oponente alcanzó " + m_MaxLosses + " DERROTAS";
            message += "\nTIEMPO TOTAL: " + m_Timer.ToString("F2") + " segundos";
        }


        return message; 
    }

    private void ResetAllTanks()
    {
        for (int i = 0; i < m_Tanks.Length; i++)
        {
            m_Tanks[i].Reset();
        }
    }

    private void EnableTankControl()
    {
        for (int i = 0; i < m_Tanks.Length; i++)
        {
            m_Tanks[i].EnableControl();
        }
    }

    private void DisableTankControl()
    {
        for (int i = 0; i < m_Tanks.Length; i++)
        {
            m_Tanks[i].DisableControl();
        }
    }
}