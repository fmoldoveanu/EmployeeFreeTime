using System;
using System.Collections.Generic;

class Solution
{
    public class Interval
    {
        public int start;
        public int end;

        public Interval() { start = 0; end = 0; }
        public Interval(int s, int e) { start = s; end = e; }
    }
    
    public static List<Interval> EmployeeFreeTime(List<List<Interval>> schedule)
    {
        List<Interval> allIntervals = new List<Interval>();

        // Flatten all schedules into one list
        foreach (var employee in schedule)
        {
            allIntervals.AddRange(employee);
        }

        // Sort intervals by start time
        allIntervals.Sort((a, b) => a.start.CompareTo(b.start));

        List<Interval> merged = new List<Interval>();
        Interval current = allIntervals[0];

        // Merge overlapping intervals
        for (int i = 1; i < allIntervals.Count; i++)
        {
            if (allIntervals[i].start <= current.end)
            {
                current.end = Math.Max(current.end, allIntervals[i].end);
            }
            else
            {
                merged.Add(current);
                current = allIntervals[i];
            }
        }
        merged.Add(current);

        // Find gaps between merged intervals
        List<Interval> freeTimes = new List<Interval>();
        for (int i = 1; i < merged.Count; i++)
        {
            int start = merged[i - 1].end;
            int end = merged[i].start;
            if (start < end)
            {
                freeTimes.Add(new Interval(start, end));
            }
        }

        return freeTimes;
    }


    public static void Main(string[] args)
    {
        List<List<Interval>> schedule = new List<List<Interval>>()
        {
            new List<Interval>() { new Interval(1, 2), new Interval(5, 6) },
            new List<Interval>() { new Interval(1, 3) },
            new List<Interval>() { new Interval(4, 10) }
        };

        List<Interval> freeTimes = EmployeeFreeTime(schedule);

        Console.WriteLine("Employee Free Time Intervals:");
        foreach (var interval in freeTimes)
        {
            Console.WriteLine($"[{interval.start}, {interval.end}]");
        }
    }
}