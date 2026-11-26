namespace FreelanceMarketplaceApi.Models;

public enum ProjectStatus
{
    Open,       // Проєкт відкритий, шукає виконавця
    Assigned,   // Виконавця обрано
    Completed,  // Завершено
    Cancelled   // Скасовано
}

public enum MilestoneStatus
{
    Pending,     // Очікує фінансування (застави)
    Funded,      // Гроші заблоковано в Escrow
    UnderReview, // Робота на перевірці у замовника
    Completed,   // Робота прийнята, гроші виплачено
    Cancelled    // Скасовано
}
