using UnityEngine;
using UnityEngine.SceneManagement; // Обязательно для перезапуска сцен

public class GameManager : MonoBehaviour
{
    [Header("Окна интерфейса")]
    public GameObject victoryPanel; // Сюда перетащим панель победы

    void Start()
    {
        // При старте уровня прячем панель победы (если забыли выключить в редакторе)
        if (victoryPanel != null)
            victoryPanel.SetActive(false);
    }

    // Метод для перезапуска игры при смерти
    public void RestartGame()
    {
        // Выгружаем и загружаем текущую сцену заново
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Метод для вызова экрана победы
    public void WinLevel()
    {
        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true); // Показываем меню

            // Возвращаем курсор мыши, чтобы нажать кнопки
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    // Кнопка "Выйти"
    public void ExitGame()
    {
        Application.Quit(); // Закрывает скомпилированную игру
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Останавливает тест в Unity
#endif
    }
}
