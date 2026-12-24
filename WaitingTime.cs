static class WaitingTime
{
    // Условие: README.md, пункт 3.
    public static int LastFinish(List<int> arrivals, int length)
    {
        int free = 0; // минута, когда преподаватель освободится
        foreach (int arrival in arrivals)
        {
            int start = Math.Max(arrival, free); // начинаем, когда и команда пришла, и преподаватель свободен
            free = start + length;
        }
        return free;
    }

    // Условие: README.md, пункт 4.
    public static int LongestWait(List<int> arrivals, int length)
    {
        int free = 0;    // минута, когда преподаватель освободится
        int longest = 0; // самое долгое ожидание
        foreach (int arrival in arrivals)
        {
            int start = Math.Max(arrival, free);
            int wait = start - arrival; // сколько ждала эта команда
            if (wait > longest)
                longest = wait;
            free = start + length;
        }
        return longest;
    }
}
