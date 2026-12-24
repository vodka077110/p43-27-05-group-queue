static class AttemptQueue
{
    // Условие: README.md, пункт 1.
    public static List<int> DefenseOrder(List<int> teams, List<int> failFirst)
    {
        Queue<int> queue = new Queue<int>(teams); // копия, исходный список не меняется
        List<int> order = new List<int>();
        while (queue.Count > 0)
        {
            int team = queue.Dequeue(); // берём первую команду из очереди
            bool firstTry = !order.Contains(team); // в списке попыток её ещё нет
            order.Add(team);
            if (firstTry && failFirst.Contains(team))
                queue.Enqueue(team); // не объяснила, встаёт в конец очереди
        }
        return order;
    }
}
