using UnityEngine;

public interface IDamage
{
    // Нанести урон объекту
    void TakeDamage(float amount);

    // Опционально: тип источника урона, позиция и т.п. можно добавить позже
}

public interface IHealth
{
    // Текущее здоровье
    float CurrentHealth { get; }

    // Максимальное здоровье
    float MaxHealth { get; }

    // Восстановление/установки здоровья
    void Heal(float amount);
    void SetHealth(float value);

    // Смерть
    void Die();
}

public interface IInteractable
{
    // Краткое описание для UI (подсказка игроку)
    string InteractionPrompt { get; }

    // Взаимодействие с объектом (например, игрок)
    void Interact(GameObject interactor);
}
