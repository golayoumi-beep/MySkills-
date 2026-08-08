using UnityEngine;
using UnityEngine.InputSystem; // Обязательно для работы с Новой системой ввода в Unity 6

public class Simple3rdPersonCamera : MonoBehaviour
{
    [Header("Кому следовать")]
    public Transform target; // Перетащите сюда PlayerArmature из иерархии

    [Header("Настройки камеры")]
    public float distance = 4.0f;     // Дистанция от камеры до игрока
    public float height = 2.5f;        // Высота камеры над игроком
    public float sensitivity = 0.2f;   // Чувствительность мыши

    private float currentX = 0.0f;
    private float currentY = 15.0f;

    void Start()
    {
        // Прячем курсор и запираем его в центре экрана при старте игры
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Ищем GameManager на сцене, чтобы проверить состояние игры
        GameManager gameManager = Object.FindFirstObjectByType<GameManager>();

        // Если GameManager найден и панель победы СЕЙЧАС АКТИВНА:
        // Камера полностью останавливает логику скрытия мыши и даёт нажимать кнопки
        if (gameManager != null && gameManager.victoryPanel != null && gameManager.victoryPanel.activeSelf)
        {
            return;
        }

        // Логика для обычного геймплея: если игрок кликнул по экрану, прячем курсор обратно
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (Cursor.lockState != CursorLockMode.Locked)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Считываем смещение мыши через New Input System
        Vector2 mouseDelta = Vector2.zero;
        if (Mouse.current != null)
        {
            mouseDelta = Mouse.current.delta.ReadValue();
        }

        // Настройка осей (без инверсии)
        currentX += mouseDelta.x * sensitivity; // Вправо/Влево
        currentY -= mouseDelta.y * sensitivity; // Вверх/Вниз

        // Ограничиваем наклон по вертикали, чтобы камера не уходила под текстуры
        currentY = Mathf.Clamp(currentY, 5f, 60f);

        // Рассчитываем новую позицию и поворот камеры вокруг цели
        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);
        Vector3 negativeDistance = new Vector3(0.0f, 0.0f, -distance);

        // Обновляем позицию камеры
        transform.position = target.position + (Vector3.up * height) + (rotation * negativeDistance);

        // Камера всегда фокусируется на персонаже
        transform.LookAt(target.position + (Vector3.up * height));
    }
}
