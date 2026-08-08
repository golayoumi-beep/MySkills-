using UnityEngine;

public class TriggerZone : MonoBehaviour
{
    public enum ZoneType { KillZone, FinishZone }

    [Header("Тип зоны")]
    public ZoneType type;

    private GameManager gameManager;

    void Start()
    {
        // Автоматически находим GameManager на сцене
        gameManager = Object.FindFirstObjectByType<GameManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        // Проверяем, что в зону вошел именно Игрок
        if (other.CompareTag("Player"))
        {
            if (type == ZoneType.KillZone)
            {
                gameManager.RestartGame(); // Убивает и перезапускает
            }
            else if (type == ZoneType.FinishZone)
            {
                gameManager.WinLevel(); // Открывает меню победы
            }
        }
    }
}
