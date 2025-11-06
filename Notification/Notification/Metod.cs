namespace Notification
{
    public class Metod
    {
        IEnumerable<Notification> FilterAndSort(IEnumerable<Notification> notifications, NotificationFilterOptions options)
        {
            var filteredNotifications = notifications.AsQueryable();

            // Фильтрация по статусу прочтения
            if (options.IsRead.HasValue)
            {
                filteredNotifications = filteredNotifications.Where(n => n.IsRead == options.IsRead.Value);
            }

            // Фильтрация по типу уведомления
            if (options.Types != null && options.Types.Length > 0)
            {
                filteredNotifications = filteredNotifications.Where(n => options.Types.Contains(n.Type));
            }

            // Фильтрация по поисковому тексту
            if (!string.IsNullOrWhiteSpace(options.SearchText))
            {
                filteredNotifications = filteredNotifications.Where(n => n.Title.Contains(options.SearchText, StringComparison.OrdinalIgnoreCase) ||
                                                                          (n.Content != null && n.Content.Contains(options.SearchText, StringComparison.OrdinalIgnoreCase)));
            }

            // Фильтрация по минимальному приоритету
            if (options.MinPriority.HasValue)
            {
                filteredNotifications = filteredNotifications.Where(n => n.Priority >= options.MinPriority.Value);
            }

            // Сортировка
            switch (options.SortBy)
            {
                case SortNotificationBy.Date:
                    filteredNotifications = options.Descending ? filteredNotifications.OrderByDescending(n => n.CreatedAt) : filteredNotifications.OrderBy(n => n.CreatedAt);
                    break;
                case SortNotificationBy.Priority:
                    filteredNotifications = options.Descending ? filteredNotifications.OrderByDescending(n => n.Priority) : filteredNotifications.OrderBy(n => n.Priority);
                    break;
                case SortNotificationBy.Title:
                    filteredNotifications = options.Descending ? filteredNotifications.OrderByDescending(n => n.Title) : filteredNotifications.OrderBy(n => n.Title);
                    break;
            }

            return filteredNotifications.ToList();
        }
    }
}
