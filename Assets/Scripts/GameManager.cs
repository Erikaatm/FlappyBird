using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Lugar centralizado para mostrar textos, reiniciar el nivel, actualizar los puntos
    // Quiero quie sea unico por eso lo hago singletone, unica instancia y facilmente accesible desde los demas scripts

    [SerializeField] private GameObject gameOverText;
    [SerializeField] private TMP_Text scoreText;

    public bool isGameOver;

    private int score;

    private static GameManager instance;
    public static GameManager Instance {  get { return instance; } }

    void Awake() // Funcion que se llama antes que start, preconfiguracion 
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Update()
    {
        if(Input.GetMouseButtonDown(0) && isGameOver)
        {
            RestartGame();
        }
    }

    public void GameOver()
    {
        isGameOver = true;
        gameOverText.SetActive(true);
    }

    private void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void IncreaseScore()
    {
        score++;
        scoreText.text = score.ToString();
    }
}
